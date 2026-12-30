namespace IoTDeviceMonitor;

public class Program
{
    public static void Main(string[] args)
    {
        var manager = new DeviceManager();

        // Keep showing the menu until the user exits
        while (true)
        {
            Console.WriteLine("\n1. Add device\n2. View devices\n0. Exit");
            Console.Write("Choose: ");

            switch (Console.ReadLine())
            {
                case "1": AddDevice(manager); break;
                case "2": ViewDevices(manager); break;
                case "0": return;
                default: Console.WriteLine("Invalid choice."); break;
            }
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

    // Shows a question and returns what the user types
    private static string Ask(string question)
    {
        Console.Write(question);
        return Console.ReadLine()?.Trim() ?? "";
    }
}