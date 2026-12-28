# Create for Arc

An unofficial port of Create 6 to ArcLoader and ConsolesForever, made from a fork of Create. The Java version is in this
repository's history. The port is not made or supported by the Create team, so please don't take problems with it to them.

## What is in it

- **Rotation.** Shafts, cogwheels, gearboxes, clutches, gearshifts, chain drives and adjustable chain gearshifts,
  encased parts, belts, chain conveyors, gantries, gauges, the speed controller, flywheel, hand crank, valve handles,
  turntable, both water wheels, windmills, the sequenced gearshift, boilers, steam engines and whistles.
- **Machines.** Millstone, crushing wheels, press, mixer, basin, depot, saw, drill, deployer, fan with nozzle, blaze
  burner, mechanical crafter, mechanical arm, weighted ejector, item drain, spout and sequenced assembly.
- **Contraptions.** Bearings (also clockwork and stabilised), pistons, rope and elevator pulleys, gantries, cart
  assemblers, couplings and controller rails, chassis, stickers and super glue. Drills, saws, harvesters, ploughs,
  rollers, deployers, seats, doors, storage, tanks, dispensers and portable interfaces work while they move.
- **Items and fluids.** Chutes, funnels, tunnels, vaults, hatches, crates, tanks, pipes, pumps, valves, hose pulleys and
  open pipe ends, honey, chocolate, builder's tea and potions. List, attribute and package filters fit every filter
  slot.
- **Redstone.** Links, the linked controller and its lectern, contacts, latches, pulse gates, the smart observer, the
  threshold switch, display links, display boards and nixie tubes.
- **Trains.** Tracks with curves and slopes, stations, signals, observers, schedules, conductors, doors, whistles,
  collisions, portals and mail.
- **Packages.** Packagers pack and unpack boxes, and repackagers join split orders. Stock links, tickers and redstone
  requesters order goods from a shared network, table cloths can be shops, and factory gauges keep stock levels.
  Packages travel by belt, funnel, chute, arm, chain conveyor and train. Frogports and postboxes send and receive them.
- **Schematics.** The schematic and quill, the table, the schematicannon and deployers that print.
- **Tools.** Goggles, wrench, clipboard, toolboxes, crafting blueprints, extendo grip, backtanks, diving gear, potato
  cannon, wand of symmetry, worldshaper, cardboard gear and tree fertilizer.
- **Building.** Casings, copycats, copper, stone palettes, windows, girders, scaffolding, bars, lamps, table cloths,
  placards, bells, cuckoo clocks and sliding doors.
- **Ponder**, advancements, ores and strata in new terrain, and Create's settings.

## How some things work here

Create's menus were redrawn so they work with a mouse, a controller, touch and split screen.

- **Ponder.** Choose "What's This?" on an item in a menu, press the Ponder key while holding one, or open the Machine
  Guide in Help & Options.
- **Schematic and quill.** Use it to pick two corners and then save. Attack grows the area, sneak-attack shrinks it and
  sneak-use drops it. Schematics are kept in `config/create/schematics`.
- **Schematic.** Use applies the current tool, attack does the opposite and sneak-use opens the tool menu.
- **Tracks.** Attack while placing switches between the widest and the tightest curve. A straight track laid against a
  nether portal joins the other side.
- **Driving.** Move to drive, turn left or right at junctions and hold jump to pull into a station. The hotbar sets the
  throttle, attack blows a whistle carried on the train and sneak lets go.
- **Moving a train.** Use a wrench on a standing train and then on a track. This also puts a derailed train back.
- **Schedules.** Use one in hand to edit it. Give it to a mob or a lit blaze burner at the controls, or leave it at a
  station so each arriving train gets it. Take it back with an empty hand.
- **Display links.** Use one on a display, then place it on the block to read. Sneak-use forgets the display. A map used
  on a station marks it on that map.
- **Filters.** Use one in hand to edit it. Craft it alone to clear it, or with blank ones to copy it.
- **Clipboards.** Use one on a frogport or postbox to write down its address. Every address box has a button that goes
  through the saved ones. Put a clipboard in the schematicannon's paper slot for a list of materials, and hold that list
  while opening a stock keeper to order what is in stock.
- **Elevators.** Choose a floor at the contraption controls inside the cabin.

Server settings are in `config/create/server.properties` and most are also in the world's options. Operators can use
`/create` (or `/c`).

Create's translations are used when the game runs in one of its languages. Words only this port has are in English.

## What is missing

- Things made from blocks Minecraft 1.16.5 doesn't have: deepslate zinc ore, the calcite, deepslate, dripstone and tuff
  sets, the bamboo, cherry and mangrove windows and armour trims. The pulse timer is made with nether quartz, because
  there is no amethyst.
- Links to other mods, such as JEI and ComputerCraft.

## Building

Put `ArcLoader`, `ArcLoaderAPI` and `ConsolesForever` next to the `ArcMods` folder and build each of them, then run
this here. It needs Arc API 0.69 or newer.

```bash
dotnet build -c Release
```

Copy `bin/Release/net10.0` into your mods folder.

`assets` holds Create's models, textures, sounds, translations and Ponder structures. They are all rights reserved, so do
not share a built copy. See [LICENSE.md](LICENSE.md).
