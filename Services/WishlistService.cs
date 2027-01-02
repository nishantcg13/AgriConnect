using AgriConnect.Data;
using AgriConnect.DTOs.Wishlist;
using AgriConnect.Models;
using AgriConnect.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect.Services
{
    /// <summary>
    /// Handles all wishlist business logic, product validation, and duplicate prevention.
    /// </summary>
    public class WishlistService : IWishlistService
    {
        private readonly ApplicationDbContext _context;

        public WishlistService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ServiceResult<WishlistResponseDto>> GetWishlistAsync(string consumerId)
        {
            var wishlist = await GetOrCreateWishlistAsync(consumerId);
            return ServiceResult<WishlistResponseDto>.Ok(MapToWishlistResponse(wishlist));
        }

        public async Task<ServiceResult<WishlistResponseDto>> AddItemAsync(string consumerId, int productId)
        {
            var product = await _context.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.ProductId == productId);

            if (product is null)
            {
                return ServiceResult<WishlistResponseDto>.NotFound($"Product with ID {productId} was not found.");
            }

            if (!product.IsActive)
            {
                return ServiceResult<WishlistResponseDto>.BadRequest("This product is currently inactive and cannot be added to the wishlist.");
            }

            var wishlist = await GetOrCreateWishlistAsync(consumerId);

            var alreadyExists = wishlist.Items.Any(i => i.ProductId == productId);
            if (alreadyExists)
            {
                return ServiceResult<WishlistResponseDto>.Conflict("This product is already in your wishlist.");
            }

            var item = new WishlistItem
            {
                WishlistId = wishlist.WishlistId,
                ProductId = productId,
                AddedAt = DateTime.UtcNow
            };

            _context.WishlistItems.Add(item);
            await _context.SaveChangesAsync();

            var updatedWishlist = await LoadWishlistWithItemsAsync(wishlist.WishlistId);
            return ServiceResult<WishlistResponseDto>.Created(
                MapToWishlistResponse(updatedWishlist!),
                "Product added to wishlist successfully.");
        }

        public async Task<ServiceResult<WishlistResponseDto>> RemoveItemAsync(string consumerId, int productId)
        {
            var wishlist = await _context.Wishlists
                .Include(w => w.Items)
                .FirstOrDefaultAsync(w => w.ConsumerId == consumerId);

            if (wishlist is null)
            {
                return ServiceResult<WishlistResponseDto>.NotFound("Wishlist not found for the current consumer.");
            }

            var item = wishlist.Items.FirstOrDefault(i => i.ProductId == productId);
            if (item is null)
            {
                return ServiceResult<WishlistResponseDto>.NotFound($"Product with ID {productId} was not found in your wishlist.");
            }

            _context.WishlistItems.Remove(item);
            await _context.SaveChangesAsync();

            var updatedWishlist = await LoadWishlistWithItemsAsync(wishlist.WishlistId);
            return ServiceResult<WishlistResponseDto>.Ok(
                MapToWishlistResponse(updatedWishlist!),
                "Product removed from wishlist successfully.");
        }

        private async Task<Wishlist> GetOrCreateWishlistAsync(string consumerId)
        {
            var wishlist = await _context.Wishlists
                .Include(w => w.Items)
                    .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(w => w.ConsumerId == consumerId);

            if (wishlist is not null)
            {
                return wishlist;
            }

            wishlist = new Wishlist
            {
                ConsumerId = consumerId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Wishlists.Add(wishlist);
            await _context.SaveChangesAsync();
            return wishlist;
        }

        private Task<Wishlist?> LoadWishlistWithItemsAsync(int wishlistId)
        {
            return _context.Wishlists
                .AsNoTracking()
                .Include(w => w.Items)
                    .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(w => w.WishlistId == wishlistId);
        }

        private static WishlistResponseDto MapToWishlistResponse(Wishlist wishlist)
        {
            var items = wishlist.Items
                .OrderByDescending(i => i.AddedAt)
                .Select(i => new WishlistItemResponseDto
                {
                    WishlistItemId = i.WishlistItemId,
                    ProductId = i.ProductId,
                    ProductName = i.Product.Name,
                    Price = i.Product.Price,
                    Unit = i.Product.Unit,
                    AvailableStock = i.Product.StockQuantity,
                    IsProductActive = i.Product.IsActive,
                    ImageUrl = i.Product.ImageUrl,
                    AddedAt = i.AddedAt
                })
                .ToList();

            return new WishlistResponseDto
            {
                WishlistId = wishlist.WishlistId,
                ConsumerId = wishlist.ConsumerId,
                Items = items,
                TotalItems = items.Count,
                CreatedAt = wishlist.CreatedAt
            };
        }
    }
}
