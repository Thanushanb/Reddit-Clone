using System.Net.Http.Json;
using System.Text.Json;
using shared.Model;

namespace kreddit_app.Data;

public class ApiService
{
    private readonly HttpClient http;
    private readonly IConfiguration configuration;
    private readonly string baseAPI = "";

    public ApiService(HttpClient http, IConfiguration configuration)
    {
        this.http = http;
        this.configuration = configuration;
        this.baseAPI = configuration["base_api"];
    }
    // Henter alle Posts
    public async Task<Post[]?> GetPosts()
    {
        string url = $"{baseAPI}posts/";
        return await http.GetFromJsonAsync<Post[]>(url);
    }
    
    //Henter en bestemt post
    public async Task<Post?> GetPost(int id)
    {
        string url = $"{baseAPI}posts/{id}/";
        return await http.GetFromJsonAsync<Post>(url);
    }

    // Opretter en Post
    public async Task<Post?> CreatePost(string forfatter, string title, string content, string linkUrl, int upvotes = 0, int downvotes = 0)
    {
        string url = $"{baseAPI}posts";
        
        // Post JSON to API, save the HttpResponseMessage
        HttpResponseMessage msg = await http.PostAsJsonAsync(url, new { Url = linkUrl, Title = title, Content = content, Forfatter = forfatter, Upvotes = upvotes, Downvotes = downvotes });
        
        // Get the JSON string from the response
        string json = await msg.Content.ReadAsStringAsync();

        // Deserialize the JSON string to a Post object
        Post? newPost = JsonSerializer.Deserialize<Post>(json, new JsonSerializerOptions {
            PropertyNameCaseInsensitive = true // Ignore case when matching JSON properties to C# properties
        });
        
        // Return the new Post 
        return newPost;
    }
    
    // Opretter en Comment
    public async Task<Comment?> CreateComment(string content, int postId, string forfatter, int upvotes = 0, int downvotes = 0)
    {
        string url = $"{baseAPI}posts/{postId}/comments";
     
        // Post JSON to API, save the HttpResponseMessage
        HttpResponseMessage msg = await http.PostAsJsonAsync(url, new { Text = content, Forfatter = forfatter,  Upvotes = upvotes, Downvotes = downvotes });

        // Get the JSON string from the response
        string json = msg.Content.ReadAsStringAsync().Result;

        // Deserialize the JSON string to a Comment object
        Comment? newComment = JsonSerializer.Deserialize<Comment>(json, new JsonSerializerOptions {
            PropertyNameCaseInsensitive = true // Ignore case when matching JSON properties to C# properties 
        });

        // Return the new comment 
        return newComment;
    }
    
    // Upvoter en Post
    public async Task<Post?> UpvotePost(int id)
    {
        string url = $"{baseAPI}posts/{id}/upvote/";
        
        HttpResponseMessage msg = await http.PutAsJsonAsync(url, "");
        
        string json = msg.Content.ReadAsStringAsync().Result;
        
        Post? updatedPost = JsonSerializer.Deserialize<Post>(json, new JsonSerializerOptions {
            PropertyNameCaseInsensitive = true 
        });
        
        return updatedPost;
    }
    
    // Downvoter en Post
    public async Task<Post?> DownvotePost(int id)
    {
        string url = $"{baseAPI}posts/{id}/downvote/";
        HttpResponseMessage msg = await http.PutAsJsonAsync(url, "");
        
        string json = msg.Content.ReadAsStringAsync().Result;
        
        Post? updatedPost = JsonSerializer.Deserialize<Post>(json, new JsonSerializerOptions {
            PropertyNameCaseInsensitive = true 
        });
        
        return updatedPost;
    }
    
    // Upvoter en Comment
    public async Task<Comment?> UpvoteComment(int id, int commentId)
    {
        string url = $"{baseAPI}posts/{id}/comments/{commentId}/upvote/";
        HttpResponseMessage msg = await http.PutAsJsonAsync(url, "");
        
        string json = msg.Content.ReadAsStringAsync().Result;
        
        Comment? updatedComment = JsonSerializer.Deserialize<Comment>(json, new JsonSerializerOptions {
            PropertyNameCaseInsensitive = true 
        });
        
        return updatedComment;
    }
    
    // Downvoter en Comment
    public async Task<Comment?> DownvoteComment(int id,  int commentId)
    {
        string url = $"{baseAPI}posts/{id}/comments/{commentId}/downvote/";
        HttpResponseMessage msg = await http.PutAsJsonAsync(url, "");
        
        string json = msg.Content.ReadAsStringAsync().Result;
        
        Comment? updatedComment = JsonSerializer.Deserialize<Comment>(json, new JsonSerializerOptions {
            PropertyNameCaseInsensitive = true
        });
        
        return updatedComment;
    }
}