namespace ITDesk;

using System.Text;
using Newtonsoft.Json;

/// <summary>
/// Author: Tin Tran
/// Manages and handles a list of resources
/// </summary>
public class ResourceManager {
    
    [JsonProperty]
    private List<Resource> _resources;
    public List<Resource> Resources => _resources;
    
    /// <summary>
    /// Takes in a list of resources that to initialize the _resources field
    /// </summary>
    /// <param name="resources">List of resources</param>
    public ResourceManager(List<Resource> resources) {
        this._resources = resources;
    }
    
    /// <summary>
    /// Returns a resource from the list of resources if available and does validation
    /// </summary>
    /// <param name="id">Id of a specific resource</param>
    /// <returns>
    /// Returns a resource given an id if the resource is available, if not, return null
    /// </returns>
    public Resource? GetResource(string id) {
        // https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1.find?view=net-9.0
        return this._resources.Find(resource => resource.Id == id);
    } 

    /// <summary>
    /// Inserts a resource to the resource list
    /// Only works for admins and employees
    /// </summary>
    /// <param name="user">The user inserting the resource</param>
    /// <param name="resource">Resource that will be inserted</param>
    /// <exception cref="ArgumentException">
    /// Thrown when the user is not an admin or employee
    /// </exception>
    public void InsertResource(User user, Resource resource) {
        ValidateUserIsNotClient(user);
        this._resources.Add(resource);
    }

    /// <summary>
    /// Deletes a resource from the resource list
    /// Only works for admins and employees
    /// </summary>
    /// <param name="user">The user deleting the resource</param>
    /// <param name="resource">Resource that will be deleted</param>
    /// <exception cref="ArgumentException">
    /// Thrown when the user is not an admin or employee
    /// </exception>
    public void DeleteResource(User user, string id) {
        ValidateUserIsNotClient(user);
        Resource? resourceToDelete = this._resources.Find(resource => resource.Id == id);
        // Early return
        if(resourceToDelete == null) return;
        this._resources.Remove(resourceToDelete);
    }

    /// <summary>
    /// Validates if a user is an admin or not
    /// </summary>
    /// <param name="user">User that will be validated</param>
    /// <exception cref="ArgumentException">Thrown when the user is not an admin or employee</exception>
    private void ValidateUserIsNotClient(User user) {
        if(user is Client) throw new ArgumentException("User must be an Administrator or an Employee to insert a resource");
    }
    
    /// <summary>
    /// Returns a copy of the list of resources for ui purposes
    /// </summary>
    /// <returns>Copy of resources list</returns>
    public List<Resource> GetCopyOfResources() {
        List<Resource> copyResourcesList = new List<Resource>();
        foreach(Resource resource in this._resources) {
            copyResourcesList.Add(ParseResource(resource));
        }
        return copyResourcesList;
    }

    /// <summary>
    /// Parses the resource type for deep copying
    /// </summary>
    /// <param name="resource">Resource that will be copied</param>
    /// <returns>Copy of the resource given</returns>
    private Resource ParseResource(Resource resource) {
        if(resource is CleaningResource) {
            return new CleaningResource((CleaningResource)resource);
        }
        else if(resource is CarResource) {
            return new CarResource((CarResource)resource);
        } 
        return new ToolKitResource((ToolKitResource)resource);
    }

    /// <summary>
    /// Returns the string representations of all the resource being managed by the resource manager
    /// </summary>
    /// <returns>String representations of the resources</returns>
    public override string ToString() {
        StringBuilder builder = new();
        for(int i = 0; i < this._resources.Count; i++) {
            builder.Append($"{this._resources[i]}");
            if(i != this._resources.Count - 1) builder.Append("\n\n");
        }
        return builder.ToString();
    }

}