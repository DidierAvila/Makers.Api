using Makers.Api.Common.Errors;
using Makers.Api.Domain.Entities.Loans;
using Makers.Api.Loans.Application.UseCases.Loans.Commands;
using Makers.Api.Loans.Tests.TestDoubles;

namespace Makers.Api.Loans.Tests;

public class ReviewLoanTests
{
    [Fact]
    public async Task ApproveLoan_ApprovesPendingLoanAndInvalidatesCaches()
    {
        var loan = LoanTestData.CreateLoan();
        var loanRepository = new InMemoryLoanRepository([loan]);
        var cacheService = new TrackingLoanCacheService();
        var sut = new ApproveLoan(loanRepository, cacheService);
        var reviewerId = Guid.NewGuid();

        var result = await sut.HandleAsync(loan.Id, reviewerId, "Aprobado", CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(LoanStatus.Approved, result.Value.Status);
        Assert.Equal(reviewerId, result.Value.ReviewedByUserId);
        Assert.Equal(DateTimeKind.Unspecified, result.Value.ReviewedAt!.Value.Kind);
        Assert.Contains(loan.Id, cacheService.RemovedLoanIds);
        Assert.Contains(loan.UserId, cacheService.RemovedUserLoanIds);

        var updatedLoan = await loanRepository.GetByID(loan.Id, CancellationToken.None);
        Assert.NotNull(updatedLoan);
        Assert.Equal(LoanStatus.Approved, updatedLoan!.Status);
        Assert.Equal(DateTimeKind.Unspecified, updatedLoan.ReviewedAt!.Value.Kind);
        Assert.Equal(DateTimeKind.Unspecified, updatedLoan.UpdatedAt!.Value.Kind);
    }

    [Fact]
    public async Task RejectLoan_ReturnsValidation_WhenCommentIsMissing()
    {
        var loan = LoanTestData.CreateLoan();
        var loanRepository = new InMemoryLoanRepository([loan]);
        var cacheService = new TrackingLoanCacheService();
        var sut = new RejectLoan(loanRepository, cacheService);

        var result = await sut.HandleAsync(loan.Id, Guid.NewGuid(), "   ", CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Validation, result.Error.Type);
        Assert.Equal("Loan.RejectionCommentRequired", result.Error.Code);
    }
}
