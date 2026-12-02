using ManufacturingApi.Data;
using ManufacturingApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ManufacturingApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly AppDbContext _context;
        private string CurrentUser => Request.Headers["X-User"].FirstOrDefault() ?? "Operator_Default";

        public CustomerController(AppDbContext context) {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _context.Customers.AsNoTracking().ToListAsync());

        [HttpPost]
        public async Task<IActionResult> Create(Customer dto)
        {
            if (await _context.Customers.IgnoreQueryFilters().AnyAsync(c => c.CustomerCode == dto.CustomerCode))
                return BadRequest("CustomerCode ya existe.");

            dto.Enabled = true;
            dto.Updated = DateTime.Now;
            dto.UpdatedBy = CurrentUser;
            _context.Customers.Add(dto);
            await _context.SaveChangesAsync();
            return Ok(dto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Customer dto)
        {
            var entity = await _context.Customers.FindAsync(id);
            if (entity == null) return NotFound();

            if (await _context.Customers.IgnoreQueryFilters().AnyAsync(c => c.CustomerCode == dto.CustomerCode && c.Id != id))
                return BadRequest("CustomerCode ya está en uso.");

            entity.Name = dto.Name;
            entity.CustomerCode = dto.CustomerCode;
            entity.Updated = DateTime.Now;
            entity.UpdatedBy = CurrentUser;
            await _context.SaveChangesAsync();
            return Ok(entity);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _context.Customers.FindAsync(id);
            if (entity == null) return NotFound();

            entity.Enabled = false;
            entity.Updated = DateTime.Now;
            entity.UpdatedBy = CurrentUser;
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
