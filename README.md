<div align="center">

# Vini's M1873 'Trapdoor'

The Springfield Model 1873 "Trapdoor" in .45-70 Government for SPT 4.1.6: a single-shot breech-loader with its own loading animations, a removable rear sight and a scout rail mount for compact sights.

![Version](https://img.shields.io/badge/version-1.0.0-orange?style=flat)
![SPT](https://img.shields.io/badge/SPT-4.1.6-blue?style=flat)
![WTT-CommonLib](https://img.shields.io/badge/WTT--CommonLib-3.0.6-purple?style=flat)
![Lots of Ammo](https://img.shields.io/badge/Lots%20of%20Ammo-2.0.0-red?style=flat)
![.NET](https://img.shields.io/badge/.NET-10-512BD4?style=flat&logo=dotnet)
![License](https://img.shields.io/badge/license-MIT-green?style=flat)

[Features](#features) · [Install](#install) · [The Rifle](#the-rifle) · [Parts](#parts) · [Build](#build-from-source)

</div>

---

## Features

- **Springfield Model 1873 "Trapdoor"**: single shot, loaded one round at a time through the hinged breechblock.
- **Removable rear sight**: it comes off the barrel, and a scout rail mount goes in its place.
- **Scout rail mount**: a short Picatinny rail ahead of the breechblock for compact reflex and holographic sights, with a ghost ring for when the rail is empty.
- **.45-70 Government**: the six rounds come from [Lots of Ammo](https://github.com/viniHNS/Lots-of-Ammo). This mod puts them on sale.
- Everything is sold by Jaeger.

---

## Install

Install these two first:

- [WTT-CommonLib](https://github.com/WelcomeToThursday/WTT-CommonLib) **3.0.6** or newer (3.0.x)
- [Lots of Ammo](https://github.com/viniHNS/Lots-of-Ammo) **2.0.0** or newer (2.0.x)

Then download `M1873.zip` from [Releases](https://github.com/viniHNS/M1873/releases) and extract it into your SPT game folder:

```
<game folder>/
└── SPT_Runtime/user/mods/M1873/
    ├── M1873.dll
    ├── bundles.json
    ├── bundles/            models, textures and animations
    └── db/                 items, preset, trader offers and locales
```

Server only, no client plugin needed.

> Without Lots of Ammo the server refuses to load this mod.

> The new items stay in your profile. Removing the mod after buying them breaks the profile.

---

## The Rifle

| | |
|---|---|
| Caliber | .45-70 Government |
| Action | Single shot, trapdoor breechblock |
| Barrel | 32.6" (830 mm) |
| Size | 6x1 with the barrel |
| Weight | 3.98 kg with barrel and rear sight |
| Ergonomics | 30 |
| Recoil (vertical / back) | 330 / 900 |
| Sold by | Jaeger LL2: 68,000 ₽ assembled (limit 2) |

---

## Parts

| Part | What it does | Sold by |
|---|---|---|
| M1873 32.6" .45-70 barrel | The barrel with handguard, bands, cleaning rod and front sight. The rifle needs it. | Jaeger LL2, 14,000 ₽ |
| M1873 rear sight | The standard rear sight. Comes on the assembled rifle. | Jaeger LL2, 1,200 ₽ |
| M1873 scout rail mount | Replaces the rear sight. Takes 19 compact reflex and holographic sights, and has a ghost ring on its front end for aiming with nothing on the rail. | Jaeger LL3, 4,400 ₽ |

The six .45-70 Government rounds are sold by Jaeger from LL2 to LL4.

---

## Build from source

Needs the .NET 10 SDK.

```sh
dotnet build M1873.sln -c Release
```

The build writes `M1873.zip` next to the project. It also copies the mod to the SPT install set in `SptModsDir` in `M1873.csproj`, when that folder exists; pass `-p:SptModsDir=<path>` to use another one.

---

## License

[MIT](LICENSE). The license covers the code and the data of the mod; third-party models keep the terms of their authors.
