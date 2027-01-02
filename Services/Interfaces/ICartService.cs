using AgriConnect.DTOs.Cart;

namespace AgriConnect.Services.Interfaces
{
    /// <summary>
    /// Defines business operations for managing a Consumer's shopping cart.
    /// </summary>
    public interface ICartService
    {
        Task<ServiceResult<CartResponseDto>> GetCartAsync(string consumerId);
        Task<ServiceResult<CartResponseDto>> AddItemAsync(string consumerId, AddCartItemRequestDto request);
        Task<ServiceResult<CartResponseDto>> UpdateItemQuantityAsync(string consumerId, int cartItemId, UpdateCartItemRequestDto request);
        Task<ServiceResult<CartResponseDto>> RemoveItemAsync(string consumerId, int cartItemId);
        Task<ServiceResult<CartResponseDto>> ClearCartAsync(string consumerId);
    }
}
