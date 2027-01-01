using AgriConnect.Api.Data;
using AgriConnect.Api.DTOs.Payments;
using AgriConnect.Api.DTOs.Reviews;
using AgriConnect.Api.DTOs.Shipments;
using AgriConnect.Api.Entities;
using AgriConnect.Api.Enums;
using AgriConnect.Api.Interfaces;
using AgriConnect.Api.Middleware;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect.Api.Services;

public class ReviewService(ApplicationDbContext db) : IReviewService
{
    public async Task<List<ReviewResponseDto>> GetByProductAsync(int productId)
    {
        return await db.Reviews
            .AsNoTracking()
            .Include(r => r.Product)
            .Include(r => r.Consumer)
            .Where(r => r.ProductId == productId && r.IsVisible)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => ToDto(r))
            .ToListAsync();
    }

    public async Task<List<ReviewResponseDto>> GetMineAsync(string consumerId)
    {
        return await db.Reviews
            .AsNoTracking()
            .Include(r => r.Product)
            .Include(r => r.Consumer)
            .Where(r => r.ConsumerId == consumerId)
            .Select(r => ToDto(r))
            .ToListAsync();
    }

    public async Task<ReviewResponseDto> CreateAsync(string consumerId, CreateReviewRequestDto dto)
    {
        if (dto.Rating < 1 || dto.Rating > 5)
            throw new BadRequestException("Rating must be between 1 and 5.");

        var item = await db.OrderItems
            .Include(i => i.Order)
            .Include(i => i.Product)
            .FirstOrDefaultAsync(i => i.OrderItemId == dto.OrderItemId)
            ?? throw new NotFoundException($"Order item {dto.OrderItemId} not found.");

        if (item.Order.ConsumerId != consumerId)
            throw new ForbiddenException("You can only review your own purchased items.");

        if (item.ItemStatus != OrderStatus.Delivered)
            throw new ConflictException("You can review an item only after it has been delivered.");

        if (await db.Reviews.AnyAsync(r => r.OrderItemId == dto.OrderItemId))
            throw new ConflictException("You have already reviewed this order item.");

        var review = new Review
        {
            ProductId = item.ProductId,
            ConsumerId = consumerId,
            OrderItemId = item.OrderItemId,
            Rating = dto.Rating,
            Comment = dto.Comment?.Trim(),
            CreatedAt = DateTime.UtcNow,
            IsVisible = true
        };

        db.Reviews.Add(review);
        await db.SaveChangesAsync();

        var loaded = await db.Reviews.AsNoTracking()
            .Include(r => r.Product)
            .Include(r => r.Consumer)
            .FirstAsync(r => r.ReviewId == review.ReviewId);
        return ToDto(loaded);
    }

    public async Task<ReviewResponseDto> UpdateAsync(int reviewId, string consumerId, UpdateReviewRequestDto dto)
    {
        if (dto.Rating < 1 || dto.Rating > 5)
            throw new BadRequestException("Rating must be between 1 and 5.");

        var review = await db.Reviews
            .Include(r => r.Product)
            .Include(r => r.Consumer)
            .FirstOrDefaultAsync(r => r.ReviewId == reviewId)
            ?? throw new NotFoundException($"Review {reviewId} not found.");

        if (review.ConsumerId != consumerId)
            throw new ForbiddenException("You can only edit your own reviews.");

        review.Rating = dto.Rating;
        review.Comment = dto.Comment?.Trim();
        review.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync();
        return ToDto(review);
    }

    public async Task DeleteAsync(int reviewId, string requesterUserId, bool isAdmin)
    {
        var review = await db.Reviews.FirstOrDefaultAsync(r => r.ReviewId == reviewId)
            ?? throw new NotFoundException($"Review {reviewId} not found.");

        if (!isAdmin && review.ConsumerId != requesterUserId)
            throw new ForbiddenException("You can only delete your own reviews.");

        db.Reviews.Remove(review);
        await db.SaveChangesAsync();
    }

    public async Task<List<ReviewResponseDto>> GetAllForAdminAsync()
    {
        return await db.Reviews
            .AsNoTracking()
            .Include(r => r.Product)
            .Include(r => r.Consumer)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => ToDto(r))
            .ToListAsync();
    }

    public async Task<ReviewResponseDto> ModerateVisibilityAsync(int reviewId, bool isVisible)
    {
        var review = await db.Reviews
            .Include(r => r.Product)
            .Include(r => r.Consumer)
            .FirstOrDefaultAsync(r => r.ReviewId == reviewId)
            ?? throw new NotFoundException($"Review {reviewId} not found.");

        review.IsVisible = isVisible;
        review.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return ToDto(review);
    }

    private static ReviewResponseDto ToDto(Review r) => new()
    {
        ReviewId = r.ReviewId,
        ProductId = r.ProductId,
        ProductName = r.Product.ProductName,
        ConsumerId = r.ConsumerId,
        ConsumerName = $"{r.Consumer.FirstName} {r.Consumer.LastName}".Trim(),
        OrderItemId = r.OrderItemId,
        Rating = r.Rating,
        Comment = r.Comment,
        IsVisible = r.IsVisible,
        CreatedAt = r.CreatedAt,
        UpdatedAt = r.UpdatedAt
    };
}
