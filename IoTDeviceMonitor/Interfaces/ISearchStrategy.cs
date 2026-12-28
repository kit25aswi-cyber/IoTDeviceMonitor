using IoTDeviceMonitor.Models;
namespace IoTDeviceMonitor.Interfaces;
public interface ISearchStrategy { Device? Search(List<Device> devices, string query); string StrategyName { get; } }
