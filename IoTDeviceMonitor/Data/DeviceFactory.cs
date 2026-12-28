using IoTDeviceMonitor.Models;
namespace IoTDeviceMonitor.Data;
public static class DeviceFactory
{
    public static Device Create(string type, string id, string name, string ip, DeviceStatus s) => type.ToLower() switch
    {
        "router" => new Router(id, name, ip, s),
        "switch" => new Switch(id, name, ip, s),
        "server" => new Server(id, name, ip, s),
        _ => throw new ArgumentException($"Unknown device type: {type}")
    };
}
