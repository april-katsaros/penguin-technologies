namespace ITDesk;

/// <summary>
/// Author: April Katsaros
/// This class represents a review made by a client
/// </summary>
public class Review {
    public Client Reviewer {get; set;}
    private string? _text;
    public string? Text {
        get => _text;
        set {
            if (value?.Length > 300) {
                throw new ArgumentOutOfRangeException("Text cannot exceed 300 characters!");
            }
            _text = value;
        }
    }
    private double _starRating;
    public double StarRating {
        get => _starRating;
        set {
            if (value < 0.5 || value > 5.0) {
                throw new ArgumentOutOfRangeException("Star rating must be between 0.5 and 5 stars!");
            }
            _starRating = value;
        }
    }
    
    /// <summary>
    /// Review constructor which takes all necessary information to make an instance of a Review
    /// </summary>
    /// <param name="reviewer">Client writing the review</param>
    /// <param name="text">text content of the review</param>
    /// <param name="starRating">double representing their star rating of the employee</param>
    public Review(Client reviewer, string? text, double starRating) {
        Reviewer = reviewer;
        Text = text;
        StarRating = starRating;
    }

    public string GetStarRatingString() {
        string starRatingBuilder = "";
        for (int i = 0; i < StarRating; i++) {
            starRatingBuilder += "★";
            if (StarRating - i == 0.5) {
                starRatingBuilder += "⯨";
            }
        }
        return starRatingBuilder;
    }

    public int GetBorderLength() {
        int textLength = Text.Length;
        int nameLength = Reviewer.Name.Length;
        int starRatingLength = GetStarRatingString().Length;

        int borderLength = textLength;

        if (nameLength > borderLength) {
            borderLength = nameLength;
        }
        else if (starRatingLength > borderLength) {
            borderLength = starRatingLength;
        }

        return borderLength;
    }

    public int GetMargin(int length, char character) {
        string marginBuilder = "";
        for (int i = 0; i < length; i++) {
            marginBuilder += character;
        }
        return marginBuilder;
    }

    public string GetBorder() {
        string borderBuilder = GetMargin(4, '-');
        
        for (int i = 0; i < GetBorderLength(); i++) {
            borderBuilder += "-";
        }

        return borderBuilder;
    }

    public override string ToString() {
        string emptyMargin = GetMargin(2, ' ');
        string starRatingString = GetStarRatingString();
        string reviewBorder = GetBorder();
        string reviewInformation = $"{emptyMargin}{Reviewer.Name}\n{emptyMargin}{starRatingString}\n{emptyMargin}{Text}";
        return $"\n{reviewBorder}\n{reviewInformation}\n{reviewBorder}";
    }
}