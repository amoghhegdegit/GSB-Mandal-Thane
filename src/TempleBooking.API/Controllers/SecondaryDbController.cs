using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TempleBooking.Infrastructure.Data;

namespace TempleBooking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SecondaryDbController : ControllerBase
{
    private readonly SecondaryDbContext _secondaryContext;
    private readonly ILogger<SecondaryDbController> _logger;

    public SecondaryDbController(SecondaryDbContext secondaryContext, ILogger<SecondaryDbController> logger)
    {
        _secondaryContext = secondaryContext;
        _logger = logger;
    }

    /// <summary>
    /// Test the secondary database connection
    /// </summary>
    [HttpGet("test-connection")]
    public async Task<IActionResult> TestConnection()
    {
        try
        {
            // Test if we can connect to the database
            var canConnect = await _secondaryContext.Database.CanConnectAsync();
            
            if (canConnect)
            {
                return Ok(new { 
                    success = true, 
                    message = "Secondary database connection successful",
                    timestamp = DateTime.UtcNow
                });
            }
            else
            {
                return BadRequest(new { 
                    success = false, 
                    message = "Cannot connect to secondary database" 
                });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error testing secondary database connection");
            return StatusCode(500, new { 
                success = false, 
                message = "Error testing database connection", 
                error = ex.Message 
            });
        }
    }

    /// <summary>
    /// Get all audit logs from secondary database
    /// </summary>
    [HttpGet("audit-logs")]
    public async Task<IActionResult> GetAuditLogs([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        try
        {
            var skip = (page - 1) * pageSize;
            var auditLogs = await _secondaryContext.AuditLogs
                .OrderByDescending(a => a.Timestamp)
                .Skip(skip)
                .Take(pageSize)
                .ToListAsync();

            var totalCount = await _secondaryContext.AuditLogs.CountAsync();

            return Ok(new
            {
                data = auditLogs,
                pagination = new
                {
                    page,
                    pageSize,
                    totalCount,
                    totalPages = (int)Math.Ceiling((double)totalCount / pageSize)
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving audit logs");
            return StatusCode(500, new { message = "Error retrieving audit logs", error = ex.Message });
        }
    }

    /// <summary>
    /// Create a new audit log entry
    /// </summary>
    [HttpPost("audit-logs")]
    public async Task<IActionResult> CreateAuditLog([FromBody] CreateAuditLogRequest request)
    {
        try
        {
            var auditLog = new AuditLog
            {
                Action = request.Action,
                EntityName = request.EntityName,
                EntityId = request.EntityId,
                UserId = User.FindFirst("sub")?.Value ?? User.FindFirst("id")?.Value,
                UserName = User.Identity?.Name,
                OldValues = request.OldValues,
                NewValues = request.NewValues,
                IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString(),
                UserAgent = Request.Headers["User-Agent"].ToString()
            };

            _secondaryContext.AuditLogs.Add(auditLog);
            await _secondaryContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAuditLogs), new { id = auditLog.Id }, auditLog);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating audit log");
            return StatusCode(500, new { message = "Error creating audit log", error = ex.Message });
        }
    }

    /// <summary>
    /// Get all system configurations
    /// </summary>
    [HttpGet("configurations")]
    public async Task<IActionResult> GetConfigurations()
    {
        try
        {
            var configurations = await _secondaryContext.SystemConfigurations
                .Where(c => c.IsActive)
                .OrderBy(c => c.Category)
                .ThenBy(c => c.Key)
                .ToListAsync();

            return Ok(configurations);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving system configurations");
            return StatusCode(500, new { message = "Error retrieving configurations", error = ex.Message });
        }
    }

    /// <summary>
    /// Create or update a system configuration
    /// </summary>
    [HttpPost("configurations")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> CreateOrUpdateConfiguration([FromBody] SystemConfigurationRequest request)
    {
        try
        {
            var existingConfig = await _secondaryContext.SystemConfigurations
                .FirstOrDefaultAsync(c => c.Key == request.Key);

            if (existingConfig != null)
            {
                existingConfig.Value = request.Value;
                existingConfig.Description = request.Description;
                existingConfig.Category = request.Category;
                existingConfig.UpdatedAt = DateTime.UtcNow;
            }
            else
            {
                var newConfig = new SystemConfiguration
                {
                    Key = request.Key,
                    Value = request.Value,
                    Description = request.Description,
                    Category = request.Category
                };
                _secondaryContext.SystemConfigurations.Add(newConfig);
            }

            await _secondaryContext.SaveChangesAsync();
            return Ok(new { message = "Configuration saved successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving system configuration");
            return StatusCode(500, new { message = "Error saving configuration", error = ex.Message });
        }
    }
}

// DTOs for the controller
public class CreateAuditLogRequest
{
    public string Action { get; set; } = string.Empty;
    public string EntityName { get; set; } = string.Empty;
    public string EntityId { get; set; } = string.Empty;
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
}

public class SystemConfigurationRequest
{
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Category { get; set; } = "General";
}