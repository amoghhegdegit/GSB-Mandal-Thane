using System.ComponentModel.DataAnnotations;

namespace TempleBooking.Core.Entities;

public class Comment
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Content { get; set; } = string.Empty;

    [Required]
    [MaxLength(450)]
    public string AuthorId { get; set; } = string.Empty;

    [Required]
    public int BlogPostId { get; set; }

    public int? ParentCommentId { get; set; }

    public int UpVotes { get; set; } = 0;

    public int DownVotes { get; set; } = 0;

    public int ReplyCount { get; set; } = 0;

    public bool IsDeleted { get; set; } = false;

    public bool IsEdited { get; set; } = false;

    [MaxLength(20)]
    public string Status { get; set; } = "Published"; // Published, Hidden, Deleted, Pending

    [MaxLength(1000)]
    public string? ModerationNotes { get; set; }

    [MaxLength(450)]
    public string? ModeratedBy { get; set; }

    public DateTime? ModeratedAt { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public int Level { get; set; } = 0; // Nesting level for replies

    // Navigation properties
    public virtual User Author { get; set; } = null!;
    public virtual BlogPost BlogPost { get; set; } = null!;
    public virtual Comment? ParentComment { get; set; }
    public virtual ICollection<Comment> Replies { get; set; } = new List<Comment>();
    public virtual ICollection<CommentVote> Votes { get; set; } = new List<CommentVote>();
    public virtual User? Moderator { get; set; }

    // Computed properties
    public int NetVotes => UpVotes - DownVotes;
    public bool IsReply => ParentCommentId.HasValue;
    public bool HasReplies => ReplyCount > 0;
    public string DisplayContent => IsDeleted ? "[deleted]" : Content;
}