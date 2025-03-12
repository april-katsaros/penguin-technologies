namespace ITDesk;

/// <summary>
/// Author: April Katsaros
/// This class represents a review made by a client
/// </summary>
public class Review {
    private Client _reviewer;
    // The employee being reviewed
    private Employee _reviewee;
    private string _text;
    private double _starRating;
    
    /// <summary>
    /// Review constructor which takes all necessary information to make an instance of a Review
    /// </summary>
    /// <param name="reviewer">Client writing the review</param>
    /// <param name="reviewee">Employee that the review is of</param>
    /// <param name="text">text content of the review</param>
    /// <param name="starRating">double representing their star rating of the employee</param>
    public Review(Client reviewer, Employee reviewee, string text, double starRating) {
        _reviewer = reviewer;
        _reviewee = reviewee;
        _text = text;
        _starRating = starRating;
    }
}