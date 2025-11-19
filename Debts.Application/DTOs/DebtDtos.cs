using Debts.Domain.Entities;
namespace Debts.Application.DTOs;
public record DebtDto(long Id, System.Guid UserId, string Title, string? Description, decimal Amount, System.DateTime DueDate, DebtStatus Status);
public record DebtCreateDto(System.Guid UserId, string Title, string? Description, decimal Amount, System.DateTime DueDate);
public record DebtUpdateDto(string Title, string? Description, decimal Amount, System.DateTime DueDate);
public record DebtsSummaryDto(System.Guid UserId, decimal TotalPaid, decimal PendingBalance);
