using Microsoft.EntityFrameworkCore;
using MotoVektor.Models;

namespace MotoVektor.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<UserAccount> Users => Set<UserAccount>();
    public DbSet<Order> Orders => Set<Order>();
}
