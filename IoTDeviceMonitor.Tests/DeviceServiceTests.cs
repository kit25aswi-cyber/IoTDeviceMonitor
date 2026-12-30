using IoTDeviceMonitor.Interfaces;
using IoTDeviceMonitor.Models;
using IoTDeviceMonitor.Services;
using Xunit;
using IoTDeviceMonitor.Data;

namespace IoTDeviceMonitor.Tests;

public class FakeRepository : IDeviceRepository
{
    public List<Device> Stored { get; set; } = new();
    public List<Device> Load() => Stored;
    public void Save(List<Device> devices) => Stored = new List<Device>(devices);
}

public class DeviceServiceTests
{
    private static DeviceService Make(out FakeRepository repo)
    {
        repo = new FakeRepository();
        var log = new LoggingService(Path.Combine(Path.GetTempPath(), $"iot_test_{Guid.NewGuid()}.txt"));
        return new DeviceService(repo, log);
    }

    [Fact] public void Add_IncreasesCount() { var s = Make(out _); s.AddDevice(new Router("R1","A","10.0.0.1",DeviceStatus.Online)); Assert.Single(s.GetAll()); }
    [Fact] public void Add_DuplicateId_Throws() { var s = Make(out _); s.AddDevice(new Router("R1","A","10.0.0.1",DeviceStatus.Online)); Assert.Throws<InvalidOperationException>(() => s.AddDevice(new Server("R1","B","10.0.0.2",DeviceStatus.Offline))); }
    [Fact] public void Search_ByName_Finds() { var s = Make(out _); s.AddDevice(new Switch("S1","Core","10.0.0.1",DeviceStatus.Online)); var f = new LinearSearchByIdOrName().Search(s.GetAll().ToList(),"Core"); Assert.NotNull(f); Assert.Equal("S1", f!.DeviceId); }
    [Fact] public void Search_Missing_ReturnsNull() { var s = Make(out _); Assert.Null(new LinearSearchByIdOrName().Search(s.GetAll().ToList(),"x")); }
    [Fact] public void ChangeStatus_Works() { var s = Make(out _); s.AddDevice(new Server("V1","V","10.0.0.5",DeviceStatus.Offline)); s.ChangeStatus("V1",DeviceStatus.Online); Assert.Equal(DeviceStatus.Online, s.FindById("V1")!.Status); }
    [Fact] public void Delete_Removes() { var s = Make(out _); s.AddDevice(new Router("R1","A","10.0.0.1",DeviceStatus.Online)); Assert.True(s.DeleteDevice("R1")); Assert.Empty(s.GetAll()); }
    [Fact] public void SortById_OrdersAsc() { var s = Make(out _); s.AddDevice(new Router("Z9","Z","10.0.0.1",DeviceStatus.Online)); s.AddDevice(new Router("A1","A","10.0.0.2",DeviceStatus.Online)); s.AddDevice(new Router("M5","M","10.0.0.3",DeviceStatus.Online)); s.SortById(); Assert.Equal(new[]{"A1","M5","Z9"}, s.GetAll().Select(d => d.DeviceId).ToArray()); }
    [Fact] public void InvalidIp_Throws() { Assert.Throws<ArgumentException>(() => new Router { DeviceId="X", DeviceName="B", IpAddress="999.999.999.999" }); }
    [Fact] public void Report_CountsStatuses() { var devices = new List<Device> { new Router("R1","A","10.0.0.1",DeviceStatus.Online), new Router("R2","B","10.0.0.2",DeviceStatus.Offline), new Router("R3","C","10.0.0.3",DeviceStatus.Online), new Router("R4","D","10.0.0.4",DeviceStatus.Maintenance) }; var r = new ReportService().GenerateHealthReport(devices); Assert.Contains("Online      : 2", r); Assert.Contains("Offline     : 1", r); Assert.Contains("Maintenance : 1", r); }
    [Fact] public void SaveLoad_RoundTrips() { var r = new FakeRepository(); var l = new LoggingService(Path.Combine(Path.GetTempPath(),$"x_{Guid.NewGuid()}.txt")); var s = new DeviceService(r, l); s.AddDevice(new Router("R1","A","10.0.0.1",DeviceStatus.Online)); s.SaveAll(); var s2 = new DeviceService(r, l); s2.LoadAll(); Assert.Single(s2.GetAll()); }


	[Fact]
	public void Add_NullDevice_Throws()
	{
		var s = Make(out _);

		Assert.Throws<ArgumentNullException>(
			() => s.AddDevice(null!));
	}

	[Fact]
	public void Update_ChangesDeviceDetails()
	{
		var s = Make(out _);

		s.AddDevice(new Router(
			"R1", "OldName", "10.0.0.1", DeviceStatus.Offline));

		s.UpdateDevice(
			"R1", "NewName", "10.0.0.2", DeviceStatus.Online);

		var device = s.FindById("R1")!;

		Assert.Equal("NewName", device.DeviceName);
		Assert.Equal("10.0.0.2", device.IpAddress);
		Assert.Equal(DeviceStatus.Online, device.Status);
	}

	[Fact]
	public void Update_MissingDevice_Throws()
	{
		var s = Make(out _);

		Assert.Throws<InvalidOperationException>(
			() => s.UpdateDevice(
				"UNKNOWN", "Name", "10.0.0.1", DeviceStatus.Online));
	}

	[Fact]
	public void Delete_MissingDevice_ReturnsFalse()
	{
		var s = Make(out _);

		Assert.False(s.DeleteDevice("UNKNOWN"));
	}

	[Fact]
	public void FindById_CaseInsensitive()
	{
		var s = Make(out _);

		s.AddDevice(new Router(
			"Router1", "Main Router", "10.0.0.1", DeviceStatus.Online));

		Assert.NotNull(s.FindById("router1"));
	}

	[Fact]
	public void Update_InvalidIp_Throws()
	{
		var s = Make(out _);

		s.AddDevice(new Router(
			"R1", "Router", "10.0.0.1", DeviceStatus.Online));

		Assert.Throws<ArgumentException>(
			() => s.UpdateDevice(
				"R1", "Router", "999.999.999.999", null));
	}

	[Fact]
	public void JsonRepository_SaveLoad_RoundTrips()
	{
		var filePath = Path.Combine(
			Path.GetTempPath(),
			$"iot_devices_{Guid.NewGuid()}.json");

		try
		{
			var repository = new JsonDeviceRepository(filePath);

			var devices = new List<Device>
		{
			new Router("R1", "Main Router", "10.0.0.1", DeviceStatus.Online),
			new Server("S1", "Main Server", "10.0.0.2", DeviceStatus.Offline)
		};

			repository.Save(devices);

			var loaded = repository.Load();

			Assert.Equal(2, loaded.Count);
			Assert.IsType<Router>(loaded[0]);
			Assert.IsType<Server>(loaded[1]);
			Assert.Equal("R1", loaded[0].DeviceId);
			Assert.Equal("S1", loaded[1].DeviceId);
			Assert.Equal(DeviceStatus.Online, loaded[0].Status);
			Assert.Equal(DeviceStatus.Offline, loaded[1].Status);
		}
		finally
		{
			if (File.Exists(filePath))
				File.Delete(filePath);
		}
	}
}
