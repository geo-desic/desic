namespace Desic.AppHost;

public static class DistributedApplicationBuilderExtensions
{
    // created the first time and then kept by aspire outside of the repository (.aspire/secrets in the user folder)
    // the other projects can't read it there, so it has to be passed to the ones that need it
    public static IResourceBuilder<ParameterResource> AddGeneratedSecret(this IDistributedApplicationBuilder builder, string name)
    {
        // meets the password rules of sql server; special characters could make connection strings or json files invalid
        var value = new GenerateParameterDefault { MinLength = 24, MinLower = 1, MinNumeric = 1, MinUpper = 1, Special = false };
        return builder.AddParameter(name, value, secret: true, persist: true);
    }
}
