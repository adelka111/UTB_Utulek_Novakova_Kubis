using UTB.Utulek.Application.Abstraction;
using UTB.Utulek.Application.ViewModels;
using UTB.Utulek.Domain.Enums;
using UTB.Utulek.Domain.Interfaces;
using UTB.Utulek.Domain.Repositories;

namespace UTB.Utulek.Application.Implementation;

public class UserAppService : IUserAppService
{
    private const string OwnAdminRoleError = "Nemůžete si odebrat roli Admin sami sobě. Jinak by nikdo nemusel mít přístup ke správě uživatelů.";

    private readonly IApplicationUserRepository _userRepository;

    public UserAppService(IApplicationUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<IList<UserEditViewModel>> SelectAll()
    {
        IList<IApplicationUser> users = await _userRepository.GetAll();

        List<UserEditViewModel> result = new List<UserEditViewModel>();
        foreach (IApplicationUser user in users)
        {
            result.Add(await ToViewModel(user));
        }
        return result;
    }

    public async Task<UserEditViewModel?> GetById(string id)
    {
        IApplicationUser? user = await _userRepository.GetById(id);
        if (user == null)
        {
            return null;
        }
        return await ToViewModel(user);
    }

    public async Task<string[]?> Edit(UserEditViewModel model, string currentUserId)
    {
        IApplicationUser? user = await _userRepository.GetById(model.Id);
        if (user == null)
        {
            return new[] { "Uživatel neexistuje." };
        }

        // Role se kontrolují předem, aby se při chybě neuložila ani změna jména a e-mailu.
        List<UserRole> roles = NormalizeRoles(model.Roles);
        string? roleError = CheckOwnAdminRole(model.Id, roles, currentUserId);
        if (roleError != null)
        {
            return new[] { roleError };
        }

        string email = model.Email.Trim();
        user.FullName = model.FullName.Trim();
        user.Email = email;
        // Uživatel se přihlašuje e-mailem, UserName se proto mění spolu s ním.
        user.UserName = email;

        string[]? errors = await _userRepository.Update(user);
        if (errors != null && errors.Length > 0)
        {
            return errors;
        }

        return await _userRepository.SetRoles(model.Id, roles);
    }

    public async Task<string[]?> SetRoles(string userId, IEnumerable<UserRole> roles, string currentUserId)
    {
        List<UserRole> normalized = NormalizeRoles(roles);
        string? roleError = CheckOwnAdminRole(userId, normalized, currentUserId);
        if (roleError != null)
        {
            return new[] { roleError };
        }

        return await _userRepository.SetRoles(userId, normalized);
    }

    // Ochrana proti zamknutí systému: přihlášený admin nesmí sám sobě odebrat roli Admin.
    private static string? CheckOwnAdminRole(string userId, IList<UserRole> roles, string currentUserId)
    {
        if (userId == currentUserId && !roles.Contains(UserRole.Admin))
        {
            return OwnAdminRoleError;
        }
        return null;
    }

    // Jen platné hodnoty výčtu, každá jednou (formulář může poslat cokoli).
    private static List<UserRole> NormalizeRoles(IEnumerable<UserRole>? roles)
    {
        if (roles == null)
        {
            return new List<UserRole>();
        }
        return roles.Where(r => Enum.IsDefined(r)).Distinct().ToList();
    }

    private async Task<UserEditViewModel> ToViewModel(IApplicationUser user)
    {
        IList<UserRole> roles = await _userRepository.GetRoles(user.Id);
        return new UserEditViewModel
        {
            Id = user.Id,
            FullName = user.FullName ?? string.Empty,
            Email = user.Email ?? string.Empty,
            Roles = roles.OrderBy(r => r).ToList()
        };
    }
}
