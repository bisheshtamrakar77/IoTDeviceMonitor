namespace IoTDeviceMonitor;

public class Program
{
    public static void Main(string[] args)
    {
        var manager = new DeviceManager();
        DeviceStorage.Load(manager);

        // Keep showing the menu until the user exits
        while (true)
        {
            Console.WriteLine("\n1. Add device\n2. View devices\n3. Update device\n4. Remove device\n0. Exit");
            Console.Write("Choose: ");

            switch (Console.ReadLine())
            {
                case "1": AddDevice(manager); break;
                case "2": ViewDevices(manager); break;
                case "3": UpdateDevice(manager); break;
                case "4": RemoveDevice(manager); break;
                case "0": return;
                default: Console.WriteLine("Invalid choice."); break;
            }
            DeviceStorage.Save(manager.GetAll());
        }
    }

    private static void AddDevice(DeviceManager manager)
    {
        string type = Ask("Type (temperature/motion): ");
        string id = Ask("ID: ");
        string name = Ask("Name: ");

        try
        {
            manager.Add(DeviceFactory.Create(type, id, name));
            Console.WriteLine("Device added.");
        }
        catch (ArgumentException ex)
        {
            // Bad input shows a message instead of crashing
            Console.WriteLine(ex.Message);
        }
    }

    private static void ViewDevices(DeviceManager manager)
    {
        if (manager.GetAll().Count == 0)
            Console.WriteLine("No devices yet.");

        foreach (Device device in manager.GetAll())
            Console.WriteLine(device);
    }

    private static void UpdateDevice(DeviceManager manager)
    {
        Device? device = manager.Find(Ask("ID to update: "));
        if (device == null)
        {
            Console.WriteLine("Device not found.");
            return;
        }

        // Leaving the name blank keeps the old one
        string name = Ask("New name (Enter to keep): ");
        if (name != "") device.Name = name;

        // Only accept y, n or blank for the status
        string online = Ask("Online? (y/n, Enter to keep): ").ToLower();
        if (online == "y") device.IsOnline = true;
        else if (online == "n") device.IsOnline = false;
        else if (online != "") Console.WriteLine("Status not changed: enter y or n.");

        Console.WriteLine(device);
    }

    private static void RemoveDevice(DeviceManager manager)
    {
        bool removed = manager.Remove(Ask("ID to remove: "));
        Console.WriteLine(removed ? "Device removed." : "Device not found.");
    }

    // Shows a question and returns what the user types
    private static string Ask(string question)
    {
        Console.Write(question);
        return Console.ReadLine()?.Trim() ?? "";
    }
}