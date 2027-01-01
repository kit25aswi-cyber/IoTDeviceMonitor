using IoTDeviceMonitor.Data;
using IoTDeviceMonitor.Interfaces;
using IoTDeviceMonitor.Services;
using IoTDeviceMonitor.Utilities;

namespace IoTDeviceMonitor;

public class Program
{
    private static DeviceService _service = null!;
    private static readonly ISearchStrategy _search = new LinearSearchByIdOrName();
    private static readonly IReportGenerator _report = new ReportService();

    public static void Main()
    {
        Console.WriteLine("Welcome to IoT Device Monitoring System");
        _service = new DeviceService(new JsonDeviceRepository(), new LoggingService());
        try { _service.LoadAll(); } catch (Exception ex) { Console.WriteLine($"[WARN] Load failed: {ex.Message}"); }
        RunMenu();
        _service.SaveAll();
        Console.WriteLine("Goodbye.");
    }

    private static void RunMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("========== IoT DEVICE MONITORING SYSTEM ==========");
            Console.WriteLine("1. Register Device");   Console.WriteLine("2. View All Devices");
            Console.WriteLine("3. Search Device");     Console.WriteLine("4. Update Device");
            Console.WriteLine("5. Delete Device");     Console.WriteLine("6. Change Device Status");
            Console.WriteLine("7. Sort Devices");      Console.WriteLine("8. Generate Health Report");
            Console.WriteLine("9. Save Data");         Console.WriteLine("10. Load Data");
            Console.WriteLine("0. Exit");
            Console.WriteLine("=================================================");
            int choice = InputValidator.ReadIntInRange("Choose: ", 0, 10);
            try
            {
                switch (choice)
                {
                    case 1: Register(); break; case 2: ViewAll(); break; case 3: Search(); break;
                    case 4: Update(); break;   case 5: Delete(); break;  case 6: ChangeStatus(); break;
                    case 7: Sort(); break;     case 8: Report(); break;
                    case 9: _service.SaveAll(); Console.WriteLine("Saved."); Pause(); break;
                    case 10: _service.LoadAll(); Console.WriteLine("Loaded."); Pause(); break;
                    case 0: return;
                }
            }
            catch (Exception ex) { Console.WriteLine($"[ERROR] {ex.Message}"); Pause(); }
        }
    }

    private static void Register()
    {
        string id = InputValidator.ReadNonEmpty("Device ID: ");
        Console.Write("Type (router/switch/server): "); string type = (Console.ReadLine() ?? "").Trim().ToLower();
        string name = InputValidator.ReadNonEmpty("Name: ");
        string ip = InputValidator.ReadValidIp("IP: ");
        var status = InputValidator.ReadStatus();
        _service.AddDevice(DeviceFactory.Create(type, id, name, ip, status));
        Console.WriteLine("Device registered."); Pause();
    }
    private static void ViewAll()
    {
        var all = _service.GetAll();
        if (all.Count == 0) { Console.WriteLine("No devices."); Pause(); return; }
        Console.WriteLine($"{"ID",-8} {"Name",-15} {"Type",-8} {"IP",-16} {"Status",-12}");
        Console.WriteLine(new string('-', 65));
        foreach (var d in all) Console.WriteLine($"{d.DeviceId,-8} {d.DeviceName,-15} {d.DeviceType,-8} {d.IpAddress,-16} {d.Status,-12}");
        Pause();
    }
    private static void Search()
    {
        var q = InputValidator.ReadNonEmpty("Search ID or Name: ");
        var f = _search.Search(_service.GetAll().ToList(), q);
        Console.WriteLine(f == null ? "Not found." : f.GetDescription()); Pause();
    }
    private static void Update()
    {
        var id = InputValidator.ReadNonEmpty("ID to update: ");
        Console.Write("New Name (blank=keep): "); var n = Console.ReadLine();
        Console.Write("New IP (blank=keep): ");   var ip = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(ip) && !InputValidator.IsValidIp(ip!)) { Console.WriteLine("Invalid IP."); Pause(); return; }
        _service.UpdateDevice(id, n, ip, null);
        Console.WriteLine("Updated."); Pause();
    }
    private static void Delete()
    {
        var id = InputValidator.ReadNonEmpty("ID to delete: ");
        Console.WriteLine(_service.DeleteDevice(id) ? "Deleted." : "Not found."); Pause();
    }
    private static void ChangeStatus()
    {
        var id = InputValidator.ReadNonEmpty("ID: ");
        var s = InputValidator.ReadStatus();
        _service.ChangeStatus(id, s); Console.WriteLine("Updated."); Pause();
    }
    private static void Sort()
    {
        Console.WriteLine("1) By ID  2) By Name");
        int c = InputValidator.ReadIntInRange("Choice: ", 1, 2);
        if (c == 1) _service.SortById(); else _service.SortByName();
        Console.WriteLine("Sorted."); Pause();
    }
	private static void Report()
	{
		string report = _report.GenerateHealthReport(_service.GetAll().ToList());
		Console.WriteLine(report);
		Directory.CreateDirectory("reports");
		string path = Path.Combine("reports", $"health_{DateTime.Now:yyyyMMdd_HHmmss}.txt");
		File.WriteAllText(path, report);
		Console.WriteLine($"Report saved to {path}");
		Pause();
	}
	private static void Pause() { Console.WriteLine("\nPress Enter..."); Console.ReadLine(); }
}
