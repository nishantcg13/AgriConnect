namespace AgriConnect.DTOs.Wishlist
{
    /// <summary>
    /// Represents a single saved product in the Consumer's wishlist response.
    /// </summary>
    public class WishlistItemResponseDto
    {
        public int WishlistItemId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Unit { get; set; } = string.Empty;
        public decimal AvailableStock { get; set; }
        public bool IsProductActive { get; set; }
        public string? ImageUrl { get; set; }
        public DateTime AddedAt { get; set; }
    }
}
