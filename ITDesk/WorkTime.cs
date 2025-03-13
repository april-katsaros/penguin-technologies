namespace ITDesk;
/// <summary>
/// Author: April Katsaros
/// This class represents the time of a single day when and employee is available
/// </summary>
public class WorkTime {
    private WeekDay _day;
    public WeekDay Day {get; set;}
    private double _startTime;
    public double StartTime {get; set;}
    private double _duration;
    public double Duration {get; set;}

    /// <summary>
    /// WorkTime constructor which takes all necessary information to create an instance of the object
    /// </summary>
    /// <param name="day">a day which the employee is working</param>
    /// <param name="startTime">time that an employee starts their shift</param>
    /// <param name="duration">time represeting how long an employee is working for</param>
    public WorkTime(WeekDay day, double startTime, double duration) {
        _day = day;
        _startTime = startTime;
        _duration = duration;
    }
}