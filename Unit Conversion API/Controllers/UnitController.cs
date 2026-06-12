using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Unit_Conversion_API.DATA;
using Unit_Conversion_API.Models;

namespace Unit_Conversion_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UnitController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public UnitController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            try
            {
                var units = await _context.Units.ToListAsync();

                return Ok(units);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new
                    {
                        Message = "An error occurred while retrieving units.",
                        Error = ex.Message
                    });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Add(Unit unit)
        {
            try
            {
                if (unit == null)
                {
                    return BadRequest("Unit data is required.");
                }

                await _context.Units.AddAsync(unit);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    Message = "Unit added successfully.",
                    Data = unit
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new
                    {
                        Message = "An error occurred while adding the unit.",
                        Error = ex.Message
                    });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Unit unit)
        {
            try
            {
                var existing = await _context.Units.FindAsync(id);

                if (existing == null)
                {
                    return NotFound($"Unit with Id {id} not found.");
                }

                existing.Name = unit.Name;
                existing.Symbol = unit.Symbol;
                existing.ConversionFactor = unit.ConversionFactor;
                existing.CategoryId = unit.CategoryId;

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    Message = "Unit updated successfully.",
                    Data = existing
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new
                    {
                        Message = "An error occurred while updating the unit.",
                        Error = ex.Message
                    });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var existing = await _context.Units.FindAsync(id);

                if (existing == null)
                {
                    return NotFound($"Unit with Id {id} not found.");
                }

                _context.Units.Remove(existing);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    Message = "Unit deleted successfully."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new
                    {
                        Message = "An error occurred while deleting the unit.",
                        Error = ex.Message
                    });
            }
        }
    }
}