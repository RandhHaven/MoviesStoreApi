namespace StoreMovie.Api.Infrastructure.Identity;

using StoreMovie.Api.Application.Areas.UserApplication.Dto;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Application.Common.Models;
using StoreMovie.Api.Application.Common.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using StoreMovie.Api.Domain.Common;
using StoreMovie.Api.Domain.Enums;
using StoreMovie.Api.Infrastructure.Persistence;

public class IdentityService : IIdentityService
{
    /// <summary>
    /// Tiempo que se reutiliza el estado de una cuenta entre peticiones. Un cambio hecho por
    /// <see cref="UpdateAccountStatusAsync"/> invalida la entrada en el momento.
    /// </summary>
    private static readonly TimeSpan AccountStatusCacheDuration = TimeSpan.FromMinutes(1);

    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IUserClaimsPrincipalFactory<ApplicationUser> _userClaimsPrincipalFactory;
    private readonly IAuthorizationService _authorizationService;
    private readonly ApplicationDbContext _context;
    private readonly IMemoryCache _cache;
    private readonly IDateTime _dateTime;

    public IdentityService(
        UserManager<ApplicationUser> userManager,
        IUserClaimsPrincipalFactory<ApplicationUser> userClaimsPrincipalFactory,
        IAuthorizationService authorizationService,
        ApplicationDbContext context,
        IMemoryCache cache,
        IDateTime dateTime)
    {
        _userManager = userManager;
        _userClaimsPrincipalFactory = userClaimsPrincipalFactory;
        _authorizationService = authorizationService;
        _context = context;
        _cache = cache;
        _dateTime = dateTime;
    }

    public static string AccountStatusCacheKey(string userId) => $"account-status:{userId}";

    public async Task<string> GetUserNameAsync(string userId)
    {
        var user = await _userManager.Users.FirstAsync(u => u.Id == userId);

        return user.UserName;
    }

    public async Task<IDictionary<string, string>> GetUserNamesAsync(IList<string> userIds, CancellationToken cancellationToken)
    {
        return await _context.Users.AsNoTracking()
            .Where(u => userIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.UserName, cancellationToken);
    }

    public IQueryable<string> SearchUserIds(string search)
    {
        return _context.Users
            .Where(u => u.Email.Contains(search) || u.UserName.Contains(search))
            .Select(u => u.Id);
    }

    public async Task<(Result Result, string UserId)> CreateUserAsync(string userName, string password)
    {
        var user = new ApplicationUser
        {
            UserName = userName,
            Email = userName,
        };

        var result = await _userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            return (result.ToApplicationResult(), user.Id);
        }

