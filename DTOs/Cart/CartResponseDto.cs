namespace AgriConnect.DTOs.Cart
{
    /// <summary>
    /// Represents the full cart response, including server-calculated totals.
    /// Designed to be directly usable by Member 4's Checkout/Order module.
    /// </summary>
    public class CartResponseDto
    {
        public int CartId { get; set; }
        public string ConsumerId { get; set; } = string.Empty;
        public List<CartItemResponseDto> Items { get; set; } = new();
        public int TotalItems { get; set; }
        public decimal SubTotal { get; set; }
        public decimal GrandTotal { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
