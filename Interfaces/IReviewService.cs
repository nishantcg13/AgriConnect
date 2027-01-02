using AgriConnect.Api.DTOs.Admin;
using AgriConnect.Api.DTOs.Payments;
using AgriConnect.Api.DTOs.Reviews;
using AgriConnect.Api.DTOs.Shipments;

namespace AgriConnect.Api.Interfaces;

public interface IReviewService
{
    Task<List<ReviewResponseDto>> GetMineAsync(string consumerId);
    Task<List<ReviewResponseDto>> GetByProductAsync(int productId);
    Task<ReviewResponseDto> CreateAsync(string consumerId, CreateReviewRequestDto dto);
    Task<ReviewResponseDto> UpdateAsync(int reviewId, string consumerId, UpdateReviewRequestDto dto);
    Task DeleteAsync(int reviewId, string requesterUserId, bool isAdmin);
    Task<List<ReviewResponseDto>> GetAllForAdminAsync();
    Task<ReviewResponseDto> ModerateVisibilityAsync(int reviewId, bool isVisible);
}
