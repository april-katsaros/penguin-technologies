using System.Text;
using Newtonsoft.Json;

namespace ITDesk.ResourceClasses;

/// <summary>
/// Author: Tin Tran
/// Class that represents a toolkit resource, which holds specific tools
/// </summary>
public class ToolKitResource : Resource {
    
    [JsonProperty]
    private List<Tool> _tools;
    public List<Tool> Tools => _tools;

    /// <summary>
    /// Constructor for a toolkit Resource which takes in a list of tools
    /// </summary>
    /// <param name="id">Unique id of the resource</param>
    /// <param name="name">The name of the resource</param>
    /// <param name="workTimes">A list of the available work times</param>
    /// <param name="tools">The tools that this cleaning toolkit resource keeps</param>
    public ToolKitResource(string id, string name, List<WorkTime> workTimes, List<Tool> tools) : base(id, name, workTimes) {
        this._tools = tools;
    }
    
    /// <summary>
    /// Empty constructor that should only be used for jsonConversion
    /// </summary>
    public ToolKitResource(){}

    /// <summary>
    /// Constructor for a toolkit Resource which does not take in a list of work times
    /// </summary>
    /// <param name="id">Unique id of the resource</param>
    /// <param name="name">The name of the resource</param>
    /// <param name="tools">The tools that this cleaning toolkit resource keeps</param>
    public ToolKitResource(string id, string name, List<Tool> tools) : base(id, name) {
        this._tools = tools;
    }

    /// <summary>
    /// Copy constructor for the toolkit Resource
    /// </summary>
    /// <param name="other">The other toolkit resource that will be copied from</param>
    public ToolKitResource(ToolKitResource other) : base(other) {
        this._tools = other._tools;
    }

    /// <summary>
    /// Returns the string representation of the toolkit resource
    /// </summary>
    /// <returns>String representation of the toolkit resource</returns>
    public override string ToString() {
        return base.ToString() + ToolsToString();
    }

    /// <summary>
    /// Returns the string representation of all the tools being used by the toolkit resource
    /// </summary>
    /// <returns>String representation of all the tools in the tools list</returns>
    private string ToolsToString() {
        StringBuilder builder = new();
        foreach(Tool tool in this._tools) builder.Append($"\n{tool}");
        return builder.ToString();
    }

}