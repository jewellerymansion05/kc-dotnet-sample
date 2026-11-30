using Newtonsoft.Json;
using TodoApi.Models;

namespace TodoApi.Services;

public interface ITodoService
{
    IReadOnlyList<TodoItem> GetAll();
    TodoItem? Get(int id);
    TodoItem Add(string title);
    bool Complete(int id);
    string Export();
}

/// <summary>Keeps the to-do list in memory (no database).</summary>
public class TodoService : ITodoService
{
    private readonly List<TodoItem> _items = new();
    private readonly object _lock = new();
    private int _nextId = 1;

    public IReadOnlyList<TodoItem> GetAll()
    {
        lock (_lock) return _items.ToList();
    }

    public TodoItem? Get(int id)
    {
        lock (_lock) return _items.FirstOrDefault(i => i.Id == id);
    }

    public TodoItem Add(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("A to-do needs a title.", nameof(title));

        lock (_lock)
        {
            var item = new TodoItem { Id = _nextId++, Title = title.Trim() };
            _items.Add(item);
            return item;
        }
    }

    public bool Complete(int id)
    {
        lock (_lock)
        {
            var item = _items.FirstOrDefault(i => i.Id == id);
            if (item is null) return false;
            item.Done = true;
            return true;
        }
    }

    // Business rule: the export lists open items first.
    public string Export()
    {
        lock (_lock)
        {
            var ordered = _items.OrderBy(i => i.Done).ThenBy(i => i.Id);
            return JsonConvert.SerializeObject(ordered);
        }
    }
}
