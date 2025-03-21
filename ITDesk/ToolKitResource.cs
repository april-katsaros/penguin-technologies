namespace ITDesk;

/// <summary>
/// Author: Tin Tran
/// Class that represents a toolkit resource, which holds specific tools
/// </summary>
public class ToolKitResource : Resource {
    private List<Tool> _tools;
    /// <summary>
    /// Constructor for a toolkit Resource which takes in a list of tools
    /// </summary>
    /// <param name="id">Unique id of the resource</param>
    /// <param name="name">The name of the resource</param>
    /// <param name="workTimes">A list of the available work times</param>
    /// <param name="tools">The tools that this cleaning toolkit resource keeps</param>
    public ToolKitResource(string id, string name, List<string> workTimes, List<Tool> tools) : base(id, name, workTimes) {
        this._tools = tools;
    }

    /// <summary>
    /// Copy constructor for the toolkit Resource
    /// </summary>
    /// <param name="other">The other toolkit resource that will be copied from</param>
    public ToolKitResource(ToolKitResource other) : base(other) {
        this._tools = other._tools;
    }

}