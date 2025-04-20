using System.ComponentModel.DataAnnotations;
using System.Text;
using ITDesk.DatabaseClasses;
using Newtonsoft.Json;

namespace ITDesk.ResourceClasses;

/// <summary>
/// Author: Tin Tran
/// Class that represents a toolkit resource, which holds specific tools
/// </summary>
public class ToolKitResource : Resource
{
    [Required]
    public List<Tool> Tools { get; set; } = null!;

    /// <summary>
    /// Constructor for a toolkit Resource which takes in a list of tools
    /// </summary>
    /// <param name="context">The context of the database</param>
    /// <param name="name">The name of the resource</param>
    /// <param name="tools">The tools that this cleaning toolkit resource keeps</param>
    public ToolKitResource(ITDeskContext context, string name, List<Tool> tools) : base(context, name) {
        this.Tools = tools;
    }
    
    /// <summary>
    /// Empty constructor that should only be used for jsonConversion
    /// </summary>
    public ToolKitResource(){}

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
        foreach(Tool tool in this.Tools) builder.Append($"\n{tool}");
        return builder.ToString();
    }

}