using CodeWear.Domain.Entities;
using CodeWear.Domain.Interfaces;
using CodeWear.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CodeWear.Infrastructure.Repositories;

public class DesignRepository : IDesignRepository
{
    private readonly ApplicationDbContext _context;
    public DesignRepository(ApplicationDbContext applicationDbContext)
    {
        _context = applicationDbContext;
    }

    public async Task AddAsync(Design design)
    {
        await _context.Designs.AddAsync(design);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Design>> GetAllAsync()
    {
        return  await _context.Designs.ToListAsync();
    }

    public async Task<Design?> GetByIdAsync(int id)
    {
        return await _context.Designs.FindAsync(id);
    }
}
