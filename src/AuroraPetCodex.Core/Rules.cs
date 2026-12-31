using System;
using System.Linq;
using System.Text;

namespace Aurora.Features;

internal enum Filter { All, Missing, Collected }

internal sealed record Card(string Id, string Name, string Skill, string Aliases, string Bonus, string Source, bool Collected);

internal static class Codex
{
    internal static Card[] Find(Card[] cards, string text, Filter filter)
    {
        var tokens = text.Normalize(NormalizationForm.FormKC).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        return cards.Where(c => filter == Filter.All || c.Collected == (filter == Filter.Collected))
            .Where(c =>
            {
                if (tokens.Length == 0) return true;
                var words = string.Join(" ", c.Name, c.Skill, c.Aliases, c.Bonus).Normalize(NormalizationForm.FormKC);
                return tokens.All(word => words.Contains(word, StringComparison.OrdinalIgnoreCase));
            }).ToArray();
    }

    internal static string? Selection(Card[] cards, string? key) =>
        cards.FirstOrDefault(c => c.Id == key)?.Id ?? cards.FirstOrDefault()?.Id;

    internal static double? Chance(double scale) => double.IsFinite(scale) && scale > 0
        ? Math.Min(1, 100.0 / scale) : null;
}
