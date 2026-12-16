using ECommerce.Api.DTOs;
using ECommerce.Api.Exceptions;
using ECommerce.Api.Mappings;
using ECommerce.Api.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<IReadOnlyList<ProductDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var products = await _repository.GetAllAsync(cancellationToken);
            return products.Select(p => p.ToDto()).ToList();
        }

        public async Task<ProductDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var product = await _repository.GetByIdAsync(id, cancellationToken);
            return product?.ToDto();
        }
        
        public async Task<ProductDto> CreateAsync(CreateProductDto dto, CancellationToken cancellationToken = default)
        {
            var product = dto.ToEntity();
            if (await _repository.SkuExistsAsync(dto.Sku, cancellationToken: cancellationToken))
                throw new DuplicateSkuException(dto.Sku);
            await _repository.AddAsync(product, cancellationToken);
            return product.ToDto();
        }

        public async Task<bool> UpdateAsync(int id, UpdateProductDto dto, CancellationToken cancellationToken = default)
        {
            var product = await _repository.GetByIdAsync(id, cancellationToken);
            if (product is null)
                return false;

            if (await _repository.SkuExistsAsync(dto.Sku, excludeProductId: id, cancellationToken: cancellationToken))
                throw new DuplicateSkuException(dto.Sku);

            product.ApplyUpdate(dto);
            await _repository.UpdateAsync(product, cancellationToken);
            return true;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var product = await _repository.GetByIdAsync(id, cancellationToken);
            if (product is null)
                return false;

            await _repository.DeleteAsync(product, cancellationToken);
            return true;
        }
    }
}
