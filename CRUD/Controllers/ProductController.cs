using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private readonly ProductService _productService;
    public ProductController(ProductService productService)
    {
        _productService=productService;
    }

    [HttpGet("/products")]
    public IActionResult GetProducts()
    {
        var products=_productService.GetProducts();
        return Ok(products);
    }

    [HttpPost("/products")]
    public IActionResult AddProduct(ProductDTO dto)
    {
        _productService.AddProduct(dto);

        return Ok();
    }
}