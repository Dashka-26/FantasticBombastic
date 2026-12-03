using Domain.Categories;
using Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class CategoryConfiguration
    : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("categories");

        builder.HasKey(category => category.Id);

        builder.Property(category => category.Id)
            .HasConversion(
                id => id.Value,
                value => new CategoryId(value))
            .ValueGeneratedNever();

        builder.Property(category => category.Name)
            .HasMaxLength(255)
            .IsRequired();

        builder.HasIndex(category => category.Name)
            .IsUnique();

        builder.Property(category => category.CreatedAt)
            .HasConversion(new DateTimeUtcConverter())
            .IsRequired();

        builder.Property(category => category.UpdatedAt)
            .HasConversion(new DateTimeUtcConverter());

        builder.Navigation(category => category.Creatures)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}