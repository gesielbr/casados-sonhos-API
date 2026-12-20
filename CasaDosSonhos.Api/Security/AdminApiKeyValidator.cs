using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;

namespace CasaDosSonhos.Api.Security;

public enum AdminApiKeyValidationResult
{
    Valid,
    MissingConfiguration,
    Invalid
}

public static class AdminApiKeyValidator
{
    public const string HeaderName = "X-Admin-Api-Key";

    public static AdminApiKeyValidationResult Validate(
        IConfiguration configuration,
        string? provided)
    {
        var expected = configuration["AdminApiKey"]
            ?? configuration["ADMIN_API_KEY"];

        if (string.IsNullOrWhiteSpace(expected))
        {
            return AdminApiKeyValidationResult.MissingConfiguration;
        }

        return IsValid(provided ?? string.Empty, expected)
            ? AdminApiKeyValidationResult.Valid
            : AdminApiKeyValidationResult.Invalid;
    }

    private static bool IsValid(string provided, string expected)
    {
        var providedHash = SHA256.HashData(Encoding.UTF8.GetBytes(provided.Trim()));
        var expectedHash = SHA256.HashData(Encoding.UTF8.GetBytes(expected.Trim()));
        return CryptographicOperations.FixedTimeEquals(providedHash, expectedHash);
    }
}
