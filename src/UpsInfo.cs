using System.Text;

namespace SMSTools;

public record UpsInfo(string Model, string Version)
{
    public static UpsInfo ParseData(byte[] data)
    {
        return new(
            Model: Encoding.ASCII.GetString(data, 1, 12).Trim(),
            Version: Encoding.ASCII.GetString(data, 13, 3).Trim()
        );
    }
}