using IoTDeviceMonitor.Interfaces;
using IoTDeviceMonitor.Models;
namespace IoTDeviceMonitor.Services;
public class LinearSearchByIdOrName : ISearchStrategy
{
    public string StrategyName => "Linear Search (ID or Name)";
    public Device? Search(List<Device> devices, string query)
    {
        if (string.IsNullOrWhiteSpace(query)) return null;
        query = query.Trim();
        for (int i = 0; i < devices.Count; i++)
        {
            var d = devices[i];
            if (string.Equals(d.DeviceId, query, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(d.DeviceName, query, StringComparison.OrdinalIgnoreCase)) return d;
        }
        return null;
    }
}
