namespace ITDesk;

/// <summary>
/// Author: April Katsaros
/// This class represents a review made by a client
/// </summary>
public class Review {
    public Client Reviewer {get; set;}
    public string Text {get; set;}
    private double _starRating;
    public double StarRating {get; set;}
    
    /// <summary>
    /// Review constructor which takes all necessary information to make an instance of a Review
    /// </summary>
    /// <param name="reviewer">Client writing the review</param>
    /// <param name="text">text content of the review</param>
    /// <param name="starRating">double representing their star rating of the employee</param>
    public Review(Client reviewer, string text, double starRating) {
        Reviewer = reviewer;
        Text = text;
        _starRating = starRating;
    }
}