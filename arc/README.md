# Create for Arc

An unofficial port of Create to ArcLoader, built from this fork. It is not made or supported by the Create team.

So far it has shafts, cogwheels, gearboxes, belts and their casings, depots, chutes, andesite and brass funnels,
andesite and brass tunnels, the item vault, crushing wheels, the wrench, sandpaper, the hand crank, the water wheel,
the creative motor, the millstone, the mechanical press, the mechanical mixer, the basin, the encased fan, the blaze
burner, mechanical and windmill bearings, fluid tanks, fluid pipes, the mechanical pump, the fluid valve, the spout,
the item drain, honey, chocolate, builder's tea and the foods made with them, copper, zinc, brass and their casings.

## Building

Put `ArcLoader`, `ArcLoaderAPI` and `ConsolesForever` next to the `ArcMods` folder and build each of them, then run
this here.

```bash
dotnet build -c Release
```

Copy `bin/Release/net10.0` into your mods folder.

The build copies Create's models and textures from this fork. They are all rights reserved, so do not share a built
copy. See [LICENSE.md](../LICENSE.md).
