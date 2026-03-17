namespace CodeWear.Domain.Entities;
public class Design
{
    public int Id {get; private set;}
    public string Content {get; private set;}
    public string Style {get; private set;}
    public DateTime CreatedAt {get; private set;}
    private Design()
    {

    }
    public Design(string content, string style)
    {
        if (string.IsNullOrEmpty(content))
        {
            throw new ArgumentException("Content cannot be empty");
        }
        Content = content;
        Style = style;
        CreatedAt = DateTime.UtcNow;
    }
}