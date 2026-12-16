using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.DTOs
{
    public record ProductDto
    {
        public int Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string? Description { get; init; }
        public decimal Price { get; init; }
        public int StockQuantity { get; init; }
        public DateTime CreatedAt { get; init; }
        public string SKU { get; init; } = string.Empty;
    }

    public record CreateProductDto
    {
        [Required]
        [StringLength(200)]
        public string Name { get; init; } = string.Empty;

        [StringLength(2000)]
        public string? Description { get; init; }

        [Range(0.01, 1000000)]
        public decimal Price { get; init; }

        [Range(0, int.MaxValue)]
        public int StockQuantity { get; init; }

        [Required]
        public string Sku { get; init; } = string.Empty;
    }

    public record UpdateProductDto
    {
        [Required]
        [StringLength(200)]
        public string Name { get; init; } = string.Empty;

        [StringLength(2000)]
        public string? Description { get; init; }

        [Range(0.01, 1000000)]
        public decimal Price { get; init; }

        [Range(0, int.MaxValue)]
        public int StockQuantity { get; init; }

        [Required]
        public string Sku { get; init; } = string.Empty;
    }
}
