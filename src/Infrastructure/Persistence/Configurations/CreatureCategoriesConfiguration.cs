using Domain.Categories;
using Domain.Creatures;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class CreatureCategoriesConfiguration : IEntityTypeConfiguration<CreatureCategory>
{
    public void Configure(EntityTypeBuilder<CreatureCategory> builder)
    {
        builder.HasKey(x => new { x.CreatureId, x.CategoryId });

        builder.Property(x => x.CreatureId)
            .HasConversion(x => x.Value, x => new CreatureId(x));

        builder.Property(x => x.CategoryId)
            .HasConversion(x => x.Value, x => new CategoryId(x));

        builder.HasOne(x => x.Creature)
            .WithMany(x => x.Categories)
            .HasForeignKey(x => x.CreatureId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Category)
            .WithMany()
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}