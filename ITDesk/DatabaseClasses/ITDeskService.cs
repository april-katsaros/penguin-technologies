using ITDesk.ResourceClasses;
using ITDesk.UserClasses;
using Microsoft.EntityFrameworkCore;

namespace ITDesk.DatabaseClasses;

/// <summary>
/// Author: Tin Tran
/// This class is used to manage operations in the app and database.
/// </summary>
public class ITDeskService {
    private ITDeskContext _context;

    /// <summary>
    /// Constructor for the ITDeskService class.
    /// </summary>
    /// <param name="context">The database context that will be manipulated</param>
    public ITDeskService(ITDeskContext context) {
        _context = context;
    }

    /// <summary>
    /// This method is used to add a client to the database.
    /// </summary>
    /// <param name="id">The id of the client</param>
    /// <param name="userName">The username of the client</param>
    /// <param name="firstName">The first name of the client</param>
    /// <param name="lastName">The last name of the client</param>
    /// <param name="pronouns">The pronouns of the client</param>
    /// <param name="dateOfBirth">The birthdate of the client</param>
    /// <param name="description">The description for the client</param>
    /// <returns>The created client</returns>
    public Client AddClient(string id, string userName, string firstName, string lastName,
    string pronouns, DateTime dateOfBirth, string? description) {
        Client client = new Client(id, userName, firstName, lastName, pronouns, dateOfBirth, description);
        _context.Clients.Add(client);
        _context.SaveChanges();
        return client;
    } 

    /// <summary>
    /// This method is used to add an admin to the database.
    /// </summary>
    /// <param name="id">The id of the admin</param>
    /// <param name="userName">The username of the admin</param>
    /// <param name="firstName">The first name of the admin</param>
    /// <param name="lastName">The last name of the admin</param>
    /// <param name="pronouns">The pronouns of the admin</param>
    /// <param name="dateOfBirth">The birthdate of the admin</param>
    /// <param name="description">The description for the admin</param>
    /// <returns>The created admin</returns>
    public Admin AddAdmin(string id, string userName, string firstName, string lastName,
    string pronouns, DateTime dateOfBirth, string? description) {
        Admin admin = new Admin(id, userName, firstName, lastName, pronouns, dateOfBirth, description);
        _context.Admins.Add(admin);
        _context.SaveChanges();
        return admin;
    } 

    /// <summary>
    /// This method is used to add an employee to the database.
    /// </summary>
    /// <param name="id">The id of the employee</param>
    /// <param name="userName">The username of the employee</param>
    /// <param name="firstName">The first name of the employee</param>
    /// <param name="lastName">The last name of the employee</param>
    /// <param name="pronouns">The pronouns of the employee</param>
    /// <param name="dateOfBirth">The birthdate of the employee</param>
    /// <param name="description">The description for the employee</param>
    /// <param name="specialties">The specialties of the employee</param>
    /// <param name="workingHours">The working hours of the employee</param>
    /// <param name="reviews">The reviews of the employee</param>
    /// <returns>The created employee</returns>
    public Employee AddEmployee(string id, string userName, string firstName, string lastName, string pronouns,
    DateTime dateOfBirth, string? description, List<EventClasses.Task> specialties, List<WorkTime> workingHours, List<Review> reviews) {
        Employee employee = new Employee(id, userName, firstName, lastName, pronouns, dateOfBirth, description, specialties, workingHours, reviews);
        _context.Employees.Add(employee);
        _context.SaveChanges();
        return employee;
    } 

    /// <summary>
    /// Removes a user from the database.
    /// </summary>
    /// <param name="id">The id of the user that will be removed</param>
    /// <returns>True if user is successfully removed, false if not</returns>
    public bool RemoveUser(string id) {
        User? user = _context.Users.Find(id);
        if (user == null) {
            return false;
        }

        // RemoveUserDependency(user);

        _context.Users.Remove(user);
        _context.SaveChanges();
        return true;
    }

    // /// <summary>
    // /// Removes all the dependencies of a user from the database.
    // /// </summary>
    // /// <param name="user">The user that will be removed</param>
    // private void RemoveUserDependency(User user) {
    //     if(user is Employee) {
    //         Employee employee = (Employee) user;
    //         // Remove all the events associated with the employee
    //         _context.Events.RemoveRange(employee.Events);
    //         // Remove all the reviews associated with the employee
    //         _context.Reviews.RemoveRange(employee.Reviews);
    //         // Remove all the 
    //         _context.Events.RemoveRange(employee.Events);
    //     } 
    //     else if (user is Client) {
    //         Client client = (Client) user;
    //         // Remove all the reviews associated with the client
    //         _context.Reviews.RemoveRange(client.Reviews);
    //     }
    // }

    /// <summary>
    /// Adds a tool kit resource to the database.
    /// </summary>
    /// <param name="name">The name of the resource</param>
    /// <param name="workTimes">The available work Times of the resource</param>
    /// <param name="tools">The tools of the resource</param>
    /// <returns>The created resource</returns>
    public Resource AddToolKitResource(string name, List<WorkTime> workTimes, List<Tool> tools) {
        ToolKitResource resource = new ToolKitResource(name, workTimes, tools);
        _context.ToolKitResources.Add(resource);
        _context.SaveChanges();
        return resource;
    }

    /// <summary>
    /// Adds a car resource to the database.
    /// </summary>
    /// <param name="name">The name of the resource</param>
    /// <param name="workTimes">The available work Times of the resource</param>
    /// <param name="availableGas">The available gas of the resource</param>
    /// <param name="gasConsumption">The gas consumption of the resource</param>
    /// <returns>The created resource</returns>
    public Resource AddCarResource(string name, List<WorkTime> workTimes, double availableGas, double gasConsumption) {
        CarResource resource = new CarResource(name, workTimes, availableGas, gasConsumption);
        _context.CarResources.Add(resource);
        _context.SaveChanges();
        return resource;
    }

    /// <summary>
    /// Adds a cleaning resource to the database.
    /// </summary>
    /// <param name="name">The name of the resource</param>
    /// <param name="workTimes">The available work Times of the resource</param>
    /// <param name="products">The products of the resource</param>
    /// <returns>The created resource</returns>
    public Resource AddCleaningResource(string name, List<WorkTime> workTimes, List<ProductInfo> products) {
        CleaningResource resource = new CleaningResource(name, workTimes, products);
        _context.CleaningResources.Add(resource);
        _context.SaveChanges();
        return resource;
    }

    /// <summary>
    /// Removes a resource from the database.
    /// </summary>
    /// <param name="id">The id of the resource</param>
    /// <returns>True if the resource is successfully removed, false if not</returns>
    public bool RemoveResource(string id) {
        Resource? resource = _context.Resources.Find(id);
        if (resource == null) {
            return false;
        }
        // Remove all the products associated with a cleaning resource resource
        // if(resource is CleaningResource) {
        //     CleaningResource cleaningResource = (CleaningResource) resource;
        //     _context.ProductInfos.RemoveRange(cleaningResource.Products);
        // }
        _context.Resources.Remove(resource);
        _context.SaveChanges();
        return true;
    }

    

    // Loading will be done in the DBLoader class

}