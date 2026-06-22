using NpgsqlTypes;
using System.ComponentModel.DataAnnotations;

namespace Makers.Api.Domain.Entities.Loans;

public enum LoanStatus
{
    [PgName("Pending")]
    [Display(Name = "Pendiente")]
    Pending = 1,

    [PgName("Approved")]
    [Display(Name = "Aprobado")]
    Approved = 2,

    [PgName("Rejected")]
    [Display(Name = "Rechazado")]
    Rejected = 3
}
