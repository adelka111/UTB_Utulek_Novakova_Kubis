using System.ComponentModel.DataAnnotations;
using UTB.Utulek.Domain.Enums;

namespace UTB.Utulek.Application.ViewModels;

// Údaje uživatele pro seznam, detail a editaci v administraci. Heslo ani jeho hash záměrně neobsahuje.
public class UserEditViewModel
{
    public string Id { get; set; } = string.Empty;

    [Required(ErrorMessage = "Jméno a příjmení je povinné.")]
    [StringLength(100, ErrorMessage = "Jméno a příjmení může mít nejvýše 100 znaků.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-mail je povinný.")]
    [EmailAddress(ErrorMessage = "Zadejte platný e-mail.")]
    [StringLength(256, ErrorMessage = "E-mail může mít nejvýše 256 znaků.")]
    public string Email { get; set; } = string.Empty;

    // Zaškrtnuté role (Admin, Manager, Customer).
    public List<UserRole> Roles { get; set; } = new List<UserRole>();
}
