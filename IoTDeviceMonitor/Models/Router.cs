namespace IoTDeviceMonitor.Models;
public class Router : Device
{
    public int PortCount { get; set; } = 4;
    public override string DeviceType => "Router";
    public Router() { }
    public Router(string id, string name, string ip, DeviceStatus s, int ports = 4) : base(id, name, ip, s) { PortCount = ports; }
    public override string GetDescription() => base.GetDescription() + $" | Ports: {PortCount}";
}
