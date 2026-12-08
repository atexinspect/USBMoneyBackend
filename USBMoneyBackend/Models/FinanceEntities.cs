using CommunityToolkit.Datasync.Server.EntityFrameworkCore;

namespace USBMoneyBackend.Models;

public enum TransactionKind { Credit, Debit, Transfer }
public enum TransactionClassification { Income, Expense }
public enum AccountType { Other, CurrentAccount, SavingsAccount, CreditCard, Cash }
public enum PaymentFrequency { Weekly, Fortnightly, Monthly, Quarterly, Yearly }

// The Datasync client omits default values when serializing, so these entities must not
// initialize properties to non-default values or omitted fields would be stored incorrectly.

public abstract class FinanceEntity : EntityTableData
{
    // Creation order assigned by the client; the app lists items in this order.
    public long SortOrder { get; set; }
}

public class Account : FinanceEntity
{
    public string Name { get; set; } = string.Empty;
    public decimal OpeningBalance { get; set; }
    public AccountType Type { get; set; }
}

public class Category : FinanceEntity
{
    public string Name { get; set; } = string.Empty;
}

public class FinanceTransaction : FinanceEntity
{
    public Guid AccountId { get; set; }
    public Guid? DestinationAccountId { get; set; }
    public TransactionKind Kind { get; set; }
    public decimal Amount { get; set; }
    public string Category { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public Guid? DirectDebitId { get; set; }
    public DateOnly? ScheduledDueDate { get; set; }
    public TransactionClassification? Classification { get; set; }
}

public class DirectDebit : FinanceEntity
{
    public Guid AccountId { get; set; }
    public string Payee { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Category { get; set; } = string.Empty;
    public PaymentFrequency Frequency { get; set; }
    public DateOnly FirstDueDate { get; set; }
    public int OccurrencesPosted { get; set; }
    public int Term { get; set; }
    public bool IsActive { get; set; }
    public TransactionKind Kind { get; set; }
    public Guid? DestinationAccountId { get; set; }
    public TransactionClassification? Classification { get; set; }
}

public class DeletedOccurrence : FinanceEntity
{
    public Guid DirectDebitId { get; set; }
    public DateOnly DueDate { get; set; }
}

public enum ReminderFrequency { Weekly, Fortnightly, Monthly, Quarterly, Yearly }

public class Reminder : FinanceEntity
{
    public DateOnly Date { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Comment { get; set; } = string.Empty;
    public ReminderFrequency Frequency { get; set; }
}

public class ClearedTransaction : FinanceEntity
{
    public Guid AccountId { get; set; }
    public Guid TransactionId { get; set; }
}
