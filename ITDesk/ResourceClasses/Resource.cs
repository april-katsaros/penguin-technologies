using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using ITDesk.DatabaseClasses;
using ITDesk.EventClasses;

namespace ITDesk.ResourceClasses;

/// <summary>
/// Author: Tin Tran
/// Represents a resource that will be used for tasks 
/// </summary>
public abstract class Resource {
    private string _id;
    [MaxLength(45)]
    public string Id {
        get => _id;
        init {
            if(value.Trim().Length == 0) throw new ArgumentException("The Id cannot be empty.");
            _id = value;
        }
    }
    [NotMapped]
    private string _name;
    
    [StringLength(50, MinimumLength = 1)]
    public string Name {
        get => _name;
        init {
            if(value.Trim().Length == 0) throw new ArgumentException("The Name cannot be empty.");
            _name = value;
        }
    }

    public List<Event> Events { get; set; } = new();

    private List<WorkTime> _workTimes = new();
    public List<WorkTime> WorkTimes {
        get => _workTimes;
        set {
            if(value == null) throw new ArgumentException("The work times cannot be null.");
            _workTimes = value;
        }
    }

    /// <summary>
    /// Constructor for the resource class
    /// </summary>
    /// <param name="name">The name of the resource</param>
    /// <param name="workTimes">All the work times that the resource is being used</param>
    public Resource(string name) {
        this.Id = $"Resource_{Guid.NewGuid()}";
        this.Name = name;
    }
    
    /// <summary>
    /// Empty constructor needed for EF
    /// </summary>
    public Resource(){}
    
    /// <summary>
    /// Checks if the resource is available at a certain time
    /// </summary>
    /// <param name="givenTime">Time checked for availability</param>
    /// <returns>Whether or not the resource is available at the given time</returns>
    public bool CheckAvailability(WorkTime givenTime) {
        // https://learn.microsoft.com/en-us/dotnet/standard/datetime/performing-arithmetic-operations
        foreach(WorkTime workTime in this.WorkTimes) {
            // If the given time conflicts with any work time in the list, then it is not available
            bool conflicting = workTime.StartTime < givenTime.EndTime && givenTime.StartTime < workTime.EndTime;
            if(conflicting) return false;
        }
        return true;
    }

    /// <summary>
    /// Returns the string representation of the resource
    /// </summary>
    /// <returns>String representation of the resource</returns>
    public override string ToString() {
        string necessaryInfo = $"Id = {this.Id}\nName = {this.Name}";
        string timeSlotsString = $"\nTime Slots being used = {GetWorkTimesString()}";
        if(this.WorkTimes == null) return necessaryInfo;
        if(this.WorkTimes.Count == 0) return necessaryInfo;
        return necessaryInfo + timeSlotsString;
    }

    /// <summary>
    /// Gets the list of work times and returns the string representations of all the work times
    /// </summary>
    /// <returns>String representation of the work times</returns>
    private string GetWorkTimesString() {
        StringBuilder builder = new StringBuilder();
        if(this.WorkTimes == null) return "";
        if (this.WorkTimes.Count == 0) return "";
        foreach(WorkTime workTime in this.WorkTimes) builder.Append(workTime.ToString());
        return builder.ToString();
    }

}