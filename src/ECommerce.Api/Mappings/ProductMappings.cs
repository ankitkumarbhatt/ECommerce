using ECommerce.Api.DTOs;
using ECommerce.Api.Entities;

namespace ECommerce.Api.Mappings
{
    public static class ProductMappings
    {
        public static ProductDto ToDto(this Product product) => new()
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            StockQuantity = product.StockQuantity,
            CreatedAt = product.CreatedAt,
            SKU = product.Sku
        };

        public static Product ToEntity(this CreateProductDto dto) => new()
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            StockQuantity = dto.StockQuantity,
            CreatedAt = DateTime.UtcNow,
            Sku = dto.Sku
        };

        public static void ApplyUpdate(this Product product, UpdateProductDto dto)
        {
            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Price = dto.Price;
            product.StockQuantity = dto.StockQuantity;
            product.UpdatedAt = DateTime.UtcNow;
            product.Sku = dto.Sku;
        }
    }
}
