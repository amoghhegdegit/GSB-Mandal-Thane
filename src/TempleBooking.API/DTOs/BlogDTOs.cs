using System.ComponentModel.DataAnnotations;

namespace TempleBooking.API.DTOs;

public class BlogPostDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string Excerpt { get; set; } = string.Empty;
    public string? FeaturedImageUrl { get; set; }
    public string Category { get; set; } = string.Empty;
    public List<string> Tags { get; set; } = new();
    public string AuthorId { get; set; } = string.Empty;
    public string AuthorName { get; set; } = string.Empty;
    public bool IsPublished { get; set; }
    public bool IsFeatured { get; set; }
    public int ViewCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? PublishedAt { get; set; }
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
    public string? MetaKeywords { get; set; }
}

public class CreateBlogPostRequestDto
{
    [Required]
    [MaxLength(300)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Summary { get; set; }

    [Required]
    public string Content { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Excerpt { get; set; }

    [MaxLength(100)]
    public string Category { get; set; } = "General";

    public List<string> Tags { get; set; } = new();

    [MaxLength(500)]
    public string? FeaturedImageUrl { get; set; }

    public bool IsPublished { get; set; } = true;

    public bool IsFeatured { get; set; } = false;

    [MaxLength(300)]
    public string? MetaTitle { get; set; }

    [MaxLength(500)]
    public string? MetaDescription { get; set; }

    [MaxLength(200)]
    public string? MetaKeywords { get; set; }
}

public class UpdateBlogPostRequestDto
{
    [Required]
    [MaxLength(300)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Summary { get; set; }

    [Required]
    public string Content { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Excerpt { get; set; }

    [MaxLength(100)]
    public string Category { get; set; } = "General";

    public List<string> Tags { get; set; } = new();

    [MaxLength(500)]
    public string? FeaturedImageUrl { get; set; }

    public bool IsPublished { get; set; }

    public bool IsFeatured { get; set; }

    [MaxLength(300)]
    public string? MetaTitle { get; set; }

    [MaxLength(500)]
    public string? MetaDescription { get; set; }

    [MaxLength(200)]
    public string? MetaKeywords { get; set; }
}

public class BlogCategoryDto
{
    public string Name { get; set; } = string.Empty;
    public int PostCount { get; set; }
}

public class BlogTagDto
{
    public string Name { get; set; } = string.Empty;
    public int PostCount { get; set; }
}

public class BlogStatisticsDto
{
    public int TotalPosts { get; set; }
    public int PublishedPosts { get; set; }
    public int DraftPosts { get; set; }
    public int TotalViews { get; set; }
    public int TotalCategories { get; set; }
    public int TotalTags { get; set; }
    public List<MonthlyPostStats> MonthlyStats { get; set; } = new();
    public List<CategoryPostStats> CategoryStats { get; set; } = new();
    public List<PopularPostDto> PopularPosts { get; set; } = new();
    public List<BlogPostDto> FeaturedPosts { get; set; } = new();
}

public class MonthlyPostStats
{
    public int Year { get; set; }
    public int Month { get; set; }
    public int PostCount { get; set; }
    public int ViewCount { get; set; }
}

public class CategoryPostStats
{
    public string Category { get; set; } = string.Empty;
    public int PostCount { get; set; }
    public int ViewCount { get; set; }
}

public class PopularPostDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public int ViewCount { get; set; }
    public DateTime PublishedAt { get; set; }
}

public class BlogSearchRequestDto
{
    public string? SearchTerm { get; set; }
    public string? Category { get; set; }
    public string? Tag { get; set; }
    public string? AuthorId { get; set; }
    public bool? IsPublished { get; set; }
    public bool? IsFeatured { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string SortBy { get; set; } = "CreatedAt"; // Title, CreatedAt, ViewCount, PublishedAt
    public string SortOrder { get; set; } = "DESC"; // ASC, DESC
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}