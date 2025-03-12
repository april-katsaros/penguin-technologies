namespace ITDesk;

/// <summary>
/// Author: April Katsaros
/// Represents an employee
/// </summary>
public class Employee : User{

    private Task[] _specialties;
    private List<WorkTime> _workingHours;
    private double _starRating;
    // average of reviews to be set through expression body
    public double StarRating {get; private set;}
    private List<Review> _reviews;

    /// <summary>
    /// This method returns a list of pending requests
    /// </summary>
    /// <returns>List<Request></returns>
    public List<Request> GetPendingRequests() {

    }
}