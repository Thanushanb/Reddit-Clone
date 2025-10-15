namespace shared.Model;

public class Post {
    public int PostId { get; set; }
    public string Url { get; set; } = "";
    public string Forfatter { get; set; } = "";
    public string Title { get; set; } = "";
    public string Content { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int Upvotes { get; set; }
    public int Downvotes { get; set; }

    public List<Comment> Comments { get; set; } = new();

    public Post(int id, string url, string forfatter, string title, string content, int upvotes = 0, int downvotes = 0)
    {
        PostId = id;
        Url = url;
        Forfatter= forfatter;
        Title = title;
        Content = content;
        Upvotes = upvotes;
        Downvotes = downvotes;
    }
    public Post() 
    {
        PostId = 0;
        Title = "";
        Content = "";
        Url = "";
        Forfatter = "";
        Upvotes = 0;
        Downvotes = 0;
    }
    
    
}