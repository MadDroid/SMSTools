using System.Text;

namespace SMSTools;

public record UpsSpecs(
    string VoltageRange,
    string CurrentRange,
    string BatteryVoltage,
    string Frequency
)
{
    public static UpsSpecs ParseData(byte[] data)
    {
        return new(
            VoltageRange: Encoding.ASCII.GetString(data, 1, 7).Trim(),
            CurrentRange: Encoding.ASCII.GetString(data, 8, 3).Trim(),
            BatteryVoltage: Encoding.ASCII.GetString(data, 11, 3).Trim(),
            Frequency: Encoding.ASCII.GetString(data, 14, 2).Trim()
        );
    }
}