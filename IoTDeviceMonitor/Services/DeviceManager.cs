namespace IoTDeviceMonitor;

// Looks after the list of devices
public class DeviceManager
{
    private readonly List<Device> devices = new();

    public void Add(Device device)
    {
        // Two devices can't share the same ID
        if (devices.Any(d => d.Id.Equals(device.Id, StringComparison.OrdinalIgnoreCase)))
            throw new ArgumentException("That ID already exists.");

        devices.Add(device);
    }

    public IReadOnlyList<Device> GetAll() => devices;
}