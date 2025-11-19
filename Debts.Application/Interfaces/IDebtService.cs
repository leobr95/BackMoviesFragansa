using Debts.Application.DTOs;
using Debts.Domain.Entities;
namespace Debts.Application.Interfaces;
public interface IDebtService
{
    System.Threading.Tasks.Task<(bool ok, long? id, string[] errors)> CreateAsync(DebtCreateDto dto, System.Threading.CancellationToken ct = default);
    System.Threading.Tasks.Task<DebtDto?> GetByIdAsync(long id, System.Threading.CancellationToken ct = default);
    System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<DebtDto>> GetByUserAsync(System.Guid userId, DebtStatus? status, System.Threading.CancellationToken ct = default);
    System.Threading.Tasks.Task<(bool ok, string[] errors)> UpdateAsync(long id, DebtUpdateDto dto, System.Threading.CancellationToken ct = default);
    System.Threading.Tasks.Task<bool> DeleteAsync(long id, System.Threading.CancellationToken ct = default);
    System.Threading.Tasks.Task<bool> MarkPaidAsync(long id, System.Threading.CancellationToken ct = default);
    System.Threading.Tasks.Task<DebtsSummaryDto> GetSummaryAsync(System.Guid userId, System.Threading.CancellationToken ct = default);
}
