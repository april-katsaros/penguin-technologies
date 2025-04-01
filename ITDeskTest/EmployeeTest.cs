using ITDesk;

namespace ITDeskTest;
/// <summary>
/// Author: April Katsaros
/// This class holds all necessary tests for the Employee class
/// </summary>
[TestClass]
public class EmployeeTest{

    /// <summary>
    /// Tests that StarRating returns null when there are no reviews
    /// </summary>
    [TestMethod]
    public void TestGetStarRating_NoReviews() {
        Employee e = new Employee("id", "username", "fname", "lname", "pronouns", new DateTime(0), "description", null, null, null);
    
        double? expected = null;
        double? actual = e.StarRating;

        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Tests that StarRating returns rating of single review when there is only one
    /// </summary>
    [TestMethod]
    public void TestGetStarRating_OneReview() {
        Review r1 = new Review(new Client("id", "username", "fname", "lname", "pronouns", new DateTime(0), "description"), null, 5);
        List<Review> reviews = [r1];
        Employee e = new Employee("id", "username", "fname", "lname", "pronouns", new DateTime(0), "description", null, null, reviews);
    
        double expected = 5;
        double? actual = e.StarRating;

        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Tests that StarRating returns the correct average of its StarRatings
    /// </summary>
    [TestMethod]
    public void TestGetStarRating_MultipleReviews() {
        Review r1 = new Review(new Client("id", "username", "fname", "lname", "pronouns", new DateTime(0), "description"), null, 5);
        Review r2 = new Review(new Client("id", "username", "fname", "lname", "pronouns", new DateTime(0), "description"), null, 4);
        List<Review> reviews = [r1, r2];
        Employee e = new Employee("id", "username", "fname", "lname", "pronouns", new DateTime(0), "description", null, null, reviews);
    
        double expected = 4.5;
        double? actual = e.StarRating;

        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Tests that an empty list is returned when an employee has no pending requests
    /// </summary>
    [TestMethod]
    public void TestGetEvents() {
        List<Event> events = new List<Event>
        {
            new ("E3", "ClientC", new SetupTask(), "description3", "ToDo", "e1", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit3",
                "Toolkit2",
                "CleaningKit1",
            }),
            new ("E4", "ClientA", new SetupTask(), "description4", "Completed", "e1", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "CleaningKit2",
            }),
            new ("E5", "ClientB", new SetupTask(), "description5", "InProgress", "e1", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit2",
                "Car1",
            }),
            new ("E6", "ClientD", new SetupTask(), "description6", "ToDo", "e1", new WorkTime(
                DateTime.Parse("2025-04-01T10:00:00"), DateTime.Parse("2025-04-01T13:00:00")), new List<string>()
            {
                "Toolkit1",
                "Toolkit3",
                "CleaningKit2",
            })
        };
        Employee e1 = new Employee("e1", "username", "fname", "lname", "pronouns", new DateTime(0), "description", null, null, null);
        EventManager em = new EventManager(events);

        List<Event> list = e1.GetEvents(em, Status.ToDo);

        string expected = "E3\nE6\n";
        string actual = "";
        foreach (Event e in list) {
            actual += e.Id + "\n";
        }

        Assert.AreEqual(expected, actual);

    }
    
}