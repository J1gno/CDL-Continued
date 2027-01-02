<div align="center">

![Choose Deal Locations - Continued: a rewritten mod for Schedule I](assets/header.jpg)

# Choose Deal Locations - Continued

**Meet your customers where you want.**<br>
Accept a deal, pick a spot on your phone, then pick the time.

[![Version](https://img.shields.io/badge/dynamic/xml?url=https%3A%2F%2Fraw.githubusercontent.com%2FJ1gno%2FCDL-Continued%2Fmain%2FCDL-Continued.csproj&query=%2F%2FVersion&label=version&color=4580b0)](CDL-Continued.csproj)
[![Schedule I 0.4.9 (Il2Cpp)](https://img.shields.io/badge/Schedule%20I-0.4.9%20%28Il2Cpp%29-5a9e3d)](https://store.steampowered.com/app/3164500/Schedule_I/)
[![MelonLoader 0.7.5](https://img.shields.io/badge/MelonLoader-0.7.5-d9534f)](https://melonwiki.xyz/)
[![S1API Forked 3.3.0+](https://img.shields.io/badge/S1API%20%28Forked%29-3.3.0%2B-8a63d2)](https://www.nexusmods.com/schedule1/mods/1194)<br>
[![License](https://img.shields.io/github/license/J1gno/CDL-Continued?color=blue)](LICENSE)
[![Last commit](https://img.shields.io/github/last-commit/J1gno/CDL-Continued)](https://github.com/J1gno/CDL-Continued/commits/main)
[![Open issues](https://img.shields.io/github/issues/J1gno/CDL-Continued)](https://github.com/J1gno/CDL-Continued/issues)

[Features](#features) · [Install](#install) · [Settings](#settings) · [Good to know](#good-to-know) · [Building](#building) · [Credits](#credits)

<img src="assets/screenshot.jpg" alt="The list of meeting spots on the phone, and a spot tagged with one planned deal" width="620">

</div>

> [!NOTE]
> This is a rewrite of **[Choose Deal Location On Accept](https://github.com/Meiscool125/ScheduleOneChooseDealLocationOnAccept)** by **meiscool125**, made with help from **JumbleBumble**. The idea and the original mod are theirs.

## Features

- **Built into the phone.** The list opens right in the Messages app and matches the game's look.
- **See the customer's pick.** Their spot is at the top. Press it to agree, or choose your own below.
- **Sorted by region**, so the right part of town is quick to find.
- **Busy spots are marked** with how many of your own deals are planned there. Deals your hired dealers handle are not counted.
- **Works in co-op.** Joining players can choose too, if the host also has the mod.
- **Follows the game's language:** English, German, Spanish, French, Italian, Portuguese (Brazil), Japanese and Chinese (Simplified).
- **Safe to remove.** Nothing is added to your save, and deals you already accepted keep their spot.

## Install

1. Install [MelonLoader](https://melonwiki.xyz/) 0.7.5 and [S1API (Forked)](https://www.nexusmods.com/schedule1/mods/1194) 3.3.0 or newer.
2. Remove the original Choose Deal Location mod if you have it. The two don't work together.
3. Put `CDL-Continued.dll` in the `Mods` folder inside your Schedule I folder.

## Settings

| Setting | Default | What it does |
|---|:---:|---|
| Choose deal locations | On | Turn it off to let customers decide, as in the normal game. |
| Hide locked regions | Off | Only list spots in regions you have unlocked. |

Change them in [Mod Manager - Phone App](https://www.nexusmods.com/schedule1/mods/397), [ModManagerPlus](https://www.nexusmods.com/schedule1/mods/3416) or `UserData/MelonPreferences.cfg`. Both managers are optional.

## Good to know

- **Going back:** press X, Escape or right-click to return to the conversation.
- **Co-op:** if the host doesn't have the mod, joining players get the normal game.
- **Controller:** move with the D-pad or left stick, press A to choose and B to go back.
- **Tutorial:** unchanged.
- **Mono:** the "alternate" version of the game is not supported.

## Building

```powershell
dotnet build -c Release CDL-Continued.csproj
```

This also copies the DLL into the game's `Mods` folder.

| Option | Use it when |
|---|---|
| `-p:CopyToMods=false` | you don't want the DLL copied |
| `-p:ScheduleIPath="D:\..."` | the game is installed somewhere else |

`dotnet run --project tests` checks the co-op message format and the translations.

## Credits

- **Original mod:** [Choose Deal Location On Accept](https://github.com/Meiscool125/ScheduleOneChooseDealLocationOnAccept) by **meiscool125**, with help from **JumbleBumble**
- **This version:** [J1gno](https://github.com/J1gno)

The original author allows modified re-uploads that credit them, link their page and use a name like this one. They are not involved in this version, so please [report problems here](https://github.com/J1gno/CDL-Continued/issues), not to them.

## License

[GPL-3.0](LICENSE). If you share your own version, also follow the original author's terms: credit meiscool125 in the description, link the [original GitHub page](https://github.com/Meiscool125/ScheduleOneChooseDealLocationOnAccept), and pick a name that can't be mistaken for the original.
