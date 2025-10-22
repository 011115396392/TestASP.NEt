using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lab.Models
{
    public class BookConfiguration : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.ToTable("Book", "Library");
            builder.HasKey(b => b.Id);

            builder.Property(b => b.Title)
                   .HasMaxLength(200)
                   .IsRequired();

            builder.Property(b => b.ISBN)
                   .HasMaxLength(50);

            builder.Property(b => b.PublishYear);

            // NEW: PhotoPath
            builder.Property(b => b.PhotoPath)
                   .HasMaxLength(255)
                   .IsRequired(false);

            builder.HasOne(b => b.Author)
                   .WithMany(a => a.Books)
                   .HasForeignKey(b => b.AuthorId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(b => b.Category)
                   .WithMany(c => c.Books)
                   .HasForeignKey(b => b.CategoryId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(b => b.Loans)
                   .WithOne(l => l.Book)
                   .HasForeignKey(l => l.BookId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
