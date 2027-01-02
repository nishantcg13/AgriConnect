using System.ComponentModel.DataAnnotations;
using AgriConnect.Api.Enums;

namespace AgriConnect.Api.DTOs.Shipments;

public class CreateShipmentRequestDto
{
    [MaxLength(100)]
    public string? TrackingNumber { get; set; }

    [MaxLength(100)]
    public string? CarrierName { get; set; }
}

public class UpdateShipmentRequestDto
{
    [MaxLength(100)]
    public string? TrackingNumber { get; set; }

    [MaxLength(100)]
    public string? CarrierName { get; set; }

    [Required]
    public ShipmentStatus DeliveryStatus { get; set; }
}

public class ShipmentResponseDto
{
    public int ShipmentId { get; set; }
    public int OrderId { get; set; }
    public string? TrackingNumber { get; set; }
    public string? CarrierName { get; set; }
    public DateTime? ShippedAt { get; set; }
    public DateTime? DeliveredAt { get; set; }
    public ShipmentStatus DeliveryStatus { get; set; }
}
