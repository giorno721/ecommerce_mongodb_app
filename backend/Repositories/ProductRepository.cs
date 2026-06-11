using Ecommerce.Api.Data;
using Ecommerce.Api.Models;
using MongoDB.Driver;

namespace Ecommerce.Api.Repositories;

public sealed class ProductRepository : IProductRepository
{
    private readonly MongoContext _context;

    public ProductRepository(MongoContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Products
            .Find(Builders<Product>.Filter.Empty)
            .SortBy(product => product.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<Product?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        return await _context.Products
            .Find(product => product.Id == id)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> IsEmptyAsync(CancellationToken cancellationToken = default)
    {
        var count = await _context.Products.CountDocumentsAsync(Builders<Product>.Filter.Empty, cancellationToken: cancellationToken);
        return count == 0;
    }

    public async Task SeedAsync(IEnumerable<Product> products, CancellationToken cancellationToken = default)
    {
        var seedProducts = products.ToList();
        if (seedProducts.Count == 0)
        {
            return;
        }

        await _context.Products.InsertManyAsync(seedProducts, cancellationToken: cancellationToken);
    }
}