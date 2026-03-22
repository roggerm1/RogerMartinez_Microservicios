using Microsoft.AspNetCore.Mvc;

namespace CustomerService.Controllers
{
    [ApiController]
    [Route("customers")]
    public class CustomersController : ControllerBase
    {
        private static List<string> customers = new List<string>
        {
            "Juan",
            "Maria",
            "Carlos"
        };

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(customers);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            if (id < 0 || id >= customers.Count)
                return NotFound();

            return Ok(customers[id]);
        }
    }
}