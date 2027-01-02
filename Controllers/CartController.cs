using System.Security.Claims;
using AgriConnect.DTOs.Cart;
using AgriConnect.Services;
using AgriConnect.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgriConnect.Controllers
{
    [ApiController]
    [Route("api/cart")]
    [Authorize(Roles = "Consumer")]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        /// <summary>
        /// Retrieves the authenticated Consumer's cart with server-calculated totals.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(CartResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetCart()
        {
            var consumerId = GetConsumerId();
            if (consumerId is null)
            {
                return Unauthorized(new { message = "Consumer identity claim not found." });
            }

            var result = await _cartService.GetCartAsync(consumerId);
            return ToActionResult(result);
        }

        /// <summary>
        /// Adds a product to the authenticated Consumer's cart or increases its quantity.
        /// </summary>
        [HttpPost("items")]
        [ProducesResponseType(typeof(CartResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> AddItem([FromBody] AddCartItemRequestDto request)
        {
            var consumerId = GetConsumerId();
            if (consumerId is null)
            {
                return Unauthorized(new { message = "Consumer identity claim not found." });
            }

            var result = await _cartService.AddItemAsync(consumerId, request);
            return ToActionResult(result);
        }

        /// <summary>
        /// Updates the quantity of an existing cart item belonging to the authenticated Consumer.
        /// </summary>
        [HttpPut("items/{cartItemId:int}")]
        [ProducesResponseType(typeof(CartResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateItemQuantity(
            int cartItemId,
            [FromBody] UpdateCartItemRequestDto request)
        {
            var consumerId = GetConsumerId();
            if (consumerId is null)
            {
                return Unauthorized(new { message = "Consumer identity claim not found." });
            }

            var result = await _cartService.UpdateItemQuantityAsync(consumerId, cartItemId, request);
            return ToActionResult(result);
        }

        /// <summary>
        /// Removes a specific item from the authenticated Consumer's cart.
        /// </summary>
        [HttpDelete("items/{cartItemId:int}")]
        [ProducesResponseType(typeof(CartResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> RemoveItem(int cartItemId)
        {
            var consumerId = GetConsumerId();
            if (consumerId is null)
            {
                return Unauthorized(new { message = "Consumer identity claim not found." });
            }

            var result = await _cartService.RemoveItemAsync(consumerId, cartItemId);
            return ToActionResult(result);
        }

        /// <summary>
        /// Clears all items from the authenticated Consumer's cart.
        /// </summary>
        [HttpDelete]
        [ProducesResponseType(typeof(CartResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> ClearCart()
        {
            var consumerId = GetConsumerId();
            if (consumerId is null)
            {
                return Unauthorized(new { message = "Consumer identity claim not found." });
            }

            var result = await _cartService.ClearCartAsync(consumerId);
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
