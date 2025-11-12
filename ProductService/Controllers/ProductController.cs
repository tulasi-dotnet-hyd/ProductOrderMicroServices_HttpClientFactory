using Microsoft.AspNetCore.Mvc;
using ProductService.Models;

namespace ProductService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly ILogger<ProductController> _logger;

        private static readonly List<Product> Products = new()
        {
            new Product { Id = 1, Name = "Apple", Price = 10.0 },
            new Product { Id = 2, Name = "Lays", Price = 20.0 },
            new Product { Id = 3, Name = "Pencil", Price = 5.0 },
            new Product { Id = 4, Name = "Eraser", Price = 3.0 },
        };

        public ProductController(ILogger<ProductController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public ActionResult<List<Product>> GetAll()
        {
            _logger.LogInformation("Fetching all products. Total count: {Count}", Products.Count);
            return Products;
        }

        [HttpGet("{id}")]
        public ActionResult<Product> GetById(int id)
        {
            _logger.LogInformation("Fetching product with ID: {Id}", id);
            var product = Products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                _logger.LogWarning("Product with ID {Id} not found.", id);
                return NotFound(new { message = $"Product with ID {id} not found." });
            }

            _logger.LogInformation("Product found: {@Product}", product);
            return product;
        }
    }
}
