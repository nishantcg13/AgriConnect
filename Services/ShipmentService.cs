using AgriConnect.Api.Data;
using AgriConnect.Api.DTOs.Payments;
using AgriConnect.Api.DTOs.Reviews;
using AgriConnect.Api.DTOs.Shipments;
using AgriConnect.Api.Entities;
using AgriConnect.Api.Enums;
using AgriConnect.Api.Interfaces;
using AgriConnect.Api.Middleware;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect.Api.Services;

public class ShipmentService(ApplicationDbContext db) : IShipmentService
{
    public async Task<ShipmentResponseDto> GetByOrderAsync(int orderId, string requesterUserId, bool isAdmin)
    {
        var order = await db.Orders.AsNoTracking()
            .Include(o => o.Shipment)
            .FirstOrDefaultAsync(o => o.OrderId == orderId)
            ?? throw new NotFoundException($"Order {orderId} not found.");

        if (!isAdmin && order.ConsumerId != requesterUserId)
            throw new ForbiddenException("You do not have access to this order's shipment.");

        if (order.Shipment == null)
            throw new NotFoundException($"No shipment record exists for order {orderId}.");

        return ToDto(order.Shipment);
    }

    public async Task<List<ShipmentResponseDto>> GetAllAsync()
    {
        var shipments = await db.Shipments.AsNoTracking().ToListAsync();
        return shipments.Select(ToDto).ToList();
    }

    public async Task<ShipmentResponseDto> CreateAsync(int orderId, CreateShipmentRequestDto dto)
    {
        var order = await db.Orders
            .Include(o => o.Shipment)
            .FirstOrDefaultAsync(o => o.OrderId == orderId)
            ?? throw new NotFoundException($"Order {orderId} not found.");

        if (order.OrderStatus == OrderStatus.Cancelled)
            throw new ConflictException("Cannot create shipment for a cancelled order.");
        if (order.Shipment != null)
            throw new ConflictException($"Shipment already exists for order {orderId}.");

        var shipment = new Shipment
        {
            OrderId = orderId,
            TrackingNumber = string.IsNullOrWhiteSpace(dto.TrackingNumber)
                ? $"TRK-{Guid.NewGuid().ToString("N")[..10].ToUpperInvariant()}"
                : dto.TrackingNumber.Trim(),
            CarrierName = dto.CarrierName?.Trim(),
            DeliveryStatus = ShipmentStatus.Pending
        };

        db.Shipments.Add(shipment);
        await db.SaveChangesAsync();
        return ToDto(shipment);
    }

    public async Task<ShipmentResponseDto> UpdateAsync(int shipmentId, UpdateShipmentRequestDto dto)
    {
        var shipment = await db.Shipments
            .Include(s => s.Order)
            .FirstOrDefaultAsync(s => s.ShipmentId == shipmentId)
            ?? throw new NotFoundException($"Shipment {shipmentId} not found.");

        if (!string.IsNullOrWhiteSpace(dto.TrackingNumber))
            shipment.TrackingNumber = dto.TrackingNumber.Trim();
        if (!string.IsNullOrWhiteSpace(dto.CarrierName))
            shipment.CarrierName = dto.CarrierName.Trim();

        shipment.DeliveryStatus = dto.DeliveryStatus;

        if ((dto.DeliveryStatus == ShipmentStatus.Shipped || dto.DeliveryStatus == ShipmentStatus.InTransit)
            && shipment.ShippedAt == null)
        {
            shipment.ShippedAt = DateTime.UtcNow;
        }
        else if (dto.DeliveryStatus == ShipmentStatus.Delivered)
        {
            shipment.ShippedAt ??= DateTime.UtcNow;
            shipment.DeliveredAt = DateTime.UtcNow;
        }

        await db.SaveChangesAsync();
        return ToDto(shipment);
    }

    private static ShipmentResponseDto ToDto(Shipment s) => new()
    {
        ShipmentId = s.ShipmentId,
        OrderId = s.OrderId,
        TrackingNumber = s.TrackingNumber,
        CarrierName = s.CarrierName,
        ShippedAt = s.ShippedAt,
        DeliveredAt = s.DeliveredAt,
        DeliveryStatus = s.DeliveryStatus
    };
}
