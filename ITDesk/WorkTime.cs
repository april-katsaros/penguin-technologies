using System.ComponentModel.DataAnnotations;
using ITDesk.ResourceClasses;
using ITDesk.UserClasses;

namespace ITDesk;
/// <summary>
/// Author: April Katsaros
/// This class represents the time of a single shift that an employee is working for
/// </summary>
public class WorkTime {
    [MaxLength(45)]
    public string Id {get; set;}
    private DateTimeOffset _startTime;
    public DateTimeOffset StartTime {
        get => _startTime;
        set {
            if(EndTime != null) {
                if (DateTimeOffset.Compare(value, EndTime) >= 0) {
                    throw new ArgumentOutOfRangeException("Start time cannot be during or after end time!");
                }
            }
            _startTime = value;
        }
    }
    private DateTimeOffset _endTime;
    public DateTimeOffset EndTime {
        get => _endTime;
        set {
            if(StartTime != null) {
                if (DateTimeOffset.Compare(value, StartTime) <= 0) {
                    throw new ArgumentOutOfRangeException("End time cannot be during or before start time!");
                }
            }
            _endTime = value;
        }
    }

    public List<Employee> Employees { get; set; } = new();
    public List<Resource> Resources { get; set; } = new();
    /// <summary>
    /// WorkTime constructor which takes all necessary information to create an instance of the object
    /// </summary>
    /// <param name="startTime">date and time representing when an employee's shift starts</param>
    /// <param name="endTime">date and time representing when an employee's shift ends</param>
    public WorkTime(DateTime startTime, DateTime endTime)
    {
        Id = $"WorkTime_{Guid.NewGuid()}";
        _startTime = new DateTimeOffset(startTime, TimeSpan.Zero);
        EndTime = new DateTimeOffset(endTime, TimeSpan.Zero);
    }

    /// <summary>
    /// Copy constructor for WorkTime
    /// </summary>
    /// <param name="workTime">previous WorkTime object to be copied</param>
    public WorkTime(WorkTime workTime)
    {
        Id = workTime.Id;
        StartTime = workTime.StartTime;
        EndTime = workTime.EndTime;
    }

    /// <summary>
    /// Empty constructor needed for json parsing
    /// </summary>
    public WorkTime(){}

    public override string ToString(){
        return $"{StartTime.ToString("yyyy/MM/dd HH:mm:ss")} - {EndTime.ToString("yyyy/MM/dd HH:mm:ss")}";
    }
}