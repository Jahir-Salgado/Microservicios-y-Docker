using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace CustomerService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomersController : ControllerBase
    {
        private static readonly List<Customer> _customers = new()
        {
            new Customer{ Id = 1, Name="Cliente Uno", Email="uno@example.com" },
            new Customer{ Id = 2, Name="Cliente Dos", Email="dos@example.com" }
        };

        [HttpGet]
        public IActionResult Get() => Ok(_customers);

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var c = _customers.FirstOrDefault(x => x.Id == id);
            if (c == null) return NotFound();
            return Ok(c);
        }
    }

    public record Customer
    {
        public int Id { get; init; }
        public string Name { get; init; }
        public string Email { get; init; }
    }
}
