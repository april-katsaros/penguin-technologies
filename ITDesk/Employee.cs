namespace ITDesk;

using Newtonsoft.Json;

/// <summary>
/// Author: April Katsaros
/// Represents an employee
/// </summary>
public class Employee : User{

    [JsonProperty]
    private List<Task> _specialties;
    [JsonProperty]
    private List<WorkTime> _workingHours;
    private double? _starRating;
    // average of reviews to be set through expression body
    public double? StarRating {get; private set;}
    [JsonProperty]
    private List<Review> _reviews;

    /// <summary>
    /// Employee constructor which sets their star rating to null and creates an empty list of reviews
    /// </summary>
    /// <param name="id">user's unique id</param>
    /// <param name="username">user's username</param>
    /// <param name="firstName">user's first name</param>
    /// <param name="lastName">user's last name</param>
    /// <param name="dateOfBirth">user's date of birth which will be used to calculate their age</param>
    /// <param name="description">short description of the user</param>
    /// <param name="specialties">a List of tasks which the employee specializes in</param>
    /// <param name="workingHours">a List of WorkTime that shows whenever an employee is available</param>
    /// <param name="reviews">a list of reviews about the employee made by clients</param>
    public Employee(string id, string username, string firstName, string lastName, string pronouns, DateTime dateOfBirth, string description, List<Task> specialties, List<WorkTime> workingHours, List<Review> reviews) : base(id, username, firstName, lastName, pronouns, dateOfBirth, description) {
        _specialties = specialties;
        _workingHours = workingHours;
        _starRating = null;
        _reviews = reviews;
    }
    /// <summary>
    /// This method returns a list of pending requests
    /// </summary>
    /// <returns>List<Request></returns>
    public List<Event> GetPendingRequests() {
        return null;
    }
}