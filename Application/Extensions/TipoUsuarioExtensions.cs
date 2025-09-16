using Core.Enums;

public static class TipoUsuarioExtensions
{
    public static string ToRoleName(this TipoUsuario tipo)
    {
        return tipo.ToString();
    }

    public static TipoUsuario ToTipoUsuario(this string roleName)
    {
        if (Enum.TryParse(roleName, out TipoUsuario result))
        {
            return result;
        }
        return TipoUsuario.Colaborador; // Valor padrão se não conseguir converter
    }
}