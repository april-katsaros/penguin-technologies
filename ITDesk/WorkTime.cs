namespace ITDesk;
/// <summary>
/// Author: April Katsaros
/// This class represents the time of a single day when and employee is available
/// </summary>
public class WorkTime {
    private DateTime _dateTime;
    public DateTime DateTime {get; set;}
    private double _duration;
    public double Duration {get; set;}

    /// <summary>
    /// WorkTime constructor which takes all necessary information to create an instance of the object
    /// </summary>
    /// <param name="dateTime">date and time of an employee's working day</param>
    /// <param name="duration">time represeting how long an employee is working for</param>
    public WorkTime(DateTime dateTime, double duration) {
        _dateTime = dateTime;
        _duration = duration;
    }
}