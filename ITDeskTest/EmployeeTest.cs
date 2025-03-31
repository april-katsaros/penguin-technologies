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
    public void TestGetPendingRequests_EmptyList() {

    }

    /// <summary>
    /// Tests that the list of requests is properly returned when there are requests in the list
    /// </summary>
    [TestMethod]
    public void TestGetPendingRequests_FullList() {

    }

    /// <summary>
    /// Tests that expression-bodied property StarRating is properly calculated by using the average of the star ratings in the list of reviews
    /// </summary>
    [TestMethod]
    public void TestCalculateStarRating() {

    }

    
}