        // Toda cuenta creada por la API es de consumidor; los administradores se crean en el seed.
        var roleResult = await _userManager.AddToRoleAsync(user, Roles.Consumer);
        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);
        }

        return (roleResult.ToApplicationResult(), user.Id);
    }

    public async Task<bool> IsInRoleAsync(string userId, string role)
    {
        var user = _userManager.Users.SingleOrDefault(u => u.Id == userId);

        return user != null && await _userManager.IsInRoleAsync(user, role);
    }

    public async Task<bool> AuthorizeAsync(string userId, string policyName)
    {
        var user = _userManager.Users.SingleOrDefault(u => u.Id == userId);

        if (user == null)
        {
            return false;
        }

        var principal = await _userClaimsPrincipalFactory.CreateAsync(user);

        var result = await _authorizationService.AuthorizeAsync(principal, policyName);

        return result.Succeeded;
    }

    public async Task<Result> DeleteUserAsync(string userId)
    {
        var user = _userManager.Users.SingleOrDefault(u => u.Id == userId);

        return user != null ? await DeleteUserAsync(user) : Result.Success();
    }

    public async Task<Result> DeleteUserAsync(ApplicationUser user)
    {
        var result = await _userManager.DeleteAsync(user);

        return result.ToApplicationResult();
    }

    public async Task<UserResult> AuthenticateAsync(string email, string password)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user is null)
            throw new UnauthorizedAccessException("Credenciales incorrectas");

        var isLockedOut = await _userManager.IsLockedOutAsync(user);
        if (isLockedOut)
            throw new UnauthorizedAccessException("Su usuario se encuentra bloqueado");

        var isCorrectPassword = await _userManager.CheckPasswordAsync(user, password);
        if (!isCorrectPassword)
            throw new UnauthorizedAccessException("Credenciales incorrectas");

        // El estado se informa solo con credenciales correctas, para no revelarlo a quien solo conoce el correo.
        if (user.Status != AccountStatus.Active)
            throw new AccountInactiveException(user.Status, user.StatusReason);

        var userRoles = await _userManager.GetRolesAsync(user);

        return new UserResult
        {
            UserId = user.Id,
            UserName = user.UserName,
            Email = user.Email,
            Roles = userRoles,
        };
    }

    public async Task<PaginatedList<AccountDto>> GetAccountsAsync(
        string? search,
        AccountStatus? status,
        string? role,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var query = _context.Users.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(u => u.Email.Contains(term) || u.UserName.Contains(term));
        }

        if (status.HasValue)
        {
            query = query.Where(u => u.Status == status.Value);
        }

        if (!string.IsNullOrWhiteSpace(role))
        {
            query = query.Where(u => _context.UserRoles.Any(ur =>
                ur.UserId == u.Id && _context.Roles.Any(r => r.Id == ur.RoleId && r.Name == role)));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var users = await query
            .OrderBy(u => u.Email)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var rolesByUser = await GetRolesByUserAsync(users.Select(u => u.Id).ToList(), cancellationToken);

        var items = users.Select(u => ToAccountDto(u, rolesByUser)).ToList();

        return new PaginatedList<AccountDto>(items, totalCount, pageNumber, pageSize);
    }

    public async Task<AccountDto?> GetAccountAsync(string userId, CancellationToken cancellationToken)
    {
        var user = await _context.Users.AsNoTracking().SingleOrDefaultAsync(u => u.Id == userId, cancellationToken);
        if (user is null)
        {
            return null;
        }

        var rolesByUser = await GetRolesByUserAsync(new List<string> { user.Id }, cancellationToken);

        return ToAccountDto(user, rolesByUser);
    }

    public async Task<AccountDto> UpdateAccountStatusAsync(
        string userId,
        AccountStatus status,
        AccountStatusReason? reason,
        string? note,
        string changedBy,
        CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
        {
            throw new NotFoundException("Account", userId);
        }

        user.Status = status;
        user.StatusReason = status == AccountStatus.Active ? null : reason;
        user.StatusNote = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
        user.StatusChangedAt = _dateTime.Now;
        user.StatusChangedBy = changedBy;

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                $"The account status could not be updated: {string.Join(", ", result.Errors.Select(e => e.Description))}");
        }

        // El cambio se aplica en la siguiente petición del usuario, sin esperar a que caduque la caché.
        _cache.Remove(AccountStatusCacheKey(userId));

        return (await GetAccountAsync(userId, cancellationToken))!;
    }

    public async Task<AccountStatusInfo?> GetAccountStatusAsync(string userId, CancellationToken cancellationToken)
    {
        return await _cache.GetOrCreateAsync(AccountStatusCacheKey(userId), async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = AccountStatusCacheDuration;

            return await _context.Users.AsNoTracking()
                .Where(u => u.Id == userId)
                .Select(u => new AccountStatusInfo(u.Status, u.StatusReason))
                .SingleOrDefaultAsync(cancellationToken);
        });
    }

    private async Task<Dictionary<string, List<string>>> GetRolesByUserAsync(List<string> userIds, CancellationToken cancellationToken)
    {
        var userRoles = await (
                from userRole in _context.UserRoles
                join identityRole in _context.Roles on userRole.RoleId equals identityRole.Id
                where userIds.Contains(userRole.UserId)
                select new { userRole.UserId, identityRole.Name })
            .ToListAsync(cancellationToken);

        return userRoles
            .GroupBy(r => r.UserId)
            .ToDictionary(g => g.Key, g => g.Select(r => r.Name).OrderBy(name => name).ToList());
    }

    private static AccountDto ToAccountDto(ApplicationUser user, IReadOnlyDictionary<string, List<string>> rolesByUser) =>
        new AccountDto
        {
            Id = user.Id,
            Email = user.Email,
            UserName = user.UserName,
            Roles = rolesByUser.TryGetValue(user.Id, out var roles) ? roles : new List<string>(),
            Status = user.Status,
            StatusReason = user.StatusReason,
            StatusNote = user.StatusNote,
            StatusChangedAt = user.StatusChangedAt,
            StatusChangedBy = user.StatusChangedBy,
        };
}
