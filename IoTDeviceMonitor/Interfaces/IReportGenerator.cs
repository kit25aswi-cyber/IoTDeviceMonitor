using IoTDeviceMonitor.Models;
namespace IoTDeviceMonitor.Interfaces;
public interface IReportGenerator { string GenerateHealthReport(List<Device> devices); }
