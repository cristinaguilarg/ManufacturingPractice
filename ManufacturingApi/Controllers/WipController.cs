using ManufacturingApi.Data;
using ManufacturingApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ManufacturingApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WipController : ControllerBase
    {
        private readonly AppDbContext _context;
        private static readonly string[] ValidOps = { "Assembly", "Test", "Packing" };
        private static readonly string[] ValidStatuses = { "In Process", "On Hold", "Completed" };
        private string CurrentUser => Request.Headers["X-User"].FirstOrDefault() ?? "Operator_Default";

        public WipController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.WIPs
                .AsNoTracking()
                .Include(w => w.Customer)
                .Include(w => w.WipRawMaterials)
                    .ThenInclude(wr => wr.RawMaterial)
                .ToListAsync();

            return Ok(list);
        }

        [HttpPost]
        public async Task<IActionResult> Create(WIP dto)
        {
            if (!ValidOps.Contains(dto.Operation))
                return BadRequest("Operation inválida. Valores permitidos: Assembly, Test, Packing.");

            if (!ValidStatuses.Contains(dto.Status))
                return BadRequest("Status inválido. Valores permitidos: In Process, On Hold, Completed.");

            if (await _context.WIPs.IgnoreQueryFilters().AnyAsync(w => w.SerialNumber == dto.SerialNumber))
                return BadRequest("SerialNumber ya existe.");

            dto.Enabled = true;
            dto.Updated = DateTime.Now;
            dto.UpdatedBy = CurrentUser;
            _context.WIPs.Add(dto);
            await _context.SaveChangesAsync();
            return Ok(dto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, WIP dto)
        {
            if (!ValidOps.Contains(dto.Operation))
                return BadRequest("Operation inválida. Valores permitidos: Assembly, Test, Packing.");

            if (!ValidStatuses.Contains(dto.Status))
                return BadRequest("Status inválido. Valores permitidos: In Process, On Hold, Completed.");

            var entity = await _context.WIPs.FindAsync(id);
            if (entity == null) return NotFound();

            if (await _context.WIPs.IgnoreQueryFilters().AnyAsync(w => w.SerialNumber == dto.SerialNumber && w.Id != id))
                return BadRequest("SerialNumber ya está en uso.");

            entity.SerialNumber = dto.SerialNumber;
            entity.WorkOrder = dto.WorkOrder;
            entity.CustomerId = dto.CustomerId;
            entity.PartNumber = dto.PartNumber;
            entity.Operation = dto.Operation;
            entity.Status = dto.Status;
            entity.Updated = DateTime.Now;
            entity.UpdatedBy = CurrentUser;
            await _context.SaveChangesAsync();
            return Ok(entity);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _context.WIPs
                .Include(w => w.WipRawMaterials)
                .FirstOrDefaultAsync(w => w.Id == id);

            if (entity == null) return NotFound();

            foreach (var item in entity.WipRawMaterials)
            {
                var rm = await _context.RawMaterials.FindAsync(item.RawMaterialId);
                if (rm != null)
                {
                    rm.OnHandQty += item.QuantityUsed;
                    rm.Updated = DateTime.Now;
                    rm.UpdatedBy = CurrentUser;
                }

                item.Enabled = false;
                item.Updated = DateTime.Now;
                item.UpdatedBy = CurrentUser;
            }

            entity.Enabled = false;
            entity.Updated = DateTime.Now;
            entity.UpdatedBy = CurrentUser;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPost("{wipId}/materials")]
        public async Task<IActionResult> AssignMaterial(int wipId, [FromBody] AssignMaterialRequest req)
        {
            if (req.QuantityUsed <= 0)
                return BadRequest("La cantidad consumida debe ser mayor a 0.");

            using var tx = await _context.Database.BeginTransactionAsync();

            var wip = await _context.WIPs.FindAsync(wipId);
            var rm = await _context.RawMaterials.FindAsync(req.RawMaterialId);

            if (wip == null || rm == null)
                return NotFound("WIP o Materia Prima no encontrados.");

            if (rm.OnHandQty < req.QuantityUsed)
                return BadRequest($"Inventario insuficiente. Disponible: {rm.OnHandQty} {rm.UnitOfMeasure}.");

            rm.OnHandQty -= req.QuantityUsed;
            rm.Updated = DateTime.Now;
            rm.UpdatedBy = CurrentUser;

            var link = new WipRawMaterial
            {
                WipId = wipId,
                RawMaterialId = req.RawMaterialId,
                QuantityUsed = req.QuantityUsed,
                Enabled = true,
                Updated = DateTime.Now,
                UpdatedBy = CurrentUser
            };

            _context.WipRawMaterials.Add(link);
            await _context.SaveChangesAsync();
            await tx.CommitAsync();

            return Ok(link);
        }

        [HttpDelete("materials/{assignmentId}")]
        public async Task<IActionResult> RemoveMaterial(int assignmentId)
        {
            using var tx = await _context.Database.BeginTransactionAsync();

            var link = await _context.WipRawMaterials.FindAsync(assignmentId);
            if (link == null) return NotFound();

            var rm = await _context.RawMaterials
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(r => r.Id == link.RawMaterialId);

            if (rm != null)
            {
                rm.OnHandQty += link.QuantityUsed;
                rm.Updated = DateTime.Now;
                rm.UpdatedBy = CurrentUser;
            }

            link.Enabled = false;
            link.Updated = DateTime.Now;
            link.UpdatedBy = CurrentUser;

            await _context.SaveChangesAsync();
            await tx.CommitAsync();

            return NoContent();
        }
    }

    public record AssignMaterialRequest(int RawMaterialId, decimal QuantityUsed);
}
