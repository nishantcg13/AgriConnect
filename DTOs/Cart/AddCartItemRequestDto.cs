using System.ComponentModel.DataAnnotations;

namespace AgriConnect.DTOs.Cart
{
    /// <summary>
    /// Request payload for adding a product to the Consumer's cart.
    /// </summary>
    public class AddCartItemRequestDto
    {
        [Required(ErrorMessage = "ProductId is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "ProductId must be a positive integer.")]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(typeof(decimal), "0.01", "99999999.99", ErrorMessage = "Quantity must be greater than zero.")]
        public decimal Quantity { get; set; }
    }
}
