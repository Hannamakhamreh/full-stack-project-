namespace TaskManagement.API.Models;

public class Lookup
{
    public long Id { get; set; }

    public int MajorCode { get; set; }

    public int MinorCode { get; set; }

    public string Name { get; set; } = string.Empty;

    // Navigation property
    public ICollection<Task> Tasks { get; set; } = new List<Task>();
}
