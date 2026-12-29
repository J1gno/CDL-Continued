![Choose Deal Locations - Continued: a rewritten mod for Schedule I](assets/header.jpg)

# Choose Deal Locations - Continued

Pick where to meet your customers. When you accept a deal in the phone's Messages app, a list of meeting spots opens. Choose one, then choose the time as usual.

## Credits

This is a rewrite of **[Choose Deal Location On Accept](https://github.com/Meiscool125/ScheduleOneChooseDealLocationOnAccept)** by **meiscool125**, made with help from **JumbleBumble**. The idea and the original mod are theirs. The author allows modified re-uploads that credit them, link that page and use a name like this one. They are not involved in this version, so please report problems here, not to them.

## What's new compared to the original

- Works with Schedule I 0.4.9 (Il2Cpp) and MelonLoader 0.7.5.
- The list is part of the phone, not a window drawn over the game.
- Spots are grouped by region, and a tag shows how many of your own deals are planned there. Deals your hired dealers handle are not counted.
- Follows the game's language: English, German, Spanish, French, Italian, Portuguese (Brazil), Japanese and Chinese (Simplified).
- The customer's own spot is shown at the top, so you can see it before you agree or choose another.
- X, Escape or right-click takes you back to the conversation.
- Co-op: joining players can choose too, if the host also has this mod. Without it on the host, they get the normal game.

## Requirements

- Schedule I 0.4.9, the normal (Il2Cpp) version
- [MelonLoader](https://melonwiki.xyz/) 0.7.5
- [S1API (Forked)](https://www.nexusmods.com/schedule1/mods/1194) 3.3.0 or newer

## Install

Put `CDL-Continued.dll` in the game's `Mods` folder. Remove the original mod first: both change the same step.

## Settings

| Setting | Default | |
|---|---|---|
| Choose deal locations | On | Off: the customer decides, as in the normal game. |
| Hide locked regions | Off | Only list spots in regions you have unlocked. |

Change them in [Mod Manager & Phone App](https://www.nexusmods.com/schedule1/mods/397), [ModManagerPlus](https://www.nexusmods.com/schedule1/mods/3416) or `UserData/MelonPreferences.cfg`. Both managers are optional, and changes work right away.

## Good to know

- With a controller you get the normal game, because the list needs a mouse.
- The tutorial is unchanged.
- The mod adds nothing to your save, so you can remove it at any time.

## Building

```powershell
dotnet build -c Release CDL-Continued.csproj
```

This also copies the DLL into the game's `Mods` folder. Add `-p:CopyToMods=false` to skip that, or `-p:ScheduleIPath="D:\..."` if the game is somewhere else. `dotnet run --project tests` checks the co-op message format and the translations.

## License

[GPL-3.0](LICENSE). If you share your own version, also follow the original author's terms: credit meiscool125 in the description, link the [original GitHub page](https://github.com/Meiscool125/ScheduleOneChooseDealLocationOnAccept), and pick a name that can't be mistaken for the original.
