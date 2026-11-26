using UTB.Utulek.Application.Abstraction;
using UTB.Utulek.Application.ViewModels;
using UTB.Utulek.Domain.Entities;
using UTB.Utulek.Domain.Repositories;

namespace UTB.Utulek.Application.Implementation;

public class AnimalUpdateAppService : IAnimalUpdateAppService
{
    private readonly IAnimalUpdateRepository _updateRepository;
    private readonly IAnimalRepository _animalRepository;

    public AnimalUpdateAppService(IAnimalUpdateRepository updateRepository, IAnimalRepository animalRepository)
    {
        _updateRepository = updateRepository;
        _animalRepository = animalRepository;
    }

    public IList<AnimalUpdate> SelectAll()
    {
        return _updateRepository.GetAllWithAnimal();
    }

    public IList<AnimalUpdate> SelectForAnimal(int animalId)
    {
        return _updateRepository.GetByAnimal(animalId);
    }

    public AnimalUpdate? GetById(int id)
    {
        return _updateRepository.GetById(id);
    }

    public bool Create(AnimalUpdateViewModel model)
    {
        if (_animalRepository.GetById(model.AnimalId) == null)
        {
            return false;
        }

        AnimalUpdate update = new AnimalUpdate
        {
            AnimalId = model.AnimalId,
            Title = model.Title.Trim(),
            Text = model.Text.Trim(),
            // Čas vytvoření určuje server, z formuláře se nebere.
            CreatedAt = DateTime.UtcNow
        };

        _updateRepository.Add(update);
        return true;
    }

    public bool Edit(AnimalUpdateViewModel model)
    {
        AnimalUpdate? existing = _updateRepository.GetById(model.Id);
        if (existing == null || _animalRepository.GetById(model.AnimalId) == null)
        {
            return false;
        }

        // CreatedAt zůstává původní, mění se jen pole z formuláře.
        existing.AnimalId = model.AnimalId;
        existing.Title = model.Title.Trim();
        existing.Text = model.Text.Trim();

        _updateRepository.Edit(existing);
        return true;
    }

    public bool Delete(int id)
    {
        AnimalUpdate? existing = _updateRepository.GetById(id);
        if (existing == null)
        {
            return false;
        }

        _updateRepository.Delete(existing);
        return true;
    }
}
