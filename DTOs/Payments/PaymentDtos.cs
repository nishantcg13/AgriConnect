using System.ComponentModel.DataAnnotations;
using AgriConnect.Api.Enums;

namespace AgriConnect.Api.DTOs.Payments;

public class DummyPaymentRequestDto
{
    [Required]
    public PaymentStatus SimulatedResult { get; set; }
}

public class PaymentResponseDto
{
    public int PaymentId { get; set; }
    public int OrderId { get; set; }
    public decimal Amount { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public PaymentStatus PaymentStatus { get; set; }
    public string? TransactionReference { get; set; }
    public bool IsSimulated { get; set; } = true;
    public DateTime? PaidAt { get; set; }
    public DateTime CreatedAt { get; set; }
}
