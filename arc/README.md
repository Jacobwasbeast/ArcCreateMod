# Create for Arc

An unofficial port of Create to ArcLoader, built from this fork. It is not made or supported by the Create team.

So far it has:

- Rotation: shafts, cogwheels, gearboxes, clutches, gearshifts, chain drives, encased shafts and cogwheels, belts, the
  speed and stress gauges, the rotation speed controller, the flywheel, the hand crank, the water wheel and the creative
  motor.
- Machines: the millstone, crushing wheels, the mechanical press, mixer, drill and saw, the basin, the depot, the encased
  fan and the blaze burner.
- Contraptions: mechanical and windmill bearings, mechanical pistons, the rope pulley.
- Items: chutes, andesite and brass funnels and tunnels, the item vault, the wrench and sandpaper.
- Fluids: tanks, pipes, the mechanical pump, the fluid valve, the spout, the item drain, honey, chocolate, builder's tea
  and the foods made with them.
- Building: copper, zinc, brass, casings, stone palettes, windows, framed glass, copper shingles and tiles.

## Building

Put `ArcLoader`, `ArcLoaderAPI` and `ConsolesForever` next to the `ArcMods` folder and build each of them, then run
this here.

```bash
dotnet build -c Release
```

Copy `bin/Release/net10.0` into your mods folder.

The build copies Create's models and textures from this fork. They are all rights reserved, so do not share a built
copy. See [LICENSE.md](../LICENSE.md).
