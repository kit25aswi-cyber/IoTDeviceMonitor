using System.Text.Json;
using System.Text.Json.Serialization;
using IoTDeviceMonitor.Interfaces;
using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Data;

public class JsonDeviceRepository : IDeviceRepository
{
    private readonly string _filePath;
    private const string DataFolder = "data";
    private const string FileName = "devices.json";
    private static readonly JsonSerializerOptions Options = new() 
    {
    WriteIndented = true, 
    Converters = 
    {
        new DeviceJsonConverter(),
        new JsonStringEnumConverter()
    } 
    };
    public JsonDeviceRepository() { _filePath = Path.Combine(DataFolder, FileName); }
    public JsonDeviceRepository(string filePath) { _filePath = filePath; }

    public List<Device> Load()
    {
        try
        {
            if (!File.Exists(_filePath)) { Console.WriteLine($"[INFO] No data file at '{_filePath}'. Starting empty."); return new(); }
            string json = File.ReadAllText(_filePath);
            if (string.IsNullOrWhiteSpace(json)) return new();
            return JsonSerializer.Deserialize<List<Device>>(json, Options) ?? new();
        }
        catch (JsonException j) { Console.WriteLine($"[ERROR] Corrupt JSON: {j.Message}"); return new(); }
        catch (IOException io) { Console.WriteLine($"[ERROR] Cannot read: {io.Message}"); return new(); }
    }
	public void Save(List<Device> devices)
	{
		try
		{
			var directory = Path.GetDirectoryName(
				Path.GetFullPath(_filePath));

			if (!string.IsNullOrEmpty(directory))
			{
				Directory.CreateDirectory(directory);
			}

			File.WriteAllText(
				_filePath,
				JsonSerializer.Serialize(devices, Options));
		}
		catch (IOException io)
		{
			Console.WriteLine($"[ERROR] Cannot save: {io.Message}");
			throw;
		}
	}
}

public class DeviceJsonConverter : JsonConverter<Device>
{

	public override Device? Read(ref Utf8JsonReader reader, Type t, JsonSerializerOptions o)
	{
		using var doc = JsonDocument.ParseValue(ref reader);
		var root = doc.RootElement;

		if (!root.TryGetProperty("$type", out var tp))
			throw new JsonException("Missing $type");

		var options = new JsonSerializerOptions(o);
		options.Converters.Remove(
			options.Converters.First(c => c is DeviceJsonConverter)
		);

		return tp.GetString() switch
		{
			"Router" => JsonSerializer.Deserialize<Router>(root.GetRawText(), options),
			"Switch" => JsonSerializer.Deserialize<Switch>(root.GetRawText(), options),
			"Server" => JsonSerializer.Deserialize<Server>(root.GetRawText(), options),
			var s => throw new JsonException($"Unknown type: {s}")
		};
	}

	public override void Write(Utf8JsonWriter w, Device v, JsonSerializerOptions o)
    {
        w.WriteStartObject();
        w.WriteString("$type", v.DeviceType);
        w.WriteString("DeviceId", v.DeviceId);
        w.WriteString("DeviceName", v.DeviceName);
        w.WriteString("IpAddress", v.IpAddress);
        w.WriteString("Status", v.Status.ToString());
        if (v is Router r) w.WriteNumber("PortCount", r.PortCount);
        else if (v is Switch s) w.WriteNumber("PortCount", s.PortCount);
        else if (v is Server sv) w.WriteString("OperatingSystem", sv.OperatingSystem);
        w.WriteEndObject();
    }
}
