using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgriConnect.Models
{
    /// <summary>
    /// Represents a personal wishlist belonging to one Consumer.
    /// </summary>
    public class Wishlist
    {
        [Key]
        public int WishlistId { get; set; }

        [Required]
        public string ConsumerId { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [ForeignKey(nameof(ConsumerId))]
        public ApplicationUser Consumer { get; set; } = null!;

        public ICollection<WishlistItem> Items { get; set; } = new List<WishlistItem>();
    }
}
