using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgriConnect.Models
{
    /// <summary>
    /// Represents a single shopping cart belonging to one Consumer.
    /// </summary>
    public class Cart
    {
        [Key]
        public int CartId { get; set; }

        [Required]
        public string ConsumerId { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        [ForeignKey(nameof(ConsumerId))]
        public ApplicationUser Consumer { get; set; } = null!;

        public ICollection<CartItem> Items { get; set; } = new List<CartItem>();
    }
}
