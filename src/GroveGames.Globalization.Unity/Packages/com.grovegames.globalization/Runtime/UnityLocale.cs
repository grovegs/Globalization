using System;
using System.Globalization;
#if UNITY_IOS && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif
#if UNITY_ANDROID && !UNITY_EDITOR
using UnityEngine;
#endif

namespace GroveGames.Globalization.Unity
{
    public sealed class UnityLocale : ILocale
    {
        private const int RegionCodeLength = 2;

        public bool TryGetRegionCode(out string regionCode)
        {
            return TryNormalize(ReadRegionCode(), out regionCode);
        }

        internal static bool TryNormalize(string? value, out string regionCode)
        {
            if (value == null || value.Length != RegionCodeLength || !IsAsciiLetter(value[0]) || !IsAsciiLetter(value[1]))
            {
                regionCode = string.Empty;
                return false;
            }

            regionCode = value.ToUpperInvariant();
            return true;
        }

        internal static string? ReadCultureRegionCode(string cultureName)
        {
            var separator = cultureName.LastIndexOf('-');
            return separator < 0 ? null : cultureName.Substring(separator + 1);
        }

        private static bool IsAsciiLetter(char value)
        {
            return (value >= 'A' && value <= 'Z') || (value >= 'a' && value <= 'z');
        }

        private static string? ReadRegionCode()
        {
#if UNITY_IOS && !UNITY_EDITOR
            return GroveGamesGlobalization_CopyRegionCode();
#elif UNITY_ANDROID && !UNITY_EDITOR
            using var localeClass = new AndroidJavaClass("java.util.Locale");
            using var locale = localeClass.CallStatic<AndroidJavaObject>("getDefault");
            return locale.Call<string>("getCountry");
#else
            return ReadCultureRegionCode(CultureInfo.CurrentCulture.Name);
#endif
        }

#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern string? GroveGamesGlobalization_CopyRegionCode();
#endif
    }
}
