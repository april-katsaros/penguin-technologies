namespace ITDesk;

/// <summary>
/// Author: Tin Tran
/// Class that represents a toolkit resource, which holds specific tools
/// </summary>
public class ToolKitResource : Resource {
    private List<Tool> tools;
    /// <summary>
    /// Constructor for a toolkit Resource which takes in a list of tools
    /// </summary>
    /// <param name="id">Unique id of the resource</param>
    /// <param name="name">The name of the resource</param>
    /// <param name="usedTimeSlot">The time slot that the resource will be reserved for</param>
    /// <param name="tools">The tools that this cleaning toolkit resource keeps</param>
    public ToolKitResource(string id, string name, WorkTime? usedTimeSlot, List<Tool> tools) {}

}