using UTB.Utulek.Application.ViewModels;
using UTB.Utulek.Domain.Enums;

namespace UTB.Utulek.Application.Abstraction;

public interface IUserAppService
{
    // Všichni uživatelé i s rolemi.
    Task<IList<UserEditViewModel>> SelectAll();

    // null, když uživatel neexistuje.
    Task<UserEditViewModel?> GetById(string id);

    // Uloží jméno, e-mail (zároveň UserName) a role. currentUserId je přihlášený admin.
    // Vrací chybové hlášky; null nebo prázdné pole znamená úspěch.
    Task<string[]?> Edit(UserEditViewModel model, string currentUserId);

    // Nastaví role. Admin si nemůže odebrat roli Admin sám sobě.
    // Vrací chybové hlášky; null nebo prázdné pole znamená úspěch.
    Task<string[]?> SetRoles(string userId, IEnumerable<UserRole> roles, string currentUserId);
}
