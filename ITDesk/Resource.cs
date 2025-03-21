namespace ITDesk;

/// <summary>
/// Author: Tin Tran
/// Represents a resource that will be used for tasks 
/// </summary>
public abstract class Resource {
    public string Id {get;}
    public string Name {get;}
    private List<string> _workTimes;
    /// <summary>
    /// Constructor for the resource class, data usually given by database manager
    /// </summary>
    /// <param name="id">Unique id of the resource</param>
    /// <param name="name">The name of the resource</param>
    /// <param name="workTimes">A list of the available work times</param>
    public Resource(string id, string name, List<string> workTimes) {
        this.Id = id;
        this.Name = name;
        this._workTimes = workTimes;
    }
    
    /// <summary>
    /// Copy constructor for the resource class
    /// </summary>
    /// <param name="other">The other resource that this resource will be copying</param>
    public Resource(Resource other) {
        this.Id = other.Id;
        this.Name = other.Name;
        this._workTimes = copyWorkTimes(other._workTimes);
    }

    private List<string> copyWorkTimes(IList<string> workTimes) {
        IList<string> copyWorkTimesList = new List<string>();
        foreach(string workTime in workTimes) copyWorkTimesList.Add(workTime);
        return copyWorkTimesList;
    }
    
    /// <summary>
    /// Checks if the resource is available at a certain time
    /// </summary>
    /// <param name="time">Time checked for availability</param>
    /// <returns>Whether or not the resource is available at the given time</returns>
    public bool CheckAvailability(string time) {
        foreach(string workTime in this._workTimes) {
            if(workTime == time) return true;
        }
        return false;
    }
}