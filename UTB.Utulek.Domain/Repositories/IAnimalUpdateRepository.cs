using UTB.Utulek.Domain.Entities;

namespace UTB.Utulek.Domain.Repositories;

public interface IAnimalUpdateRepository : IRepository<AnimalUpdate, int>
{
    // Novinky jednoho zvířete, nejnovější první.
    IList<AnimalUpdate> GetByAnimal(int animalId);

    // Všechny novinky i se zvířetem (pro administraci), nejnovější první.
    IList<AnimalUpdate> GetAllWithAnimal();
}
