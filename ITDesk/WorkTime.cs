namespace ITDesk;
/// <summary>
/// Author: April Katsaros
/// This class represents the time of a single shift that an employee is working for
/// </summary>
public class WorkTime {
    private DateTime _startTime;
    public DateTime StartTime {get; set;}
    private DateTime _endTime;
    public DateTime EndTime {get; set;}

    /// <summary>
    /// WorkTime constructor which takes all necessary information to create an instance of the object
    /// </summary>
    /// <param name="startTime">date and time representing when an employee's shift starts</param>
    /// <param name="endTime">date and time representing when an employee's shift ends</param>
    public WorkTime(DateTime startTime, DateTime endTime) {
        StartTime = startTime;
        EndTime = endTime;
    }

    /// <summary>
    /// Copy constructor for WorkTime
    /// </summary>
    /// <param name="workTime">previous WorkTime object to be copied</param>
    public WorkTime(WorkTime workTime) {
        StartTime = workTime.StartTime;
        EndTime = workTime.EndTime;
    }
}