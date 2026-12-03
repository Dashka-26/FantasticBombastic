using Domain.Categories;
using Domain.CreatureImages;
using Domain.Creatures;
using Domain.LoreRecords;
using Domain.Realms;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class ApplicationDbContext(
    DbContextOptions<ApplicationDbContext> options)
    : DbContext(options)
{
    public DbSet<Creature> Creatures { get; init; }
    public DbSet<Category> Categories { get; init; }
    public DbSet<CreatureCategory> CreatureCategories { get; init; }
    public DbSet<CreatureImage> CreatureImages { get; init; }
    public DbSet<Realm> Realms { get; init; }
    public DbSet<LoreRecord> LoreRecords { get; init; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ApplicationDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}
