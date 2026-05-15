public class ProductService : IProductService
{

    private readonly List<Product>_products=new List<Product>()
    {
        new Product
        {
            Id=new Guid(),
            Name = "Laptop",
            Description = "Gaming Laptop",
            Stock = 5,
            Price = 50000
        },

        new Product
        {
            Id=new Guid(),
            Name = "Mouse",
            Description = "Wireless Mouse",
            Stock = 20,
            Price = 1000
        }

    };
    public List<Product> GetProducts()
    {
        return _products;
    }

    public void AddProduct(ProductDTO dto)
    {
        Product product = new()
        {
            Id=new Guid(),
            Name = dto.Name,
            Description = dto.Description,
            Stock = dto.Stock,
            Price = dto.Price
        };

        _products.Add(product);
    }
}