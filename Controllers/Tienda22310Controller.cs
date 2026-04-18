using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebApiDemo.Modelo;
using ModeloProducto = WebApiDemo.Modelo.Producto;

namespace WebApiDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Tienda22310Controller : ControllerBase
    {
        private readonly AppDbContext _context;

        public Tienda22310Controller(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Tienda22310
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ModeloProducto>>> GetProductos()
        {
            return await _context.Tienda22310.ToListAsync();
        }

        // POST: api/Tienda22310
        [HttpPost]
        public async Task<ActionResult<ModeloProducto>> PostProducto(ModeloProducto producto)
        {
            _context.Tienda22310.Add(producto);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetProductos), new { id = producto.IdProducto }, producto);
        }

        // PUT: api/Tienda22310/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProducto(int id, ModeloProducto producto)
        {
            if (id != producto.IdProducto) return BadRequest();

            _context.Entry(producto).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/Tienda22310/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProducto(int id)
        {
            var producto = await _context.Tienda22310.FindAsync(id);
            if (producto == null) return NotFound();

            _context.Tienda22310.Remove(producto);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
