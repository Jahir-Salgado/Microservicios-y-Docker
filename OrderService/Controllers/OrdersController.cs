using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace OrderService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private static readonly List<Order> _orders = new()
        {
            new Order{ Id = 1, CustomerId=1, Total=30.0m },
            new Order{ Id = 2, CustomerId=2, Total=20.0m }
        };

        [HttpGet]
        public IActionResult Get() => Ok(_orders);

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var order = _orders.FirstOrDefault(x => x.Id == id);
            if (order == null) return NotFound();
            return Ok(order);
        }
    }

    public record Order
    {
        public int Id { get; init; }
        public int CustomerId { get; init; }
        public decimal Total { get; init; }
    }
}
