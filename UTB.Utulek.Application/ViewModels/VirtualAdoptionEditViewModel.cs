using System.ComponentModel.DataAnnotations;

namespace UTB.Utulek.Application.ViewModels;

// Úprava adopce administrátorem. Měnit jde jen částku, vzkaz a stav;
// AnimalId, UserId a StartDate formulář záměrně neobsahuje.
public class VirtualAdoptionEditViewModel
{
    public int Id { get; set; }

    // Celé koruny, stejně jako při vytvoření adopce.
    [Range(50, 100000, ErrorMessage = "Měsíční příspěvek musí být 50 až 100 000 Kč.")]
    public int MonthlyAmount { get; set; }

    [StringLength(500, ErrorMessage = "Vzkaz může mít nejvýše 500 znaků.")]
    public string? Message { get; set; }

    public bool IsActive { get; set; }

    // Jen pro zobrazení ve formuláři, při uložení se nepoužívají.
    public string? AnimalName { get; set; }
    public string? UserName { get; set; }
    public DateTime StartDate { get; set; }
}
