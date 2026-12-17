namespace LunaShop.Core.Concretes.DTOs.Sales;

public class CartDto
{
    public IEnumerable<CartItemDto> Items { get; set; } = [];
    public int ItemCount => Items.Count();
    public int TotalQuantity => Items.Sum(i => i.Quantity);
    public decimal TotalPrice => Items.Sum(i => i.Price * i.Quantity);
}

public class CartItemDto
{
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public string ProductName { get; set; } = null!;
    public string ProductSlug { get; set; } = null!;
    public string? CoverImageUrl { get; set; }
}
