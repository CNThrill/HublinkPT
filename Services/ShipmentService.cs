using System.Net.Http.Json;
using System.Text.Json;
using HubLink.Models;

namespace HubLink.Services;

public class ShipmentService : IShipmentService
{
    private readonly HttpClient _http;
    private const string Endpoint = "/api/shipments";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public ShipmentService(HttpClient http)
    {
        _http = http;
    }

    public async Task<ShipmentResponse> GetShipmentsAsync(string branchCode, CancellationToken cancellationToken = default)
    {
        var url = $"{Endpoint}?branchCode={Uri.EscapeDataString(branchCode)}";
        var response = await _http.GetAsync(url, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new HttpRequestException(
                $"Service returned HTTP {(int)response.StatusCode} {response.ReasonPhrase}. {body}");
        }

        var raw = await response.Content.ReadAsStringAsync(cancellationToken);

        ShipmentResponse? result;
        try
        {
            result = JsonSerializer.Deserialize<ShipmentResponse>(raw, JsonOptions);
        }
        catch (JsonException ex)
        {
            throw new InvalidOperationException($"Response could not be parsed as shipment data: {ex.Message}");
        }

        if (result is null)
            throw new InvalidOperationException("Service returned an empty or null response body.");

        return result;
    }
}
