using CodeWear.Domain.Entities;

namespace CodeWear.Domain.Interfaces;
public interface IDesignRepossitory
{
    Task AddAsync(Design design);
    Task<Design?> GetByIdAsync(int id);
    Task<List<Design>> GetAllAsync();
}