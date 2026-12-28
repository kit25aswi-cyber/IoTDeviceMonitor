namespace IoTDeviceMonitor.Models;
public abstract class Device
{
    private string _deviceName = string.Empty;
    private string _ipAddress = string.Empty;
    public string DeviceId { get; set; } = string.Empty;
    public string DeviceName
    {
        get => _deviceName;
        set { if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Device name cannot be empty."); _deviceName = value.Trim(); }
    }
    public string IpAddress
    {
        get => _ipAddress;
        set { if (!System.Net.IPAddress.TryParse(value, out _)) throw new ArgumentException($"Invalid IP: {value}"); _ipAddress = value.Trim(); }
    }
    public DeviceStatus Status { get; set; } = DeviceStatus.Offline;
    public abstract string DeviceType { get; }
    public virtual string GetDescription() => $"{DeviceType} '{DeviceName}' ({DeviceId}) @ {IpAddress} - {Status}";
    protected Device() { }
    protected Device(string id, string name, string ip, DeviceStatus status)
    { DeviceId = id; DeviceName = name; IpAddress = ip; Status = status; }
}
