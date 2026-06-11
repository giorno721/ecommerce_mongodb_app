namespace Ecommerce.Api.Data;

public sealed class MongoSettings
{
    public const string SectionName = "MongoSettings";

    public string ConnectionString { get; set; } = string.Empty;

    public string DatabaseName { get; set; } = "EcommerceDb";

    public string ProductsCollectionName { get; set; } = "Products";
}