using Unit_Conversion_API.Models;

namespace Unit_Conversion_API.Repository
{
    public interface IUnitRepository
    {
        Task<Unit> GetByNameAsync(string name);

        Task<List<Unit>> GetAllAsync();

        Task AddAsync(Unit unit);

        Task SaveAsync();
    }
}
