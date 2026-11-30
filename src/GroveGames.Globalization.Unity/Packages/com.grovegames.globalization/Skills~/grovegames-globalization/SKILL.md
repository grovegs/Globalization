---
name: grovegames-globalization
description: Rules for formatting numbers, percentages, durations and Roman numerals for the player with GroveGames.Globalization. Use when writing or reviewing code that turns a value into text for a label, such as a price, a balance, a bonus, a timer, a countdown or a tier.
---

# Using GroveGames.Globalization

Rules for game code that uses this package. They hold in every game. The API is in the package's `README.md`.

- Every number, percentage and duration the player sees goes through a formatter of this package. Never call `ToString` with a format string, and never write a suffix table in game code.
- For text that changes often, such as a timer or a balance, call `TryFormat` into a `stackalloc char[X.MaxLength]` buffer and hand the span to the label. `Format` allocates a string; use it only for text that is set once.
- A method that takes display text should also accept `TextInterpolatedStringHandler`, so callers write `$"Stage {number}"` and no string is built. Read `Written`, then call `Dispose`.
- Pick the rounding by meaning: `Floor` for what the player owns, `Ceiling` for what the player must pay, `Nearest` for everything else. A balance must never look larger than it is.
- Round a price that is computed, not authored, with `CompactFormatter.Round(price, NumberRounding.Ceiling)` when it is computed, so the price is exactly what its label shows and the shown balance reaches the shown price exactly when the player can pay.
- `PercentFormatter` takes a fraction: pass `0.05` for 5%.
- Text a designer or developer types, such as an amount in a setting or a developer option, is read with the same formatter's `TryParse`, so it uses the notation the player sees (`1.5M`, `10aa`, `1m 30s`). Never parse a suffix table in game code.
- `DurationStyle.Digital` is for a running clock, `DurationStyle.Narrow` for a remaining time or a length.
- Format only when the value changed, not every frame.

## Unity

- The formatters are in the `GroveGames.Globalization` namespace. The Unity package adds no types.
- Format a `BigNumber` with `BigNumberCompactFormatter` and `BigNumberPercentFormatter` from GroveGames.Mathematics. Never convert it to `double` first.
- An asmdef that overrides references lists `GroveGames.Globalization.dll` in its precompiled references.
