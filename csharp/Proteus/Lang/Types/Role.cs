namespace Proteus.Lang.Types;

public enum Role
{
    Client,
    Server
}

public static class RoleExtensions
{
    public static Role ParseRole(string s) => s.ToUpperInvariant() switch
    {
        "CLIENT" => Role.Client,
        "SERVER" => Role.Server,
        _ => throw new FormatException($"Invalid role: {s}")
    };
}
