using System.Text.Json.Serialization;

namespace SMSTools;

[JsonSourceGenerationOptions(WriteIndented = true)]
[JsonSerializable(typeof(UpsInfo))]
[JsonSerializable(typeof(UpsState))]
[JsonSerializable(typeof(UpsSpecs))]
[JsonSerializable(typeof(BatteryStatus))]
[JsonSerializable(typeof(BatteryStatusExpanded))]
public partial class SourceGenerationContext : JsonSerializerContext {}