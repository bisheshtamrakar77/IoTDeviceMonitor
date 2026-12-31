namespace IoTDeviceMonitor;

// Looks after the list of devices
public class DeviceManager
{
    private readonly List<Device> devices = new();

    public void Add(Device device)
    {
        // Two devices can't share the same ID
        if (Find(device.Id) != null)
            throw new ArgumentException("That ID already exists.");

        devices.Add(device);
    }

    public IReadOnlyList<Device> GetAll() => devices;

    public Device? Find(string id) =>
        devices.FirstOrDefault(d => d.Id.Equals(id, StringComparison.OrdinalIgnoreCase));

    public bool Remove(string id)
    {
        Device? device = Find(id);
        return device != null && devices.Remove(device);
    }

    // Insertion sort: move each device left until its ID is in order
    public List<Device> SortById()
    {
        var sorted = new List<Device>(devices); // copy, so the original stays the same

        for (int i = 1; i < sorted.Count; i++)
        {
            Device current = sorted[i];
            int j = i - 1;

            while (j >= 0 && string.Compare(sorted[j].Id, current.Id, StringComparison.OrdinalIgnoreCase) > 0)
            {
                sorted[j + 1] = sorted[j];
                j--;
            }
            sorted[j + 1] = current;
        }
        return sorted;
    }

    // Binary search: halve the sorted list until the ID is found
    public Device? BinarySearch(string id)
    {
        List<Device> sorted = SortById();
        int low = 0, high = sorted.Count - 1;

        while (low <= high)
        {
            int middle = (low + high) / 2;
            int result = string.Compare(sorted[middle].Id, id, StringComparison.OrdinalIgnoreCase);

            if (result == 0) return sorted[middle];
            if (result < 0) low = middle + 1;
            else high = middle - 1;
        }
        return null;
    }

    // Uses the built-in List.Sort to order by name
    public List<Device> SortByName()
    {
        var sorted = new List<Device>(devices);
        sorted.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase));
        return sorted;
    }
}