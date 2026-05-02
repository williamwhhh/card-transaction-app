using CardApi.Application.Abstractions;
using CardApi.Domain.Entities;
using CardApi.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace CardApi.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<Card> Cards => Set<Card>();

    public DbSet<PurchaseTransaction> PurchaseTransactions => Set<PurchaseTransaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Card>(builder =>
        {
            builder.HasKey(card => card.Id);
            builder.OwnsOne(card => card.CreditLimit, moneyBuilder =>
            {
                moneyBuilder.Property(money => money.Amount)
                    .HasColumnName("CreditLimitAmount")
                    .HasPrecision(18, 2);
                moneyBuilder.Property(money => money.CurrencyCode)
                    .HasColumnName("CreditLimitCurrencyCode")
                    .HasMaxLength(3)
                    .IsRequired();
            });
            builder.HasMany(card => card.Transactions)
                .WithOne(transaction => transaction.Card)
                .HasForeignKey(transaction => transaction.CardId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<PurchaseTransaction>(builder =>
        {
            builder.HasKey(transaction => transaction.Id);
            builder.Property(transaction => transaction.Description).HasMaxLength(200).IsRequired();
            builder.OwnsOne(transaction => transaction.Amount, moneyBuilder =>
            {
                moneyBuilder.Property(money => money.Amount)
                    .HasColumnName("Amount")
                    .HasPrecision(18, 2);
                moneyBuilder.Property(money => money.CurrencyCode)
                    .HasColumnName("CurrencyCode")
                    .HasMaxLength(3)
                    .IsRequired();
            });
            builder.HasIndex(transaction => transaction.CardId);
        });
    }
}
