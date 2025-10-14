using Microsoft.EntityFrameworkCore;
using WebAppAPI.Models.Domain;

namespace WebAppAPI.Data;

public class WebApiDbContext: DbContext
{
    public WebApiDbContext(DbContextOptions dbContextOptions) : base(dbContextOptions)
    {
        
    }
    
    public DbSet<Walk> Walks { get; set; }
    public DbSet<Region> Regions { get; set; }
    public DbSet<Difficulty> Difficulties { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        
    }
}