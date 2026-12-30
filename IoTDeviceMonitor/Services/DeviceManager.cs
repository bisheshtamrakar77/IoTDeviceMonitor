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
    // Returns the matching device, or null if there isn't one
    public Device? Find(string id) =>
        devices.FirstOrDefault(d => d.Id.Equals(id, StringComparison.OrdinalIgnoreCase));

    public bool Remove(string id)
    {
        Device? device = Find(id);
        return device != null && devices.Remove(device);
    }
}