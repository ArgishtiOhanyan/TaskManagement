namespace TaskManagement.Domain.Entities;

public class TaskItem
{
    public const int TitleMaxLength = 200;
    public const int DescriptionMaxLength = 2000;

    private TaskItem()
    {
        Title = string.Empty;
        Description = string.Empty;
    }

    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string Title { get; private set; }
    public string Description { get; private set; }
    public bool IsCompleted { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public TaskItem(Guid userId, string title, string description)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("Task owner is required.", nameof(userId));
        }

        ValidateTitle(title);
        ValidateDescription(description);

        Id = Guid.NewGuid();
        UserId = userId;
        Title = title;
        Description = description;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public void Complete()
    {
        IsCompleted = true;
    }

    public void UpdateDescription(string description)
    {
        ValidateDescription(description);
        Description = description;
    }

    public void UpdateTitle(string title)
    {
        ValidateTitle(title);
        Title = title;
    }

    private static void ValidateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Task title cannot be empty.", nameof(title));
        }

        if (title.Length > TitleMaxLength)
        {
            throw new ArgumentException($"Task title cannot exceed {TitleMaxLength} characters.", nameof(title));
        }
    }

    private static void ValidateDescription(string description)
    {
        ArgumentNullException.ThrowIfNull(description);
        if (description.Length > DescriptionMaxLength)
        {
            throw new ArgumentException(
                $"Task description cannot exceed {DescriptionMaxLength} characters.",
                nameof(description));
        }
    }
}