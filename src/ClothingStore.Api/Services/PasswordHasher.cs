using Microsoft.AspNetCore.Identity;
static class PasswordService
{
    static readonly PasswordHasher<Customer> Hasher = new();
    public static string Hash(Customer c, string password) => Hasher.HashPassword(c, password);
    public static bool Verify(Customer c, string password) =>
        Hasher.VerifyHashedPassword(c, c.PasswordHash, password) != PasswordVerificationResult.Failed;
}

