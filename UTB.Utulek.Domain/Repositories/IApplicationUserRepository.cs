using System.Security.Claims;
using UTB.Utulek.Domain.Enums;
using UTB.Utulek.Domain.Interfaces;

namespace UTB.Utulek.Domain.Repositories;

public interface IApplicationUserRepository
{
    Task<IApplicationUser?> FindByEmail(string email);

    Task<IApplicationUser?> GetCurrentUser(ClaimsPrincipal principal);

    // Správa uživatelů. Vrácené objekty nesou jen Id, UserName, Email a FullName, nikdy hash hesla.
    Task<IList<IApplicationUser>> GetAll();

    Task<IApplicationUser?> GetById(string id);

    // Uloží FullName, Email a UserName. Vrací chybové hlášky; null nebo prázdné pole znamená úspěch.
    Task<string[]?> Update(IApplicationUser user);

    Task<IList<UserRole>> GetRoles(string id);

    // Nastaví uživateli přesně dané role (chybějící přidá, přebývající odebere).
    // Vrací chybové hlášky; null nebo prázdné pole znamená úspěch.
    Task<string[]?> SetRoles(string id, IEnumerable<UserRole> roles);
}
