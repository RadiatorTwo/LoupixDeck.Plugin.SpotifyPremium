using System.Globalization;
using LoupixDeck.PluginSdk;

namespace LoupixDeck.Plugin.SpotifyPremium.Commands.Common;

/// <summary>Reads a command's optional parameters, so every option parses its value the same way.</summary>
internal static class CommandArgs
{
    /// <summary>
    /// The parameter at <paramref name="index"/> as a whole number, or <paramref name="fallback"/> when
    /// it is missing (an older binding) or not a number.
    /// </summary>
    public static int Int(CommandContext ctx, int index, int fallback) =>
        ctx.Parameters is { } p && p.Length > index &&
        int.TryParse(p[index].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var value)
            ? value
            : fallback;
}
