using AgriConnect.DTOs.Wishlist;

namespace AgriConnect.Services.Interfaces
{
    /// <summary>
    /// Defines business operations for managing a Consumer's wishlist.
    /// </summary>
    public interface IWishlistService
    {
        Task<ServiceResult<WishlistResponseDto>> GetWishlistAsync(string consumerId);
        Task<ServiceResult<WishlistResponseDto>> AddItemAsync(string consumerId, int productId);
        Task<ServiceResult<WishlistResponseDto>> RemoveItemAsync(string consumerId, int productId);
    }
}
