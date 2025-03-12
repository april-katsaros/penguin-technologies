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
}