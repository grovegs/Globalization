using GroveGames.DependencyInjection;

namespace GroveGames.Globalization.Unity
{
    public static class GlobalizationContainerBuilderExtensions
    {
        public static IContainerBuilder AddLocale(this IContainerBuilder builder)
        {
            return builder.AddSingleton<ILocale, UnityLocale>();
        }
    }
}
