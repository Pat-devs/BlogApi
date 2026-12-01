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
app.MapGet("/posts", () => posts);
// filter by id
app.MapGet("/posts/{id:int}", (int id) =>
{
    Post? post = posts.Find(p => p.Id == id);

    if (post is null)
    {
        return Results.NotFound();
    }

    return Results.Ok(post);
});


app.Run("http://localhost:8080");



public class Post
{
    public int Id {get; set;} 
    public int UserId {get; set;} 
    public string Title {get; set;} 
    public string Body {get; set;} 
}