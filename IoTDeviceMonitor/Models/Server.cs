namespace IoTDeviceMonitor.Models;
public class Server : Device
{
    public string OperatingSystem { get; set; } = "Linux";
    public override string DeviceType => "Server";
    public Server() { }
    public Server(string id, string name, string ip, DeviceStatus s, string os = "Linux") : base(id, name, ip, s) { OperatingSystem = os; }
    public override string GetDescription() => base.GetDescription() + $" | OS: {OperatingSystem}";
}
