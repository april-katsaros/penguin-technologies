namespace ITDesk;

/// <summary>
/// Author: April Katsaros
/// This class represents a review made by a client
/// </summary>
public class Review {
    public Client Reviewer {get; set;}
    private string _text;
    public string Text {
        get => _text;
        set {
            if (value > 300) {
                throw new ArgumentOutOfRangeException("Text cannot exceed 300 characters!");
            }
            _text = value;
        }
    }
    private double _starRating;
    public double StarRating {
        get => _starRating
        set {
            if (value < 0.5 || value > 5.0) {
                throw new ArgumentOutOfRangeException("Star rating must be between 0.5 and 5 stars!");
            }
            _starRating = value;
        }
    
    /// <summary>
    /// Review constructor which takes all necessary information to make an instance of a Review
    /// </summary>
    /// <param name="reviewer">Client writing the review</param>
    /// <param name="text">text content of the review</param>
    /// <param name="starRating">double representing their star rating of the employee</param>
    public Review(Client reviewer, string text, double starRating) {
        Reviewer = reviewer;
        Text = text;
        StarRating = starRating;
    }

    public string getStarRatingString() {
        string starRatingBuilder;
        for (int i = 0; i < StarRating; i++) {
            starRatingBuilder += "*"
        }
        starRatingBuilder += " / *****"
        return starRatingBuilder;
    }
    public int getBorderLength() {
        int textLength = Text.Length;
        int nameLength = Reviewer.Name.Length;
        int starRatingLength = getStarRatingString().Length;

        int borderLength = textLength;

        if (nameLength > borderLength) {
            borderLength = nameLength;
        }
        else if (starRatingLength > borderLength) {
            borderLength = starRatingLength;
        }

        return borderLength;
    }

    public int getMarginLength() {
        return 2;
    }
    public string getBorder() {
        int BothMarginsLength = getMarginLength()*2;
        string borderBuilder;
        for (int i = 0; i < BothMarginsLength; i++) {
            borderBuilder += "-"
        }
        for (int i = 0; i < getBorderLength(); i++) {
            borderBuilder += "-";
        }

        return borderBuilder;
    }

    public override string ToString() {
        string reviewInformation = $"{Reviewer.Name}\n{StarRating}\n{Text}"
        string reviewBorder = ;
        foreach (char c in reviewInformation) {
            reviewBorder += '-'
        } 
        return reviewBorder + reviewInformation + 
    }
}