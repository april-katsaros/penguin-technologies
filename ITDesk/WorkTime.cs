namespace ITDesk;
/// <summary>
/// This class represents the time of a single day when and employee is available
/// </summary>
public class WorkTime {
    private WeekDay _day;
    private double _startTime;
    private double _duration;

    public WorkTime(WeekDay day, double startTime, double duration) {
        _day = day;
        _startTime = startTime;
        _duration = duration;
    }
}