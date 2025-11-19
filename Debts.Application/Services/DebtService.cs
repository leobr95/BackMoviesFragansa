using System.Linq;
using Debts.Application.DTOs;
using Debts.Application.Interfaces;
using Debts.Domain.Entities;
using Debts.Domain.Interfaces;
namespace Debts.Application.Services;
public class DebtService(IDebtRepository repo) : IDebtService
{
    public async System.Threading.Tasks.Task<(bool ok, long? id, string[] errors)> CreateAsync(DebtCreateDto dto, System.Threading.CancellationToken ct = default)
    {
        var errors = Validate(dto.Title, dto.Amount);
        if (errors.Count > 0) return (false, null, errors.ToArray());
        var entity = new Debt{ UserId = dto.UserId, Title = dto.Title.Trim(), Description = dto.Description?.Trim(), Amount = dto.Amount, DueDate = dto.DueDate.ToUniversalTime() };
        var id = await repo.CreateAsync(entity, ct);
        return (true, id, System.Array.Empty<string>());
    }
    public async System.Threading.Tasks.Task<DebtDto?> GetByIdAsync(long id, System.Threading.CancellationToken ct = default)
        => (await repo.GetByIdAsync(id, ct)) is { } d ? Map(d) : null;
    public async System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<DebtDto>> GetByUserAsync(System.Guid userId, DebtStatus? status, System.Threading.CancellationToken ct = default)
        => (await repo.GetByUserAsync(userId, status, ct)).Select(Map).ToList();
    public async System.Threading.Tasks.Task<(bool ok, string[] errors)> UpdateAsync(long id, DebtUpdateDto dto, System.Threading.CancellationToken ct = default)
    {
        var found = await repo.GetByIdAsync(id, ct);
        if (found is null) return (false, new[] { "Debt not found." });
        if (found.Status == DebtStatus.Paid) return (false, new[] { "A paid debt cannot be modified." });
        var errors = Validate(dto.Title, dto.Amount);
        if (errors.Count > 0) return (false, errors.ToArray());
        found.Title = dto.Title.Trim(); found.Description = dto.Description?.Trim(); found.Amount = dto.Amount; found.DueDate = dto.DueDate.ToUniversalTime(); found.UpdatedAt = System.DateTime.UtcNow;
        var ok = await repo.UpdateAsync(found, ct);
        return (ok, ok ? System.Array.Empty<string>() : new[] { "Update failed." });
    }
    public async System.Threading.Tasks.Task<bool> DeleteAsync(long id, System.Threading.CancellationToken ct = default)
        => await repo.DeleteAsync(id, ct);
    public async System.Threading.Tasks.Task<bool> MarkPaidAsync(long id, System.Threading.CancellationToken ct = default)
    {
        var d = await repo.GetByIdAsync(id, ct);
        if (d is null) return false;
        if (d.Status == DebtStatus.Paid) return true;
        d.MarkPaid();
        return await repo.UpdateAsync(d, ct);
    }
    public async System.Threading.Tasks.Task<DebtsSummaryDto> GetSummaryAsync(System.Guid userId, System.Threading.CancellationToken ct = default)
    {
        var totalPaid = await repo.GetTotalPaidAsync(userId, ct);
        var pending = await repo.GetPendingBalanceAsync(userId, ct);
        return new DebtsSummaryDto(userId, totalPaid, pending);
    }
    private static System.Collections.Generic.List<string> Validate(string title, decimal amount)
    {
        var errs = new System.Collections.Generic.List<string>();
        if (string.IsNullOrWhiteSpace(title)) errs.Add("Title is required.");
        if (amount <= 0) errs.Add("Amount must be positive.");
        return errs;
    }
    private static DebtDto Map(Debt d) => new(d.DebtId, d.UserId, d.Title, d.Description, d.Amount, d.DueDate, d.Status);
}
