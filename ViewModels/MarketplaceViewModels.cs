using AgriConnect.Api.DTOs.Addresses;
using AgriConnect.Api.DTOs.Admin;
using AgriConnect.Api.DTOs.Categories;
using AgriConnect.Api.DTOs.Farmers;
using AgriConnect.Api.DTOs.Orders;
using AgriConnect.Api.DTOs.Payments;
using AgriConnect.Api.DTOs.Products;
using AgriConnect.Api.DTOs.Reviews;
using AgriConnect.Api.DTOs.Shipments;

namespace AgriConnect.Api.ViewModels;

public class MarketplaceIndexViewModel
{
    public ProductFilterRequestDto Filter { get; set; } = new();
    public List<CategoryResponseDto> Categories { get; set; } = new();
    public PagedResultDto<ProductListItemDto> Products { get; set; } = new();
}

public class ProductDetailsViewModel
{
    public ProductDetailsDto Product { get; set; } = null!;
    public List<ReviewResponseDto> Reviews { get; set; } = new();
}

public class CartPageViewModel
{
    public DTOs.Cart.CartResponseDto Cart { get; set; } = null!;
    public List<AddressResponseDto> Addresses { get; set; } = new();
}

public class OrderDetailsViewModel
{
    public OrderDetailsDto Order { get; set; } = null!;
    public List<PaymentResponseDto> Payments { get; set; } = new();
    public ShipmentResponseDto? Shipment { get; set; }
    public List<ReviewResponseDto> MyReviews { get; set; } = new();
}

public class FarmerDashboardViewModel
{
    public FarmerApplicationResponseDto Application { get; set; } = null!;
    public List<CategoryResponseDto> Categories { get; set; } = new();
    public List<ProductListItemDto> MyProducts { get; set; } = new();
}

public class AdminDashboardViewModel
{
    public AdminDashboardSummaryDto Summary { get; set; } = null!;
    public List<FarmerProfileResponseDto> Farmers { get; set; } = new();
    public List<CategoryResponseDto> Categories { get; set; } = new();
    public List<ProductListItemDto> Products { get; set; } = new();
    public List<OrderResponseDto> Orders { get; set; } = new();
    public List<AdminUserDto> Users { get; set; } = new();
    public string? UserSearch { get; set; }
    public List<CategoryResponseDto> AllCategories { get; set; } = new();
    public List<ShipmentResponseDto> Shipments { get; set; } = new();
    public List<ReviewResponseDto> Reviews { get; set; } = new();
}
