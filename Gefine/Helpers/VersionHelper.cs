using Microsoft.AspNetCore.Mvc.Rendering;
using System.Reflection;

public static class VersionHelper
{
    // Método para obter a versão (SemVer + metadata)
    public static string? GetVersion()
    {
        var fullVersion = Assembly.GetEntryAssembly()?
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
            .InformationalVersion ?? "0.0.0"; // Fallback

        return fullVersion?.Split('+')[0]; // "1.2.0"

    }

    // Extensão para IHtmlHelper (opcional)
    public static string AppVersion(this IHtmlHelper html)
    {
        return GetVersion();
    }
}