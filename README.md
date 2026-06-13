# SMSTools

CLI utility to read metrics and status flags from single-phase **Legrand SMS UPS** systems via a USB port connection.

It outputs clean JSON, making it easy to pipe directly into monitoring tools like **Zabbix**.

## Repository Contents
- `src/`: The C# source code for the utility.
- `monofasico.xml`: The original protocol specifications file extracted from the official **SMS PowerView** desktop application. It serves as the reverse-engineering baseline for commands like `Q`, `I` and `F`.
- `ups_sms_by_zabbix_agent_template.yaml`: A pre-configured Zabbix template designed to ingest this tool's JSON output, automatically map the values, and handle metrics spacing.

## Setting Up the Persistent `/dev/ttyUPS` Symlink
On Linux, serial device path like `/dev/ttyUSB0` or `/dev/ttyACM0` can shift randomly after a reboot or when reconnecting cables. To lock the interface path permanently to `/dev/ttyUPS`, create a custom `udev` hardware rule.

### 1. Identify Your Serial Adapter
Plug in your UPS USB cable and find its Vendor ID(`idVendor`) and Product ID(`idProduct`) by running:
```bash
lsusb
```
*Look for a line matching your UPS (in my case is **Prolific Technology, Inc. ATEN Serial Bridge**). It will display an identifier pair like `1a86:7523` where `1a86` is the Vendor ID and `7523` is the Product ID.*

### 2. Create the udev Rule
Create a new configuration rule file:
```bash
sudo vim /etc/udev/rules.d/99-sms-ups.rules
```
Paste de following line, replacing `XXXX` with your **Vendor ID** and `YYYY` with your **Product ID**
```plaintext
SUBSYSTEM=="tty", ATTRS{idVendor}=="XXXX", ATTRS{idProduct}=="YYYY", SYMLINK+="ttyUPS", MODE="0660", GROUP="dialout"
```

### 3. Reload Rules
Apply the changes immediately without rebooting:
```bash
sudo udevadm control --reload-rules
sudo udevadm trigger
``` 
Your USB interface will now persistenly mount under `/dev/ttyUPS` whenever connected.

## Usage
```bash
./SMSTools [PORT] [COMMAND]
```
- **PORT**: Path to your USB device (e.g., `/dev/ttyUPS` or `/dev/ttyUSB0`).
- **COMMAND**: `info`, `state` or `specs`.

### Examples
```bash
./SMSTools /dev/ttyUPS info
./SMSTools /dev/ttyUPS state
./SMSTools /dev/ttyUPS specs
```

## JSON Output Formats
`info` (Command 'I')
```json
{
  "model": "PRO1500BiBiW",
  "version": "1.3"
}
```
`specs` (Command 'F')
```json
{
  "voltageRange": "EBiS220",
  "currentRange": "000",
  "batteryVoltage": "24",
  "frequency": "60"
}
```
`state` (Command 'Q')
```json
{
  "lastInputVoltage": 232.0,
  "inputVoltage": 232.0,
  "outputVoltage": 220.9,
  "load": 25.5,
  "inputFrequency": 60,
  "batteryCharge": 100.0,
  "temperature": 24.2,
  "status": {
    "onBattery": false,
    "batteryLow": false,
    "bypass": false,
    "boost": false,
    "upsOk": true,
    "testActive": false,
    "shutdownActive": false,
    "beepOn": false
  }
}
```
## Zabbix Integration Setup

1. Create a configuration file snippet on the monitored host (e.g., `/etc/zabbix/zabbix_agentd.d/ups.conf`)
```plaintext
UserParameter=ups.get[*], /opt/smstools/SMSTools /dev/ttyUPS $1
```
2. Restart Zabbix Agent to apply the new parameter. 
```bash
sudo systemctl restart zabbix-agent
```
3. Import the template.
