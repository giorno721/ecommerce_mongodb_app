using Ecommerce.Api.Models;
using Ecommerce.Api.Repositories;

namespace Ecommerce.Api.Services;

public sealed class ProductSeederHostedService : IHostedService
{
    private readonly IProductRepository _repository;
    private readonly ILogger<ProductSeederHostedService> _logger;

    public ProductSeederHostedService(IProductRepository repository, ILogger<ProductSeederHostedService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        if (!await _repository.IsEmptyAsync(cancellationToken))
        {
            return;
        }

        var products = new[]
        {
            new Product
            {
                Name = "Aurora Wireless Headphones",
                Description = "Noise-cancelling over-ear headphones with 40-hour battery life.",
                Price = 179.99m,
                ImageUrl = "https://images.unsplash.com/photo-1518441319443-f4b1a2f2cb8d?auto=format&fit=crop&w=1200&q=80"
            },
            new Product
            {
                Name = "Nimbus Smartwatch",
                Description = "Fitness-focused smartwatch with GPS, heart-rate tracking, and sleep insights.",
                Price = 219.00m,
                ImageUrl = "https://images.unsplash.com/photo-1523275335684-37898b6baf30?auto=format&fit=crop&w=1200&q=80"
            },
            new Product
            {
                Name = "Canvas Weekender Bag",
                Description = "Durable travel bag with water-resistant canvas and leather accents.",
                Price = 98.50m,
                ImageUrl = "https://images.unsplash.com/photo-1542291026-7eec264c27ff?auto=format&fit=crop&w=1200&q=80"
            },
            new Product
            {
                Name = "Minimal Desk Lamp",
                Description = "Adjustable LED desk lamp with warm and cool lighting modes.",
                Price = 64.95m,
                ImageUrl = "https://images.unsplash.com/photo-1517705008128-361805f42e86?auto=format&fit=crop&w=1200&q=80"
            },
            new Product
            {
                Name = "Everyday Linen Shirt",
                Description = "Breathable long-sleeve linen shirt designed for casual comfort.",
                Price = 54.00m,
                ImageUrl = "https://images.unsplash.com/photo-1483985988355-763728e1935b?auto=format&fit=crop&w=1200&q=80"
            }
        };

        await _repository.SeedAsync(products, cancellationToken);
        _logger.LogInformation("Seeded {Count} products into MongoDB.", products.Length);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}