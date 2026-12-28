using System.ComponentModel.DataAnnotations;

namespace TaskManagement.API.DTOs.Tasks;

public class UpdateTaskDto
{
    [Required]
    public long Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }

    [Required]
    public DateTime FromDate { get; set; }

    [Required]
    public DateTime ToDate { get; set; }

    [Required]
    public long StatusId { get; set; }
}
