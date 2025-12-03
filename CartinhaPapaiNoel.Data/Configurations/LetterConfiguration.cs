using CartinhaPapaiNoel.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CartinhaPapaiNoel.Data.Configurations;

public class LetterConfiguration : IEntityTypeConfiguration<Letter>
{
    public void Configure(EntityTypeBuilder<Letter> builder)
    {
        builder.ToTable("Letters");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedOnAdd();

        builder.Property(x => x.ChildName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(x => x.ChildAge)
            .IsRequired();

        builder.Property(x => x.LetterText)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(x => x.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETDATE()");

        // Configuração para Address como propriedade do valor
        builder.OwnsOne(x => x.Address, address =>
        {
            address.Property(a => a.Street)
                .IsRequired()
                .HasMaxLength(200)
                .HasColumnName("Street");

            address.Property(a => a.Number)
                .IsRequired()
                .HasMaxLength(20)
                .HasColumnName("Number");

            address.Property(a => a.Neighborhood)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnName("Neighborhood");

            address.Property(a => a.City)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnName("City");

            address.Property(a => a.State)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnName("State");

            address.Property(a => a.ZipCode)
                .IsRequired()
                .HasMaxLength(10)
                .HasColumnName("ZipCode");
        });
    }
}