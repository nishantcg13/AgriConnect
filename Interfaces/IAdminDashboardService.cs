using AgriConnect.Api.DTOs.Admin;
using AgriConnect.Api.DTOs.Payments;
using AgriConnect.Api.DTOs.Reviews;
using AgriConnect.Api.DTOs.Shipments;

namespace AgriConnect.Api.Interfaces;

public interface IAdminDashboardService
{
    Task<AdminDashboardSummaryDto> GetSummaryAsync();
    Task<List<AdminUserDto>> GetUsersAsync(string? search);
    Task SetUserActiveStatusAsync(string userId, bool isActive);
}
