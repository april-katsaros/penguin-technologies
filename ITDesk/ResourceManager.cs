namespace ITDesk;

using System.Text;

/// <summary>
/// Author: Tin Tran
/// Manages and handles a list of resources
/// </summary>
public class ResourceManager {
    private IList<Resource> _resources;
    
    /// <summary>
    /// Takes in a list of resources that to initialize the _resources field
    /// </summary>
    /// <param name="resources">List of resources</param>
    public ResourceManager(IList<Resource> resources) {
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
        foreach(Resource resource in this._resources) {
            if(resource.id == id) return resource;
        }
        return null;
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
        if(user is Client) throw new ArgumentException("User must be an Administrator or an Employee to insert a resource");
        this._resources.Add(resource);
    }

    /// <summary>
    /// Returns a copy of the list of resources for ui purposes
    /// </summary>
    /// <returns>Copy of resources list</returns>
    public IList<Resource> GetCopyOfResources() {
        IList<Resource> copyResourcesList = new List<Resource>();
        foreach(Resource resource in this._resources) {
            Resource copyResource = new Resource(resource);
            copyResourcesList.Add(copyResource);
        }
        return copyResourcesList;
    }

    /// <summary>
    /// Returns the string representations of all the resource being managed by the resource manager
    /// </summary>
    /// <returns>String representations of the resources</returns>
    public override string ToString() {
        StringBuilder builder = new();
        foreach(Resource resource in this._resources) builder.Append($"{resource}\n");
        return builder.ToString();
    }

}