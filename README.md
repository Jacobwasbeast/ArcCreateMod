# Create for Arc

Create 6 for Consoles Forever, rebuilt in C# as an ArcLoader mod. Trains, contraptions, fluids, packages, schematics
and Ponder are all here, and every menu works with a mouse, a controller, touch and split screen.

This is an unofficial fork. The Create team didn't make it and doesn't support it, so please don't take problems with
it to them.

## Controls

| | Keyboard | Controller | Touch |
| --- | --- | --- | --- |
| Ponder the item you're holding | H | D-pad up | Magnifier, top right |
| Open the toolbox wheel | Left Alt | D-pad down | Toolbox, top right |

You can also choose "What's This?" on an item in a menu, or browse every scene from the Machine Guide in
Help & Options.

## What works differently

- **Schematic and quill:** use it to pick two corners, then save. Attack grows the area, sneak-attack shrinks it and
  sneak-use drops it. Schematics are kept in `config/create/schematics`.
- **Schematic:** use applies the current tool, attack does the opposite and sneak-use opens the tool menu.
- **Tracks:** attack while placing to switch between the widest and the tightest curve.
- **Trains:** the hotbar sets the throttle, attack blows the whistle and sneak lets go of the controls. Hold jump to
  pull into a station.
- **Filters:** use one in hand to edit it. Craft it alone to clear it, or with blank ones to copy it.
- **Elevators:** choose a floor at the contraption controls inside the cabin.
- **Pulse timer:** made with nether quartz, because there is no amethyst.

Server settings are in `config/create/server.properties`, and most are also in the world's options.

## What is missing

- Decoration made from blocks newer than Minecraft 1.16.5: the calcite, deepslate, dripstone and tuff sets, and the
  bamboo, cherry and mangrove windows. Deepslate zinc ore and armour trims are out for the same reason.
- Links to other mods, such as JEI and ComputerCraft.

## Building

There is no download, so you build it yourself. You need .NET 10 and Arc API 0.72.2 or newer.

1. Put `ArcLoader`, `ArcLoaderAPI` and `ConsolesForever` next to the `ArcMods` folder and build each one.
2. Run `dotnet build -c Release` here.
3. Copy `bin/Release/net10.0` into your mods folder.

## License

Create's code is MIT. Everything in `assets` belongs to the Create team, all rights reserved, so don't share a built
copy. See [LICENSE.md](LICENSE.md).
