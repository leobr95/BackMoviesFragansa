namespace Debts.Domain.Entities;
public enum DebtStatus { Pending = 0, Paid = 1 }
public class Debt
{
    public long DebtId { get; set; }
    public System.Guid UserId { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public decimal Amount { get; set; }
    public System.DateTime DueDate { get; set; }
    public DebtStatus Status { get; set; } = DebtStatus.Pending;
    public System.DateTime CreatedAt { get; set; } = System.DateTime.UtcNow;
    public System.DateTime UpdatedAt { get; set; } = System.DateTime.UtcNow;
    public void MarkPaid(){ if (Status != DebtStatus.Paid){ Status = DebtStatus.Paid; UpdatedAt = System.DateTime.UtcNow; } }
}
