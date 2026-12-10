using Application.Helpers;

namespace UnitTests.Fakes;

public class FakePasswordHasher : IPasswordHasher
{
    public string Hash(string password)
    {
        return password;
    }

    public bool Verify(string password, string passwordHash)
    {
        return passwordHash == password;
    }
}