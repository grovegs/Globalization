---
name: grovegames-globalization
description: Rules for formatting numbers, percentages, durations and Roman numerals for the player, and for reading the device region, with GroveGames.Globalization. Use when writing or reviewing code that turns a value into text for a label, such as a price, a balance, a bonus, a timer, a countdown or a tier, or that depends on the device region.
---

# Using GroveGames.Globalization

Rules for game code that uses this package. They hold in every game. The API is in the package's `README.md`.

- Every number, percentage and duration the player sees goes through a formatter of this package. Never call `ToString` with a format string, and never write a suffix table in game code.
- For text that changes often, such as a timer or a balance, call `TryFormat` into a `stackalloc char[X.MaxLength]` buffer and hand the span to the label. `Format` allocates a string; use it only for text that is set once.
- A method that takes display text should also accept `TextInterpolatedStringHandler`, so callers write `$"Stage {number}"` and no string is built. Read `Written`, then call `Dispose`.
- Pick the rounding by meaning: `Floor` for what the player owns, `Ceiling` for what the player must pay, `Nearest` for everything else. A balance must never look larger than it is.
- `PercentFormatter` takes a fraction: pass `0.05` for 5%.
- Text a designer or developer types, such as an amount in a setting or a developer option, is read with the same formatter's `TryParse`, so it uses the notation the player sees (`1.5M`, `10aa`, `1m 30s`). Never parse a suffix table in game code.
- `DurationStyle.Digital` is for a running clock, `DurationStyle.Narrow` for a remaining time or a length.
- Format only when the value changed, not every frame.
- Read the device region through `ILocale.TryGetRegionCode`, never from `CultureInfo` or `RegionInfo` in game code. Handle the false case: some devices have no region. The region is a device setting, not the player's location.

## Unity

- The formatters and `ILocale` are in the `GroveGames.Globalization` namespace. The Unity package adds `UnityLocale`; register it with `builder.AddLocale()` and inject `ILocale`. Tests use `FakeLocale` from `GroveGames.Globalization.Unity.Testing`.
- Format a `BigNumber` with `BigNumberCompactFormatter` and `BigNumberPercentFormatter` from GroveGames.Mathematics. Never convert it to `double` first.
- An asmdef that overrides references lists `GroveGames.Globalization.dll` in its precompiled references.
