


using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyFirstApi.Models;
using MyFirstApi.Data;

namespace MyFirstApi.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/products
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetAll()
        {
            var products = await _context.Products.ToListAsync();
            return Ok(products);
        }

        // GET: api/products/1
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetById(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();
            return Ok(product);
        }

        // POST: api/products
        [HttpPost]
        public async Task<ActionResult<Product>> Create(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }

        // PUT: api/products/{id}
        // This method updates an existing product.
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Product product)
        {
            // Check if the ID in the URL matches the ID in the request body.
            if (id != product.Id)
            {
                return BadRequest("Product ID mismatch.");
            }

            // Tell the DbContext that this entity has been modified.
            _context.Entry(product).State = EntityState.Modified;

            try
            {
                // Save the changes to the database.
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // Check if the product was not found (e.g., deleted by another process).
                if (!ProductExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw; // Re-throw the exception if it's a different concurrency issue.
                }
            }

            // Return a 204 No Content status code upon success.
            return NoContent();
        }

        // DELETE: api/products/{id}
        // This method deletes a product from the database.
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            // Find the product in the database.
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            // Remove the product from the context.
            _context.Products.Remove(product);
            // Save the changes to the database.
            await _context.SaveChangesAsync();

            // Return a 204 No Content status code.
            return NoContent();
        }

        // Private helper method to check if a product exists.
        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.Id == id);
        }
    }
}