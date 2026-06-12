namespace AadhakiloBackOfficeAPI.Services
{
    public static class DateTimeExtensions
    {
        public static DateTime IST(this DateTime dt)
        {
            return TimeZoneInfo.ConvertTimeBySystemTimeZoneId(dt, "India Standard Time");
        }
    }

}
