using UTB.Utulek.Application.ViewModels;
using UTB.Utulek.Domain.Entities;

namespace UTB.Utulek.Application.Abstraction;

public interface IVirtualAdoptionAppService
{
    IList<VirtualAdoption> SelectForUser(string userId);

    // false, když zvíře neexistuje.
    bool Create(string userId, VirtualAdoptionCreateViewModel model);

    // false, když adopce neexistuje, nepatří uživateli nebo už je zrušená.
    bool Cancel(int id, string userId);

    // Všechny adopce všech uživatelů (pro administraci).
    IList<VirtualAdoption> SelectAll();

    // Zrušení adopce administrátorem bez ohledu na vlastníka; false, když neexistuje nebo už je zrušená.
    bool Cancel(int id);

    // Adopce i se zvířetem a uživatelem (pro administraci); null, když neexistuje.
    VirtualAdoption? GetById(int id);

    // Úprava administrátorem: mění jen MonthlyAmount, Message a IsActive. false, když adopce neexistuje.
    bool Edit(VirtualAdoptionEditViewModel model);
}
