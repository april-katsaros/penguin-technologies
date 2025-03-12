namespace ITDesk;

/// <summary>
/// Author: April Katsaros
/// Represents an employee
/// </summary>
public class Employee : User{

    private List<Task> _specialties;
    private List<WorkTime> _workingHours;
    private double _starRating;
    // average of reviews to be set through expression body
    public double StarRating {get; private set;}
    private List<Review> _reviews;

    /// <summary>
    /// Employee constructor which sets their star rating to null and creates an empty list of reviews
    /// </summary>
    /// <param name="specialties">a List of tasks which the employee specializes in</param>
    /// <param name="workingHours">a List of WorkTime that shows whenever an employee is available</param>
    public Employee(List<Task> specialties, List<WorkTime> workingHours) {
        _specialties = specialties;
        _workingHours = workingHours;
        _starRating = null;
        _reviews = new List<Review>();
    }
    /// <summary>
    /// This method returns a list of pending requests
    /// </summary>
    /// <returns>List<Request></returns>
    public List<Request> GetPendingRequests() {

    }
}