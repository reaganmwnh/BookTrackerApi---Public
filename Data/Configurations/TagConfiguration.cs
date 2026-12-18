using BookTracker.Models.DbModels;
using BookTracker.Services.Internal;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookTracker.Data.Configurations
{
    public class TagConfiguration : IEntityTypeConfiguration<Tag>
    {
        public void Configure(EntityTypeBuilder<Tag> builder)
        {
            builder.ToTable("Tags");

            builder.HasKey(t => t.TagId);

            // Properties
            builder.Property(t => t.TagId)
                .HasColumnName("T_id");

            builder.Property(t => t.Name)
                .IsRequired()
                .HasColumnName("tag_name")
                .HasMaxLength(TagNames.MaxTagLength);

            // Indexes
            builder.HasIndex(t => t.Name).IsUnique().HasDatabaseName("UQ_Tag");
        }
    }
}
