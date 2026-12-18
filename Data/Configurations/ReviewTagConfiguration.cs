using BookTracker.Models.DbModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookTracker.Data.Configurations
{
    public class ReviewTagConfiguration : IEntityTypeConfiguration<ReviewTag>
    {
        public void Configure(EntityTypeBuilder<ReviewTag> builder)
        {
            builder.ToTable("ReviewTags");

            builder.HasKey(rt => new { rt.ReviewId, rt.TagId });

            // Properties
            builder.Property(rt => rt.ReviewId)
                .HasColumnName("R_id");

            builder.Property(rt => rt.TagId)
                .HasColumnName("T_id");

            builder.Property(rt => rt.LikeFlag)
                .HasColumnName("likeFlag");

            // Relationships
            builder.HasOne(rt => rt.Review)
                .WithMany(r => r.ReviewTags)
                .HasForeignKey(rt => rt.ReviewId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(rt => rt.Tag)
                .WithMany(t => t.ReviewTags)
                .HasForeignKey(rt => rt.TagId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.HasIndex(rt => rt.TagId).HasDatabaseName("IX_ReviewTags_tag");

        }

    }
}
