using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UTB.Utulek.Domain.Enums;
using UTB.Utulek.Domain.Interfaces;
using UTB.Utulek.Domain.Repositories;
using UTB.Utulek.Infrastructure.Identity;

namespace UTB.Utulek.Infrastructure.Repositories;

public class ApplicationUserRepository : IApplicationUserRepository
{
    private readonly UserManager<ApplicationUser> _userManager;

    public ApplicationUserRepository(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<IApplicationUser?> FindByEmail(string email)
    {
        return await _userManager.FindByEmailAsync(email);
    }

    public async Task<IApplicationUser?> GetCurrentUser(ClaimsPrincipal principal)
    {
        return await _userManager.GetUserAsync(principal);
    }

    // Projekce jen na potřebné sloupce: hash hesla se z databáze vůbec nenačte.
    public async Task<IList<IApplicationUser>> GetAll()
    {
        List<UserInfo> users = await _userManager.Users
            .OrderBy(u => u.Email)
            .Select(u => new UserInfo(u.Id) { UserName = u.UserName, Email = u.Email, FullName = u.FullName })
            .ToListAsync();

        return users.Cast<IApplicationUser>().ToList();
    }

    public async Task<IApplicationUser?> GetById(string id)
    {
        return await _userManager.Users
            .Where(u => u.Id == id)
            .Select(u => new UserInfo(u.Id) { UserName = u.UserName, Email = u.Email, FullName = u.FullName })
            .FirstOrDefaultAsync();
    }

    public async Task<string[]?> Update(IApplicationUser user)
    {
        ApplicationUser? existing = await _userManager.FindByIdAsync(user.Id);
        if (existing == null)
        {
            return new[] { "Uživatel neexistuje." };
        }

        // Mění se jen tato tři pole; UpdateAsync je znormalizuje a ověří unikátnost e-mailu i jména.
        existing.FullName = user.FullName ?? string.Empty;
        existing.Email = user.Email;
        existing.UserName = user.UserName;

        IdentityResult result = await _userManager.UpdateAsync(existing);
        return result.Succeeded ? null : GetErrors(result);
    }

    public async Task<IList<UserRole>> GetRoles(string id)
    {
        ApplicationUser? user = await _userManager.FindByIdAsync(id);
        if (user == null)
        {
            return new List<UserRole>();
        }

        IList<string> roleNames = await _userManager.GetRolesAsync(user);
        return ToUserRoles(roleNames);
    }

    public async Task<string[]?> SetRoles(string id, IEnumerable<UserRole> roles)
    {
        ApplicationUser? user = await _userManager.FindByIdAsync(id);
        if (user == null)
        {
            return new[] { "Uživatel neexistuje." };
        }

        HashSet<string> wanted = roles.Distinct().Select(r => r.ToString()).ToHashSet();
        IList<string> current = await _userManager.GetRolesAsync(user);

        string[] toRemove = current.Where(r => !wanted.Contains(r)).ToArray();
        string[] toAdd = wanted.Where(r => !current.Contains(r)).ToArray();

        if (toRemove.Length > 0)
        {
            IdentityResult result = await _userManager.RemoveFromRolesAsync(user, toRemove);
            if (!result.Succeeded)
            {
                return GetErrors(result);
            }
        }

        if (toAdd.Length > 0)
        {
            IdentityResult result = await _userManager.AddToRolesAsync(user, toAdd);
            if (!result.Succeeded)
            {
                return GetErrors(result);
            }
        }

        return null;
    }

    private static IList<UserRole> ToUserRoles(IEnumerable<string> roleNames)
    {
        List<UserRole> roles = new List<UserRole>();
        foreach (string name in roleNames)
        {
            if (Enum.TryParse(name, out UserRole role))
            {
                roles.Add(role);
            }
        }
        return roles;
    }

    private static string[] GetErrors(IdentityResult result)
    {
        return result.Errors.Select(e => e.Description).ToArray();
    }

    // Údaje uživatele bez hesla a dalších citlivých polí; ven se nikdy nevrací ApplicationUser.
    private class UserInfo : IApplicationUser
    {
        public UserInfo(string id)
        {
            Id = id;
        }

        public string Id { get; }
        public string? UserName { get; set; }
        public string? Email { get; set; }
        public string? FullName { get; set; }
    }
}
