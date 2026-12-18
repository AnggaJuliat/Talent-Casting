using System.Globalization;

namespace TalentCasting.Extention
{
    public static class StringExtentions
    {
        public static string ToIDR(this decimal value)
        {
            return $"IDR {value.ToString("N0", new CultureInfo("id-ID"))},-";
        }

        public static string ToIDDate(this DateTime dt)
        {
            return dt.ToString("dd/MM/yyyy", new CultureInfo("id-ID"));
        }
    }

}
