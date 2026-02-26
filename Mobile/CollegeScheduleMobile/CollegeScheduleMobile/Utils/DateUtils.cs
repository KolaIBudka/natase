namespace CollegeScheduleMobile.Utils;

public static class DateUtils
{
    public static (string Start, string End) GetCurrentWeekRange()
    {
        var today = DateTime.Today;
        var start = today.DayOfWeek == DayOfWeek.Sunday ? today.AddDays(1) : today;
        var end = start;
        var daysAdded = 0;

        while (daysAdded < 5) // 6 учебных дней
        {
            end = end.AddDays(1);
            if (end.DayOfWeek != DayOfWeek.Sunday)
                daysAdded++;
        }

        return (start.ToString("yyyy-MM-dd"), end.ToString("yyyy-MM-dd"));
    }
}