using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using api.Models;

namespace EPcore.configuration;

public class CommentConfiguration : IEntityTypeConfiguration<Comment>
{
    public void Configure(EntityTypeBuilder<Comment> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Title).IsRequired().HasMaxLength(100);

        builder.Property(c => c.Content).IsRequired().HasMaxLength(500);

        builder.Property(c => c.CreatedOn).IsRequired();

        builder.Property(c => c.StockId).IsRequired(false);  // Nullable int

        // Relationship: Comment has ONE Stock
        builder.HasOne(c => c.Stock)
               .WithMany(s => s.Comments)
               .HasForeignKey(c => c.StockId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
