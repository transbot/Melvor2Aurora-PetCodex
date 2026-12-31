using Aurora.Features;
using Godot;

namespace AuroraPetCodex.Core;

public static class Entry
{
    public static void OnStandaloneLoad() => PanelHost.Start("PetCodex", Key.F8);
}
