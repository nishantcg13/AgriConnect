namespace AgriConnect.DTOs.Cart
{
    /// <summary>
    /// Represents a single item in the Consumer's cart response.
    /// </summary>
    public class CartItemResponseDto
    {
        public int CartItemId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public string Unit { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public decimal LineTotal { get; set; }
        public decimal AvailableStock { get; set; }
        public bool IsProductActive { get; set; }
        public string? ImageUrl { get; set; }
        public DateTime AddedAt { get; set; }
    }
}
