using AgriConnect.Data;
using AgriConnect.DTOs.Cart;
using AgriConnect.Models;
using AgriConnect.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect.Services
{
    /// <summary>
    /// Handles all shopping cart business logic, stock validation, and server-side total calculations.
    /// </summary>
    public class CartService : ICartService
    {
        private readonly ApplicationDbContext _context;

        public CartService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ServiceResult<CartResponseDto>> GetCartAsync(string consumerId)
        {
            var cart = await GetOrCreateCartAsync(consumerId);
            return ServiceResult<CartResponseDto>.Ok(MapToCartResponse(cart));
        }

        public async Task<ServiceResult<CartResponseDto>> AddItemAsync(string consumerId, AddCartItemRequestDto request)
        {
            if (request.Quantity <= 0)
            {
                return ServiceResult<CartResponseDto>.BadRequest("Quantity must be greater than zero.");
            }

            var product = await _context.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.ProductId == request.ProductId);

            if (product is null)
            {
                return ServiceResult<CartResponseDto>.NotFound($"Product with ID {request.ProductId} was not found.");
            }

            if (!product.IsActive)
            {
                return ServiceResult<CartResponseDto>.BadRequest("This product is currently inactive and cannot be added to the cart.");
            }

            var cart = await GetOrCreateCartAsync(consumerId);
            var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == request.ProductId);

            var targetQuantity = existingItem is null
                ? request.Quantity
                : existingItem.Quantity + request.Quantity;

            if (targetQuantity > product.StockQuantity)
            {
                return ServiceResult<CartResponseDto>.BadRequest(
                    $"Insufficient stock for '{product.Name}'. Available stock: {product.StockQuantity} {product.Unit}.");
            }

            if (existingItem is null)
            {
                var newItem = new CartItem
                {
                    CartId = cart.CartId,
                    ProductId = product.ProductId,
                    Quantity = request.Quantity,
                    AddedAt = DateTime.UtcNow
                };

                _context.CartItems.Add(newItem);
            }
            else
            {
                existingItem.Quantity = targetQuantity;
            }

            cart.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            var updatedCart = await LoadCartWithItemsAsync(cart.CartId);
            return ServiceResult<CartResponseDto>.Ok(
                MapToCartResponse(updatedCart!),
                "Item added to cart successfully.");
        }

        public async Task<ServiceResult<CartResponseDto>> UpdateItemQuantityAsync(
            string consumerId,
            int cartItemId,
            UpdateCartItemRequestDto request)
        {
            if (request.Quantity <= 0)
            {
                return ServiceResult<CartResponseDto>.BadRequest("Quantity must be greater than zero.");
            }

            var cartItem = await _context.CartItems
                .Include(ci => ci.Cart)
                .Include(ci => ci.Product)
                .FirstOrDefaultAsync(ci => ci.CartItemId == cartItemId);

            if (cartItem is null)
            {
                return ServiceResult<CartResponseDto>.NotFound($"Cart item with ID {cartItemId} was not found.");
            }

            if (cartItem.Cart.ConsumerId != consumerId)
            {
                return ServiceResult<CartResponseDto>.Forbidden("You are not authorized to modify another consumer's cart item.");
            }

            if (!cartItem.Product.IsActive)
            {
                return ServiceResult<CartResponseDto>.BadRequest("This product is currently inactive.");
            }

            if (request.Quantity > cartItem.Product.StockQuantity)
            {
                return ServiceResult<CartResponseDto>.BadRequest(
                    $"Insufficient stock for '{cartItem.Product.Name}'. Available stock: {cartItem.Product.StockQuantity} {cartItem.Product.Unit}.");
            }

            cartItem.Quantity = request.Quantity;
            cartItem.Cart.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var updatedCart = await LoadCartWithItemsAsync(cartItem.CartId);
            return ServiceResult<CartResponseDto>.Ok(
                MapToCartResponse(updatedCart!),
                "Cart item quantity updated successfully.");
        }

        public async Task<ServiceResult<CartResponseDto>> RemoveItemAsync(string consumerId, int cartItemId)
        {
            var cartItem = await _context.CartItems
                .Include(ci => ci.Cart)
                .FirstOrDefaultAsync(ci => ci.CartItemId == cartItemId);

            if (cartItem is null)
            {
                return ServiceResult<CartResponseDto>.NotFound($"Cart item with ID {cartItemId} was not found.");
            }

            if (cartItem.Cart.ConsumerId != consumerId)
            {
                return ServiceResult<CartResponseDto>.Forbidden("You are not authorized to remove another consumer's cart item.");
            }

            var cartId = cartItem.CartId;
            cartItem.Cart.UpdatedAt = DateTime.UtcNow;
            _context.CartItems.Remove(cartItem);

            await _context.SaveChangesAsync();

            var updatedCart = await LoadCartWithItemsAsync(cartId);
            return ServiceResult<CartResponseDto>.Ok(
                MapToCartResponse(updatedCart!),
                "Item removed from cart successfully.");
        }

        public async Task<ServiceResult<CartResponseDto>> ClearCartAsync(string consumerId)
        {
            var cart = await GetOrCreateCartAsync(consumerId);

            if (cart.Items.Count > 0)
            {
                _context.CartItems.RemoveRange(cart.Items);
                cart.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }

            var updatedCart = await LoadCartWithItemsAsync(cart.CartId);
            return ServiceResult<CartResponseDto>.Ok(
                MapToCartResponse(updatedCart!),
                "Cart cleared successfully.");
        }

        private async Task<Cart> GetOrCreateCartAsync(string consumerId)
        {
            var cart = await _context.Carts
                .Include(c => c.Items)
                    .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.ConsumerId == consumerId);

            if (cart is not null)
            {
                return cart;
            }

            cart = new Cart
            {
                ConsumerId = consumerId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Carts.Add(cart);
            await _context.SaveChangesAsync();
            return cart;
        }

        private Task<Cart?> LoadCartWithItemsAsync(int cartId)
        {
            return _context.Carts
                .AsNoTracking()
                .Include(c => c.Items)
                    .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.CartId == cartId);
        }

        private static CartResponseDto MapToCartResponse(Cart cart)
        {
            var items = cart.Items
                .OrderByDescending(i => i.AddedAt)
                .Select(i =>
                {
                    var lineTotal = decimal.Round(i.Product.Price * i.Quantity, 2, MidpointRounding.AwayFromZero);
                    return new CartItemResponseDto
                    {
                        CartItemId = i.CartItemId,
                        ProductId = i.ProductId,
                        ProductName = i.Product.Name,
                        UnitPrice = i.Product.Price,
                        Unit = i.Product.Unit,
                        Quantity = i.Quantity,
                        LineTotal = lineTotal,
                        AvailableStock = i.Product.StockQuantity,
                        IsProductActive = i.Product.IsActive,
                        ImageUrl = i.Product.ImageUrl,
                        AddedAt = i.AddedAt
                    };
                })
                .ToList();

            var subTotal = items.Sum(i => i.LineTotal);

            return new CartResponseDto
            {
                CartId = cart.CartId,
                ConsumerId = cart.ConsumerId,
                Items = items,
                TotalItems = items.Count,
                SubTotal = subTotal,
                GrandTotal = subTotal,
                UpdatedAt = cart.UpdatedAt
            };
        }
    }
}
