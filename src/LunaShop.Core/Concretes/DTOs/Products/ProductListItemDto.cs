namespace LunaShop.Core.Concretes.DTOs.Products;

public class ProductListItemDto
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Slug { get; set; } = null!;
    public string? CoverImageUrl {get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public string Sku { get; set; } = null!;
    public string BrandId { get; set; } = null!;
    public string BrandName { get; set; } = null!;
    public string CategoryId { get; set; } = null!;
    public string CategoryName { get; set; } = null!;
}