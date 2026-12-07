namespace Desic.Bff;

internal static class Paths
{
    internal const string Api = "/api"; // followed by the path in the api, e.g. /api/v1/me
    internal const string Session = "/bff";
    internal const string SignInFailed = "/?signin=failed"; // lets the frontend show a message
}
