using TaskManagement.Domain.Entities;

namespace TaskManagement.Domain.Tests;

public sealed class TaskItemTests
{
    [Fact]
    public void ConstructorCreatesAnIncompleteTaskForItsOwner()
    {
        var userId = Guid.NewGuid();

        var task = new TaskItem(userId, "Study", "Read the documentation");

        Assert.NotEqual(Guid.Empty, task.Id);
        Assert.Equal(userId, task.UserId);
        Assert.Equal("Study", task.Title);
        Assert.Equal("Read the documentation", task.Description);
        Assert.False(task.IsCompleted);
        Assert.NotEqual(default, task.CreatedAt);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void ConstructorRejectsBlankTitles(string title)
    {
        Assert.Throws<ArgumentException>(() => new TaskItem(Guid.NewGuid(), title, string.Empty));
    }

    [Fact]
    public void UpdateTitleRejectsTitlesLongerThanTheDomainLimit()
    {
        var task = new TaskItem(Guid.NewGuid(), "Study", string.Empty);
        var title = new string('a', TaskItem.TitleMaxLength + 1);

        Assert.Throws<ArgumentException>(() => task.UpdateTitle(title));
    }

    [Fact]
    public void CompleteMarksTaskAsCompleted()
    {
        var task = new TaskItem(Guid.NewGuid(), "Study", string.Empty);

        task.Complete();

        Assert.True(task.IsCompleted);
    }
}
