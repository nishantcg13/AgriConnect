namespace AgriConnect.Api.Entities;

public class Review
{
    public int ReviewId { get; set; }
    public int ProductId { get; set; }
    public string ConsumerId { get; set; } = string.Empty;
    public int OrderItemId { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public bool IsVisible { get; set; } = true;

    public Product Product { get; set; } = null!;
    public ApplicationUser Consumer { get; set; } = null!;
    public OrderItem OrderItem { get; set; } = null!;
}
