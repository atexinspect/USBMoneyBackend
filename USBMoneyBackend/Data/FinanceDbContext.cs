using Microsoft.EntityFrameworkCore;
using USBMoneyBackend.Models;

namespace USBMoneyBackend.Data;

public class FinanceDbContext(DbContextOptions<FinanceDbContext> options) : DbContext(options)
{
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<FinanceTransaction> Transactions => Set<FinanceTransaction>();
    public DbSet<DirectDebit> DirectDebits => Set<DirectDebit>();
    public DbSet<DeletedOccurrence> DeletedOccurrences => Set<DeletedOccurrence>();
    public DbSet<ClearedTransaction> ClearedTransactions => Set<ClearedTransaction>();
    public DbSet<Reminder> Reminders => Set<Reminder>();

    // Each table has an AFTER INSERT, UPDATE trigger (created in the InitialCreate migration)
    // that maintains UpdatedAt, which the Datasync service uses for incremental sync.
    public static string UpdatedAtTriggerName(string tableName) => $"{tableName}_datasync";

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Account>(entity =>
        {
            entity.ToTable(nameof(Accounts), table => table.HasTrigger(UpdatedAtTriggerName(nameof(Accounts))));
            entity.Property(item => item.Name).HasMaxLength(200);
            entity.Property(item => item.OpeningBalance).HasPrecision(18, 2);
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable(nameof(Categories), table => table.HasTrigger(UpdatedAtTriggerName(nameof(Categories))));
            entity.Property(item => item.Name).HasMaxLength(200);
        });

        modelBuilder.Entity<FinanceTransaction>(entity =>
        {
            entity.ToTable(nameof(Transactions), table => table.HasTrigger(UpdatedAtTriggerName(nameof(Transactions))));
            entity.Property(item => item.Amount).HasPrecision(18, 2);
            entity.Property(item => item.Category).HasMaxLength(200);
        });

        modelBuilder.Entity<DirectDebit>(entity =>
        {
            entity.ToTable(nameof(DirectDebits), table => table.HasTrigger(UpdatedAtTriggerName(nameof(DirectDebits))));
            entity.Property(item => item.Amount).HasPrecision(18, 2);
            entity.Property(item => item.Category).HasMaxLength(200);
            entity.Property(item => item.Term).HasDefaultValue(0);
        });

        modelBuilder.Entity<DeletedOccurrence>(entity =>
            entity.ToTable(nameof(DeletedOccurrences), table => table.HasTrigger(UpdatedAtTriggerName(nameof(DeletedOccurrences)))));

        modelBuilder.Entity<ClearedTransaction>(entity =>
            entity.ToTable(nameof(ClearedTransactions), table => table.HasTrigger(UpdatedAtTriggerName(nameof(ClearedTransactions)))));

        modelBuilder.Entity<Reminder>(entity =>
        {
            entity.ToTable(nameof(Reminders), table => table.HasTrigger(UpdatedAtTriggerName(nameof(Reminders))));
            entity.Property(item => item.Description).HasMaxLength(200);
            entity.Property(item => item.Comment).HasMaxLength(2000);
        });
    }
}
