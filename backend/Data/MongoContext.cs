using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace Ecommerce.Api.Data;

public sealed class MongoContext
{
    public MongoContext(IConfiguration configuration, IOptions<MongoSettings> options)
    {
        var settings = options.Value;
        if (string.IsNullOrWhiteSpace(settings.ConnectionString))
        {
            settings.ConnectionString = configuration["MongoSettings:ConnectionString"] ?? string.Empty;
        }

        Client = new MongoClient(settings.ConnectionString);
        Database = Client.GetDatabase(settings.DatabaseName);
        Products = Database.GetCollection<Models.Product>(settings.ProductsCollectionName);
    }

    public IMongoClient Client { get; }

    public IMongoDatabase Database { get; }

    public IMongoCollection<Models.Product> Products { get; }
}