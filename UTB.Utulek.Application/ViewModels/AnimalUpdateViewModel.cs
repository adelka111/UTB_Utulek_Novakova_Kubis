using System.ComponentModel.DataAnnotations;

namespace UTB.Utulek.Application.ViewModels;

// Formulář novinky pro Create i Edit. Záměrně neobsahuje CreatedAt, ten nastavuje server.
public class AnimalUpdateViewModel
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Vyberte zvíře.")]
    public int AnimalId { get; set; }

    [Required(ErrorMessage = "Nadpis je povinný.")]
    [StringLength(150, ErrorMessage = "Nadpis může mít nejvýše 150 znaků.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Text je povinný.")]
    [StringLength(2000, ErrorMessage = "Text může mít nejvýše 2000 znaků.")]
    public string Text { get; set; } = string.Empty;
}
