using System.Security.Claims;
using AgriConnect.DTOs.Wishlist;
using AgriConnect.Services;
using AgriConnect.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgriConnect.Controllers
{
    [ApiController]
    [Route("api/wishlist")]
    [Authorize(Roles = "Consumer")]
    public class WishlistController : ControllerBase
    {
        private readonly IWishlistService _wishlistService;

        public WishlistController(IWishlistService wishlistService)
        {
            _wishlistService = wishlistService;
        }

        /// <summary>
        /// Retrieves the authenticated Consumer's wishlist with product details.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(WishlistResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetWishlist()
        {
            var consumerId = GetConsumerId();
            if (consumerId is null)
            {
                return Unauthorized(new { message = "Consumer identity claim not found." });
            }

            var result = await _wishlistService.GetWishlistAsync(consumerId);
            return ToActionResult(result);
        }

        /// <summary>
        /// Adds an active product to the authenticated Consumer's wishlist.
        /// </summary>
        [HttpPost("items/{productId:int}")]
        [ProducesResponseType(typeof(WishlistResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> AddItem(int productId)
        {
            var consumerId = GetConsumerId();
            if (consumerId is null)
            {
                return Unauthorized(new { message = "Consumer identity claim not found." });
            }

            var result = await _wishlistService.AddItemAsync(consumerId, productId);
            return ToActionResult(result);
        }

        /// <summary>
        /// Removes a product from the authenticated Consumer's wishlist.
        /// </summary>
        [HttpDelete("items/{productId:int}")]
        [ProducesResponseType(typeof(WishlistResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> RemoveItem(int productId)
        {
            var consumerId = GetConsumerId();
            if (consumerId is null)
            {
                return Unauthorized(new { message = "Consumer identity claim not found." });
            }

            var result = await _wishlistService.RemoveItemAsync(consumerId, productId);
            return ToActionResult(result);
        }

        private string? GetConsumerId() => User.FindFirstValue(ClaimTypes.NameIdentifier);

        private IActionResult ToActionResult<T>(ServiceResult<T> result)
        {
            if (result.Success)
            {
                return StatusCode(result.StatusCode, result.Data);
            }

            return StatusCode(result.StatusCode, new { message = result.Message });
        }
    }
}
