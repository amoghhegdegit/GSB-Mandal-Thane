using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TempleBooking.API.DTOs;
using TempleBooking.Core.Entities;
using TempleBooking.Infrastructure.Data;

namespace TempleBooking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BlogController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<BlogController> _logger;

    public BlogController(ApplicationDbContext context, ILogger<BlogController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BlogPostDto>>> GetBlogPosts([FromQuery] BlogSearchRequestDto request)
    {
        try
        {
            var query = _context.BlogPosts
                .Include(bp => bp.Author)
                .Where(bp => bp.IsPublished)
                .AsQueryable();

            // Apply filters
            if (!string.IsNullOrEmpty(request.SearchTerm))
            {
                query = query.Where(bp => bp.Title.Contains(request.SearchTerm) || 
                                         bp.Content.Contains(request.SearchTerm) ||
                                         bp.Summary.Contains(request.SearchTerm));
            }

            if (!string.IsNullOrEmpty(request.Category))
            {
                query = query.Where(bp => bp.Category == request.Category);
            }

            if (!string.IsNullOrEmpty(request.Tag))
            {
                query = query.Where(bp => bp.Tags.Contains(request.Tag));
            }

            if (!string.IsNullOrEmpty(request.AuthorId))
            {
                query = query.Where(bp => bp.AuthorId == request.AuthorId);
            }

            if (request.StartDate.HasValue)
            {
                query = query.Where(bp => bp.PublishedAt >= request.StartDate.Value);
            }

            if (request.EndDate.HasValue)
            {
                query = query.Where(bp => bp.PublishedAt <= request.EndDate.Value);
            }

            if (request.IsFeatured.HasValue)
            {
                query = query.Where(bp => bp.IsFeatured == request.IsFeatured.Value);
            }

            // Apply sorting
            query = request.SortBy.ToLower() switch
            {
                "title" => request.SortOrder.ToUpper() == "DESC" ? 
                    query.OrderByDescending(bp => bp.Title) : query.OrderBy(bp => bp.Title),
                "publishedat" => request.SortOrder.ToUpper() == "DESC" ? 
                    query.OrderByDescending(bp => bp.PublishedAt) : query.OrderBy(bp => bp.PublishedAt),
                "viewcount" => request.SortOrder.ToUpper() == "DESC" ? 
                    query.OrderByDescending(bp => bp.ViewCount) : query.OrderBy(bp => bp.ViewCount),
                "createdat" => request.SortOrder.ToUpper() == "DESC" ? 
                    query.OrderByDescending(bp => bp.CreatedAt) : query.OrderBy(bp => bp.CreatedAt),
                _ => request.SortOrder.ToUpper() == "DESC" ? 
                    query.OrderByDescending(bp => bp.PublishedAt) : query.OrderBy(bp => bp.PublishedAt)
            };

            // Apply pagination
            var totalCount = await query.CountAsync();
            var blogPosts = await query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();

            var blogPostDtos = blogPosts.Select(MapBlogPostToDto).ToList();

            Response.Headers.Add("X-Total-Count", totalCount.ToString());
            Response.Headers.Add("X-Page", request.Page.ToString());
            Response.Headers.Add("X-Page-Size", request.PageSize.ToString());

            return Ok(blogPostDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving blog posts");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<BlogPostDto>> GetBlogPost(int id)
    {
        try
        {
            var blogPost = await _context.BlogPosts
                .Include(bp => bp.Author)
                .FirstOrDefaultAsync(bp => bp.Id == id);

            if (blogPost == null)
            {
                return NotFound();
            }

            // Only show published posts to non-admin users
            var userRole = User.FindFirstValue(ClaimTypes.Role);
            if (!blogPost.IsPublished && userRole != "Admin" && userRole != "Moderator")
            {
                return NotFound();
            }

            // Increment view count for published posts
            if (blogPost.IsPublished)
            {
                blogPost.ViewCount++;
                await _context.SaveChangesAsync();
            }

            var blogPostDto = MapBlogPostToDto(blogPost);
            return Ok(blogPostDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving blog post {BlogPostId}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("{slug}/by-slug")]
    public async Task<ActionResult<BlogPostDto>> GetBlogPostBySlug(string slug)
    {
        try
        {
            var blogPost = await _context.BlogPosts
                .Include(bp => bp.Author)
                .FirstOrDefaultAsync(bp => bp.Slug == slug);

            if (blogPost == null)
            {
                return NotFound();
            }

            // Only show published posts to non-admin users
            var userRole = User.FindFirstValue(ClaimTypes.Role);
            if (!blogPost.IsPublished && userRole != "Admin" && userRole != "Moderator")
            {
                return NotFound();
            }

            // Increment view count for published posts
            if (blogPost.IsPublished)
            {
                blogPost.ViewCount++;
                await _context.SaveChangesAsync();
            }

            var blogPostDto = MapBlogPostToDto(blogPost);
            return Ok(blogPostDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving blog post by slug {Slug}", slug);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Moderator")]
    public async Task<ActionResult<BlogPostDto>> CreateBlogPost(CreateBlogPostRequestDto request)
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            // Generate slug from title
            var slug = GenerateSlug(request.Title);

            // Ensure slug is unique
            var existingSlug = await _context.BlogPosts.AnyAsync(bp => bp.Slug == slug);
            if (existingSlug)
            {
                slug = $"{slug}-{DateTime.UtcNow.Ticks}";
            }

            var blogPost = new BlogPost
            {
                Title = request.Title,
                Slug = slug,
                Summary = request.Summary,
                Content = request.Content,
                Category = request.Category,
                Tags = request.Tags != null ? string.Join(",", request.Tags) : null,
                ImageUrl = request.FeaturedImageUrl,
                IsFeatured = request.IsFeatured,
                IsPublished = request.IsPublished,
                AuthorId = userId,
                CreatedAt = DateTime.UtcNow,
                ViewCount = 0
            };

            if (request.IsPublished)
            {
                blogPost.PublishedAt = DateTime.UtcNow;
            }

            _context.BlogPosts.Add(blogPost);
            await _context.SaveChangesAsync();

            // Reload with navigation properties
            await _context.Entry(blogPost)
                .Reference(bp => bp.Author)
                .LoadAsync();

            var blogPostDto = MapBlogPostToDto(blogPost);

            _logger.LogInformation("Blog post {BlogPostId} created by user {UserId}", blogPost.Id, userId);

            return CreatedAtAction(nameof(GetBlogPost), new { id = blogPost.Id }, blogPostDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating blog post");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Moderator")]
    public async Task<IActionResult> UpdateBlogPost(int id, UpdateBlogPostRequestDto request)
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRole = User.FindFirstValue(ClaimTypes.Role);

            var blogPost = await _context.BlogPosts.FindAsync(id);
            if (blogPost == null)
            {
                return NotFound();
            }

            // Check authorization - moderators can only edit their own posts, admins can edit any
            if (userRole == "Moderator" && blogPost.AuthorId != userId)
            {
                return Forbid();
            }

            // Update slug if title changed
            var newSlug = blogPost.Slug;
            if (request.Title != blogPost.Title)
            {
                newSlug = GenerateSlug(request.Title);
                
                // Ensure new slug is unique (excluding current post)
                var existingSlug = await _context.BlogPosts
                    .AnyAsync(bp => bp.Slug == newSlug && bp.Id != id);
                if (existingSlug)
                {
                    newSlug = $"{newSlug}-{DateTime.UtcNow.Ticks}";
                }
            }

            blogPost.Title = request.Title;
            blogPost.Slug = newSlug;
            blogPost.Summary = request.Summary;
            blogPost.Content = request.Content;
            blogPost.Category = request.Category;
            blogPost.Tags = request.Tags != null ? string.Join(",", request.Tags) : null;
            blogPost.ImageUrl = request.FeaturedImageUrl;
            blogPost.IsFeatured = request.IsFeatured;
            
            // Handle publishing status change
            if (request.IsPublished && !blogPost.IsPublished)
            {
                blogPost.PublishedAt = DateTime.UtcNow;
            }
            else if (!request.IsPublished && blogPost.IsPublished)
            {
                blogPost.PublishedAt = null;
            }
            
            blogPost.IsPublished = request.IsPublished;
            blogPost.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Blog post {BlogPostId} updated by user {UserId}", id, userId);

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating blog post {BlogPostId}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteBlogPost(int id)
    {
        try
        {
            var blogPost = await _context.BlogPosts.FindAsync(id);
            if (blogPost == null)
            {
                return NotFound();
            }

            _context.BlogPosts.Remove(blogPost);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Blog post {BlogPostId} deleted", id);

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting blog post {BlogPostId}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("featured")]
    public async Task<ActionResult<IEnumerable<BlogPostDto>>> GetFeaturedPosts([FromQuery] int count = 5)
    {
        try
        {
            var featuredPosts = await _context.BlogPosts
                .Include(bp => bp.Author)
                .Where(bp => bp.IsPublished && bp.IsFeatured)
                .OrderByDescending(bp => bp.PublishedAt)
                .Take(count)
                .ToListAsync();

            var blogPostDtos = featuredPosts.Select(MapBlogPostToDto).ToList();
            return Ok(blogPostDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving featured blog posts");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("recent")]
    public async Task<ActionResult<IEnumerable<BlogPostDto>>> GetRecentPosts([FromQuery] int count = 10)
    {
        try
        {
            var recentPosts = await _context.BlogPosts
                .Include(bp => bp.Author)
                .Where(bp => bp.IsPublished)
                .OrderByDescending(bp => bp.PublishedAt)
                .Take(count)
                .ToListAsync();

            var blogPostDtos = recentPosts.Select(MapBlogPostToDto).ToList();
            return Ok(blogPostDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving recent blog posts");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("popular")]
    public async Task<ActionResult<IEnumerable<BlogPostDto>>> GetPopularPosts([FromQuery] int count = 10)
    {
        try
        {
            var popularPosts = await _context.BlogPosts
                .Include(bp => bp.Author)
                .Where(bp => bp.IsPublished)
                .OrderByDescending(bp => bp.ViewCount)
                .Take(count)
                .ToListAsync();

            var blogPostDtos = popularPosts.Select(MapBlogPostToDto).ToList();
            return Ok(blogPostDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving popular blog posts");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("categories")]
    public async Task<ActionResult<IEnumerable<BlogCategoryDto>>> GetCategories()
    {
        try
        {
            var categories = await _context.BlogPosts
                .Where(bp => bp.IsPublished)
                .GroupBy(bp => bp.Category)
                .Select(g => new BlogCategoryDto
                {
                    Name = g.Key,
                    PostCount = g.Count()
                })
                .OrderBy(c => c.Name)
                .ToListAsync();

            return Ok(categories);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving blog categories");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("tags")]
    public async Task<ActionResult<IEnumerable<BlogTagDto>>> GetTags()
    {
        try
        {
            var allTags = await _context.BlogPosts
                .Where(bp => bp.IsPublished && !string.IsNullOrEmpty(bp.Tags))
                .Select(bp => bp.Tags)
                .ToListAsync();

            var tagCounts = new Dictionary<string, int>();
            foreach (var tagString in allTags)
            {
                var tags = tagString.Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(t => t.Trim())
                    .Where(t => !string.IsNullOrEmpty(t));

                foreach (var tag in tags)
                {
                    tagCounts[tag] = tagCounts.GetValueOrDefault(tag, 0) + 1;
                }
            }

            var tagDtos = tagCounts
                .Select(kvp => new BlogTagDto
                {
                    Name = kvp.Key,
                    PostCount = kvp.Value
                })
                .OrderByDescending(t => t.PostCount)
                .ThenBy(t => t.Name)
                .ToList();

            return Ok(tagDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving blog tags");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("statistics")]
    [Authorize(Roles = "Admin,Moderator")]
    public async Task<ActionResult<BlogStatisticsDto>> GetBlogStatistics()
    {
        try
        {
            var totalPosts = await _context.BlogPosts.CountAsync();
            var publishedPosts = await _context.BlogPosts.CountAsync(bp => bp.IsPublished);
            var draftPosts = totalPosts - publishedPosts;
            var featuredPosts = await _context.BlogPosts.CountAsync(bp => bp.IsFeatured);
            var totalViews = await _context.BlogPosts.SumAsync(bp => bp.ViewCount);

            var statistics = new BlogStatisticsDto
            {
                TotalPosts = totalPosts,
                PublishedPosts = publishedPosts,
                DraftPosts = draftPosts,
                FeaturedPosts = new List<BlogPostDto>(),
                TotalViews = totalViews
            };

            return Ok(statistics);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving blog statistics");
            return StatusCode(500, "Internal server error");
        }
    }

    private BlogPostDto MapBlogPostToDto(BlogPost blogPost)
    {
        return new BlogPostDto
        {
            Id = blogPost.Id,
            Title = blogPost.Title,
            Slug = blogPost.Slug,
            Excerpt = blogPost.Summary,
            Content = blogPost.Content,
            Category = blogPost.Category,
            Tags = !string.IsNullOrEmpty(blogPost.Tags) ? blogPost.Tags.Split(',').ToList() : new List<string>(),
            FeaturedImageUrl = blogPost.ImageUrl,
            IsFeatured = blogPost.IsFeatured,
            IsPublished = blogPost.IsPublished,
            ViewCount = blogPost.ViewCount,
            AuthorId = blogPost.AuthorId,
            AuthorName = blogPost.Author?.UserName,
            CreatedAt = blogPost.CreatedAt,
            UpdatedAt = blogPost.UpdatedAt,
            PublishedAt = blogPost.PublishedAt
        };
    }

    private string GenerateSlug(string title)
    {
        if (string.IsNullOrEmpty(title))
            return string.Empty;

        // Convert to lowercase and replace spaces with hyphens
        var slug = title.ToLowerInvariant()
            .Replace(" ", "-")
            .Replace("_", "-");

        // Remove special characters except hyphens
        slug = System.Text.RegularExpressions.Regex.Replace(slug, @"[^a-z0-9\-]", "");

        // Remove multiple consecutive hyphens
        slug = System.Text.RegularExpressions.Regex.Replace(slug, @"-+", "-");

        // Remove leading and trailing hyphens
        slug = slug.Trim('-');

        return slug;
    }
}