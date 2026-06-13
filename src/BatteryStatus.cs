namespace SMSTools;

[Flags]
public enum BatteryStatus
{
    OnBattery = 0b10000000,
    BatteryLow = 0b01000000,
    Bypass = 0b00100000,
    Boost = 0b00010000,
    UpsOk = 0b00001000,
    TestActive = 0b00000100,
    ShutdownActive = 0b00000010,
    BeepOn = 0b00000001
}

public record BatteryStatusExpanded(
    bool OnBattery,
    bool BatteryLow,
    bool Bypass,
    bool Boost,
    bool UpsOk,
    bool TestActive,
    bool ShutdownActive,
    bool BeepOn
);

public static class BatteryStatusExtensions
{
    public static BatteryStatusExpanded Expand(this BatteryStatus status)
    {
        return new(
            OnBattery: status.HasFlag(BatteryStatus.OnBattery),
            BatteryLow: status.HasFlag(BatteryStatus.BatteryLow),
            Bypass: status.HasFlag(BatteryStatus.Bypass),
            Boost: status.HasFlag(BatteryStatus.Boost),
            UpsOk: status.HasFlag(BatteryStatus.UpsOk),
            TestActive: status.HasFlag(BatteryStatus.TestActive),
            ShutdownActive: status.HasFlag(BatteryStatus.ShutdownActive),
            BeepOn: status.HasFlag(BatteryStatus.BeepOn));
    }
}