using IoTDeviceMonitor.Interfaces;
using IoTDeviceMonitor.Models;
namespace IoTDeviceMonitor.Services;
public class DeviceService
{
    private readonly IDeviceRepository _repository;
    private readonly LoggingService _logger;
    private readonly List<Device> _devices = new();
    public DeviceService(IDeviceRepository repository, LoggingService logger) { _repository = repository; _logger = logger; }
    public IReadOnlyList<Device> GetAll() => _devices.AsReadOnly();

    public void AddDevice(Device device)
    {
        if (device == null) throw new ArgumentNullException(nameof(device));
        foreach (var d in _devices)
            if (string.Equals(d.DeviceId, device.DeviceId, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException($"Device ID '{device.DeviceId}' already exists.");
        _devices.Add(device);
        _logger.Log($"ADD {device.DeviceType} '{device.DeviceName}' (ID={device.DeviceId})");
    }
    public void UpdateDevice(string id, string? newName, string? newIp, DeviceStatus? newStatus)
    {
        var d = FindById(id) ?? throw new InvalidOperationException($"Device '{id}' not found.");
        if (!string.IsNullOrWhiteSpace(newName)) d.DeviceName = newName!;
        if (!string.IsNullOrWhiteSpace(newIp)) d.IpAddress = newIp!;
        if (newStatus.HasValue) d.Status = newStatus.Value;
        _logger.Log($"UPDATE device ID={id}");
    }
    public bool DeleteDevice(string id)
    {
        var d = FindById(id); if (d == null) return false;
        _devices.Remove(d); _logger.Log($"DELETE device ID={id}"); return true;
    }
    public void ChangeStatus(string id, DeviceStatus status)
    {
        var d = FindById(id) ?? throw new InvalidOperationException($"Device '{id}' not found.");
        d.Status = status; _logger.Log($"STATUS device ID={id} -> {status}");
    }
    public Device? FindById(string id)
    {
        foreach (var d in _devices)
            if (string.Equals(d.DeviceId, id, StringComparison.OrdinalIgnoreCase)) return d;
        return null;
    }
    public void SortById()
    {
        for (int i = 1; i < _devices.Count; i++)
        {
            var key = _devices[i]; int j = i - 1;
            while (j >= 0 && string.Compare(_devices[j].DeviceId, key.DeviceId, StringComparison.OrdinalIgnoreCase) > 0)
                { _devices[j + 1] = _devices[j]; j--; }
            _devices[j + 1] = key;
        }
        _logger.Log("SORT devices by ID (insertion)");
    }
    public void SortByName()
    {
        for (int i = 1; i < _devices.Count; i++)
        {
            var key = _devices[i]; int j = i - 1;
            while (j >= 0 && string.Compare(_devices[j].DeviceName, key.DeviceName, StringComparison.OrdinalIgnoreCase) > 0)
                { _devices[j + 1] = _devices[j]; j--; }
            _devices[j + 1] = key;
        }
        _logger.Log("SORT devices by Name (insertion)");
    }
    public void SaveAll() { _repository.Save(_devices); _logger.Log($"SAVE {_devices.Count} device(s)"); }
    public void LoadAll() { var loaded = _repository.Load(); _devices.Clear(); _devices.AddRange(loaded); _logger.Log($"LOAD {_devices.Count} device(s)"); }
}
