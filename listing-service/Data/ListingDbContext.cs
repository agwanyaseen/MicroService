using ListingService.Models;
using Microsoft.EntityFrameworkCore;

namespace ListingService.Data;

public class ListingDbContext : DbContext
{
    public ListingDbContext(DbContextOptions<ListingDbContext> options) : base(options) { }

    public DbSet<Listing> Listings => Set<Listing>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Listing>().HasData(
            new Listing { Id = 1, Title = "First Listing", Description = "This is the first listing." },
            new Listing { Id = 2, Title = "Second Listing", Description = "This is the second listing." }
        );
    }
}
