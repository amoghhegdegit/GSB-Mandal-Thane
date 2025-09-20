using System.ComponentModel.DataAnnotations;

namespace TempleBooking.Core.Entities;

public class BlogPostVote
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(450)]
    public string UserId { get; set; } = string.Empty;

    [Required]
    public int BlogPostId { get; set; }

    [Required]
    public bool IsUpVote { get; set; } // true for upvote, false for downvote

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public virtual User User { get; set; } = null!;
    public virtual BlogPost BlogPost { get; set; } = null!;
}