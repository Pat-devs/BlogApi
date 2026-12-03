List<Post> posts = new()
{
    new Post
    {
        Id = 1,
        UserId = 1,
        Title = "Kode C#",
        Body = "Prøve og feile"
    },
    new Post
    {
        Id = 2,
        UserId = 1,
        Title = "Kode Javascript",
        Body = "Prøve og teste"
    },
    new Post
    {
        Id = 3,
        UserId = 2,
        Title = "Designe noe CSS",
        Body = "Tralala"
    }
};

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");
//app.MapGet("/posts", () => posts);
// filter by id (f.eks /posts/1)
app.MapGet("/posts/{id:int}", (int id) =>
{
    Post? post = posts.Find(p => p.Id == id);

    if (post is null)
    {
        return Results.NotFound(new { error = $"Fant ikke innlegg med id {id}"});
    }

    return Results.Ok(post);
});

// filter by UserId (f.eks /posts?userId=2) 
// if doing the request with curl (or other terminal based http client, remember to escape the ?: f.eks curl -i http://localhost:8080/posts\?userId=-1)
app.MapGet("/posts", (int? userId) =>
{
    if (userId is null)
    {
        return Results.Ok(posts);
    }
    
    if (userId <= 0)
    {
        return Results.BadRequest(new { error = $"userId må være større enn 0"});
    }

    List<Post> filteredPosts = posts.Where(p => p.UserId == userId.Value).ToList();

    return Results.Ok(filteredPosts);
});


app.Run("http://localhost:8080");





public class Post
{
    public int Id {get; set;} 
    public int UserId {get; set;} 
    public string Title {get; set;} 
    public string Body {get; set;} 
}

public class CreatePostRequest
{
    public int UserId {get; set;} 
    public string Title {get; set;} 
    public string Body {get; set;} 
}