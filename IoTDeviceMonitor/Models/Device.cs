using System.Text.Json.Serialization;

namespace IoTDeviceMonitor;

// Base class for every device. It's abstract because we never
// create a plain "Device", only a specific kind of one.
[JsonDerivedType(typeof(TemperatureSensor), "temperature")]
[JsonDerivedType(typeof(MotionSensor), "motion")]
public abstract class Device
{
    // The ID can't change after the device is created
    public string Id { get; }

    // The name and online status can be updated later
    public string Name { get; set; }
    public bool IsOnline { get; set; } = true; // new devices start online

    protected Device(string id, string name)
    {
        // Stop blank values from getting into the system
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("ID is required.");
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.");

        Id = id;
        Name = name;
    }

    // Each subclass has to say what type it is
    public abstract string Type { get; }

    // Controls how a device looks when printed to the console
    public override string ToString() =>
        $"{Id} | {Type} | {Name} | {(IsOnline ? "Online" : "Offline")}";
}

// A sensor for temperature, reusing everything from Device
public class TemperatureSensor : Device
{
    public TemperatureSensor(string id, string name) : base(id, name) { }
    public override string Type => "Temperature";
}

// A sensor for movement, set up the same way
public class MotionSensor : Device
{
    public MotionSensor(string id, string name) : base(id, name) { }
    public override string Type => "Motion";
}