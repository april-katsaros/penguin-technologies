using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using ITDesk.EventClasses;
using Microsoft.EntityFrameworkCore;

namespace ITDesk.ResourceClasses;

/// <summary>
/// Author: Tin Tran
/// Represents a resource that will be used for tasks 
/// </summary>
public abstract class Resource {
    private string _id;
    public string Id {
        get => _id;
        init {
            if(value.Trim().Length == 0) throw new ArgumentException("The Id cannot be empty.");
            _id = value;
        }
    }
    [NotMapped]
    private string _name;
    public string Name {
        get => _name;
        init {
            if(value.Trim().Length == 0) throw new ArgumentException("The Name cannot be empty.");
            _name = value;
        }
    }

    public List<Event> Events { get; set; } = new();

    public List<WorkTime> WorkTimes { get; set; } = new();

    /// <summary>
    /// Constructor for the resource class
    /// </summary>
    /// <param name="id">Unique id of the resource</param>
    /// <param name="name">The name of the resource</param>
    /// <param name="workTimes">A list of the available work times</param>
    public Resource(string id, string name, List<WorkTime> workTimes) {
        this.Id = $"Resource_{Guid.NewGuid()}";
        this.Name = name;
        this.WorkTimes = workTimes;
    }
    
    /// <summary>
    /// Empty constructor that should only be used for jsonConversion
    /// </summary>
    public Resource(){}

    /// <summary>
    /// Constructor for the resource class, without taking in a list of work times
    /// </summary>
    /// <param name="id">Unique id of the resource</param>
    /// <param name="name">The name of the resource</param>
    public Resource(string id, string name) {
        this.Id = $"Resource_{Guid.NewGuid()}";
        this.Name = name;
        this.WorkTimes = new List<WorkTime>();
    }
    
    /// <summary>
    /// Copy constructor for the resource class
    /// </summary>
    /// <param name="other">The other resource that this resource will be copying</param>
    public Resource(Resource other) {
        this.Id = other.Id;
        this.Name = other.Name;
        this.WorkTimes = CopyWorkTimes(other.WorkTimes);
    }

    /// <summary>
    /// Creates a deep copy of the work times list
    /// </summary>
    /// <param name="workTimes">The list that will be copied</param>
    /// <returns>List of copied work times</returns>
    private List<WorkTime> CopyWorkTimes(List<WorkTime> workTimes) {
        List<WorkTime> copyWorkTimesList = new List<WorkTime>();
        foreach(WorkTime workTime in workTimes) copyWorkTimesList.Add(new WorkTime(workTime));
        return copyWorkTimesList;
    }
    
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