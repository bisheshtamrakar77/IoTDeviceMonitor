namespace IoTDeviceMonitor;

public class Program
{
    public static void Main(string[] args)
    {
        // Two valid devices
        Console.WriteLine(DeviceFactory.Create("temperature", "T1", "Lab sensor"));
        Console.WriteLine(DeviceFactory.Create("motion", "M1", "Door sensor"));

        // An invalid type should show a message, not crash
        try
        {
            DeviceFactory.Create("camera", "C1", "Gate camera");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}