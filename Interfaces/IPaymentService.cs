using AgriConnect.Api.DTOs.Admin;
using AgriConnect.Api.DTOs.Payments;
using AgriConnect.Api.DTOs.Reviews;
using AgriConnect.Api.DTOs.Shipments;

namespace AgriConnect.Api.Interfaces;

public interface IPaymentService
{
    Task<PaymentResponseDto> ProcessDummyPaymentAsync(int orderId, string consumerId, DummyPaymentRequestDto dto);
    Task<List<PaymentResponseDto>> GetByOrderAsync(int orderId, string requesterUserId, bool isAdmin);
}
