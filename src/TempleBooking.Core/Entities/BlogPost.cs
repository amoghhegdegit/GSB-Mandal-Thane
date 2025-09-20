using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TempleBooking.Core.Entities;

public class BlogPost
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(300)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Content { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Summary { get; set; }

    [Required]
    [MaxLength(450)]
    public string AuthorId { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Category { get; set; } = "General";

    [MaxLength(500)]
    public string? Tags { get; set; } // Comma-separated tags

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    public int ViewCount { get; set; } = 0;

    public int UpVotes { get; set; } = 0;

    public int DownVotes { get; set; } = 0;

    public int CommentCount { get; set; } = 0;

    public bool IsPublished { get; set; } = true;

    public bool IsFeatured { get; set; } = false;

    public bool IsSticky { get; set; } = false;

    public bool IsLocked { get; set; } = false;

    [MaxLength(20)]
    public string Status { get; set; } = "Published"; // Draft, Published, Archived, Deleted

    [MaxLength(1000)]
    public string? ModerationNotes { get; set; }

    [MaxLength(450)]
    public string? ModeratedBy { get; set; }

    public DateTime? ModeratedAt { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public DateTime? PublishedAt { get; set; }

    [MaxLength(300)]
    public string? Slug { get; set; }

    [MaxLength(500)]
    public string? MetaDescription { get; set; }

    [MaxLength(200)]
    public string? MetaKeywords { get; set; }

    // Navigation properties
    public virtual User Author { get; set; } = null!;
    public virtual User? Moderator { get; set; }
    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public virtual ICollection<BlogPostVote> Votes { get; set; } = new List<BlogPostVote>();

    // Computed properties
    public int NetVotes => UpVotes - DownVotes;
    public double HotScore => CalculateHotScore();
    public string[] TagList => Tags?.Split(',', StringSplitOptions.RemoveEmptyEntries) ?? Array.Empty<string>();

    private double CalculateHotScore()
    {
        var ageInHours = (DateTime.UtcNow - CreatedAt).TotalHours;
        var score = NetVotes + (CommentCount * 0.5);
        return score / Math.Pow(ageInHours + 2, 1.5);
    }
}