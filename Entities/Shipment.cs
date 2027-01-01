using AgriConnect.Api.Enums;

namespace AgriConnect.Api.Entities;

public class Shipment
{
    public int ShipmentId { get; set; }
    public int OrderId { get; set; }
    public string? TrackingNumber { get; set; }
    public string? CarrierName { get; set; }
    public DateTime? ShippedAt { get; set; }
    public DateTime? DeliveredAt { get; set; }
    public ShipmentStatus DeliveryStatus { get; set; } = ShipmentStatus.Pending;

    public Order Order { get; set; } = null!;
}
