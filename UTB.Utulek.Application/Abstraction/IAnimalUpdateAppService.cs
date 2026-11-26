using UTB.Utulek.Application.ViewModels;
using UTB.Utulek.Domain.Entities;

namespace UTB.Utulek.Application.Abstraction;

public interface IAnimalUpdateAppService
{
    IList<AnimalUpdate> SelectAll();

    // Novinky jednoho zvířete, nejnovější první.
    IList<AnimalUpdate> SelectForAnimal(int animalId);

    AnimalUpdate? GetById(int id);

    // false, když zvíře neexistuje.
    bool Create(AnimalUpdateViewModel model);

    // false, když novinka nebo zvíře neexistuje.
    bool Edit(AnimalUpdateViewModel model);

    // false, když novinka neexistuje.
    bool Delete(int id);
}
