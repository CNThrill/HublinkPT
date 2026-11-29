namespace HubLink.Models;

public class Shipment
{
    public string TrackingNumber { get; set; } = string.Empty;
    public string BranchCode { get; set; } = string.Empty;
    public string Origin { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime LastUpdatedUtc { get; set; }
}
