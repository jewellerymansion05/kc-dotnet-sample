using TodoApi.Services;
using Xunit;

namespace TodoApi.Tests;

public class TodoServiceTests
{
    [Fact]
    public void Add_gives_each_item_a_new_id()
    {
        var todos = new TodoService();
        var a = todos.Add("Buy milk");
        var b = todos.Add("Write report");
        Assert.Equal(1, a.Id);
        Assert.Equal(2, b.Id);
        Assert.Equal(2, todos.GetAll().Count);
    }

    [Fact]
    public void Add_rejects_an_empty_title()
    {
        var todos = new TodoService();
        Assert.Throws<ArgumentException>(() => todos.Add("  "));
    }

    [Fact]
    public void Complete_marks_the_item_done()
    {
        var todos = new TodoService();
        var item = todos.Add("Call client");
        Assert.True(todos.Complete(item.Id));
        Assert.True(todos.Get(item.Id)!.Done);
        Assert.False(todos.Complete(99));
    }

    [Fact]
    public void Export_lists_open_items_first()
    {
        var todos = new TodoService();
        todos.Add("First");
        todos.Add("Second");
        todos.Complete(1);
        var json = todos.Export();
        Assert.True(json.IndexOf("Second", StringComparison.Ordinal) < json.IndexOf("First", StringComparison.Ordinal));
    }
}
