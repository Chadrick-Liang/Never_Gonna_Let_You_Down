public static class AssetValueFormatter
{
    private const int CurrencyPerPoint = 1000;

    public static string Format(int points)
    {
        long value = (long)points * CurrencyPerPoint;
        return $"${value:N0}";
    }
}
