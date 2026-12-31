namespace IoTDeviceMonitor;

// Writes a health report that opens in Excel
public static class ReportExporter
{
    public static void Export(IReadOnlyList<Device> devices, string fileName)
    {
        // First line is the column headings
        var lines = new List<string> { "ID,Type,Name,Status" };

        foreach (Device d in devices)
        {
            string status = d.IsOnline ? "Online" : "Offline";
            lines.Add($"{Clean(d.Id)},{d.Type},{Clean(d.Name)},{status}");
        }

        // Summary at the bottom
        int online = devices.Count(d => d.IsOnline);
        lines.Add("");
        lines.Add($"Total,{devices.Count}");
        lines.Add($"Online,{online}");
        lines.Add($"Offline,{devices.Count - online}");

        File.WriteAllLines(fileName, lines);
    }

    // Quotes keep commas inside a name from splitting the column
    private static string Clean(string value) =>
        "\"" + value.Replace("\"", "\"\"") + "\"";
}