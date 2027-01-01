using AgriConnect.Api.DTOs.Admin;
using AgriConnect.Api.DTOs.Payments;
using AgriConnect.Api.DTOs.Reviews;
using AgriConnect.Api.DTOs.Shipments;

namespace AgriConnect.Api.Interfaces;

public interface IShipmentService
{
    Task<List<ShipmentResponseDto>> GetAllAsync();
    Task<ShipmentResponseDto> GetByOrderAsync(int orderId, string requesterUserId, bool isAdmin);
    Task<ShipmentResponseDto> CreateAsync(int orderId, CreateShipmentRequestDto dto);
    Task<ShipmentResponseDto> UpdateAsync(int shipmentId, UpdateShipmentRequestDto dto);
}
