using BookTracker.Models.DbModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookTracker.Data.Configurations
{
    public class ReviewConfiguration : IEntityTypeConfiguration<Review>
    {
        public void Configure(EntityTypeBuilder<Review> builder)
        {
            builder.ToTable("Reviews");

            builder.HasKey(r => r.ReviewId);

            // Properties
            builder.Property(r => r.ReviewId)
                .HasColumnName("R_id")
                .ValueGeneratedOnAdd();

            builder.Property(r => r.AppUserId)
                .HasColumnName("U_id")
                .IsRequired();

            builder.Property(r => r.BookId)
                .HasColumnName("B_id");

            builder.Property(r => r.Rating)
                .HasColumnName("rating");

            builder.Property(r => r.Notes)
                .HasColumnName("notes");

            builder.Property(r => r.Mood)
                .HasColumnName("mood");

            builder.Property(r => r.Speed)
                .HasColumnName("speed");

            builder.Property(r => r.Ownership)
                .HasColumnName("ownership");

            builder.Property(r => r.Cost)
                .HasColumnName("cost")
                .HasPrecision(10, 2);

            builder.Property(r => r.StartDate)
                .HasColumnName("start_date");

            builder.Property(r => r.EndDate)
                .HasColumnName("end_date");

            builder.Property(r => r.Status)
                .HasColumnName("status");

            builder.Property(r => r.IsPublic)
                .HasColumnName("is_public");

            builder.Property(r => r.CreatedAt)
                .HasColumnName("created_at");

            builder.Property(r => r.UpdatedAt)
                .HasColumnName("updated_at");

            // Relationships
            builder.HasOne(r => r.AppUser)
                .WithMany(au => au.Reviews)
                .HasForeignKey(r => r.AppUserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(r => r.Book)
                .WithMany(b => b.Reviews)
                .HasForeignKey(r => r.BookId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.HasIndex(r => new { r.AppUserId, r.BookId }).HasDatabaseName("IX_Reviews_U_id_B_id");
        }
    }
}
