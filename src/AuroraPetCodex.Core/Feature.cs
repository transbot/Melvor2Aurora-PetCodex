using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using GamesByMalcs.Melvor2;
using GamesByMalcs.Melvor2.Components.Experience;
using GamesByMalcs.Melvor2.Components.Pets;
using GamesByMalcs.Melvor2.Utils;

namespace Aurora.Features;

// Project only immutable display data into the panel. A card never exposes its
// underlying pet, inventory, save, or any game command to the UI.
internal sealed class Feature
{
    private readonly Words text;
    private readonly LineEdit search = new() { Name = "PetSearch", ClearButtonEnabled = true };
    private readonly OptionButton filters = Sheet.Choice("PetFilter");
    private readonly OptionButton list = Sheet.Choice("PetList");
    private readonly Label total = Sheet.Caption("", Sheet.Mint, 22);
    private readonly Label matches = Sheet.Caption("", Sheet.Muted);
    private readonly Label header = Sheet.Caption("", Sheet.Gold, 21);
    private readonly Label odds = Sheet.Caption("");
    private readonly Label bonus = Sheet.Caption("");
    private readonly Label hint;
    private readonly TextureRect icon = new()
    {
        CustomMinimumSize = new Vector2(58, 58), ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
        StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered
    };
    private readonly Dictionary<string, Texture2D> icons = new(StringComparer.Ordinal);
    private Card[] cards = [];
    private Card[] visible = [];
    private string? selected;
    private string? signature;
    private Filter current;

    internal Feature(Sheet window, Action<Action<Game>> run)
    {
        text = window.Text;
        var top = window.Card();
        top.AddChild(total);
        search.PlaceholderText = text["search.placeholder"];
        Sheet.InputField(search);
        search.CustomMinimumSize = new Vector2(0, 42);
        top.AddChild(search);
        top.AddChild(filters);
        top.AddChild(matches);
        top.AddChild(list);
        var details = window.Card();
        var row = new HBoxContainer();
        row.AddThemeConstantOverride("separation", 12);
        row.AddChild(icon);
        header.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        row.AddChild(header);
        details.AddChild(row);
        details.AddChild(odds);
        bonus.Name = "PetBonus";
        bonus.AddThemeColorOverride("font_color", Sheet.Mint);
        details.AddChild(bonus);
        hint = Sheet.Caption(text["detail.title"], Sheet.Muted, 16);
        details.AddChild(hint);
        search.TextChanged += _ => FilterCards();
        filters.ItemSelected += index =>
        {
            if (index < 0 || index > (int)Filter.Collected) return;
            current = (Filter)index;
            FilterCards();
        };
        list.ItemSelected += index =>
        {
            if (index < 0 || index >= visible.Length) return;
            selected = visible[index].Id;
            Detail();
        };
    }

    internal void Refresh(Game game)
    {
        var all = game.PetEntities.SelectMany(skill => skill.Pets.ActivePets.Values
            .Select(pet => (skill, pet))).ToArray();
        string updated = string.Join("|", all.Select(p => p.pet.Pet.Id + (p.pet.IsUnlocked ? "+" : "-")));
        if (updated == signature) return;
        icons.Clear();
        cards = all.Select(pair =>
        {
            var pet = pair.pet.Pet;
            string name = pair.skill.DisplayName.Text;
            if (pet.Icon != null) icons[pet.Id] = pet.Icon;
            string aliases = string.Join(" ", pet.LocalId, pet.DisplayName.Message, pair.skill.DisplayName.Message);
            return new Card(pet.Id, pet.DisplayName.Text, name, aliases, Bonus(pet), Source(pet, name), pair.pet.IsUnlocked);
        }).OrderBy(c => c.Skill, StringComparer.Ordinal).ThenBy(c => c.Name, StringComparer.Ordinal).ToArray();
        signature = updated;
        int found = cards.Count(c => c.Collected);
        total.Text = text.Format("summary.header", found, cards.Length,
            text.Percent(cards.Length == 0 ? 0 : (double)found / cards.Length, 1));
        filters.Clear();
        filters.AddItem(text.Format("filter.all", cards.Length));
        filters.AddItem(text.Format("filter.locked", cards.Length - found));
        filters.AddItem(text.Format("filter.unlocked", found));
        filters.Select((int)current);
        FilterCards();
    }

    private void FilterCards()
    {
        visible = Codex.Find(cards, search.Text, current);
        selected = Codex.Selection(visible, selected);
        list.Clear();
        foreach (var pet in visible)
            list.AddItem($"{pet.Name}   ·   {pet.Skill}   ·   {State(pet)}");
        list.Disabled = visible.Length == 0;
        list.Select(Array.FindIndex(visible, x => x.Id == selected));
        matches.Text = list.Disabled ? text["search.none"] : text.Format("search.count", visible.Length);
        Detail();
    }

    private string State(Card entry) => text[entry.Collected ? "status.unlocked_short" : "status.locked_short"];

    private void Detail()
    {
        var card = visible.FirstOrDefault(c => c.Id == selected);
        header.Text = card == null ? text["search.none"] : text.Format("detail.header", card.Name, card.Skill, State(card));
        list.TooltipText = header.Text;
        odds.Text = card?.Source ?? "";
        bonus.Text = card == null ? "" : text.Format("detail.bonus", card.Bonus);
        odds.Visible = bonus.Visible = hint.Visible = card != null;
        icon.Texture = card == null ? null : icons.GetValueOrDefault(card.Id);
        icon.Visible = icon.Texture != null;
    }

    private string Source(Pet pet, string skill)
    {
        if (pet.Trigger is ChancePerExperienceTrigger xp && Codex.Chance(xp.ScaleFactor) is double p)
            return text.Format("detail.odds_xp", skill, text.Factor(xp.ScaleFactor), text.RareChance(p));
        var description = pet.Trigger?.GetDescription() ?? pet.Description;
        return text.Format("detail.odds_other", string.IsNullOrWhiteSpace(description) ? "—" : Clean(description));
    }

    private static string Clean(string value) =>
        StringUtils.StripBBCode(value.Replace("[effectIcon/]", "", StringComparison.Ordinal)).Trim();

    private string Bonus(Pet pet)
    {
        if (pet.Bonuses is not { } modifiers) return text["detail.bonus_none"];
        var lines = new List<string>();
        foreach (var bonus in modifiers.Global) lines.Add(Clean(bonus.GetDescription(1)));
        foreach (var bonus in modifiers.Component) lines.Add(Clean(bonus.GetDescription(1)));
        foreach (var bonus in modifiers.CombatEffect)
        {
            var effect = bonus.Modifier.Effect.GetDescription(bonus.Modifier.AppliesTo, bonus.Chance);
            lines.Add(Clean($"{bonus.Modifier.Trigger.Description} {effect}"));
        }
        lines.RemoveAll(string.IsNullOrWhiteSpace);
        return lines.Count == 0 ? text["detail.bonus_none"] : string.Join("\n", lines);
    }
}
