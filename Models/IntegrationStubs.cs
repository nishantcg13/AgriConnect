using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace AgriConnect.Models
{
    // =========================================================================
    // TEMPORARY INTEGRATION STUBS
    // Delete this file once Member 1 (ApplicationUser) and Member 2 (Product)
    // merge their entity classes into the shared AgriConnect project.
    // =========================================================================

    /// <summary>
    /// Stub for Member 1's ApplicationUser entity.
    /// </summary>
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
    }

    /// <summary>
    /// Stub for Member 2's Product entity.
    /// </summary>
    public class Product
    {
        [Key]
        public int ProductId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal StockQuantity { get; set; }

        [MaxLength(50)]
        public string Unit { get; set; } = "kg";

        public bool IsActive { get; set; } = true;

        public string? ImageUrl { get; set; }
    }
}
