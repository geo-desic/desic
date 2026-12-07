using Microsoft.Extensions.Hosting;

namespace Desic.AppHost;

// a local identity provider with predefined users (Keycloak/desic-realm.json), which is recreated every time the AppHost starts
// the users are public and one of them is an administrator, so it must never be deployed
public static class DevelopmentKeycloak
{
    private const int Port = 8443; // fixed because it's part of the issuer, which identifies the logins in the database
    private const string Issuer = "https://localhost:8443/realms/desic";
    private const string AdministratorSubject = "5f0c3a52-6d0e-4b5b-9a53-0d6f0e5d1a01"; // the id of the developer user in desic-realm.json

    public static void AddDevelopmentKeycloak<TApi, TBff, TDbUpdater>(this IDistributedApplicationBuilder builder, IResourceBuilder<TApi> api, IResourceBuilder<TBff> bff, IResourceBuilder<TDbUpdater> dbUpdater)
        where TApi : IResourceWithEnvironment
        where TBff : IResourceWithEnvironment, IResourceWithWaitSupport
        where TDbUpdater : IResourceWithEnvironment
    {
        if (!builder.ExecutionContext.IsRunMode || !builder.Environment.IsDevelopment()) return;

        var bffClientSecret = builder.AddGeneratedSecret("keycloak-bff-client-secret");
        var usersPassword = builder.AddGeneratedSecret("keycloak-users-password");

        var keycloak = builder.AddKeycloak("keycloak", port: Port)
            .WithEnvironment("DESIC_BFF_CLIENT_SECRET", bffClientSecret) // these are filled in by keycloak when it imports desic-realm.json
            .WithEnvironment("DESIC_USERS_PASSWORD", usersPassword)
            .WithRealmImport("./Keycloak");

        // tokens of create-dev-token.ps1 remain valid as well; the api doesn't wait for keycloak because those work without it
        api.WithEnvironment("Authentication__Schemes__Bearer__Authority", Issuer);

        // the client in desic-realm.json, which also has the address of the bff
        bff.WithEnvironment("Authentication__Schemes__OpenIdConnect__Authority", Issuer)
            .WithEnvironment("Authentication__Schemes__OpenIdConnect__ClientId", "desic-bff")
            .WithEnvironment("Authentication__Schemes__OpenIdConnect__ClientSecret", bffClientSecret)
            .WaitFor(keycloak);

        // sign in as the same user as with the default token of create-dev-token.ps1
        dbUpdater
            .WithEnvironment("Databases__Application__Seeding__Administrator__AdditionalLogins__0__Issuer", Issuer)
            .WithEnvironment("Databases__Application__Seeding__Administrator__AdditionalLogins__0__Subject", AdministratorSubject);
    }

    // created the first time and then kept by aspire outside of the repository (.aspire/secrets in the user folder)
    private static IResourceBuilder<ParameterResource> AddGeneratedSecret(this IDistributedApplicationBuilder builder, string name)
        => builder.AddParameter(name, new GenerateParameterDefault { MinLength = 24, Special = false }, secret: true, persist: true); // special characters could make the json file invalid
}
