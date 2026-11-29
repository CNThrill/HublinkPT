namespace HubLink.Models;

public class ShipmentResponse
{
    public string BranchCode { get; set; } = string.Empty;
    public List<Shipment> Shipments { get; set; } = new();
}
