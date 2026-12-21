using System.Security.Cryptography;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace SpeedCubeTimerAPI.Tests.Support;

/// <summary>
/// Signs tokens like the identity provider would, with a key that only exists in the tests
/// </summary>
public static class TestTokens
{
    public const string Issuer = "https://issuer.test";
    public const string Audience = "speedcube-api";

    public static SecurityKey Key { get; } = NewKey();

    public static SecurityKey NewKey() => new RsaSecurityKey(RSA.Create(2048)) { KeyId = "test" };

    public static string Create(string? subject = "cuber", string issuer = Issuer, string audience = Audience,
        TimeSpan? expiresIn = null, SecurityKey? key = null)
    {
        var expires = DateTime.UtcNow + (expiresIn ?? TimeSpan.FromMinutes(5));
        return new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = issuer,
            Audience = audience,
            Claims = subject is null ? null : new Dictionary<string, object> { ["sub"] = subject },
            NotBefore = expires.AddMinutes(-5),
            Expires = expires,
            SigningCredentials = new SigningCredentials(key ?? Key, SecurityAlgorithms.RsaSha256)
        });
    }
}
