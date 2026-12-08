using CommunityToolkit.Datasync.Server;
using CommunityToolkit.Datasync.Server.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using USBMoneyBackend.Data;
using USBMoneyBackend.Models;

namespace USBMoneyBackend.Controllers;

// Soft delete is required so that deletions reach other devices during incremental pulls.
public abstract class FinanceTableController<TEntity> : TableController<TEntity> where TEntity : EntityTableData
{
    protected FinanceTableController(FinanceDbContext context, ILogger logger)
        : base(new SoftDeleteAwareRepository<TEntity>(context))
    {
        Logger = logger;
        Options = new TableControllerOptions { EnableSoftDelete = true, MaxTop = 1000, PageSize = 500 };
    }
}

[Route("tables/accounts")]
public sealed class AccountsController(FinanceDbContext context, ILogger<AccountsController> logger)
    : FinanceTableController<Account>(context, logger);

[Route("tables/categories")]
public sealed class CategoriesController(FinanceDbContext context, ILogger<CategoriesController> logger)
    : FinanceTableController<Category>(context, logger);

[Route("tables/transactions")]
public sealed class TransactionsController(FinanceDbContext context, ILogger<TransactionsController> logger)
    : FinanceTableController<FinanceTransaction>(context, logger);

[Route("tables/directdebits")]
public sealed class DirectDebitsController(FinanceDbContext context, ILogger<DirectDebitsController> logger)
    : FinanceTableController<DirectDebit>(context, logger);

[Route("tables/deletedoccurrences")]
public sealed class DeletedOccurrencesController(FinanceDbContext context, ILogger<DeletedOccurrencesController> logger)
    : FinanceTableController<DeletedOccurrence>(context, logger);

[Route("tables/clearedtransactions")]
public sealed class ClearedTransactionsController(FinanceDbContext context, ILogger<ClearedTransactionsController> logger)
    : FinanceTableController<ClearedTransaction>(context, logger);

[Route("tables/reminders")]
public sealed class RemindersController(FinanceDbContext context, ILogger<RemindersController> logger)
    : FinanceTableController<Reminder>(context, logger);
