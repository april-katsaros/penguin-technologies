namespace ITDesk;

/// <summary>
/// Author: Tin Tran
/// Manages and handles a list of resources
/// </summary>
public class ResourceManager {
    private IList<IResource> _resources;
    
    /// <summary>
    /// Takes in a list of resources that would be passed in from the database manager
    /// to initialize the _resources field
    /// </summary>
    /// <param name="resources">List of resources from the database manager</param>
    public ResourceManager(IList<IResource> resources) {}
    
    /// <summary>
    /// Returns a resource from the list of resources if available and does validation
    /// </summary>
    /// <param name="id">Id of a specific resource</param>
    /// <returns>
    /// Returns a resource given an id if the resource is available, if not, return null
    /// </returns>
    public IResource? GetResource(string id) {}

    /// <summary>
    /// Inserts a resource to the resource list and updates the resource list in the database as well
    /// Only works if the user is an admin
    /// </summary>
    /// <param name="user">User to check if they are an admin or not</param>
    /// <param name="resource">Resource that will be inserted</param>
    public void InsertResource(IUser user, IResource resource) {}

    /// <summary>
    /// Returns a resource to a list once it is finished being used in a task
    /// </summary>
    /// <param name="resource">Resource that will be returned</param>
    public void ReturnResourceToList(IResource resource) {}

    /// <summary>
    /// Returns a copy of the list of resources for ui purposes
    /// </summary>
    /// <returns>Copy of resources list</returns>
    public IList<IResource> GetCopyOfResources() {}

}