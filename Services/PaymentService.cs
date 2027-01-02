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

public class PaymentService(ApplicationDbContext db) : IPaymentService
{
    public async Task<PaymentResponseDto> ProcessDummyPaymentAsync(int orderId, string consumerId, DummyPaymentRequestDto dto)
    {
        var order = await db.Orders
            .FirstOrDefaultAsync(o => o.OrderId == orderId)
            ?? throw new NotFoundException($"Order {orderId} not found.");

        if (order.ConsumerId != consumerId)
            throw new ForbiddenException("You can only pay for your own order.");
        if (order.OrderStatus == OrderStatus.Cancelled)
            throw new ConflictException("Cannot pay for a cancelled order.");
        if (order.PaymentStatus == PaymentStatus.Success)
            throw new ConflictException("Order has already been paid.");
        if (dto.SimulatedResult != PaymentStatus.Success && dto.SimulatedResult != PaymentStatus.Failed)
            throw new BadRequestException("SimulatedResult must be Success or Failed.");

        var payment = new Payment
        {
            OrderId = orderId,
            Amount = order.TotalAmount,
            PaymentMethod = PaymentMethod.DummyOnline,
            PaymentStatus = dto.SimulatedResult,
            TransactionReference = $"DEMO-TXN-{Guid.NewGuid().ToString("N")[..10].ToUpperInvariant()}",
            PaidAt = dto.SimulatedResult == PaymentStatus.Success ? DateTime.UtcNow : null,
            CreatedAt = DateTime.UtcNow
        };

        db.Payments.Add(payment);
        order.PaymentStatus = dto.SimulatedResult;
        order.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync();
        return ToDto(payment);
    }

    public async Task<List<PaymentResponseDto>> GetByOrderAsync(int orderId, string requesterUserId, bool isAdmin)
    {
        var order = await db.Orders.AsNoTracking()
            .FirstOrDefaultAsync(o => o.OrderId == orderId)
            ?? throw new NotFoundException($"Order {orderId} not found.");

        if (!isAdmin && order.ConsumerId != requesterUserId)
            throw new ForbiddenException("You do not have access to this order's payment details.");

        return await db.Payments.AsNoTracking()
            .Where(p => p.OrderId == orderId)
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => ToDto(p))
            .ToListAsync();
    }

    private static PaymentResponseDto ToDto(Payment p) => new()
    {
        PaymentId = p.PaymentId,
        OrderId = p.OrderId,
        Amount = p.Amount,
        PaymentMethod = p.PaymentMethod,
        PaymentStatus = p.PaymentStatus,
        TransactionReference = p.TransactionReference,
        IsSimulated = true,
        PaidAt = p.PaidAt,
        CreatedAt = p.CreatedAt
    };
}
