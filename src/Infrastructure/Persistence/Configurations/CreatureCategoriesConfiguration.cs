using Domain.Categories;
using Domain.Creatures;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class CreatureCategoriesConfiguration
    : IEntityTypeConfiguration<CreatureCategory>
{
    public void Configure(EntityTypeBuilder<CreatureCategory> builder)
    {
        builder.HasKey(link => new
        {
            link.CreatureId,
            link.CategoryId
        });

        builder.Property(link => link.CreatureId)
            .HasConversion(
                id => id.Value,
                value => new CreatureId(value));

        builder.Property(link => link.CategoryId)
            .HasConversion(
                id => id.Value,
                value => new CategoryId(value));

        builder.HasOne(link => link.Creature)
            .WithMany(creature => creature.Categories)
            .HasForeignKey(link => link.CreatureId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(link => link.Category)
            .WithMany(category => category.Creatures)
            .HasForeignKey(link => link.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}