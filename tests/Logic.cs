using System;
using System.Linq;
using Aurora.Features;

int checks = 0;
void Expect(bool condition, string test)
{
    if (!condition) throw new InvalidOperationException(test);
    checks++;
}

Expect(Words.Normalize("zh-Hant-HK") == "zh_TW", "Traditional Chinese script");
Expect(Words.Normalize("zh_SG") == "zh_CN", "Simplified Chinese region");
Expect(Words.Normalize("pt-BR") == "pt_BR", "Brazilian Portuguese");
Expect(Words.Normalize("pt") == "pt_PT", "Portuguese fallback");
Expect(Words.Normalize("es_MX") == "es_ES", "Spanish fallback");
Expect(Words.Normalize("unknown") == "en_GB", "Unsupported locale");
foreach (var code in Words.Locales)
{
    var copy = new Words(code);
    Expect(copy["title"].Length > 0 && copy["close"].Length > 0, "Missing essential text " + code);
}
Expect(new Words("en-US")["title"] == "Pet Codex", "English title");
var cards = new [] {
    new Card("a", "Moss", "Gathering", "Herbs", "First", "Found", false),
    new Card("b", "Caf\u00e9", "Alchemy", "Craft", "Extra XP", "Found", true),
    new Card("c", "Sparrow", "Hunting", "狩猎", "Speed", "Found", true)
};
Expect(Codex.Find(cards, "", Filter.All).Length == 3, "All");
Expect(Codex.Find(cards, " ", Filter.Missing).Single().Id == "a", "Missing only");
Expect(Codex.Find(cards, "Moss", Filter.Collected).Length == 0, "Do not fall back to other cards");
Expect(Codex.Find(cards, "  SPARRow ", Filter.Collected).Single().Id == "c", "Trim and ignore case");
Expect(Codex.Find(cards, "Extra xp", Filter.All).Single().Id == "b", "Find a bonus");
Expect(Codex.Find(cards, "Ｃafe\u0301", Filter.All).Single().Id == "b", "Unicode normalization");
Expect(Codex.Find(cards, "狩猎", Filter.All).Single().Id == "c", "Localized aliases");
Expect(Codex.Find(cards, "hunting speed", Filter.All).Single().Id == "c", "Search across fields");
Expect(Codex.Selection(cards, "b") == "b" && Codex.Selection(cards, "unknown") == "a", "Keep stable selection");
Expect(Codex.Selection([], "b") == null, "Empty results clear details");
Expect(Codex.Chance(250) == 0.4 && Codex.Chance(20) == 1.0, "Bounded XP chance");
Expect(Codex.Chance(double.NaN) == null && Codex.Chance(0) == null, "Unknown XP scale");
var words = new Words("en_GB");
Expect(words.Factor(250.5) == "250.5" && words.Factor(0.125) == "0.125", "Keep fractional divisors");
Expect(words.Factor(1200000) == "1,200,000", "Group ordinary integer divisors");
Expect(words.Factor(1e21).Contains("E", StringComparison.Ordinal) && !words.Factor(1e21).StartsWith('-'), "Large positive divisor");
Expect(!words.RareChance(Codex.Chance(1e21)!.Value).StartsWith("0.0000000000", StringComparison.Ordinal),
    "Very rare chances do not render as zero");
Expect(words.RareChance(0.01).Contains("1.00", StringComparison.Ordinal), "Ordinary XP chance");
Expect(new Words("de_DE").Factor(293.125) == "293,125", "Locale-aware scale");
Expect(words.RareChance(double.NaN) == "—", "Non-finite probability");
Console.WriteLine($"{checks} assertions passed");
