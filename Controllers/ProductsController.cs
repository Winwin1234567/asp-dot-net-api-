

// MyFirstApi/Controllers/ProductsController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // Needed for ToListAsync, FindAsync, etc.
using MyFirstApi.Models;
using MyFirstApi.Data;

namespace MyFirstApi.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductsController : ControllerBase
    {
        // Use a private field to hold the database context
        private readonly AppDbContext _context;

        // Use dependency injection to get the database context
        public ProductsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/products
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetAll()
        {
            // Use _context.Products to query the database
            var products = await _context.Products.ToListAsync();
            return Ok(products);
        }

        // GET: api/products/1
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetById(int id)
        {
            // Use _context.Products.FindAsync to find a product by ID
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();
            return Ok(product);
        }

        // POST: api/products
        [HttpPost]
        public async Task<ActionResult<Product>> Create(Product product)
        {
            // Use _context.Products.Add to add the product to the context
            _context.Products.Add(product);
            // Save the changes to the database
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }
    }
}
