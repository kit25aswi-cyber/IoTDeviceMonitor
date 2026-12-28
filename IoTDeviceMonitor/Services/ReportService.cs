using System.Text;
using IoTDeviceMonitor.Interfaces;
using IoTDeviceMonitor.Models;
namespace IoTDeviceMonitor.Services;
public class ReportService : IReportGenerator
{
    public string GenerateHealthReport(List<Device> devices)
    {
        if (devices == null || devices.Count == 0) return "No devices registered.";
        int online = 0, offline = 0, maint = 0;
        foreach (var d in devices) { if (d.Status == DeviceStatus.Online) online++; else if (d.Status == DeviceStatus.Offline) offline++; else maint++; }
        var sb = new StringBuilder();
        sb.AppendLine("========== SYSTEM HEALTH REPORT ==========");
        sb.AppendLine($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        sb.AppendLine($"Total Devices : {devices.Count}");
        sb.AppendLine($"  Online      : {online}");
        sb.AppendLine($"  Offline     : {offline}");
        sb.AppendLine($"  Maintenance : {maint}");
        double pct = online * 100.0 / devices.Count;
        sb.AppendLine($"Health Score  : {pct:F1}%");
        if (offline > 0)
        {
            sb.AppendLine().AppendLine("Devices needing attention:");
            foreach (var d in devices) if (d.Status == DeviceStatus.Offline)
                sb.AppendLine($"  - {d.DeviceId} {d.DeviceName} ({d.IpAddress})");
        }
        sb.AppendLine("==========================================");
        return sb.ToString();
    }
}
