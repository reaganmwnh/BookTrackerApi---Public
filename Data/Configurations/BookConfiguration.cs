using BookTracker.Models.DbModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookTracker.Data.Configurations
{
    public class BookConfiguration : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.ToTable("Books");

            builder.HasKey(b => b.BookId);

            // Properties
            builder.Property(b => b.BookId)
               .HasColumnName("B_id")
               .ValueGeneratedOnAdd();

            builder.Property(b => b.Isbn)
                .HasColumnName("isbn")
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(b => b.Title)
                .HasColumnName("title")
                .HasMaxLength(500);

            builder.Property(b => b.Author)
                .HasColumnName("author")
                .HasMaxLength(300);

            builder.Property(b => b.Description)
                .HasColumnName("description");

            builder.Property(b => b.CoverImageUrl)
                .HasColumnName("cover_image_url");

            builder.Property(b => b.PublishDate)
                .HasColumnName("publish_date");

            builder.Property(b => b.PageCount)
                .HasColumnName("page_size");

            builder.Property(b => b.Publisher)
                .HasColumnName("publisher")
                .HasMaxLength(100);

            builder.Property(b => b.CreatedAt)
               .HasColumnName("created_at");

            builder.Property(b => b.UpdatedAt)
               .HasColumnName("updated_at");

            // Indexes
            builder.HasIndex(b => b.Isbn).IsUnique().HasDatabaseName("IX_Books_isbn");
        }
    }
}