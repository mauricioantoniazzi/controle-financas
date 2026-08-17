using ControleFinancas.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ControleFinancas.Infrastructure.Data.Mappings;

public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("Accounts");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(a => a.Type)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(a => a.IsActive)
            .IsRequired();

        builder.Property(a => a.CreatedAt)
            .IsRequired();

        builder.Property(a => a.UpdatedAt);

        builder.ComplexProperty(a => a.InitialBalance, money =>
        {
            money.Property(m => m.Amount)
                .HasColumnName("InitialBalance_Amount")
                .HasPrecision(18, 2)
                .IsRequired();

            money.Property(m => m.Currency)
                .HasColumnName("InitialBalance_Currency")
                .HasMaxLength(3)
                .IsRequired();
        });

        builder.ComplexProperty(a => a.CurrentBalance, money =>
        {
            money.Property(m => m.Amount)
                .HasColumnName("CurrentBalance_Amount")
                .HasPrecision(18, 2)
                .IsRequired();

            money.Property(m => m.Currency)
                .HasColumnName("CurrentBalance_Currency")
                .HasMaxLength(3)
                .IsRequired();
        });
    }
}
