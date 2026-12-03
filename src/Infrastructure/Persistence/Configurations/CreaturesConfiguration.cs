using Domain.Creatures;
using Domain.Realms;
using Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class CreaturesConfiguration : IEntityTypeConfiguration<Creature>
{
    public void Configure(EntityTypeBuilder<Creature> builder)
    {
        builder.HasKey(creature => creature.Id);

        builder.Property(creature => creature.Id)
            .HasConversion(
                id => id.Value,
                value => new CreatureId(value));

        builder.Property(creature => creature.Title)
            .HasColumnType("varchar(255)")
            .IsRequired();

        builder.HasIndex(creature => creature.Title)
            .IsUnique();

        builder.Property(creature => creature.Description)
            .HasColumnType("varchar(500)")
            .IsRequired();

        builder.Property(creature => creature.RealmId)
            .HasConversion(
                id => id.Value,
                value => new RealmId(value))
            .IsRequired();

        builder.HasOne(creature => creature.Realm)
            .WithMany(realm => realm.Creatures)
            .HasForeignKey(creature => creature.RealmId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(creature => creature.CreatedAt)
            .HasConversion(new DateTimeUtcConverter())
            .HasDefaultValueSql("timezone('utc', now())")
            .IsRequired();

        builder.Property(creature => creature.UpdatedAt)
            .HasConversion(
                value => value.HasValue
                    ? value.Value.ToUniversalTime()
                    : (DateTime?)null,
                value => value.HasValue
                    ? DateTime.SpecifyKind(value.Value, DateTimeKind.Utc)
                    : (DateTime?)null);

        builder.OwnsOne(
            creature => creature.Attributes,
            attributes => attributes.ToJson());
    }
}