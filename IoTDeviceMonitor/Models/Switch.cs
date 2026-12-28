namespace IoTDeviceMonitor.Models;
public class Switch : Device
{
    public int PortCount { get; set; } = 24;
    public override string DeviceType => "Switch";
    public Switch() { }
    public Switch(string id, string name, string ip, DeviceStatus s, int ports = 24) : base(id, name, ip, s) { PortCount = ports; }
    public override string GetDescription() => base.GetDescription() + $" | Ports: {PortCount}";
}
