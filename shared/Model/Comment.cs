namespace shared.Model;

public class Comment
{
    public int CommentId { get; set; }
    public string Text { get; set; }
    public string Forfatter { get; set; }
    public DateTime Created { get; set; } = DateTime.UtcNow;
    public int Upvotes { get; set; }
    
    public int Downvotes { get; set; }

    public int PostId { get; set; }
    public Post? Post { get; set; }
    

    public Comment(int id, string text, string forfatter, int upvotes, int downvotes, int postId)
    {
        CommentId = id;
        Text = text;
        Forfatter = forfatter;
        Upvotes = upvotes;
        Downvotes = downvotes;
        PostId = postId;
    }
    public Comment() {
        CommentId = 0;
        Text = "";
        Forfatter = "Anonym";
        Upvotes = 0;
        Downvotes = 0;
    }
}