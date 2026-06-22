using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Makers.Api.Common.Controllers;
using Makers.Api.Common.PermissionAttribute;
using Makers.Api.Common.Utils;
using Makers.Api.Loans.Application.UseCases.Loans.Commands;
using Makers.Api.Loans.Application.UseCases.Loans.Dtos;
using Makers.Api.Loans.Application.UseCases.Loans.Queries;

namespace Makers.Api.Loans.Controllers;

[Route("Api/[controller]")]
[Authorize]
public class LoansController(
    CreateLoanRequest createLoanRequest,
    GetMyLoans getMyLoans,
    GetLoanById getLoanById,
    GetAllLoans getAllLoans,
    ApproveLoan approveLoan,
    RejectLoan rejectLoan) : ApiControllerBase
{
    private readonly CreateLoanRequest _createLoanRequest = createLoanRequest;
    private readonly GetMyLoans _getMyLoans = getMyLoans;
    private readonly GetLoanById _getLoanById = getLoanById;
    private readonly GetAllLoans _getAllLoans = getAllLoans;
    private readonly ApproveLoan _approveLoan = approveLoan;
    private readonly RejectLoan _rejectLoan = rejectLoan;

    [HttpPost]
    [RequirePermission("loans.create")]
    public async Task<IActionResult> Create([FromBody] CreateLoanDto request, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == Guid.Empty)
            return HandleError(Common.Errors.Error.Unauthorized("Loan.InvalidToken", "No fue posible identificar al usuario autenticado."));

        var result = await _createLoanRequest.HandleAsync(userId, request, cancellationToken);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, result.Value)
            : HandleError(result.Error);
    }

    [HttpGet("me")]
    [RequirePermission("loans.read")]
    public async Task<IActionResult> GetMine(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == Guid.Empty)
            return HandleError(Common.Errors.Error.Unauthorized("Loan.InvalidToken", "No fue posible identificar al usuario autenticado."));

        return HandleResult(await _getMyLoans.HandleAsync(userId, cancellationToken));
    }

    [HttpGet("admin")]
    [RequirePermission("loans.review")]
    public async Task<IActionResult> GetAll([FromQuery] LoanFilterDto filter, CancellationToken cancellationToken)
        => HandleResult(await _getAllLoans.HandleAsync(filter, cancellationToken));

    [HttpGet("{id:guid}")]
    [RequirePermission("loans.read")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == Guid.Empty)
            return HandleError(Common.Errors.Error.Unauthorized("Loan.InvalidToken", "No fue posible identificar al usuario autenticado."));

        return HandleResult(await _getLoanById.HandleAsync(id, userId, HasPermission("loans.review"), cancellationToken));
    }

    [HttpPut("{id:guid}/approve")]
    [RequirePermission("loans.review")]
    public async Task<IActionResult> Approve(Guid id, [FromBody] ReviewLoanDto request, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == Guid.Empty)
            return HandleError(Common.Errors.Error.Unauthorized("Loan.InvalidToken", "No fue posible identificar al usuario autenticado."));

        return HandleResult(await _approveLoan.HandleAsync(id, userId, request.Comment, cancellationToken));
    }

    [HttpPut("{id:guid}/reject")]
    [RequirePermission("loans.review")]
    public async Task<IActionResult> Reject(Guid id, [FromBody] ReviewLoanDto request, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == Guid.Empty)
            return HandleError(Common.Errors.Error.Unauthorized("Loan.InvalidToken", "No fue posible identificar al usuario autenticado."));

        return HandleResult(await _rejectLoan.HandleAsync(id, userId, request.Comment, cancellationToken));
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(CustomClaimTypes.UserId)?.Value;
        return Guid.TryParse(userIdClaim, out var userId) ? userId : Guid.Empty;
    }

    private bool HasPermission(string permission)
        => User.FindAll(CustomClaimTypes.Permission).Any(x => string.Equals(x.Value, permission, StringComparison.Ordinal));
}
