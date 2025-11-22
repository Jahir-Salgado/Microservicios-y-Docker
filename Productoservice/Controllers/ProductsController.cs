using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace ProductService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private static readonly List<Product> _products = new()
        {
            new Product{ Id = 1, Name="Producto A", Price=10.0m },
            new Product{ Id = 2, Name="Producto B", Price=20.0m }
        };

        [HttpGet]
        public IActionResult Get() => Ok(_products);

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var p = _products.FirstOrDefault(x => x.Id == id);
            if (p == null) return NotFound();
            return Ok(p);
        }
    }

    public record Product
    {
        public int Id { get; init; }
        public string Name { get; init; }
        public decimal Price { get; init; }
    }
}
