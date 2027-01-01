using System;
using System.Linq;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Nodes.Screens.MainMenu;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.Timeline;

namespace TimelineUnlocker;

[ModInitializer(nameof(Init))]
public static class Mod
{
    public static void Init() => new Harmony("timelineunlocker").PatchAll(typeof(Mod).Assembly);
}

// Schaltet beim Laden des Hauptmenüs die gesamte Timeline frei.
// Mit Mods nutzt das Spiel eigene Spielstände, die normalen bleiben unberührt.
[HarmonyPatch(typeof(NMainMenu), nameof(NMainMenu._Ready))]
static class UnlockPatch
{
    static void Prefix()
    {
        try
        {
            var save = SaveManager.Instance;
            var missing = EpochModel.AllEpochIds.Where(id => !save.IsEpochRevealed(id)).ToList();
            if (missing.Count == 0) return;
            foreach (var id in missing) save.ObtainEpochOverride(id, EpochState.Revealed);
            save.SaveProgressFile();
            GD.Print($"[TimelineUnlocker] {missing.Count} timeline entries unlocked");
        }
        catch (Exception e) { GD.PrintErr("[TimelineUnlocker] " + e); }
    }
}
