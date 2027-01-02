using System.ComponentModel.DataAnnotations;

namespace AgriConnect.DTOs.Cart
{
    /// <summary>
    /// Request payload for updating the quantity of an existing cart item.
    /// </summary>
    public class UpdateCartItemRequestDto
    {
        [Required(ErrorMessage = "Quantity is required.")]
        [Range(typeof(decimal), "0.01", "99999999.99", ErrorMessage = "Quantity must be greater than zero.")]
        public decimal Quantity { get; set; }
    }
}
