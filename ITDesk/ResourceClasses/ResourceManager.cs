using System.Text;
using ITDesk.UserClasses;
using ITDesk.DatabaseClasses;

namespace ITDesk.ResourceClasses;

/// <summary>
/// Author: Tin Tran
/// Manages and handles a list of resources
/// </summary>
public class ResourceManager {
    
    private ITDeskContext _context = new ITDeskContext();

    /// <summary>
    /// Constructor for the resource manager
    /// <param name="context">The context of the database</param>
    /// </summary>
    public ResourceManager(ITDeskContext context) {
        _context = context;
    }
    
    /// <summary>
    /// Returns a resource from the database if available
    /// </summary>
    /// <param name="id">Id of a specific resource</param>
    /// <exception cref="ArgumentException">
    /// Thrown when the user is not found in the database
    /// </exception>
    /// <returns>
    /// Returns a resource given an id if the resource is available, if not, return null
    /// </returns>
    public Resource? GetResource(string id) {
        Resource? resource = _context.Resources.FirstOrDefault(r => r.Id == id);
        if(resource == null) throw new ArgumentException("Resource not found");
        return resource;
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
        _context.Resources.Add(resource);
        _context.SaveChanges();
    }

    /// <summary>
    /// Updates a resource in the resource list
    /// Only works for admins and employees
    /// </summary>
    /// <param name="user">The user updating the resource</param>
    /// <param name="resource">Resource that will be updated</param>
    /// <exception cref="ArgumentException">
    /// Thrown when the user is not an admin or employee or if the resource is not found
    /// </exception>
    public void UpdateResource(User user, Resource resource) {
        ValidateUserIsNotClient(user);
        var existing = _context.Resources.Find(resource.Id);
        if (existing == null)
            throw new ArgumentException("Resource not found.");
        _context.Resources.Update(resource);
        _context.SaveChanges();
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
        Resource? resource = GetResource(id);
        _context.Resources.Remove(resource);
        _context.SaveChanges();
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
    /// Returns a list of all the resources being managed by the resource manager
    /// </summary>
    /// <returns>The list of all the resources</returns>
    public List<Resource> GetResources() {
        List<Resource> resources = _context.Resources.ToList();
        SetProductInfosForCleaningResources(resources);
        return resources;
    }

    /// <summary>
    /// Sets the product infos for cleaning resources
    /// </summary>
    /// <param name="resources">List of overall resources</param>
    private void SetProductInfosForCleaningResources(List<Resource> resources) {
        foreach(Resource resource in resources) {
            if(resource is CleaningResource cleaningResource) {
                cleaningResource.Products = _context.ProductInfos.Where(p => p.CleaningResourceId == resource.Id).ToList();
            }
        }
    }

}