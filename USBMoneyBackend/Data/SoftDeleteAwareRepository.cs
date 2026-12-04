using CommunityToolkit.Datasync.Server.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace USBMoneyBackend.Data;

/// <summary>
/// Clients use stable IDs, so a record can legitimately be re-created after it was soft-deleted
/// (for example when a backup is restored). The default repository rejects that with 409 Conflict;
/// this repository revives the soft-deleted row instead.
/// </summary>
public sealed class SoftDeleteAwareRepository<TEntity>(DbContext context) : EntityTableRepository<TEntity>(context)
    where TEntity : EntityTableData
{
    public override async ValueTask CreateAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        if (!string.IsNullOrEmpty(entity.Id)
            && await DataSet.AsNoTracking().AnyAsync(item => item.Id == entity.Id && item.Deleted, cancellationToken))
        {
            entity.Deleted = false;
            await ReplaceAsync(entity, version: null, cancellationToken);
            var stored = await GetEntityAsync(entity.Id, cancellationToken);
            entity.UpdatedAt = stored.UpdatedAt;
            entity.Version = stored.Version;
            return;
        }

        await base.CreateAsync(entity, cancellationToken);
    }
}
