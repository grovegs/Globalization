using GroveGames.Globalization.Unity.Testing;
using NUnit.Framework;

namespace GroveGames.Globalization.Unity.Tests
{
    public sealed class UnityLocaleTests
    {
        [TestCase("DE", "DE")]
        [TestCase("tr", "TR")]
        [TestCase("Gb", "GB")]
        public void TryNormalize_TwoLetters_ReturnsTheUppercaseCode(string value, string expected)
        {
            var isRead = UnityLocale.TryNormalize(value, out var regionCode);

            Assert.That(isRead, Is.True);
            Assert.That(regionCode, Is.EqualTo(expected));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("D")]
        [TestCase("DEU")]
        [TestCase("419")]
        [TestCase("D1")]
        public void TryNormalize_NotTwoLetters_ReturnsFalseAndEmpty(string? value)
        {
            var isRead = UnityLocale.TryNormalize(value, out var regionCode);

            Assert.That(isRead, Is.False);
            Assert.That(regionCode, Is.Empty);
        }

        [TestCase("en-US", "US")]
        [TestCase("zh-Hans-CN", "CN")]
        [TestCase("de", null)]
        [TestCase("", null)]
        public void ReadCultureRegionCode_CultureName_ReturnsItsLastPart(string cultureName, string? expected)
        {
            var regionCode = UnityLocale.ReadCultureRegionCode(cultureName);

            Assert.That(regionCode, Is.EqualTo(expected));
        }

        [Test]
        public void TryGetRegionCode_InTheEditor_ReturnsAnUppercaseCodeOrNothing()
        {
            var locale = new UnityLocale();

            var isRead = locale.TryGetRegionCode(out var regionCode);

            Assert.That(regionCode, isRead ? Does.Match("^[A-Z]{2}$") : Is.Empty);
        }

        [Test]
        public void FakeLocale_RegionCodeSet_ReturnsIt()
        {
            var locale = new FakeLocale();
            locale.SetRegionCode("FR");

            var isRead = locale.TryGetRegionCode(out var regionCode);

            Assert.That(isRead, Is.True);
            Assert.That(regionCode, Is.EqualTo("FR"));
        }

        [Test]
        public void FakeLocale_NothingSet_ReturnsFalse()
        {
            var locale = new FakeLocale();

            var isRead = locale.TryGetRegionCode(out var regionCode);

            Assert.That(isRead, Is.False);
            Assert.That(regionCode, Is.Empty);
        }
    }
}
