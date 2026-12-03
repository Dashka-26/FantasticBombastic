using Domain.Creatures;
using Domain.LoreRecords;
using Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class LoreRecordConfiguration
    : IEntityTypeConfiguration<LoreRecord>
{
    public void Configure(EntityTypeBuilder<LoreRecord> builder)
    {
        builder.ToTable("lore_records");

        builder.HasKey(record => record.Id);

        builder.Property(record => record.Id)
            .HasConversion(
                id => id.Value,
                value => new LoreRecordId(value))
            .ValueGeneratedNever();

        builder.Property(record => record.CreatureId)
            .HasConversion(
                id => id.Value,
                value => new CreatureId(value))
            .IsRequired();

        builder.Property(record => record.AuthorName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(record => record.Content)
            .HasMaxLength(1000)
            .IsRequired();

        builder.Property(record => record.RecordedAt)
            .HasConversion(new DateTimeUtcConverter())
            .IsRequired();

        builder.HasOne<Creature>()
            .WithMany(creature => creature.LoreRecords)
            .HasForeignKey(record => record.CreatureId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}