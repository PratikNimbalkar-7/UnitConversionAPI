using Microsoft.EntityFrameworkCore;
using Unit_Conversion_API.DATA;
using Unit_Conversion_API.Models;

namespace Unit_Conversion_API.Repository.Implementations
{
    public class UnitRepository : IUnitRepository
    {
        private readonly ApplicationDbContext _context;

        public UnitRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Unit> GetByNameAsync(string name)
        {
            return await _context.Units
                .Include(x => x.Category)
                .FirstOrDefaultAsync(x => x.Name == name);
        }

        public async Task<List<Unit>> GetAllAsync()
        {
            return await _context.Units.ToListAsync();
        }

        public async Task AddAsync(Unit unit)
        {
            await _context.Units.AddAsync(unit);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
