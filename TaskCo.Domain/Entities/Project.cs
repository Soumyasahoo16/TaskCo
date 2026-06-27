namespace TaskCo.Domain.Entities;

public class Project
{
    public Guid Id { get; set; }
    public Guid OwnerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public User Owner { get; set; } = null!;
    public ICollection<TaskItem> TaskItems { get; set; } = new List<TaskItem>();
}
