using System.IO;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.Data;
using System.Text;
var currentDirectory = Directory.GetCurrentDirectory();
var storesDirectory = Path.Combine(currentDirectory, "stores");

var salesTotalDir = Path.Combine(currentDirectory, "salesTotalDir");
Directory.CreateDirectory(salesTotalDir);

var salesFiles = FindFiles(storesDirectory);

var salesTotal = CalculateSalesTotal(salesFiles);

File.AppendAllText(Path.Combine(salesTotalDir, "totals.txt"), $"{salesTotal}{Environment.NewLine}");

var reportPath = Path.Combine(salesTotalDir, "SalesSummary.txt");
GenerateSalesSummaryReport(salesFiles, reportPath);
void GenerateSalesSummaryReport(IEnumerable<string> salesFiles, string reportPath)
{
    var details = new List<string>();
    double grandTotal = 0;

    foreach (var file in salesFiles)
    {
        string salesJson = File.ReadAllText(file);
        var data = JsonConvert.DeserializeObject<SalesData>(salesJson);

        double total = data?.Total ?? 0;
        grandTotal += total;

        string fileName = Path.GetFileName(file);
        details.Add($"  {fileName}: ${total:N2}");
    }

    var report = new StringBuilder();
    report.AppendLine("Sales Summary");
    report.AppendLine("----------------------------");
    report.AppendLine($" Total Sales: ${grandTotal:N2}");
    report.AppendLine();
    report.AppendLine(" Details:");
    report.Append(string.Join(Environment.NewLine, details));

    File.WriteAllText(reportPath, report.ToString());
    Console.WriteLine($"Sales summary report saved to: {reportPath}");
}

IEnumerable<string> FindFiles(string folderName)
{
    List<string> salesFiles = new List<string>();

    var foundFiles = Directory.EnumerateFiles(folderName, "*", SearchOption.AllDirectories);

    foreach (var file in foundFiles)
    {
        var extension = Path.GetExtension(file);
        if (extension == ".json")
        {
            salesFiles.Add(file);
        }
    }

    return salesFiles;
}

double CalculateSalesTotal(IEnumerable<string> salesFiles)
{
    double salesTotal = 0;

    // Loop over each file path in salesFiles
    foreach (var file in salesFiles)
    {
        // Read the contents of the file
        string salesJson = File.ReadAllText(file);

        // Parse the contents as JSON
        SalesData? data = JsonConvert.DeserializeObject<SalesData?>(salesJson);

        // Add the amount found in the Total field to the salesTotal variable
        salesTotal += data?.Total ?? 0;
    }

    return salesTotal;
}
record SalesData(double Total);
