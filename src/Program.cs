using System.Text.Json;
using SMSTools;

if (args.Length < 2)
{
    PrintHelp();
    return;
}

var portName = args[0];

if (!Path.Exists(portName))
{
    Console.Error.WriteLine($"Port '{portName}' not found.");
    return;
}

using var ups = new SinglePhase(portName, 2400);

object? data = args[1] switch
{
    "info" => ups.GetInfo(),
    "state" => ups.GetState(),
    "specs" => ups.GetSpecs(),
    var invalid => $"'{invalid}' is not a valid command."
};

if (data is string)
{
    Console.Error.WriteLine(data);
    PrintHelp();
    return;
}

var options = new JsonSerializerOptions
{
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    TypeInfoResolver = SourceGenerationContext.Default,
    WriteIndented = true
};

var json = SerializeData(data);

Console.WriteLine(json);

static void PrintHelp()
{
    var appPath = Environment.ProcessPath!;
    var appName = appPath[(appPath.LastIndexOf('/') + 1)..];
    Console.WriteLine($"Usage: {appName} [PORT] [COMMAND]");
    Console.WriteLine();
    Console.WriteLine("PORT:");
    Console.WriteLine("  Path to the serial device (e.g. /dev/ttyUSB0).");
    Console.WriteLine();
    Console.WriteLine("COMMAND:");
    Console.WriteLine("  info    Get information about the UPS.");
    Console.WriteLine("  state   Get the state of the UPS.");
    Console.WriteLine("  specs   Get the specifications of the UPS.");
}

static string SerializeData(object data)
{
    var options = new JsonSerializerOptions
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        TypeInfoResolver = SourceGenerationContext.Default,
        WriteIndented = true
    };

#pragma warning disable IL2026 // Members annotated with 'RequiresUnreferencedCodeAttribute' require dynamic access otherwise can break functionality when trimming application code
#pragma warning disable IL3050 // Calling members annotated with 'RequiresDynamicCodeAttribute' may break functionality when AOT compiling.
    var json = JsonSerializer.Serialize(data, data.GetType(), options: options);

    return json;
}