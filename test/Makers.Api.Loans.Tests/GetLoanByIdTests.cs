using Makers.Api.Common.Errors;
using Makers.Api.Loans.Application.UseCases.Loans.Dtos;
using Makers.Api.Loans.Application.UseCases.Loans.Queries;
using Makers.Api.Loans.Tests.TestDoubles;

namespace Makers.Api.Loans.Tests;

public class GetLoanByIdTests
{
    [Fact]
    public async Task HandleAsync_ReturnsForbidden_WhenLoanBelongsToAnotherUserWithoutReviewPermission()
    {
        var ownerId = Guid.NewGuid();
        var requesterId = Guid.NewGuid();
        var loan = LoanTestData.CreateLoan(userId: ownerId);
        var loanRepository = new InMemoryLoanRepository([loan]);
        var cacheService = new TrackingLoanCacheService();
        var sut = new GetLoanById(loanRepository, cacheService);

        var result = await sut.HandleAsync(loan.Id, requesterId, canReviewLoans: false, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Forbidden, result.Error.Type);
        Assert.Equal("Loan.Forbidden", result.Error.Code);
    }

    [Fact]
    public async Task HandleAsync_ReturnsCachedLoan_WhenAvailableForOwner()
    {
        var ownerId = Guid.NewGuid();
        var loan = LoanTestData.CreateLoan(userId: ownerId);
        var loanRepository = new InMemoryLoanRepository([loan]);
        var cacheService = new TrackingLoanCacheService();
        cacheService.SetLoan(new LoanDto
        {
            Id = loan.Id,
            UserId = ownerId,
            Amount = loan.Amount,
            TermMonths = loan.TermMonths,
            Status = loan.Status,
            RequestedAt = loan.CreatedAt
        });

        var sut = new GetLoanById(loanRepository, cacheService);

        var result = await sut.HandleAsync(loan.Id, ownerId, canReviewLoans: false, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(loan.Id, result.Value.Id);
        Assert.Equal(ownerId, result.Value.UserId);
    }
}
