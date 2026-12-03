using Domain.Realms;
using Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class RealmConfiguration
    : IEntityTypeConfiguration<Realm>
{
    public void Configure(EntityTypeBuilder<Realm> builder)
    {
        builder.ToTable("realms");

        builder.HasKey(realm => realm.Id);

        builder.Property(realm => realm.Id)
            .HasConversion(
                id => id.Value,
                value => new RealmId(value))
            .ValueGeneratedNever();

        builder.Property(realm => realm.Name)
            .HasMaxLength(255)
            .IsRequired();

        builder.HasIndex(realm => realm.Name)
            .IsUnique();

        builder.Property(realm => realm.Description)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(realm => realm.CreatedAt)
            .HasConversion(new DateTimeUtcConverter())
            .IsRequired();

        builder.Property(realm => realm.UpdatedAt)
            .HasConversion(new DateTimeUtcConverter());

        builder.OwnsOne(realm => realm.Attributes, attributes =>
        {
            attributes.ToJson("attributes");

            attributes.Property(attribute => attribute.Climate)
                .HasMaxLength(255);

            attributes.Property(attribute => attribute.MagicDensity);

            attributes.Property(attribute =>
                attribute.IsAccessibleToHumans);
        });

        builder.Navigation(realm => realm.Attributes)
            .IsRequired();

        builder.Navigation(realm => realm.Creatures)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}