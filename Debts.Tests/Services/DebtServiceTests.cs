using System;
using System.Linq;
using System.Threading.Tasks;
using Debts.Application.DTOs;
using Debts.Application.Services;
using Debts.Domain.Entities;
using Debts.Domain.Interfaces;
using FluentAssertions;
using Moq;
using NUnit.Framework;

namespace Debts.Tests.Services;
[TestFixture]
public class DebtServiceTests
{
    [Test]
    public async Task Create_Should_Fail_When_Amount_Not_Positive()
    {
        var repo = new Mock<IDebtRepository>();
        var svc = new DebtService(repo.Object);
        var dto = new DebtCreateDto(Guid.NewGuid(), "Test", null, 0m, DateTime.UtcNow.AddDays(1));
        var (ok, id, errors) = await svc.CreateAsync(dto);
        ok.Should().BeFalse();
        errors.Any(e => e.Contains("positive", StringComparison.OrdinalIgnoreCase)).Should().BeTrue();
        id.Should().BeNull();
    }
    [Test]
    public async Task Update_Should_Fail_If_Paid()
    {
        var repo = new Mock<IDebtRepository>();
        var d = new Debt { DebtId = 10, UserId = Guid.NewGuid(), Title = "x", Amount = 10, DueDate = DateTime.UtcNow.AddDays(1), Status = DebtStatus.Paid };
        repo.Setup(r => r.GetByIdAsync(10, default)).ReturnsAsync(d);
        var svc = new DebtService(repo.Object);
        var (ok, errors) = await svc.UpdateAsync(10, new DebtUpdateDto("y", null, 15m, DateTime.UtcNow.AddDays(2)));
        ok.Should().BeFalse();
        errors.Any(e => e.Contains("cannot be modified", StringComparison.OrdinalIgnoreCase)).Should().BeTrue();
    }
    [Test]
    public async Task Summary_Should_Aggregate_From_Repository()
    {
        var repo = new Mock<IDebtRepository>();
        var user = Guid.NewGuid();
        repo.Setup(r => r.GetTotalPaidAsync(user, default)).ReturnsAsync(120m);
        repo.Setup(r => r.GetPendingBalanceAsync(user, default)).ReturnsAsync(80m);
        var svc = new DebtService(repo.Object);
        var s = await svc.GetSummaryAsync(user);
        s.TotalPaid.Should().Be(120m);
        s.PendingBalance.Should().Be(80m);
        s.UserId.Should().Be(user);
    }
}
