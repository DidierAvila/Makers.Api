using System.ComponentModel.DataAnnotations;

namespace Makers.Api.Domain.Entities.Authentication;

public enum UserTypeEnum
{
    [Display(Name = "Consultor")]
    Consultant,
    [Display(Name = "Asistente")]
    Assistant,
    [Display(Name = "Proveedor")]
    Supplier,
    [Display(Name = "Cliente")]
    Client
}
