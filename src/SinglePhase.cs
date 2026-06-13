using System.IO.Ports;

namespace SMSTools;

public sealed class SinglePhase(string portName, int baudRate) : IDisposable
{
    private readonly SerialPort _serialPort = new(portName, baudRate, Parity.None, 8, StopBits.One)
    {
        ReadTimeout = 2000
    };

    public UpsState GetState()
    {
        var data = ExecuteCommand('Q');
        return UpsState.ParseData(data);
    }

    public UpsInfo GetInfo()
    {
        var data = ExecuteCommand('I');
        return UpsInfo.ParseData(data);
    }

    public UpsSpecs GetSpecs()
    {
        var data = ExecuteCommand('F');
        return UpsSpecs.ParseData(data);
    }

    private byte[] ExecuteCommand(char cmd, int retries = 3)
    {
        var command = BuildCommand(cmd);

        var buffer = new byte[18];

        while (retries-- > 0)
        {
            try
            {
                var bytesRead = SendCommand(command, buffer);

                if (bytesRead >= buffer.Length)
                {
                    ValidateChecksum(buffer[0..16], buffer[16]);
                    return buffer;
                }
            }
            catch (TimeoutException)
            {
                // Retry
            }
            catch(InvalidOperationException ex) when (ex.Message.StartsWith("Wrong checksum"))
            {
                // Retry
            }

            Thread.Sleep(200);
        }

        throw new InvalidOperationException($"UPS didn't returned a valid response for command '{cmd}'.");
    }

    private int SendCommand(byte[] command, byte[] buffer)
    {
        if (!_serialPort.IsOpen)
        {
            _serialPort.Open();
        }

        _serialPort.DiscardInBuffer();
        _serialPort.Write(command, 0, command.Length);

        Thread.Sleep(300);

        return _serialPort.Read(buffer, 0, buffer.Length);
    }

    private static byte[] BuildCommand(char command)
    {
        byte[] packet = new byte[7];

        Array.Fill<byte>(packet, 0xFF);

        packet[0] = (byte)command;
        packet[5] = CalculateChecksum(packet[0..5]);

        packet[6] = (byte)'\r';

        return packet;
    }

    private static byte CalculateChecksum(byte[] data)
    {
        var sum = data.Aggregate((a, b) => (byte)(a + b));
        return (byte)(sum * -1);
    }

    private static void ValidateChecksum(byte[] data, byte expectedChecksum)
    {
        var currentChecksum = CalculateChecksum(data);

        if (currentChecksum != expectedChecksum)
        {
            throw new InvalidOperationException($"Wrong checksum. Current: '{currentChecksum}', Expected: '{expectedChecksum}'");
        }
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
        _serialPort.Dispose();
    }
}