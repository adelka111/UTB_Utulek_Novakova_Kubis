using UTB.Utulek.Domain.Entities;

namespace UTB.Utulek.Domain.Repositories;

public interface IVirtualAdoptionRepository : IRepository<VirtualAdoption, int>
{
    IList<VirtualAdoption> GetByUserWithAnimal(string userId);

    // Všechny adopce i se zvířetem a uživatelem (pro administraci).
    IList<VirtualAdoption> GetAllWithAnimalAndUser();

    // Jedna adopce i se zvířetem a uživatelem (pro editaci v administraci).
    VirtualAdoption? GetByIdWithAnimalAndUser(int id);
}
