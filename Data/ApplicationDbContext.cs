using DjantaRoots.Models;
using Microsoft.EntityFrameworkCore;

namespace DjantaRoots.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();
}
