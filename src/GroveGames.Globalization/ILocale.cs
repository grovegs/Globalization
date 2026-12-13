namespace GroveGames.Globalization;

public interface ILocale
{
    public bool TryGetRegionCode(out string regionCode);
}
