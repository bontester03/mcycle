using CycleCare.Application.Common;
using CycleCare.Application.Interfaces;

namespace CycleCare.Application.Services;

public class AccountService : IAccountService
{
    private readonly IUserRepository _users;
    private readonly IUnitOfWork _uow;
    private readonly ICurrentUserService _currentUser;

    public AccountService(IUserRepository users, IUnitOfWork uow, ICurrentUserService currentUser)
    {
        _users = users;
        _uow = uow;
        _currentUser = currentUser;
    }

    /// <summary>UK GDPR right to erasure — cascades to cycles and daily logs.</summary>
    public async Task DeleteAccountAsync(CancellationToken ct = default)
    {
        var userId = _currentUser.GetRequiredUserId();
        var user = await _users.GetByIdAsync(userId, ct)
            ?? throw new NotFoundException("User not found.");

        _users.Remove(user);
        await _uow.SaveChangesAsync(ct);
    }
}
