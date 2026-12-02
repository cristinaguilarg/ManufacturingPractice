using ManufacturingApi.Data;
using ManufacturingApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ManufacturingApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RawMaterialController : ControllerBase
    {
        private readonly AppDbContext _context;
        private static readonly string[] ValidUoms = { "EA", "KG", "M" };
        private string CurrentUser => Request.Headers["X-User"].FirstOrDefault() ?? "Operator_Default";

        public RawMaterialController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _context.RawMaterials.AsNoTracking().ToListAsync());

        [HttpPost]
        public async Task<IActionResult> Create(RawMaterial dto)
        {
            if (!ValidUoms.Contains(dto.UnitOfMeasure))
                return BadRequest("UnitOfMeasure inválido. Valores permitidos: EA, KG, M.");

            if (dto.OnHandQty < 0)
                return BadRequest("OnHandQty no puede ser negativo.");

            if (await _context.RawMaterials.IgnoreQueryFilters().AnyAsync(r => r.PartNumber == dto.PartNumber))
                return BadRequest("PartNumber ya existe.");

            dto.Enabled = true;
            dto.Updated = DateTime.Now;
            dto.UpdatedBy = CurrentUser;
            _context.RawMaterials.Add(dto);
            await _context.SaveChangesAsync();
            return Ok(dto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, RawMaterial dto)
        {
            if (!ValidUoms.Contains(dto.UnitOfMeasure))
                return BadRequest("UnitOfMeasure inválido. Valores permitidos: EA, KG, M.");

            if (dto.OnHandQty < 0)
                return BadRequest("OnHandQty no puede ser negativo.");

            var entity = await _context.RawMaterials.FindAsync(id);
            if (entity == null) return NotFound();

            if (await _context.RawMaterials.IgnoreQueryFilters().AnyAsync(r => r.PartNumber == dto.PartNumber && r.Id != id))
                return BadRequest("PartNumber ya está en uso.");

            entity.PartNumber = dto.PartNumber;
            entity.Description = dto.Description;
            entity.OnHandQty = dto.OnHandQty;
            entity.UnitOfMeasure = dto.UnitOfMeasure;
            entity.Updated = DateTime.Now;
            entity.UpdatedBy = CurrentUser;
            await _context.SaveChangesAsync();
            return Ok(entity);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _context.RawMaterials.FindAsync(id);
            if (entity == null) return NotFound();

            entity.Enabled = false;
            entity.Updated = DateTime.Now;
            entity.UpdatedBy = CurrentUser;
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
