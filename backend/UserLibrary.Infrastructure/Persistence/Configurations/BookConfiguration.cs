using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UserLibrary.Domain.Entities;

namespace UserLibrary.Infrastructure.Persistence.Configurations
{
    public class BookConfiguration : IEntityTypeConfiguration<Book>
    {
        public const int EnumMaxLength = 30;

        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.ToTable("books");

            builder.HasKey(book => book.Id);

            builder.Property(book => book.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            builder.Property(book => book.Title)
                .HasColumnName("title")
                .HasMaxLength(Book.TitleMaxLength)
                .IsRequired();

            builder.Property(book => book.Author)
                .HasColumnName("author")
                .HasMaxLength(Book.AuthorMaxLength)
                .IsRequired();

            builder.Property(book => book.Genre)
                .HasColumnName("genre")
                .HasConversion<string>()
                .HasMaxLength(EnumMaxLength)
                .IsRequired();

            builder.Property(book => book.Status)
                .HasColumnName("status")
                .HasConversion<string>()
                .HasMaxLength(EnumMaxLength)
                .IsRequired();

            builder.Property(book => book.UserId)
                .HasColumnName("user_id")
                .IsRequired();

            builder.HasIndex(book => book.UserId);

            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(book => book.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
