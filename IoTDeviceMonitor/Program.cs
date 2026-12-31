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
            Console.WriteLine("\n1. Add device\n2. View devices\n3. Update device\n4. Remove device");
            Console.WriteLine("5. Search by ID\n6. Sort by ID\n7. Sort by name\n8. Export CSV report\n0. Exit");
            Console.Write("Choose: ");

            switch (Console.ReadLine())
            {
                case "1": AddDevice(manager); break;
                case "2": Show(manager.GetAll()); break;
                case "3": UpdateDevice(manager); break;
                case "4": RemoveDevice(manager); break;
                case "5": SearchDevice(manager); break;
                case "6": Show(manager.SortById()); break;
                case "7": Show(manager.SortByName()); break;
                case "8": ExportReport(manager); break;
                case "0": return;
                default: Console.WriteLine("Invalid choice."); break;
            }

            // Save after every action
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
            Logger.Instance.Log("INFO", $"Added {id}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
            Logger.Instance.Log("ERROR", ex.Message);
        }
    }

    private static void Show(IReadOnlyList<Device> list)
    {
        if (list.Count == 0)
            Console.WriteLine("No devices yet.");

        foreach (Device device in list)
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

        string online = Ask("Online? (y/n, Enter to keep): ").ToLower();
        if (online == "y") device.IsOnline = true;
        else if (online == "n") device.IsOnline = false;
        else if (online != "") Console.WriteLine("Status not changed: enter y or n.");

        Console.WriteLine(device);
        Logger.Instance.Log("INFO", $"Updated {device.Id}");
    }

    private static void RemoveDevice(DeviceManager manager)
    {
        string id = Ask("ID to remove: ");
        bool removed = manager.Remove(id);
        Console.WriteLine(removed ? "Device removed." : "Device not found.");
        if (removed) Logger.Instance.Log("INFO", $"Removed {id}");
    }

    private static void SearchDevice(DeviceManager manager)
    {
        Device? device = manager.BinarySearch(Ask("ID to search: "));
        Console.WriteLine(device?.ToString() ?? "Device not found.");
    }

    private static void ExportReport(DeviceManager manager)
    {
        try
        {
            ReportExporter.Export(manager.GetAll(), "health_report.csv");
            Console.WriteLine("Report saved to health_report.csv");
            Logger.Instance.Log("INFO", "Exported CSV report");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Usually happens if the file is still open in Excel
            Console.WriteLine("Could not save the report. Close it in Excel and try again.");
            Logger.Instance.Log("ERROR", $"Export failed: {ex.Message}");
        }
    }

    // Shows a question and returns what the user types
    private static string Ask(string question)
    {
        Console.Write(question);
        return Console.ReadLine()?.Trim() ?? "";
    }
}