using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagement.API.Data;
using TaskManagement.API.DTOs.Tasks;
using TaskItem = TaskManagement.API.Models.Task;

namespace TaskManagement.API.Controllers;

[ApiController]
[Route("api/tasks")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public TasksController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet("GetByCriteria")]
    public async Task<ActionResult<IEnumerable<TaskResponseDto>>> GetByCriteria([FromQuery] TaskCriteriaDto criteria)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
        {
            return Unauthorized(new { message = "Invalid user token." });
        }

        var query = _context.Tasks
            .AsNoTracking()
            .Where(t => t.UserId == userId.Value);

        if (!string.IsNullOrWhiteSpace(criteria.Title))
        {
            var titleFilter = criteria.Title.Trim().ToLower();
            query = query.Where(t => t.Title.ToLower().Contains(titleFilter));
        }

        if (criteria.StatusId.HasValue)
        {
            query = query.Where(t => t.StatusId == criteria.StatusId.Value);
        }

        var tasks = await query
            .OrderByDescending(t => t.Id)
            .Select(t => MapToResponseDto(t, t.Status.Name))
            .ToListAsync();

        return Ok(tasks);
    }

    [HttpGet("GetById/{id:long}")]
    public async Task<ActionResult<TaskResponseDto>> GetById(long id)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
        {
            return Unauthorized(new { message = "Invalid user token." });
        }

        var task = await _context.Tasks
            .AsNoTracking()
            .Include(t => t.Status)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (task is null)
        {
            return NotFound(new { message = "Task not found." });
        }

        if (task.UserId != userId.Value)
        {
            return BadRequest(new { message = "You do not have permission to view this task." });
        }

        return Ok(MapToResponseDto(task, task.Status.Name));
    }

    [HttpPost("Add")]
    public async Task<ActionResult<TaskResponseDto>> Add([FromBody] CreateTaskDto dto)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
        {
            return Unauthorized(new { message = "Invalid user token." });
        }

        if (dto.FromDate > dto.ToDate)
        {
            return BadRequest(new { message = "FromDate must be less than or equal to ToDate." });
        }

        var statusName = await GetStatusNameAsync(dto.StatusId);
        if (statusName is null)
        {
            return BadRequest(new { message = "Invalid StatusId." });
        }

        var task = new TaskItem { UserId = userId.Value };
        SetTaskDetails(task, dto);

        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();

        var response = MapToResponseDto(task, statusName);
        return CreatedAtAction(nameof(GetById), new { id = task.Id }, response);
    }

    [HttpPut("Update")]
    public async Task<ActionResult<TaskResponseDto>> Update([FromBody] UpdateTaskDto dto)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
        {
            return Unauthorized(new { message = "Invalid user token." });
        }

        if (dto.FromDate > dto.ToDate)
        {
            return BadRequest(new { message = "FromDate must be less than or equal to ToDate." });
        }

        var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == dto.Id);
        if (task is null)
        {
            return NotFound(new { message = "Task not found." });
        }

        if (task.UserId != userId.Value)
        {
            return BadRequest(new { message = "You do not have permission to update this task." });
        }

        var statusName = await GetStatusNameAsync(dto.StatusId);
        if (statusName is null)
        {
            return BadRequest(new { message = "Invalid StatusId." });
        }

        SetTaskDetails(task, dto);
        await _context.SaveChangesAsync();

        return Ok(MapToResponseDto(task, statusName));
    }

    [HttpDelete("Delete/{id:long}")]
    public async Task<ActionResult> Delete(long id)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
        {
            return Unauthorized(new { message = "Invalid user token." });
        }

        var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id);
        if (task is null)
        {
            return NotFound(new { message = "Task not found." });
        }

        if (task.UserId != userId.Value)
        {
            return BadRequest(new { message = "You do not have permission to delete this task." });
        }

        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Task deleted successfully." });
    }

    private long? GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst("UserId")?.Value;
        return long.TryParse(userIdClaim, out var userId) ? userId : null;
    }

    private Task<string?> GetStatusNameAsync(long statusId)
    {
        // Minor code 0 identifies the category heading.
        return _context.Lookups
            .Where(l => l.Id == statusId && l.MajorCode == 1 && l.MinorCode != 0)
            .Select(l => l.Name)
            .FirstOrDefaultAsync();
    }

    private static void SetTaskDetails(TaskItem task, CreateTaskDto dto)
    {
        task.Title = dto.Title.Trim();
        task.Description = dto.Description?.Trim();
        task.FromDate = dto.FromDate;
        task.ToDate = dto.ToDate;
        task.StatusId = dto.StatusId;
    }

    private static TaskResponseDto MapToResponseDto(TaskItem task, string statusName)
    {
        return new TaskResponseDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            FromDate = task.FromDate,
            ToDate = task.ToDate,
            StatusId = task.StatusId,
            StatusName = statusName,
            UserId = task.UserId
        };
    }
}
