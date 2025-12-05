using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Web_API_CRUD.Data;
using Web_API_CRUD.Entities;

namespace Web_API_CRUD.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_context.Products.ToList());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return NotFound();

            return Ok(product);
        }

        [HttpPost]
        public async Task<IActionResult> Post(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return Ok(product);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Product product)
        {
            var put = await _context.Products.FindAsync(product.Id);
            if (put == null)
                return NotFound();
            put.Name = product.Name;
            put.Description = product.Description;
            put.Price = product.Price;
            await _context.SaveChangesAsync();
            return Ok(put);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var delete = await _context.Products.FindAsync(id);
            if (delete == null)
                return NotFound();
            _context.Products.Remove(delete);
            await _context.SaveChangesAsync();
            return Ok(delete);
        }
    }
}
