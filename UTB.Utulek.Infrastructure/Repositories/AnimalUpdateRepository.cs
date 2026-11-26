using Microsoft.EntityFrameworkCore;
using UTB.Utulek.Domain.Entities;
using UTB.Utulek.Domain.Repositories;
using UTB.Utulek.Infrastructure.Database;

namespace UTB.Utulek.Infrastructure.Repositories;

public class AnimalUpdateRepository : Repository<AnimalUpdate, int>, IAnimalUpdateRepository
{
    public AnimalUpdateRepository(UtulekDbContext dbContext) : base(dbContext)
    {
    }

    public IList<AnimalUpdate> GetByAnimal(int animalId)
    {
        return dbSet
            .Where(u => u.AnimalId == animalId)
            .OrderByDescending(u => u.CreatedAt)
            .ToList();
    }

    public IList<AnimalUpdate> GetAllWithAnimal()
    {
        return dbSet
            .Include(u => u.Animal)
            .OrderByDescending(u => u.CreatedAt)
            .ToList();
    }
}
