using UTB.Utulek.Domain.Entities;

namespace UTB.Utulek.Application.ViewModels;

// Veřejný detail zvířete: údaje o zvířeti a jeho novinky (nejnovější první).
public class AnimalDetailViewModel
{
    public required Animal Animal { get; set; }

    public IList<AnimalUpdate> Updates { get; set; } = new List<AnimalUpdate>();
}
