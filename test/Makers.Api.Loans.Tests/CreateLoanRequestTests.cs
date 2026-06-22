using Makers.Api.Common.Errors;
using Makers.Api.Domain.Entities.Loans;
using Makers.Api.Loans.Application.UseCases.Loans.Commands;
using Makers.Api.Loans.Application.UseCases.Loans.Dtos;
using Makers.Api.Loans.Tests.TestDoubles;

namespace Makers.Api.Loans.Tests;

public class CreateLoanRequestTests
{
    [Fact]
    public async Task HandleAsync_CreatesPendingLoanAndInvalidatesUserCache_WhenUserIsActive()
    {
        var user = LoanTestData.CreateUser();
        var userRepository = new InMemoryUserRepository([user]);
        var loanRepository = new InMemoryLoanRepository();
        var cacheService = new TrackingLoanCacheService();
        var sut = new CreateLoanRequest(loanRepository, userRepository, cacheService);

        var result = await sut.HandleAsync(
            user.Id,
            new CreateLoanDto { Amount = 2500.75m, TermMonths = 18 },
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(LoanStatus.Pending, result.Value.Status);
        Assert.Equal(2500.75m, result.Value.Amount);
        Assert.Equal(18, result.Value.TermMonths);
        Assert.Equal(DateTimeKind.Unspecified, result.Value.RequestedAt.Kind);
        Assert.Contains(user.Id, cacheService.RemovedUserLoanIds);

        var savedLoan = await loanRepository.GetByID(result.Value.Id, CancellationToken.None);
        Assert.NotNull(savedLoan);
        Assert.Equal(DateTimeKind.Unspecified, savedLoan!.CreatedAt.Kind);
    }

    [Fact]
    public async Task HandleAsync_ReturnsForbidden_WhenUserIsInactive()
    {
        var user = LoanTestData.CreateUser(status: Domain.Entities.Authentication.UserStatus.Suspendido);
        var userRepository = new InMemoryUserRepository([user]);
        var loanRepository = new InMemoryLoanRepository();
        var cacheService = new TrackingLoanCacheService();
        var sut = new CreateLoanRequest(loanRepository, userRepository, cacheService);

        var result = await sut.HandleAsync(
            user.Id,
            new CreateLoanDto { Amount = 1000m, TermMonths = 6 },
            CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Forbidden, result.Error.Type);
        Assert.Equal("Loan.UserInactive", result.Error.Code);
    }
}
