# Timeline Unlocker

A mod for Slay the Spire 2 that reveals the entire timeline as soon as the main menu loads, so all of its content is unlocked right away. There is nothing to configure.

![Unlocked timeline](workshop/previews/1-timeline.jpg)

## Please read first

- The unlock is **permanent** for your modded save profile. Removing the mod does not undo it.
- The game keeps separate saves for modded play. Your unmodded save is not touched.

## Installation

**Manual**

1. Download `TimelineUnlocker-<version>.zip` from the [releases](https://github.com/Anbif/SlayTheSpire2-Unlocker/releases).
2. Extract it into the `mods` folder inside the game folder (create `mods` if it doesn't exist). You should end up with `mods/TimelineUnlocker/TimelineUnlocker.dll` and `mods/TimelineUnlocker/TimelineUnlocker.json`.
   To find the game folder: right-click the game in Steam → Manage → Browse local files.
3. Start the game and allow mods when asked.

Made for game version v0.111.1 or later. The game keeps separate saves for modded play.

## Building

You need the [.NET SDK](https://dotnet.microsoft.com/download) 10. The game itself is not required, the signatures of its assemblies come from the NuGet package [Book.StS2.RefLib](https://www.nuget.org/packages/Book.StS2.RefLib).

```sh
dotnet build -c Release                   # result in dist/TimelineUnlocker
dotnet build -c Release -p:Install=true   # also copies it into the game's mods folder
```

If the game is not in the default Steam folder, add `-p:GameDir="/path/to/Slay the Spire 2"`.

GitHub Actions builds every push to `main` and offers the mod as a zip under *Artifacts*. Pushing a tag such as `v1.2.3` (matching `version` in `TimelineUnlocker.json`) also publishes the zip as a release.

## Steam Workshop

`workshop/` is the workspace for the official [mod uploader](https://github.com/megacrit/sts2-mod-uploader). Build first, which fills `workshop/content`, then:

```sh
ModUploader upload -w /path/to/this/repo/workshop
ModUploader status -w /path/to/this/repo/workshop
```

---

The code is released under the [MIT License](LICENSE). Fan-made mod, not affiliated with Mega Crit. Slay the Spire 2 and its artwork, including what is visible in the screenshots, belong to Mega Crit and are not covered by this license.
