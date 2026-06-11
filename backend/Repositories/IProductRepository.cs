using Ecommerce.Api.Models;

namespace Ecommerce.Api.Repositories;

public interface IProductRepository
{
    Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Product?> GetByIdAsync(string id, CancellationToken cancellationToken = default);

    Task<bool> IsEmptyAsync(CancellationToken cancellationToken = default);

    Task SeedAsync(IEnumerable<Product> products, CancellationToken cancellationToken = default);
}