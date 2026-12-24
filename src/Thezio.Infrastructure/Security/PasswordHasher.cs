using Microsoft.AspNetCore.Identity;
using Thezio.Domain.Entities;
using IAppPasswordHasher = Thezio.Application.Abstractions.Security.IPasswordHasher;

namespace Thezio.Infrastructure.Security;

public class PasswordHasher : IAppPasswordHasher
{
    private readonly PasswordHasher<User> _inner = new();
    private static readonly User Dummy = new();

    public string Hash(string password) => _inner.HashPassword(Dummy, password);

    public bool Verify(string hash, string password) =>
        _inner.VerifyHashedPassword(Dummy, hash, password) != PasswordVerificationResult.Failed;
}
