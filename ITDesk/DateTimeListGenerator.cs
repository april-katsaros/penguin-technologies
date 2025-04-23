namespace ITDesk;

/// <summary>
/// Author: Khymari Sandy
/// This class is what we will use to generate a lot of worktimes at once
/// </summary>
public class DateTimeListGenerator
{
    /// <summary>
    /// This method generates a list of worktimes with the desired times
    /// </summary>
    /// <param name="startHour">The hour a shift should start</param>
    /// <param name="startMinute">The minute a shift should start</param>
    /// <param name="endHour">The hour a shift should end</param>
    /// <param name="endMinute">The minute a shift should end</param>
    /// <param name="endYear">The last year you will be working at Penguin Technologies</param>
    /// <returns>A list of worktimes spanning from now till the <see cref="endYear"/></returns>
    /// <exception cref="Exception">In case the lengths of starts and ends are different, this exception is thrown</exception>
    public static List<WorkTime> GenerateWorkTimes(int startHour, int startMinute, int endHour, int endMinute, int endYear)
    {
        List<DateTime> starts = GenerateDateTimes(startHour, startMinute, endYear);
        List<DateTime> ends = GenerateDateTimes(endHour, endMinute, endYear);
        if (starts.Count != ends.Count)
            throw new Exception("Start and end lists are different lengths.");
        List<WorkTime> workTimes = new List<WorkTime>();
        for (int i = 0; i < starts.Count; i++)
        {
            workTimes.Add(new WorkTime(starts[i], ends[i]));
        }
        return workTimes;
    }

    /// <summary>
    /// This method is used to generate a single list of dates with the same hour and minute that end at the <see cref="endYear"/>
    /// </summary>
    /// <param name="hour">The hour we wish to make the DateTime on</param>
    /// <param name="minute">The minute we wish to make the DateTime on</param>
    /// <param name="endYear">The last year we want</param>
    /// <returns>A list of datetimes taht span the desired length</returns>
    private static List<DateTime> GenerateDateTimes(int hour, int minute, int endYear)
    {
        List<DateTime> times = new();
        DateTime currentTime = DateTime.Now.AddDays(1);
        for (int year = currentTime.Year; year <= endYear; year++)
        {
            for (int month = currentTime.Month; month <= 12; month++)
            {
                int daysInMonth = DateTime.DaysInMonth(year, month);
                for (int day = currentTime.Day; day <= daysInMonth; day++)
                {
                    DateTime date = new DateTime(year, month, day, hour, minute, 0);
                    if (date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday)
                        continue;
                    times.Add(date);
                }
                currentTime = currentTime.AddDays(-currentTime.Day + 1);
            }
            currentTime = currentTime.AddMonths(-currentTime.Month + 1);
        }
        return times;
    }
}