using CsvHelper;
using CsvHelper.Configuration;
using HubLink.Models;
using System.Globalization;

namespace HubLink.Helpers;

public static class CsvExporter
{
    public static void Export(IEnumerable<Shipment> shipments, string filePath)
    {
        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true
        };

        using var writer = new StreamWriter(filePath, append: false, System.Text.Encoding.UTF8);
        using var csv = new CsvWriter(writer, config);

        csv.WriteHeader<ShipmentCsvRow>();
        csv.NextRecord();

        foreach (var s in shipments)
        {
            csv.WriteRecord(new ShipmentCsvRow
            {
                TrackingNumber = s.TrackingNumber,
                Origin = s.Origin,
                Destination = s.Destination,
                Status = s.Status,
                LastUpdatedUtc = s.LastUpdatedUtc.ToString("o")
            });
            csv.NextRecord();
        }
    }

    private sealed class ShipmentCsvRow
    {
        public string TrackingNumber { get; set; } = string.Empty;
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string LastUpdatedUtc { get; set; } = string.Empty;
    }
}
