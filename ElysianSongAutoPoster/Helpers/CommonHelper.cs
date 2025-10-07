using System.ComponentModel;

namespace ElysianSongAutoPoster.Helpers
{
    public static class CommonHelper
    {
        public static DateTime ParseDateTime(string dateTimeString)
        {
            if (string.IsNullOrEmpty(dateTimeString))
            {
                throw new ArgumentException("Date time string cannot be null or empty.", nameof(dateTimeString));
            }

            if (DateTime.TryParse(dateTimeString, out DateTime result))
            {
                return result;
            }
            else
            {
                throw new FormatException($"Unable to parse '{dateTimeString}' as a DateTime.");
            }
        }

        public static bool isToday(DateTime? dateTime)
        {
            DateTime today = DateTime.Today;

            if (dateTime == null)
            {
                return false;
            }

            return dateTime.Value.Year == today.Year && dateTime.Value.Month == today.Month && dateTime.Value.Day == today.Day;
        }

        public static string GetDescription(this Enum value)
        {
            var field = value.GetType().GetField(value.ToString());

            if (field != null && Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute)) is DescriptionAttribute attribute)
            {
                return attribute.Description;
            }

            return value.ToString();
        }
    }
}
