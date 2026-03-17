using Domain.Codes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configuration;

public class CodeConfiguration : IEntityTypeConfiguration<Code>
{
    public void Configure(EntityTypeBuilder<Code> builder)
    {
        builder.ToTable("Codes");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id).ValueGeneratedOnAdd();

        builder.Property(c => c.Name).HasMaxLength(255);

        builder.Property(c => c.Description).HasMaxLength(255);

        builder.HasOne(c => c.Enterprise).WithMany(e => e.Codes).HasForeignKey(c => c.OwnerId);

        builder.HasData(
            new Code(1, "Codigo 1", "Codigo inicial")
            {
                Id = 1
            });
    }
}