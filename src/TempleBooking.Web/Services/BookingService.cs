using System.Text;
using System.Text.Json;

namespace TempleBooking.Web.Services;

public class BookingService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<BookingService> _logger;

    public BookingService(IHttpClientFactory httpClientFactory, ILogger<BookingService> logger)
    {
        _httpClient = httpClientFactory.CreateClient("ApiClient");
        _logger = logger;
    }

    public async Task<BookingResponse<List<BookingDto>>> GetBookingsAsync(BookingSearchRequest? request = null)
    {
        try
        {
            var queryString = BuildQueryString(request);
            var response = await _httpClient.GetAsync($"bookings{queryString}");
            
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var bookings = JsonSerializer.Deserialize<List<BookingDto>>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return new BookingResponse<List<BookingDto>>
                {
                    Success = true,
                    Data = bookings ?? new List<BookingDto>(),
                    TotalCount = GetHeaderValue(response, "X-Total-Count"),
                    Page = GetHeaderValue(response, "X-Page"),
                    PageSize = GetHeaderValue(response, "X-Page-Size")
                };
            }

            return new BookingResponse<List<BookingDto>>
            {
                Success = false,
                ErrorMessage = "Failed to retrieve bookings"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving bookings");
            return new BookingResponse<List<BookingDto>>
            {
                Success = false,
                ErrorMessage = "An error occurred while retrieving bookings"
            };
        }
    }

    public async Task<BookingResponse<BookingDto>> GetBookingAsync(int id)
    {
        try
        {
            var response = await _httpClient.GetAsync($"bookings/{id}");
            
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var booking = JsonSerializer.Deserialize<BookingDto>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return new BookingResponse<BookingDto>
                {
                    Success = true,
                    Data = booking
                };
            }

            return new BookingResponse<BookingDto>
            {
                Success = false,
                ErrorMessage = response.StatusCode == System.Net.HttpStatusCode.NotFound ? "Booking not found" : "Failed to retrieve booking"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving booking {BookingId}", id);
            return new BookingResponse<BookingDto>
            {
                Success = false,
                ErrorMessage = "An error occurred while retrieving the booking"
            };
        }
    }

    public async Task<BookingResponse<BookingDto>> CreateBookingAsync(CreateBookingRequestDto request)
    {
        try
        {
            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("bookings", content);
            
            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                var booking = JsonSerializer.Deserialize<BookingDto>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return new BookingResponse<BookingDto>
                {
                    Success = true,
                    Data = booking
                };
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return new BookingResponse<BookingDto>
            {
                Success = false,
                ErrorMessage = errorContent
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating booking");
            return new BookingResponse<BookingDto>
            {
                Success = false,
                ErrorMessage = "An error occurred while creating the booking"
            };
        }
    }

    public async Task<BookingResponse<BookingDto>> UpdateBookingAsync(int id, UpdateBookingRequestDto request)
    {
        try
        {
            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"bookings/{id}", content);
            
            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                var booking = JsonSerializer.Deserialize<BookingDto>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return new BookingResponse<BookingDto>
                {
                    Success = true,
                    Data = booking
                };
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return new BookingResponse<BookingDto>
            {
                Success = false,
                ErrorMessage = errorContent
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating booking {BookingId}", id);
            return new BookingResponse<BookingDto>
            {
                Success = false,
                ErrorMessage = "An error occurred while updating the booking"
            };
        }
    }

    public async Task<BookingResponse<bool>> CancelBookingAsync(int id, string? reason = null)
    {
        try
        {
            var request = new { Reason = reason };
            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"bookings/{id}/cancel", content);
            
            return new BookingResponse<bool>
            {
                Success = response.IsSuccessStatusCode,
                Data = response.IsSuccessStatusCode,
                ErrorMessage = response.IsSuccessStatusCode ? null : "Failed to cancel booking"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error canceling booking {BookingId}", id);
            return new BookingResponse<bool>
            {
                Success = false,
                ErrorMessage = "An error occurred while canceling the booking"
            };
        }
    }

    public async Task<BookingResponse<bool>> RateBookingAsync(int id, RateBookingRequestDto request)
    {
        try
        {
            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"bookings/{id}/rate", content);
            
            return new BookingResponse<bool>
            {
                Success = response.IsSuccessStatusCode,
                Data = response.IsSuccessStatusCode,
                ErrorMessage = response.IsSuccessStatusCode ? null : "Failed to rate booking"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error rating booking {BookingId}", id);
            return new BookingResponse<bool>
            {
                Success = false,
                ErrorMessage = "An error occurred while rating the booking"
            };
        }
    }

    public async Task<BookingResponse<BookingStatisticsDto>> GetStatisticsAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("bookings/statistics");
            
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var statistics = JsonSerializer.Deserialize<BookingStatisticsDto>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return new BookingResponse<BookingStatisticsDto>
                {
                    Success = true,
                    Data = statistics
                };
            }

            return new BookingResponse<BookingStatisticsDto>
            {
                Success = false,
                ErrorMessage = "Failed to retrieve statistics"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving booking statistics");
            return new BookingResponse<BookingStatisticsDto>
            {
                Success = false,
                ErrorMessage = "An error occurred while retrieving statistics"
            };
        }
    }

    private string BuildQueryString(BookingSearchRequest? request)
    {
        if (request == null) return string.Empty;

        var queryParams = new List<string>();

        if (!string.IsNullOrEmpty(request.UserId))
            queryParams.Add($"userId={Uri.EscapeDataString(request.UserId)}");
        
        if (request.ServiceId.HasValue)
            queryParams.Add($"serviceId={request.ServiceId.Value}");
        
        if (!string.IsNullOrEmpty(request.Status))
            queryParams.Add($"status={Uri.EscapeDataString(request.Status)}");
        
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

public class BookingResponse<T>
{
    public bool Success { get; set; }
    public T? Data { get; set; }
    public string? ErrorMessage { get; set; }
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}

public class BookingSearchRequest
{
    public string? UserId { get; set; }
    public int? ServiceId { get; set; }
    public string? Status { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string SortBy { get; set; } = "bookingDate";
    public string SortOrder { get; set; } = "DESC";
}

public class BookingDto
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string UserEmail { get; set; } = string.Empty;
    public int ServiceId { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public DateTime BookingDate { get; set; }
    public TimeSpan BookingTime { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public string? SpecialRequests { get; set; }
    public string? CancellationReason { get; set; }
    public DateTime? CancelledAt { get; set; }
    public int? Rating { get; set; }
    public string? Review { get; set; }
    public DateTime? RatedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class CreateBookingRequestDto
{
    public int ServiceId { get; set; }
    public DateTime BookingDate { get; set; }
    public TimeSpan BookingTime { get; set; }
    public string? SpecialRequests { get; set; }
}

public class UpdateBookingRequestDto
{
    public DateTime BookingDate { get; set; }
    public TimeSpan BookingTime { get; set; }
    public string? SpecialRequests { get; set; }
}

public class RateBookingRequestDto
{
    public int Rating { get; set; }
    public string? Review { get; set; }
}

public class BookingStatisticsDto
{
    public int TotalBookings { get; set; }
    public int PendingBookings { get; set; }
    public int ConfirmedBookings { get; set; }
    public int CompletedBookings { get; set; }
    public int CancelledBookings { get; set; }
    public decimal TotalRevenue { get; set; }
    public double AverageRating { get; set; }
    public List<MonthlyBookingStats> MonthlyStats { get; set; } = new();
    public List<ServiceBookingStats> ServiceStats { get; set; } = new();
}

public class MonthlyBookingStats
{
    public int Year { get; set; }
    public int Month { get; set; }
    public int BookingCount { get; set; }
    public decimal Revenue { get; set; }
}

public class ServiceBookingStats
{
    public int ServiceId { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public int BookingCount { get; set; }
    public decimal Revenue { get; set; }
    public double AverageRating { get; set; }
}