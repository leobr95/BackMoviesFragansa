using Debts.Api.Contracts;
using Debts.Application.DTOs;
using Debts.Domain.Entities;
using Swashbuckle.AspNetCore.Filters;

namespace Debts.Api.Swagger.Examples;

public class DebtDtoExample : IExamplesProvider<DebtDto>
{
    public DebtDto GetExamples() => new(
        Id: 123,
        UserId: Guid.Parse("7e61b9fa-26a2-4b07-9f05-9783b6b6f1e3"),
        Title: "Credit Card",
        Description: "May statement",
        Amount: 250.00m,
        DueDate: DateTime.UtcNow.Date.AddDays(28),
        Status: DebtStatus.Pending
    );
}

public class DebtListExample : IExamplesProvider<IReadOnlyList<DebtDto>>
{
    public IReadOnlyList<DebtDto> GetExamples() => new[]
    {
        new DebtDtoExample().GetExamples(),
        new(
            Id: 124,
            UserId: Guid.Parse("7e61b9fa-26a2-4b07-9f05-9783b6b6f1e3"),
            Title: "Loan payment",
            Description: "Car loan",
            Amount: 500.00m,
            DueDate: DateTime.UtcNow.Date.AddDays(15),
            Status: DebtStatus.Paid
        )
    };
}

public class DebtCreateExample : IExamplesProvider<DebtCreateDto>
{
    public DebtCreateDto GetExamples() => new(
        UserId: Guid.Parse("7e61b9fa-26a2-4b07-9f05-9783b6b6f1e3"),
        Title: "Utility bill",
        Description: "Electricity - August",
        Amount: 120.99m,
        DueDate: DateTime.UtcNow.Date.AddDays(10)
    );
}

public class DebtUpdateExample : IExamplesProvider<DebtUpdateDto>
{
    public DebtUpdateDto GetExamples() => new(
        Title: "Utility bill - Updated",
        Description: "Electricity - September",
        Amount: 135.50m,
        DueDate: DateTime.UtcNow.Date.AddDays(30)
    );
}

public class DebtsSummaryExample : IExamplesProvider<DebtsSummaryDto>
{
    public DebtsSummaryDto GetExamples() => new(
        UserId: Guid.Parse("7e61b9fa-26a2-4b07-9f05-9783b6b6f1e3"),
        TotalPaid: 1200.00m,
        PendingBalance: 800.00m
    );
}

public class ErrorResponseExample : IExamplesProvider<ErrorResponse>
{
    public ErrorResponse GetExamples() => new(new[] { "Title is required.", "Amount must be positive." });
}

public class NotFoundMessageExample : IExamplesProvider<MessageResponse>
{
    public MessageResponse GetExamples() => new("Debt not found.");
}
