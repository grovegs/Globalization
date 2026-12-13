## Unity

- The formatters and `ILocale` are in the `GroveGames.Globalization` namespace. The Unity package adds `UnityLocale`; register it with `builder.AddLocale()` and inject `ILocale`. Tests use `FakeLocale` from `GroveGames.Globalization.Unity.Testing`.
- Format a `BigNumber` with `BigNumberCompactFormatter` and `BigNumberPercentFormatter` from GroveGames.Mathematics. Never convert it to `double` first.
- An asmdef that overrides references lists `GroveGames.Globalization.dll` in its precompiled references.
