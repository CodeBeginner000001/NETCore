namespace Todo.Domain.Entities;

// defining the entity class for a todo item with properties for Id, Title, and IsCompleted status
// it represents a single todo item in the application and will be used to store and manage todo data
// it is like schema in a database that defines the structure of the data for a todo item
public class TodoItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
}