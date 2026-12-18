using BookTracker.Models.DbModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookTracker.Data.Configurations
{
    public class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
    {
        public void Configure(EntityTypeBuilder<AppUser> builder)
        {
            builder.ToTable("Users");

            builder.HasKey(au => au.AppUserId);

            // Properties
            builder.Property(au => au.AppUserId)
                .HasColumnName("U_id")
                .ValueGeneratedOnAdd();

            builder.Property(au => au.Username)
                .HasColumnName("username")
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(au => au.IdentityId)
                .HasColumnName("identity_id")
                .HasMaxLength(450)
                .IsRequired();


            // Indexes
            builder.HasIndex(au => au.Username).IsUnique().HasDatabaseName("UQ_Users_username");
            builder.HasIndex(au => au.IdentityId).IsUnique().HasDatabaseName("UQ_Users_identity_id");
        }
    }
}