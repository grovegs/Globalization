namespace GroveGames.Globalization.Unity.Testing
{
    public sealed class FakeLocale : ILocale
    {
        private string _regionCode = string.Empty;

        public void SetRegionCode(string regionCode)
        {
            _regionCode = regionCode;
        }

        public bool TryGetRegionCode(out string regionCode)
        {
            regionCode = _regionCode;
            return regionCode.Length > 0;
        }
    }
}
