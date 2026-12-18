using BookTracker.Models.DbModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookTracker.Data.Configurations
{
    public class SettingsConfiguration : IEntityTypeConfiguration<Settings>
    {
        public void Configure(EntityTypeBuilder<Settings> builder)
        {
            builder.ToTable("Settings");

            builder.HasKey(s => s.SettingsId);

            // Properties
            builder.Property(s => s.SettingsId)
                .HasColumnName("S_id")
                .ValueGeneratedOnAdd();

            builder.Property(s => s.Rating)
                .HasColumnName("rating");

            builder.Property(s => s.Notes)
                .HasColumnName("notes");

            builder.Property(s => s.Mood)
                .HasColumnName("mood");

            builder.Property(s => s.Speed)
                .HasColumnName("speed");

            builder.Property(s => s.Ownership)
                .HasColumnName("own");

            builder.Property(s => s.Cost)
                .HasColumnName("cost");

            builder.Property(s => s.StartDate)
                .HasColumnName("startDate");

            builder.Property(s => s.EndDate)
                .HasColumnName("endDate");

            builder.Property(s => s.LikeTags)
                .HasColumnName("likes");

            builder.Property(s => s.DislikeTags)
                .HasColumnName("dislikes");

            builder.Property(s => s.Status)
                .HasColumnName("status");

            builder.Property(s => s.ShareTagData)
                .HasColumnName("share_tag_data");

            builder.Property(s => s.AllowRecommendations)
                .HasColumnName("allow_recommendations");

            builder.Property(s => s.AppUserId)
                .HasColumnName("U_id");

            // Relationships
            builder.HasOne(s => s.AppUser)
                    .WithOne(au => au.Settings)
                    .HasForeignKey<Settings>(s => s.AppUserId)
                    .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            builder.HasIndex(s => s.AppUserId)
                .IsUnique().HasDatabaseName("IX_Settings_U_Id");
        }
    }
}
