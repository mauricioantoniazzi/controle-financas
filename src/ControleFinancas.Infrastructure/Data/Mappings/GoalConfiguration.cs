using ControleFinancas.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ControleFinancas.Infrastructure.Data.Mappings;

public class GoalConfiguration : IEntityTypeConfiguration<Goal>
{
    public void Configure(EntityTypeBuilder<Goal> builder)
    {
        builder.ToTable("Goals");

        builder.HasKey(g => g.Id);

        builder.Property(g => g.Title)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(g => g.TargetDate)
            .IsRequired();

        builder.Property(g => g.IsCompleted)
            .IsRequired();

        builder.Property(g => g.Description)
            .HasMaxLength(500);

        builder.Property(g => g.CreatedAt)
            .IsRequired();

        builder.Property(g => g.UpdatedAt);

        builder.ComplexProperty(g => g.TargetAmount, money =>
        {
            money.Property(m => m.Amount)
                .HasColumnName("TargetAmount_Amount")
                .HasPrecision(18, 2)
                .IsRequired();

            money.Property(m => m.Currency)
                .HasColumnName("TargetAmount_Currency")
                .HasMaxLength(3)
                .IsRequired();
        });

        builder.ComplexProperty(g => g.CurrentAmount, money =>
        {
            money.Property(m => m.Amount)
                .HasColumnName("CurrentAmount_Amount")
                .HasPrecision(18, 2)
                .IsRequired();

            money.Property(m => m.Currency)
                .HasColumnName("CurrentAmount_Currency")
                .HasMaxLength(3)
                .IsRequired();
        });

        builder.HasIndex(g => g.TargetDate);
        builder.HasIndex(g => g.IsCompleted);
    }
}
