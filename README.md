# <p align=center style="text-align: center;"> Quartermaster-CE Compatibility Patch </p>

<p align="center" style="text-align: center;">
	<img alt="Version" src="https://img.shields.io/badge/Version-1.0.0-orange">
	<img alt="Available for" src="https://img.shields.io/badge/Available_for-1.6_|_1.7-blue">
	<img alt="License" src="https://img.shields.io/badge/License-MIT-green">
</p>

<p align="center" style="text-align: center;">
	<a alt="Buy Me a Coffee" href="https://buymeacoffee.com/aspctt"><img alt="Buy Me a Coffee" height="40" src="https://cdn.jsdelivr.net/npm/@intergrav/devins-badges@3/assets/compact/donate/buymeacoffee-singular_vector.svg"></a>
</p>

<p align="center" style="text-align: center;">
	<a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3856909936"><img src="https://cdn.jsdelivr.net/npm/@intergrav/devins-badges@3/assets/compact-minimal/available/steam_vector.svg" alt="Available on the Steam Workshop"></a>
	<a href="https://github.com/aspctt/quartermaster-ce-compatibility"><img src="https://cdn.jsdelivr.net/npm/@intergrav/devins-badges@3/assets/compact-minimal/available/github_vector.svg" alt="Available on GitHub"></a>
</p>

<p align="center" style="text-align: center;">
	<img alt="Quartermaster, optimally gear your colonists, CE patch" src="Mod/About/Preview.png">
</p>

## Description

[Quartermaster](https://steamcommunity.com/sharedfiles/filedetails/?id=3737474260) works out the best gear your colony can craft, and it does so with vanilla's numbers. [Combat Extended](https://steamcommunity.com/sharedfiles/filedetails/?id=2890901044) gives most of those numbers another meaning. Armor is measured in mm RHA and MPa instead of percent, guns take their damage from their ammo and the vanilla accuracy stats stay empty. Quartermaster still runs, but a flak vest counts as 800% armor and every gun always hits.

This patch makes Quartermaster score gear with Combat Extended's numbers and show it in Combat Extended's units.

## What it changes

* **Armor** is scored as the share of a typical enemy's attack it stops, sharp and blunt each against their own value. The armor cap per body part is in mm RHA and starts at 20.
* **Recommended sets** stay within a bulk budget, so pawns have room left for a weapon and ammo. What a piece lets its wearer carry is taken off its bulk, otherwise no power armor would ever fit. No piece counts for less than nothing, so the room a heavy bandolier adds stays free for ammo. Shields are only added if you pin them, since they rule out two-handed weapons.
* **Guns** get the damage and penetration of the first ammo type they take. Their DPS includes reloading and the time to take aim, and their accuracy is the hit chance Combat Extended gives a shooter with a Shooting skill of 10 against a standing human.
* **Melee weapons** get their real penetration, and their material counts. Under Combat Extended, Quartermaster sees the same damage for every material and picks the one that lasts longest.
* **Grenades, javelins and rocket launchers** are listed under their own headings. Without the patch, every grenade is a launcher and the firefoam grenade does 999,999 damage. Binoculars, which only mark targets for artillery, are left out.
* **Penetration** is shown as sharp / blunt in the weapon table, armor has its units in the headers, and the body diagram has a line for the bulk of the set.

## Settings

The bulk budget is 7 by default, out of the 20 a human can carry. An assault rifle takes about 10 in Combat Extended, which leaves room for some 150 rounds. Lower the budget if your shooters should carry more, or raise it for plate armor (10) or a hyperweave parka (8). You can also turn it off, and Quartermaster then fills every slot it can.

The other two sliders are the enemy that gear is scored against, by default 15 mm RHA and 34 MPa. Recon armor stops about that much, a charge rifle gets through as much sharp armor and an assault rifle hits with as much blunt force. Lower them if your raids still come with bows.

## What it leaves out

* Recoil, which Combat Extended leaves out of its own hit chance readout as well. It also keeps guns with long bursts, such as the minigun, from aiming faster on repeat bursts, so those are rated a little high.
* Fragments, which do much of the damage of frag grenades and HE rounds, so those are rated low.
* Heat weapons. Beams and fire are rated as if blunt armor stopped them, which in Combat Extended it does not.
* The weak spots Combat Extended gives some armor, such as the neck of a flak vest.
* Every ammo type but the first.
* Crafting costs. Quartermaster reads them from the weapon rather than from the recipe, so for the grenades, javelins and disposable rocket launcher that Combat Extended has its own recipes for, it shows the wrong materials or none. Those without any always count as craftable.

## Compatibility

This mod is made for RimWorld 1.7 and works with the Workshop version of Combat Extended, which is still marked as a 1.6 mod. It has also been tested with the 1.7 version that Combat Extended has in development.

On RimWorld 1.6 you get an older build that stays as it is and gets no support. It was made for an older Quartermaster and does not count carry capacity, aiming time or melee materials, leave out shields or list grenades and launchers separately.

## Installation

Subscribe on the [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3856909936), or download the release zip from GitHub and place the `quartermaster-ce-compatibility` folder in it inside your RimWorld `Mods` folder (e.g. `.../steamapps/common/RimWorld/Mods/quartermaster-ce-compatibility`), then enable it in the in-game mod list below its dependencies.

**REMOVE ANY OLD VERSIONS BEFORE INSTALLING.**

## Dependencies

All three must load before this mod.

* [Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077) (`brrainz.harmony`)
* [Quartermaster](https://steamcommunity.com/sharedfiles/filedetails/?id=3737474260) (`slim.quartermaster`)
* [Combat Extended](https://steamcommunity.com/sharedfiles/filedetails/?id=2890901044) (`CETeam.CombatExtended`)

## Building

Needs the .NET 10 SDK or newer. `dotnet build src/QuartermasterCECompat.csproj -c Release`, output to `Mod/1.7/Assemblies`.

Point the build at your installs with `-p:RimWorldDir=...` and `-p:WorkshopDir=...`, the second being the `steamapps/workshop/content/294100` folder with the three mods above in it.

`dotnet run --project tests/PatchCheck` applies every patch to the installed Quartermaster without starting the game. Run it after a Quartermaster update, since it names the patches that no longer fit. It takes the same `-p:RimWorldDir` and `-p:WorkshopDir` options.

GitHub builds the patch on every push with `-p:UseReferencePackages=true`, against NuGet packages of the game and Harmony and stand-ins for the two mods in `ci/ReferenceStubs`. That only shows the code compiles, so the DLL that ships always comes from a build against the real mods.

## Licensing

* [MIT License](https://opensource.org/license/mit). See [LICENSE](./LICENSE).

Please note the copyrights and trademarks in [NOTICE](./NOTICE), which also names the parts the license does not cover.

## Credits

### Core Team

* aspctt: programming, project lead

### Dependencies and tools

* SLIM: Quartermaster
* The Combat Extended team: Combat Extended: [github](https://github.com/CombatExtended-Continued/CombatExtended)
* Andreas Pardeike (brrainz): Harmony runtime patching library: [github](https://github.com/pardeike/Harmony)

### Acknowledgements

* Ludeon Studios: for RimWorld and its modding support.
