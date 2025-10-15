using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Data;
using Microsoft.AspNetCore.Mvc;
using shared.Model;
using WebServer.Service;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    options.SerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
});

// Sætter CORS så API'en kan bruges fra andre domæner

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
        policy.WithOrigins("https://localhost:7009")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

// Tilføj DbContext som service.
builder.Services.AddDbContext<PostContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("ContextSQLite")));

// Tilføj DataService så den kan bruges i endpoints
builder.Services.AddScoped<DataService>();


var app = builder.Build();
app.UseCors("AllowFrontend");

// Seed data hvis nødvendigt.
using (var scope = app.Services.CreateScope())
{
    var dataService = scope.ServiceProvider.GetRequiredService<DataService>();
    dataService.SeedData();
}

app.UseHttpsRedirection();


// Middleware der sætter ContentType til JSON
app.Use(async (context, next) =>
{
    context.Response.ContentType = "application/json; charset=utf-8";
    await next(context);
});

// --------- Endpoints ---------

app.MapGet("/", () =>
{
    return new { message = "Hello World!" };
});

// Hent alle posts
app.MapGet("/api/posts", (DataService service) =>
{
    return service.GetPosts();
});

// Hent ét post med comments
app.MapGet("/api/posts/{id:int}", (DataService service, int id) =>
{
    var post = service.GetPost(id);
    return post is null ? Results.NotFound() : Results.Ok(post);
});

// Hent comments for et post
app.MapGet("/api/posts/{id:int}/comments", (DataService service, int id) =>
{
    return service.GetComments(id);
});

// Opret et nyt post
app.MapPost("/api/posts", (DataService service, Post data) =>
{
    var post = service.CreatePost(data.Forfatter, data.Url, data.Title, data.Content, upvotes: 0, downvotes: 0);
    return post is null?  Results.NotFound() : Results.Ok(post);
});

// Opret en comment
app.MapPost("/api/posts/{postId}/comments", (DataService service, int postId, Comment data) =>
{
    var comment = service.CreateComment(data.Text, postId, data.Forfatter, upvotes:0, downvotes: 0);
    return comment is null ? Results.BadRequest() : Results.Ok(comment);
});

// Upvote et post
app.MapPut("/api/posts/{id}/upvote", async (DataService service, int id) =>
{
    var post = await service.UpvotePost(id);
    return post is null ? Results.NotFound() : Results.Ok(post);
});

// Downvote et post
app.MapPut("/api/posts/{id}/downvote", async (DataService service, int id) =>
{
    var post = await service.DownvotePost(id);
    return post is null ? Results.NotFound() : Results.Ok(post);
});

//Upvote et comment
app.MapPut("/api/posts/{postId:int}/comments/{commentId:int}/upvote", async (DataService service, int postId, int commentId) =>
    {
        var comment = await service.UpvoteComment(postId, commentId);
        return comment is null ? Results.NotFound() : Results.Ok(comment);
    });

// Downvote et comment
app.MapPut("/api/posts/{postId:int}/comments/{commentId:int}/downvote",
     async (DataService service, int postId, int commentId) =>
    {
        var comment = await service.DownvoteComment(postId, commentId);
        return comment is null ? Results.NotFound() : Results.Ok(comment);
    });

app.Run();




