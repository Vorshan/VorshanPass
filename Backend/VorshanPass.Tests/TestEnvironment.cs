using System.Runtime.CompilerServices;

namespace VorshanPass.Tests;

internal static class TestEnvironment
{
    internal const string JwtSecret = "VorshanPass.Tests-only-signing-key-123456";
    internal const string JwtIssuer = "VorshanPassApi";
    internal const string JwtAudience = "VorshanPassApiUsers";
    internal const string DatabaseConnection = "Host=localhost;Database=VorshanPassTests;Username=test;Password=test";

    [ModuleInitializer]
    internal static void Initialize()
    {
        Environment.SetEnvironmentVariable("ConnectionStrings__DefaultConnection", DatabaseConnection);
        Environment.SetEnvironmentVariable("Jwt__SecretKey", JwtSecret);
        Environment.SetEnvironmentVariable("Jwt__Issuer", JwtIssuer);
        Environment.SetEnvironmentVariable("Jwt__Audience", JwtAudience);
        Environment.SetEnvironmentVariable("RegistrationEnabled", "true");
    }
}
