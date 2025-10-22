using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentPaymentApi.Models;
using StudentPaymentApi.ViewModels;

namespace StudentPaymentApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PriceListsController : ControllerBase
    {
        private readonly DataContext _context;

        public PriceListsController(DataContext context)
        {
            _context = context;
        }

        // GET: api/pricelists
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PriceListViewModel>>> GetAll()
        {
            var items = await _context.PriceLists
                .Select(pl => new PriceListViewModel
                {
                    SpecialtyCode = pl.SpecialtyCode,
                    SpecialtyName = pl.SpecialtyName,
                    AnnualFee = pl.AnnualFee
                })
                .ToListAsync();
            return Ok(items);
        }

        // GET: api/pricelists/{code}
        [HttpGet("{code}")]
        public async Task<ActionResult<PriceListViewModel>> GetByCode(string code)
        {
            var item = await _context.PriceLists
                .Where(pl => pl.SpecialtyCode == code)
                .Select(pl => new PriceListViewModel
                {
                    SpecialtyCode = pl.SpecialtyCode,
                    SpecialtyName = pl.SpecialtyName,
                    AnnualFee = pl.AnnualFee
                })
                .FirstOrDefaultAsync();
            if (item == null)
                return NotFound();
            return Ok(item);
        }

        // POST: api/pricelists
        [HttpPost]
        public async Task<ActionResult<PriceListViewModel>> Create(PriceListViewModel model)
        {
            if (await _context.PriceLists.AnyAsync(p => p.SpecialtyCode == model.SpecialtyCode))
                return Conflict("SpecialtyCode already exists");
            var entity = new PriceList
            {
                SpecialtyCode = model.SpecialtyCode,
                SpecialtyName = model.SpecialtyName,
                AnnualFee = model.AnnualFee
            };
            _context.PriceLists.Add(entity);
            await _context.SaveChangesAsync();
            // Возвращаем созданную ViewModel
            return CreatedAtAction(nameof(GetByCode), new { code = entity.SpecialtyCode }, model);
        }

        // PUT: api/pricelists/{code}
        [HttpPut("{code}")]
        public async Task<IActionResult> Update(string code, PriceListViewModel model)
        {
            if (code != model.SpecialtyCode)
                return BadRequest("SpecialtyCode in URL and body must match");
            var entity = await _context.PriceLists.FindAsync(code);
            if (entity == null)
                return NotFound();
            entity.SpecialtyName = model.SpecialtyName;
            entity.AnnualFee = model.AnnualFee;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/pricelists/{code}
        [HttpDelete("{code}")]
        public async Task<IActionResult> Delete(string code)
        {
            var entity = await _context.PriceLists.FindAsync(code);
            if (entity == null)
                return NotFound();
            // Проверка: есть ли студенты с этой специальностью
            bool hasStudents = await _context.Students.AnyAsync(s => s.SpecialtyCode == code);
            if (hasStudents)
                return Conflict("Cannot delete: students with this specialty exist");
            _context.PriceLists.Remove(entity);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
} 