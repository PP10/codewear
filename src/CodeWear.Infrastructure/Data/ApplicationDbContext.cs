using CodeWear.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CodeWear.Infrastructure.Data;

public class ApplicationDbContext: DbContext
{
    public DbSet<Design> Designs => Set<Design>();

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        :base(options)
    {

    }
}