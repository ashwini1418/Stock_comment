using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using api.Models;


namespace EPcore.configuration;

public class StockConfiguration : IEntityTypeConfiguration<Stock>
{
    public void Configure(EntityTypeBuilder<Stock> builder)
    {
        builder.HasKey(s => s.Id);
        builder.Property(s => s.symbol).IsRequired().HasMaxLength(10);
        builder.Property(s => s.CompanyName).IsRequired().HasMaxLength(100);
        builder.Property(s => s.Purchase).HasColumnType("decimal(18,2)");
        builder.Property(s => s.LastDiv).HasColumnType("decimal(18,2)");
        builder.Property(s => s.Indrustry).HasMaxLength(50);
        builder.HasMany(s => s.Comments)
               .WithOne(c => c.Stock)
               .HasForeignKey(c => c.StockId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}