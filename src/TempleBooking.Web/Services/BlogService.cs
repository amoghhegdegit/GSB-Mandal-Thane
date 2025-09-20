using System.Text;
using System.Text.Json;

namespace TempleBooking.Web.Services;

public class BlogService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<BlogService> _logger;

    public BlogService(IHttpClientFactory httpClientFactory, ILogger<BlogService> logger)
    {
        _httpClient = httpClientFactory.CreateClient("ApiClient");
        _logger = logger;
    }

    public async Task<BlogResponse<List<BlogPostDto>>> GetBlogPostsAsync(BlogSearchRequest? request = null)
    {
        try
        {
            var queryString = BuildQueryString(request);
            var response = await _httpClient.GetAsync($"blog{queryString}");
            
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var posts = JsonSerializer.Deserialize<List<BlogPostDto>>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return new BlogResponse<List<BlogPostDto>>
                {
                    Success = true,
                    Data = posts ?? new List<BlogPostDto>(),
                    TotalCount = GetHeaderValue(response, "X-Total-Count"),
                    Page = GetHeaderValue(response, "X-Page"),
                    PageSize = GetHeaderValue(response, "X-Page-Size")
                };
            }

            return new BlogResponse<List<BlogPostDto>>
            {
                Success = false,
                ErrorMessage = "Failed to retrieve blog posts"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving blog posts");
            return new BlogResponse<List<BlogPostDto>>
            {
                Success = false,
                ErrorMessage = "An error occurred while retrieving blog posts"
            };
        }
    }

    public async Task<BlogResponse<BlogPostDto>> GetBlogPostAsync(int id)
    {
        try
        {
            var response = await _httpClient.GetAsync($"blog/{id}");
            
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var post = JsonSerializer.Deserialize<BlogPostDto>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return new BlogResponse<BlogPostDto>
                {
                    Success = true,
                    Data = post
                };
            }

            return new BlogResponse<BlogPostDto>
            {
                Success = false,
                ErrorMessage = response.StatusCode == System.Net.HttpStatusCode.NotFound ? "Blog post not found" : "Failed to retrieve blog post"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving blog post {PostId}", id);
            return new BlogResponse<BlogPostDto>
            {
                Success = false,
                ErrorMessage = "An error occurred while retrieving the blog post"
            };
        }
    }

    public async Task<BlogResponse<BlogPostDto>> GetBlogPostBySlugAsync(string slug)
    {
        try
        {
            var response = await _httpClient.GetAsync($"blog/slug/{slug}");
            
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var post = JsonSerializer.Deserialize<BlogPostDto>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return new BlogResponse<BlogPostDto>
                {
                    Success = true,
                    Data = post
                };
            }

            return new BlogResponse<BlogPostDto>
            {
                Success = false,
                ErrorMessage = response.StatusCode == System.Net.HttpStatusCode.NotFound ? "Blog post not found" : "Failed to retrieve blog post"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving blog post by slug {Slug}", slug);
            return new BlogResponse<BlogPostDto>
            {
                Success = false,
                ErrorMessage = "An error occurred while retrieving the blog post"
            };
        }
    }

    public async Task<BlogResponse<List<BlogCategoryDto>>> GetCategoriesAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("blog/categories");
            
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var categories = JsonSerializer.Deserialize<List<BlogCategoryDto>>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return new BlogResponse<List<BlogCategoryDto>>
                {
                    Success = true,
                    Data = categories ?? new List<BlogCategoryDto>()
                };
            }

            return new BlogResponse<List<BlogCategoryDto>>
            {
                Success = false,
                ErrorMessage = "Failed to retrieve categories"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving blog categories");
            return new BlogResponse<List<BlogCategoryDto>>
            {
                Success = false,
                ErrorMessage = "An error occurred while retrieving categories"
            };
        }
    }

    public async Task<BlogResponse<List<BlogTagDto>>> GetTagsAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("blog/tags");
            
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var tags = JsonSerializer.Deserialize<List<BlogTagDto>>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return new BlogResponse<List<BlogTagDto>>
                {
                    Success = true,
                    Data = tags ?? new List<BlogTagDto>()
                };
            }

            return new BlogResponse<List<BlogTagDto>>
            {
                Success = false,
                ErrorMessage = "Failed to retrieve tags"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving blog tags");
            return new BlogResponse<List<BlogTagDto>>
            {
                Success = false,
                ErrorMessage = "An error occurred while retrieving tags"
            };
        }
    }

    public async Task<BlogResponse<BlogStatisticsDto>> GetStatisticsAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("blog/statistics");
            
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var statistics = JsonSerializer.Deserialize<BlogStatisticsDto>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return new BlogResponse<BlogStatisticsDto>
                {
                    Success = true,
                    Data = statistics
                };
            }

            return new BlogResponse<BlogStatisticsDto>
            {
                Success = false,
                ErrorMessage = "Failed to retrieve statistics"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving blog statistics");
            return new BlogResponse<BlogStatisticsDto>
            {
                Success = false,
                ErrorMessage = "An error occurred while retrieving statistics"
            };
        }
    }

    private string BuildQueryString(BlogSearchRequest? request)
    {
        if (request == null) return string.Empty;

        var queryParams = new List<string>();

        if (!string.IsNullOrEmpty(request.SearchTerm))
            queryParams.Add($"searchTerm={Uri.EscapeDataString(request.SearchTerm)}");
        
        if (!string.IsNullOrEmpty(request.Category))
            queryParams.Add($"category={Uri.EscapeDataString(request.Category)}");
        
        if (!string.IsNullOrEmpty(request.Tag))
            queryParams.Add($"tag={Uri.EscapeDataString(request.Tag)}");
        
        if (!string.IsNullOrEmpty(request.Author))
            queryParams.Add($"author={Uri.EscapeDataString(request.Author)}");
        
        if (request.IsPublished.HasValue)
            queryParams.Add($"isPublished={request.IsPublished.Value}");
        
        if (request.StartDate.HasValue)
            queryParams.Add($"startDate={request.StartDate.Value:yyyy-MM-dd}");
        
        if (request.EndDate.HasValue)
            queryParams.Add($"endDate={request.EndDate.Value:yyyy-MM-dd}");
        
        queryParams.Add($"page={request.Page}");
        queryParams.Add($"pageSize={request.PageSize}");
        queryParams.Add($"sortBy={request.SortBy}");
        queryParams.Add($"sortOrder={request.SortOrder}");

        return queryParams.Any() ? "?" + string.Join("&", queryParams) : string.Empty;
    }

    private int GetHeaderValue(HttpResponseMessage response, string headerName)
    {
        if (response.Headers.TryGetValues(headerName, out var values))
        {
            if (int.TryParse(values.FirstOrDefault(), out var value))
                return value;
        }
        return 0;
    }
}

public class BlogResponse<T>
{
    public bool Success { get; set; }
    public T? Data { get; set; }
    public string? ErrorMessage { get; set; }
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}

public class BlogSearchRequest
{
    public string? SearchTerm { get; set; }
    public string? Category { get; set; }
    public string? Tag { get; set; }
    public string? Author { get; set; }
    public bool? IsPublished { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string SortBy { get; set; } = "publishedAt";
    public string SortOrder { get; set; } = "DESC";
}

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