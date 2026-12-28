using System.Net;
using IoTDeviceMonitor.Models;
namespace IoTDeviceMonitor.Utilities;
public static class InputValidator
{
    public static string ReadNonEmpty(string prompt)
    {
        while (true) { Console.Write(prompt); var i = Console.ReadLine(); if (!string.IsNullOrWhiteSpace(i)) return i.Trim(); Console.WriteLine("  ! Empty input."); }
    }
    public static bool IsValidIp(string ip) => IPAddress.TryParse(ip, out _);
    public static string ReadValidIp(string prompt)
    {
        while (true) { var ip = ReadNonEmpty(prompt); if (IsValidIp(ip)) return ip; Console.WriteLine("  ! Invalid IP."); }
    }
    public static int ReadIntInRange(string prompt, int min, int max)
    {
        while (true) { Console.Write(prompt); if (int.TryParse(Console.ReadLine(), out var v) && v >= min && v <= max) return v; Console.WriteLine($"  ! Enter {min}-{max}."); }
    }
    public static DeviceStatus ReadStatus()
    {
        Console.WriteLine("  Status: 1) Online  2) Offline  3) Maintenance");
        return ReadIntInRange("  Choice: ", 1, 3) switch { 1 => DeviceStatus.Online, 2 => DeviceStatus.Offline, _ => DeviceStatus.Maintenance };
    }
}
