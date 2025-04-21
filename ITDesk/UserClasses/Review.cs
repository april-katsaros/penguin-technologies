using System.ComponentModel.DataAnnotations;
using ITDesk.DatabaseClasses;

namespace ITDesk.UserClasses;

/// <summary>
/// Author: April Katsaros
/// This class represents a review made by a client
/// </summary>
public class Review {
    [MaxLength(43)]
    public string Id {get; set;}
    [MaxLength(5)]
    public string ClientId {get; set;}
    public Client Client { get; set; } = null!;
    public string? ReviewerName => Client.Username;
    private string? _text;
    [MaxLength(300)]
    public string? Text {
        get => _text;
        set {
            if (value?.Length > 300) {
                throw new ArgumentOutOfRangeException("Text cannot exceed 300 characters!");
            }
            _text = value;
            _context.SaveChanges();
        }
    }
    private double _starRating;
    [Range(0.5, 5)]
    public double StarRating {
        get => _starRating;
        set {
            if (value < 0.5 || value > 5.0) {
                throw new ArgumentOutOfRangeException("Star rating must be between 0.5 and 5 stars!");
            }
            _starRating = value;
            _context.SaveChanges();
        }
    }
    
    [MaxLength(5)]
    public string EmployeeId {get; set;}
    public Employee Employee {get; set;} = null!;

    private ITDeskContext _context;
    
    /// <summary>
    /// Review constructor which takes all necessary information to make an instance of a Review
    /// </summary>
    /// <param name="context">The context of the database</param>
    /// <param name="reviewerId">Name of the Client writing the review</param>
    /// <param name="text">text content of the review</param>
    /// <param name="starRating">double representing their star rating of the employee</param>
    /// <param name="employeeId">The id of the employee</param>
    public Review(ITDeskContext context, string reviewerId, string? text, double starRating, string employeeId)
    {
        _context = context;
        Id = $"Review_{Guid.NewGuid()}";
        ClientId = reviewerId;
        Text = text;
        StarRating = starRating;
        EmployeeId = employeeId;
    }
    
    public Review(){}

    /// <summary>
    /// Converts StarRating double into a representative string
    /// </summary>
    /// <returns>formatted star rating string </returns>
    public string BuildStarRatingString() {
        string starRatingBuilder = "";
        for (int i = 0; i < Math.Floor(StarRating); i++) {
            starRatingBuilder += "★";
        }
        if (StarRating - Math.Floor(StarRating) == 0.5) {
                starRatingBuilder += "⯨";
            }
        return starRatingBuilder;
    }

    /// <summary>
    /// Compares all Properties and returns the greatest length to be used to create an appropriate sized border
    /// </summary>
    /// <returns>int representing the border length</returns>
    public int GetBorderLength() {
        int textLength = 0;
        if (Text != null) {
            textLength = Text.Trim().Length;
        }
        int nameLength = ReviewerName == null ? ClientId.Length : ReviewerName.Length;
        int starRatingLength = BuildStarRatingString().Length;

        int borderLength = Math.Max(textLength, Math.Max(nameLength, starRatingLength));

        return borderLength;
    }

    /// <summary>
    /// Creates a margin of length 'length' with character 'character'. Used for adding extra characters for margin to avoid arbitrary extra characters in ToString
    /// </summary>
    /// <param name="length">length of the margin</param>
    /// <param name="character">character to be used for the margin</param>
    /// <returns>built margin string</returns>
    public static string BuildMargin(int length, char character) {
        string marginBuilder = "";
        for (int i = 0; i < length; i++) {
            marginBuilder += character;
        }
        return marginBuilder;
    }

    /// <summary>
    /// Builds border by concatenating appropriate margin and border length
    /// </summary>
    /// <returns>built border string</returns>
    public string BuildBorder() {
        string borderBuilder = BuildMargin(4, '-');
        
        for (int i = 0; i < GetBorderLength(); i++) {
            borderBuilder += "-";
        }

        return borderBuilder;
    }

    /// <summary>
    /// overriden ToString
    /// </summary>
    /// <returns>formatted string for a Review</returns>
    public override string ToString() {
        string emptyMargin = BuildMargin(2, ' ');
        string starRatingString = BuildStarRatingString();
        string reviewBorder = BuildBorder();
        string client = ReviewerName == null ? ClientId : ReviewerName;
        string reviewInformation = $"{emptyMargin}{client}\n{emptyMargin}{starRatingString}\n{emptyMargin}{Text}";
        return $"\n{reviewBorder}\n{reviewInformation}\n{reviewBorder}";
    }
}