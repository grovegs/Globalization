using GroveGames.DependencyInjection;
using NUnit.Framework;

namespace GroveGames.Globalization.Unity.Tests
{
    public sealed class GlobalizationContainerBuilderExtensionsTests
    {
        [Test]
        public void AddLocale_Always_ResolvesUnityLocale()
        {
            var builder = new ContainerBuilder();
            builder.AddLocale();
            var container = builder.Build();

            var locale = container.Resolve<ILocale>();
            container.Dispose();

            Assert.That(locale, Is.TypeOf<UnityLocale>());
        }
    }
}
