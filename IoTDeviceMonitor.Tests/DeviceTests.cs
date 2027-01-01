using IoTDeviceMonitor;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;

namespace IoTDeviceMonitor.Tests;

[TestClass]
public class DeviceTests
{
    // Gives each test a manager with two devices, added out of order
    private static DeviceManager CreateManager()
    {
        var manager = new DeviceManager();
        manager.Add(DeviceFactory.Create("motion", "T2", "Attic"));
        manager.Add(DeviceFactory.Create("temperature", "T1", "Yard"));
        return manager;
    }

    [TestMethod]
    public void Factory_CreatesTemperatureSensor()
    {
        Device device = DeviceFactory.Create(" Temperature ", "T1", "Lab");
        Assert.AreEqual("Temperature", device.Type);
    }

    [TestMethod]
    public void Factory_RejectsUnknownType()
    {
        Assert.ThrowsExactly<ArgumentException>(() => DeviceFactory.Create("camera", "C1", "Gate"));
    }

    [TestMethod]
    public void Add_RejectsDuplicateId()
    {
        DeviceManager manager = CreateManager();
        Assert.ThrowsExactly<ArgumentException>(
            () => manager.Add(DeviceFactory.Create("motion", "t1", "Copy")));
    }

    [TestMethod]
    public void Remove_DeletesDevice()
    {
        DeviceManager manager = CreateManager();
        Assert.IsTrue(manager.Remove("T1"));
        Assert.IsNull(manager.Find("T1"));
    }

    [TestMethod]
    public void SortById_PutsIdsInOrder()
    {
        var sorted = CreateManager().SortById();
        Assert.AreEqual("T1", sorted[0].Id);
        Assert.AreEqual("T2", sorted[1].Id);
    }

    [TestMethod]
    public void BinarySearch_FindsDevice()
    {
        Device? found = CreateManager().BinarySearch("t2");
        Assert.AreEqual("Attic", found?.Name);
    }

    [TestMethod]
    public void BinarySearch_ReturnsNullWhenMissing()
    {
        Assert.IsNull(CreateManager().BinarySearch("Z9"));
    }
}