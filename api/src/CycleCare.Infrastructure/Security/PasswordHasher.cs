using CycleCare.Application.Interfaces;

namespace CycleCare.Infrastructure.Security;

public class PasswordHasher : IPasswordHasher
{
    // Work factor of 12 is a sensible default for interactive logins.
    private const int WorkFactor = 12;

    public string Hash(string password) =>
        BCrypt.Net.BCrypt.HashPassword(password, WorkFactor);

    public bool Verify(string password, string hash)
    {
        try
        {
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }
        catch (BCrypt.Net.SaltParseException)
        {
            return false;
        }
    }
}
