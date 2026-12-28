using System.ComponentModel.DataAnnotations.Schema;

namespace TaskManagement.API.Models;

[Table("Tasks")]
public class Task
{
    public long Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime FromDate { get; set; }

    public DateTime ToDate { get; set; }

    // Foreign key -> Lookups.Id
    public long StatusId { get; set; }

    public Lookup Status { get; set; } = null!;

    // Foreign key -> Users.Id
    public long UserId { get; set; }

    public User User { get; set; } = null!;
}
