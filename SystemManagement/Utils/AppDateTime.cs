using System;

namespace SystemManagement
{
    public static class AppDateTime
    {
        public static DateTime VietNamNow()
        {
            try
            {
                TimeZoneInfo vnZone = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");
                return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, vnZone);
            }
            catch
            {
                return DateTime.UtcNow.AddHours(7);
            }
        }
    }
}