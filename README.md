# AstraOrbitalDrydock

AstraOrbitalDrydock adds the ASTRA S-08 "Slipway" (`astraSlipway08`), a deployable four-rail orbital assembly drydock for Kerbal Space Program 1.12.5 integrated with Extraplanetary Launchpads.

Note: This is an earlier standalone orbital drydock project superseded by [Keelworks](https://github.com/rafonium/Keelworks).

![ASTRA S-08 Slipway deployed](docs/renders/01-Deployed.png)
![ASTRA S-08 Slipway stowed for launch](docs/renders/02-Stowed.png)
![Geared rotary drive and wrist mechanism](docs/renders/03-Drive.png)

## Specifications

| Parameter | Measurement |
|---|---|
| Rear stack mount | 5.0 m (`size4` rear node) |
| Stowed dimensions | 6.765 m diameter by 14.064 m length (fits long 7.5 m NFLV cargo bay `nflv-cargo-75-1`) |
| Deployed dimensions | 11.362 m outside diameter, 8.0 m clear build cylinder, 8.575 m guided length |
| Commissioning drive | Four geared rotary arms drawing 4 EC/s over 36 s (144 EC total, 240 EC internal battery) |
| EL workshop | Automated productivity 1.6 when locked open, 1,200 RocketParts buffer |
| Dry mass and cost | 14.8 t and 284,000 funds |
| Asset budget | One 4K DXT5 plus DXT5nm atlas, one 1K emissive map, 38,224 triangles, 25 colliders |

## Operating sequence

1. Attach the rear `size4` node to a station arm or carrier bottom node, with the four rails oriented diagonal to NFLV cargo bay door axes.
2. Clear the carrier in orbit with an unobstructed 11.37 m by 14.07 m cylinder ahead of the mating plane.
3. Click `Commission drydock (permanent)` in an unshielded orbit. Commissioning is one-way so rails cannot close around a captured vessel.
4. Once `Locked open / EL online` appears, open the Extraplanetary Launchpads UI, select `Astra 08`, supply RocketParts, build a centered vessel within a 4 m radius, and release forward along `+Y`.

## Requirements and installation

Required:

- Kerbal Space Program 1.12.5
- ModuleManager
- Extraplanetary Launchpads (`Launchpad.dll`)

Installation:

1. Download `AstraOrbitalDrydock.zip` from [GitHub Releases](https://github.com/rafonium/AstraOrbitalDrydock/releases).
2. Extract `GameData/AstraOrbitalDrydock/` into `<KSP>/GameData/`.

## Building from source

Compile `src/AstraOrbitalDrydock.csproj` targeting `.NET Framework 4.7.2` against KSP 1.12.5 managed assemblies and `Launchpad.dll` with `<Private>false</Private>` on all references.

## License

MIT License. See [LICENSE](LICENSE).
