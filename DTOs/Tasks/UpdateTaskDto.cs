using System.ComponentModel.DataAnnotations;

namespace TaskManagement.API.DTOs.Tasks;

public class UpdateTaskDto : CreateTaskDto
{
    [Required]
    public long Id { get; set; }
}
