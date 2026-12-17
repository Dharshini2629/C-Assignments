//4.	Export the roster to JSON using System.Text.Json source generation and to an Excel-compatible CSV.
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
public class RosterStudent
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Course { get; set; }
    public int Score { get; set; }
}

// JSON source generation
[JsonSerializable(typeof(List<RosterStudent>))]
internal partial class RosterJsonContext : JsonSerializerContext
{
}
class RosterExporter
{
    static void Main(string[] args)
    {
        List<RosterStudent> roster = new List<RosterStudent>
        {
            new RosterStudent
            {
                Id = 101,
                Name = "Dharsh",
                Course = "C#",
                Score = 85
            },
            new RosterStudent
            {
                Id = 102,
                Name = "Laksh",
                Course = "OOPS",
                Score = 90
            },
            new RosterStudent
            {
                Id = 103,
                Name = "Rocky",
                Course = "Python",
                Score = 95
            },
            new RosterStudent
            {
                Id = 104,
                Name = "Jack",
                Course = "C#",
                Score = 88
            }
        };

        // Create export directory
        string folder = "Exports";
        Console.WriteLine("Full folder path: " + Path.GetFullPath(folder));
        Directory.CreateDirectory(folder);

        // 1. Export to JSON using source generation
        string json = JsonSerializer.Serialize(
            roster,
            RosterJsonContext.Default.ListRosterStudent
        );

        string jsonPath = Path.Combine(folder, "roster.json");

        File.WriteAllText(jsonPath, json);

        Console.WriteLine("JSON exported successfully!");
        Console.WriteLine(jsonPath);

        // 2. Export to Excel-compatible CSV
        StringBuilder csv = new StringBuilder();

        csv.AppendLine("ID,Name,Course,Score");

        foreach (RosterStudent student in roster)
        {
            csv.AppendLine(
                $"{student.Id}," +
                $"\"{student.Name.Replace("\"", "\"\"")}\"," +
                $"\"{student.Course.Replace("\"", "\"\"")}\"," +
                $"{student.Score}"
            );
        }

        string csvPath = Path.Combine(folder, "roster.csv");

        // UTF-8 BOM helps Excel identify UTF-8 text
        File.WriteAllText(
            csvPath,
            csv.ToString(),
            new UTF8Encoding(true)
        );

        Console.WriteLine("\nCSV exported successfully!");
        Console.WriteLine(csvPath);
        Console.WriteLine("\nExport completed!");
    }
}
