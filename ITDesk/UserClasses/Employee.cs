using System.ComponentModel.DataAnnotations;
using ITDesk.DatabaseClasses;
using ITDesk.EventClasses;
using Task = ITDesk.EventClasses.Task;

namespace ITDesk.UserClasses;

/// <summary>
/// Author: April Katsaros
/// Represents an employee
/// </summary>
public class Employee : User
{
    [Required]
    public List<Task> Specialties { get; set; } = null!;

    private List<WorkTime> _workingHours;
    public List<WorkTime> WorkingHours {
        get => _context.WorkTime.Where(w => w.Employees.Contains(this)).ToList();
        set {
            if(value == null) throw new ArgumentException("The work times cannot be null.");
            this._workingHours = value;
            _context.SaveChanges();
        }
    }
    // average of reviews to be set through expression body
    public double? StarRating {
        get {
            if (Reviews == null) {
                return null;
            }
            int reviewCount = 0;
            double totalStarRating = 0;
            foreach (Review review in Reviews) {
                totalStarRating += review.StarRating;
                reviewCount++;
            }
            return totalStarRating/reviewCount;
        }
    }
    public List<Review> Reviews {get; set;} = new();

    public List<Event> Events {get; set;} = new();
    /// <summary>
    /// Employee constructor which sets their star rating to null and creates an empty list of reviews
    /// </summary>
    /// <param name="context">The context of the database</param>
    /// <param name="id">user's unique id</param>
    /// <param name="username">user's username</param>
    /// <param name="firstName">user's first name</param>
    /// <param name="lastName">user's last name</param>
    /// <param name="dateOfBirth">user's date of birth which will be used to calculate their age</param>
    /// <param name="description">short description of the user</param>
    /// <param name="specialties">a List of tasks which the employee specializes in</param>
    /// <param name="workingHours">a List of WorkTime that shows whenever an employee is available</param>
    /// <param name="reviews">a list of reviews about the employee made by clients</param>
    public Employee(ITDeskContext context, string id, string username, string firstName, string lastName, string pronouns, DateTime dateOfBirth, string? description, List<Task> specialties, List<WorkTime> workingHours, List<Review> reviews) : base(context, id, username, firstName, lastName, pronouns, dateOfBirth, description) {
        Specialties = specialties;
        WorkingHours = workingHours;
        Reviews = reviews;
    }

    /// <summary>
    /// Empty constructor
    /// </summary>
    public Employee(){}

    /// <summary>
    /// This method returns a list of events that are assigned to an employee with the given status
    /// </summary>
    /// <param name="status">status of the event</param>
    /// <returns>List of events</returns>
    public List<Event> GetEvents(Status status) {
        return _context.Events.Where(e => e.Employee == this).Where(e => e.Status == status).ToList();
    }

}