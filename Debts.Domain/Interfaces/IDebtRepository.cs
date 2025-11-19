using Debts.Domain.Entities;
namespace Debts.Domain.Interfaces;
public interface IDebtRepository
{
    System.Threading.Tasks.Task<long> CreateAsync(Debt debt, System.Threading.CancellationToken ct = default);
    System.Threading.Tasks.Task<Debt?> GetByIdAsync(long id, System.Threading.CancellationToken ct = default);
    System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<Debt>> GetByUserAsync(System.Guid userId, DebtStatus? status, System.Threading.CancellationToken ct = default);
    System.Threading.Tasks.Task<bool> UpdateAsync(Debt debt, System.Threading.CancellationToken ct = default);
    System.Threading.Tasks.Task<bool> DeleteAsync(long id, System.Threading.CancellationToken ct = default);
    System.Threading.Tasks.Task<decimal> GetTotalPaidAsync(System.Guid userId, System.Threading.CancellationToken ct = default);
    System.Threading.Tasks.Task<decimal> GetPendingBalanceAsync(System.Guid userId, System.Threading.CancellationToken ct = default);
}
