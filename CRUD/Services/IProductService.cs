interface IProductService
{
    public List<Product> GetProducts();

    public void AddProduct(ProductDTO product);
}