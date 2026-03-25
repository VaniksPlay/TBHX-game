using System.Globalization;

namespace HeroTrust.Core
{
    /// <summary>
    /// Formatting rules (anime-like, no unnecessary zeros):
    /// - < 1,000,000: show full number with spaces (no 'k')
    /// - 1,000,000 .. 999,999,999: "X млн Yк" (Y in thousands; omit if 0)
    /// - >= 1,000,000,000: "X млрд Yмлн" (Y in millions; omit if 0)
    /// </summary>
    public static class TrustFormatter
    {
        private static readonly CultureInfo Ru = new CultureInfo("ru-RU");

        public static string Format(long trust)
        {
            if (trust < 1_000_000)
            {
                return trust.ToString("N0", Ru);
            }

            if (trust < 1_000_000_000)
            {
                long millions = trust / 1_000_000;
                long thousands = (trust % 1_000_000) / 1_000;

                if (thousands == 0) return $"{millions} млн";
                return $"{millions} млн {thousands}к";
            }
            else
            {
                long billions = trust / 1_000_000_000;
                long millions = (trust % 1_000_000_000) / 1_000_000;

                if (millions == 0) return $"{billions} млрд";
                return $"{billions} млрд {millions}млн";
            }
        }
    }
}
