using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UserLibrary.Domain.Entities;

namespace UserLibrary.Infrastructure.Persistence.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public const int PasswordHashMaxLength = 255;

        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("users");

            builder.HasKey(user => user.Id);

            builder.Property(user => user.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            builder.Property(user => user.Name)
                .HasColumnName("name")
                .HasMaxLength(User.NameMaxLength)
                .IsRequired();

            builder.Property(user => user.Email)
                .HasColumnName("email")
                .HasMaxLength(User.EmailMaxLength)
                .IsRequired();

            builder.Property(user => user.PasswordHash)
                .HasColumnName("password_hash")
                .HasMaxLength(PasswordHashMaxLength)
                .IsRequired();

            builder.HasIndex(user => user.Email).IsUnique();
        }
    }
}
