using HubLink.Models;

namespace HubLink.Services;

public interface IShipmentService
{
    Task<ShipmentResponse> GetShipmentsAsync(string branchCode, CancellationToken cancellationToken = default);
}
