namespace AgriConnect.DTOs.Wishlist
{
    /// <summary>
    /// Represents the Consumer's full wishlist response.
    /// </summary>
    public class WishlistResponseDto
    {
        public int WishlistId { get; set; }
        public string ConsumerId { get; set; } = string.Empty;
        public List<WishlistItemResponseDto> Items { get; set; } = new();
        public int TotalItems { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
