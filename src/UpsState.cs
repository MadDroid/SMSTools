namespace SMSTools;

public record UpsState(
    double LastInputVoltage,
    double InputVoltage,
    double OutputVoltage,
    double Load,
    double InputFrequency,
    double BatteryCharge,
    double Temperature,
    BatteryStatusExpanded Status
)
{
    public static UpsState ParseData(byte[] data)
    {
        double lastInputVoltage = ((data[1] << 8) | data[2]) / 10d;
        double inputVoltage = ((data[3] << 8) | data[4]) / 10;
        double outputVoltage = ((data[5] << 8) | data[6]) / 10.0;
        double load = ((data[7] << 8) | data[8]) / 10.0;
        double outputFrequency = ((data[9] << 8) | data[10]) / 10.0;
        double batteryCharge = ((data[11] << 8) | data[12]) / 10.0;
        double temperature = ((data[13] << 8) | data[14]) / 10.0;

        var batteryStatus = (BatteryStatus)data[15];

        return new(
            lastInputVoltage,
            inputVoltage,
            outputVoltage,
            load,
            outputFrequency,
            batteryCharge,
            temperature,
            batteryStatus.Expand()
        );
    }
}