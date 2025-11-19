using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Debts.Domain.Entities;
using Debts.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace Debts.Infrastructure.EF.Repositories;
public class EfDebtRepository(DebtsDbContext db) : IDebtRepository
{
    public async Task<long> CreateAsync(Debt debt, CancellationToken ct = default)
    {
        db.Debts.Add(debt);
        await db.SaveChangesAsync(ct);
        return debt.DebtId;
    }
    public Task<Debt?> GetByIdAsync(long id, CancellationToken ct = default)
        => db.Debts.AsNoTracking().FirstOrDefaultAsync(x => x.DebtId == id, ct);
    public async Task<System.Collections.Generic.IReadOnlyList<Debt>> GetByUserAsync(System.Guid userId, DebtStatus? status, CancellationToken ct = default)
    {
        var q = db.Debts.AsNoTracking().Where(x => x.UserId == userId);
        if (status.HasValue) q = q.Where(x => x.Status == status.Value);
        return await q.OrderByDescending(x => x.UpdatedAt).ToListAsync(ct);
    }
    public async Task<bool> UpdateAsync(Debt debt, CancellationToken ct = default)
    {
        db.Debts.Update(debt);
        return await db.SaveChangesAsync(ct) > 0;
    }
    public async Task<bool> DeleteAsync(long id, CancellationToken ct = default)
    {
        var row = await db.Debts.FirstOrDefaultAsync(x => x.DebtId == id, ct);
        if (row is null) return false;
        db.Debts.Remove(row);
        return await db.SaveChangesAsync(ct) > 0;
    }
    public async Task<decimal> GetTotalPaidAsync(System.Guid userId, CancellationToken ct = default)
        => await db.Debts.AsNoTracking().Where(x => x.UserId == userId && x.Status == DebtStatus.Paid).SumAsync(x => (decimal?)x.Amount, ct) ?? 0m;
    public async Task<decimal> GetPendingBalanceAsync(System.Guid userId, CancellationToken ct = default)
        => await db.Debts.AsNoTracking().Where(x => x.UserId == userId && x.Status == DebtStatus.Pending).SumAsync(x => (decimal?)x.Amount, ct) ?? 0m;
}
