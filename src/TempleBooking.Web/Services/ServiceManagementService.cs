using System.Text;
using System.Text.Json;

namespace TempleBooking.Web.Services;

public class ServiceManagementService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ServiceManagementService> _logger;

    public ServiceManagementService(IHttpClientFactory httpClientFactory, ILogger<ServiceManagementService> logger)
    {
        _httpClient = httpClientFactory.CreateClient("ApiClient");
        _logger = logger;
    }

    public async Task<ServiceResponse<List<ServiceDto>>> GetServicesAsync(ServiceSearchRequest? request = null)
    {
        try
        {
            var queryString = BuildQueryString(request);
            var response = await _httpClient.GetAsync($"services{queryString}");
            
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var services = JsonSerializer.Deserialize<List<ServiceDto>>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return new ServiceResponse<List<ServiceDto>>
                {
                    Success = true,
                    Data = services ?? new List<ServiceDto>(),
                    TotalCount = GetHeaderValue(response, "X-Total-Count"),
                    Page = GetHeaderValue(response, "X-Page"),
                    PageSize = GetHeaderValue(response, "X-Page-Size")
                };
            }

            return new ServiceResponse<List<ServiceDto>>
            {
                Success = false,
                ErrorMessage = "Failed to retrieve services"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving services");
            return new ServiceResponse<List<ServiceDto>>
            {
                Success = false,
                ErrorMessage = "An error occurred while retrieving services"
            };
        }
    }

    public async Task<ServiceResponse<ServiceDto>> GetServiceAsync(int id)
    {
        try
        {
            var response = await _httpClient.GetAsync($"services/{id}");
            
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var service = JsonSerializer.Deserialize<ServiceDto>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return new ServiceResponse<ServiceDto>
                {
                    Success = true,
                    Data = service
                };
            }

            return new ServiceResponse<ServiceDto>
            {
                Success = false,
                ErrorMessage = response.StatusCode == System.Net.HttpStatusCode.NotFound ? "Service not found" : "Failed to retrieve service"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving service {ServiceId}", id);
            return new ServiceResponse<ServiceDto>
            {
                Success = false,
                ErrorMessage = "An error occurred while retrieving the service"
            };
        }
    }

    public async Task<ServiceResponse<List<ServiceCategoryDto>>> GetCategoriesAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("services/categories");
            
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var categories = JsonSerializer.Deserialize<List<ServiceCategoryDto>>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return new ServiceResponse<List<ServiceCategoryDto>>
                {
                    Success = true,
                    Data = categories ?? new List<ServiceCategoryDto>()
                };
            }

            return new ServiceResponse<List<ServiceCategoryDto>>
            {
                Success = false,
                ErrorMessage = "Failed to retrieve categories"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving service categories");
            return new ServiceResponse<List<ServiceCategoryDto>>
            {
                Success = false,
                ErrorMessage = "An error occurred while retrieving categories"
            };
        }
    }

    public async Task<ServiceResponse<ServiceAvailabilityResponseDto>> CheckAvailabilityAsync(int serviceId, DateTime date)
    {
        try
        {
            var request = new { Date = date };
            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"services/{serviceId}/check-availability", content);
            
            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                var availability = JsonSerializer.Deserialize<ServiceAvailabilityResponseDto>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return new ServiceResponse<ServiceAvailabilityResponseDto>
                {
                    Success = true,
                    Data = availability
                };
            }

            return new ServiceResponse<ServiceAvailabilityResponseDto>
            {
                Success = false,
                ErrorMessage = "Failed to check availability"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking availability for service {ServiceId}", serviceId);
            return new ServiceResponse<ServiceAvailabilityResponseDto>
            {
                Success = false,
                ErrorMessage = "An error occurred while checking availability"
            };
        }
    }

    private string BuildQueryString(ServiceSearchRequest? request)
    {
        if (request == null) return string.Empty;

        var queryParams = new List<string>();

        if (!string.IsNullOrEmpty(request.SearchTerm))
            queryParams.Add($"searchTerm={Uri.EscapeDataString(request.SearchTerm)}");
        
        if (!string.IsNullOrEmpty(request.Category))
            queryParams.Add($"category={Uri.EscapeDataString(request.Category)}");
        
        if (request.MinPrice.HasValue)
            queryParams.Add($"minPrice={request.MinPrice.Value}");
        
        if (request.MaxPrice.HasValue)
            queryParams.Add($"maxPrice={request.MaxPrice.Value}");
        
        if (request.MinDuration.HasValue)
            queryParams.Add($"minDuration={request.MinDuration.Value}");
        
        if (request.MaxDuration.HasValue)
            queryParams.Add($"maxDuration={request.MaxDuration.Value}");
        
        if (request.IsAvailable.HasValue)
            queryParams.Add($"isAvailable={request.IsAvailable.Value}");
        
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

public class ServiceResponse<T>
{
    public bool Success { get; set; }
    public T? Data { get; set; }
    public string? ErrorMessage { get; set; }
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}

public class ServiceSearchRequest
{
    public string? SearchTerm { get; set; }
    public string? Category { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public int? MinDuration { get; set; }
    public int? MaxDuration { get; set; }
    public bool? IsAvailable { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string SortBy { get; set; } = "name";
    public string SortOrder { get; set; } = "ASC";
}

public class ServiceDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Category { get; set; } = string.Empty;
    public int Duration { get; set; }
    public string? ImageUrl { get; set; }
    public string? Requirements { get; set; }
    public string? Benefits { get; set; }
    public bool IsActive { get; set; }
    public bool IsAvailable { get; set; }
    public int MaxBookingsPerDay { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public string? SpecialInstructions { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public string? UpdatedBy { get; set; }
    public int TotalBookings { get; set; }
    public double AverageRating { get; set; }
    public bool IsPopular { get; set; }
    public bool IsNew { get; set; }
}

public class ServiceCategoryDto
{
    public string Name { get; set; } = string.Empty;
    public int ServiceCount { get; set; }
}

public class ServiceAvailabilityResponseDto
{
    public int ServiceId { get; set; }
    public DateTime Date { get; set; }
    public bool IsAvailable { get; set; }
    public int RemainingSlots { get; set; }
    public List<TimeSlot> AvailableTimeSlots { get; set; } = new();
    public string Message { get; set; } = string.Empty;
}

public class TimeSlot
{
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public bool IsAvailable { get; set; }
    public int AvailableSlots { get; set; }
}