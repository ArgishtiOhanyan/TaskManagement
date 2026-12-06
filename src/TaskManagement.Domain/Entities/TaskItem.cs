namespace TaskManagement.Domain.Entities;

public class TaskItem
{
    public Guid Id { get; private set; }    
    public string Title { get; private set; }
    public string Description { get; private set; }
    public bool IsCompleted { get; private set; } = false;
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    public TaskItem(string title, string description)
    {
        if(string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Task title cnot be empty.");
        }
        Id = Guid.NewGuid();
        Title = title;
        Description = description;
        IsCompleted = false;
        CreatedAt = DateTime.UtcNow;
    }
    public void Complete()
    {
        IsCompleted = true;
    }

    public void UpdateDescription(string description)
    {
        Description = description;
    }
    public void UpdateTitle(string title)
    {
        if(string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Task title cannot be empty");
        }
        Title = title;
    }
}