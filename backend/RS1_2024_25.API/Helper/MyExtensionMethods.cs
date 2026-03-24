using System.Text.RegularExpressions;

namespace RS1_2024_25.API.Helper;

public static class MyExtensionMethods
{
    public static string RemoveTags(this string input)
    {
        return Regex.Replace(input, "<.*?>", string.Empty);
    }

    public static List<T> GetRandomElements<T>(this IEnumerable<T> list, int elementsCount)
    {
        return list.OrderBy(arg => Guid.NewGuid()).Take(elementsCount).ToList();
    }

    public static string RandomString(int size)
    {
        System.Text.StringBuilder builder = new System.Text.StringBuilder();
        Random random = new Random();
        char ch;
        for (int i = 0; i < size; i++)
        {
            ch = Convert.ToChar(Convert.ToInt32(Math.Floor(26 * random.NextDouble() + 65)));
            builder.Append(ch);
        }
        return builder.ToString();
    }

    public static byte[] MyParseBase64(this string base64string)
    {
        base64string = base64string.Split(',')[1];
        return Convert.FromBase64String(base64string);
    }

    /// <summary>
    /// Calculates realistic volunteer hours for an event.
    /// Same-day event: actual hour difference (e.g. 09:00–14:00 = 5h).
    /// Multi-day event: 8 hours per calendar day (realistic working day cap).
    /// </summary>
    public static int CalculateEventHours(DateTime startDate, DateTime endDate)
    {
        if (startDate.Date == endDate.Date)
        {
            // Same day — use actual duration
            return (int)Math.Ceiling((endDate - startDate).TotalHours);
        }

        // Multi-day — cap at 8 hours per calendar day
        int numberOfDays = (endDate.Date - startDate.Date).Days + 1;
        return numberOfDays * 8;
    }
}