using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

public class day8NguyenHongPhucContext(DbContextOptions<day8NguyenHongPhucContext> options) : IdentityDbContext(options)
{
    public DbSet<day8NguyenHongPhuc.Models.Product> Product { get; set; } = default!;
}
