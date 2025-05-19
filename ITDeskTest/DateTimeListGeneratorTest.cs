using ITDesk;

namespace ITDeskTest;

/// <summary>
/// Author: Khymari Sandy
/// Test class for DateTimeListGenerator
/// </summary>
[TestClass]
public class DateTimeListGeneratorTest
{
    /// <summary>
    /// Tests if a proper list of Worktimes is created
    /// </summary>
    [TestMethod]
    public void TestDateTimeListGenerator()
    {
        int startHour = 9;
        int endHour = 17;
        int startMinute = 0;
        int endMinute = 30;
        int endYear = 2026;
        
        List<WorkTime> t = DateTimeListGenerator.GenerateWorkTimes(startHour, startMinute, endHour, endMinute, endYear);
        foreach (WorkTime w in t)
        {
            if (w.StartTime.Hour != startHour || w.StartTime.Minute != startMinute || w.EndTime.Hour != endHour || w.EndTime.Minute != endMinute)
                Assert.Fail();
            
        }
        
        int currDay = DateTime.Now.AddDays(1).Day;
        int currMonth = DateTime.Now.Month;
        int currYear = DateTime.Now.Year;
        int dex = 0;
        for (int year = currYear; year <= endYear; year++)
        {
            for (int month = currMonth; month <= 12; month++)
            {
                int days = DateTime.DaysInMonth(year, month);
                for (int day = currDay; day <= days; day++)
                {
                    DateTime dt = new DateTime(year, month, day);
                    if (dt.DayOfWeek == DayOfWeek.Sunday || dt.DayOfWeek == DayOfWeek.Saturday) continue;
                    if (t[dex].StartTime.Day != day || t[dex].StartTime.Month != month || t[dex].StartTime.Year != year ||
                        t[dex].EndTime.Day != day || t[dex].EndTime.Month != month || t[dex].EndTime.Year != year)
                        Assert.Fail($"Expected {dex} iteration: Year = {year}, Month = {month}, Day = {day}\nGot: Year = {t[dex].StartTime.Year}, Month = {t[dex].StartTime.Month}, Day = {t[dex].StartTime.Day}");
                    dex++;
                }
                currDay = 1;
            }
            currMonth = 1;
        }
        if (t[t.Count - 1].EndTime.Year != endYear || t[t.Count - 1].StartTime.Year != endYear)
            Assert.Fail();
    }
}