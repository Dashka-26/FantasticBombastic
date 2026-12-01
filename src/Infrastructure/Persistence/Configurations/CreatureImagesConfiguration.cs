using Domain.CreatureImages;
using Domain.Creatures;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class CreatureImagesConfiguration : IEntityTypeConfiguration<CreatureImage>
{
    public void Configure(EntityTypeBuilder<CreatureImage> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasConversion(x => x.Value, x => new CreatureImageId(x));

        builder.Property(x => x.OriginalName)
            .HasColumnType("varchar(255)")
            .IsRequired();

        builder.Property(x => x.CreatureId)
            .HasConversion(x => x.Value, x => new CreatureId(x))
            .IsRequired();

        builder.HasOne(x => x.Creature)
            .WithMany(x => x.Images)
            .HasForeignKey(x => x.CreatureId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}