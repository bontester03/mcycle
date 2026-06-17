using CycleCare.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CycleCare.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/account")]
public class AccountController : ControllerBase
{
    private readonly IAccountService _account;
    public AccountController(IAccountService account) => _account = account;

    /// <summary>UK GDPR right to erasure: permanently deletes the account and all related data.</summary>
    [HttpDelete]
    public async Task<IActionResult> DeleteMyAccount(CancellationToken ct)
    {
        await _account.DeleteAccountAsync(ct);
        return NoContent();
    }
}
