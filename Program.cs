var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<IPostRepository, InMemoryPostRepository>();
var app = builder.Build();

app.MapGet("/", () => new
{
    message = "BlogApi som kjører på ASP.NET Core!",
    endpoints = new[] { "/posts", "/posts/{id}"}
});

app.MapGet("/posts", async (int? userId, IPostRepository repository) =>
{   
    if (userId <= 0)
    {
        return Results.BadRequest(new { error = $"userId må være større enn 0"});
    }

    List<Post> result = await repository.GetAllAsync(userId);
    return Results.Ok(result);
});

app.MapGet("/posts/{id:int}", async (int id, IPostRepository repository) =>
{
    Post? post = await repository.GetByIdAsync(id);

    if (post is null)
    {
        return Results.NotFound(new { error = $"Fant ikke innlegg med id {id}"});
    }

    return Results.Ok(post);
});

app.MapPost("/posts", async (CreatePostRequest input, IPostRepository repository) =>
{
    if (input.UserId <= 0)
    {
        return Results.BadRequest(new { error = $"userId må være større enn 0"});
    }
    if (string.IsNullOrWhiteSpace(input.Title))
    {
        return Results.BadRequest(new { error = $"Title kan ikke være tom"});
    }
    if (string.IsNullOrWhiteSpace(input.Body))
    {
        return Results.BadRequest(new { error = $"Body kan ikke være tom"});
    }

    Post newPost = await repository.CreateAsync(new Post
    {
        UserId = input.UserId,
        Title = input.Title,
        Body = input.Body
    });

    return Results.Created($"/posts/{newPost.Id}", newPost);
});

app.MapPut("/posts/{id:int}", async (int id, UpdatePostRequest input, IPostRepository repository) =>
{
    if (input.UserId <= 0)
    {
        return Results.BadRequest(new { error = $"userId må være større enn 0"});
    }
    if (string.IsNullOrWhiteSpace(input.Title))
    {
        return Results.BadRequest(new { error = $"Title kan ikke være tom"});
    }
    if (string.IsNullOrWhiteSpace(input.Body))
    {
        return Results.BadRequest(new { error = $"Body kan ikke være tom"});
    }

    Post? updatedPost = await repository.UpdateAsync(id, new Post
    {
        UserId = input.UserId,
        Title = input.Title,
        Body = input.Body
    });

    if (updatedPost is null)
    {
        return Results.NotFound(new { error = $"Fant ikke post med id {id}"});
    }

    return Results.Ok(updatedPost);
});

app.MapPatch("/posts/{id:int}", async (int id, PatchPostRequest input, IPostRepository repository) =>
{
    if (string.IsNullOrWhiteSpace(input.Title))
    {
        return Results.BadRequest(new { error = $"Title kan ikke være tom"});
    }

    Post? updatedPost = await repository.PatchTitleAsync(id, input.Title);

    if (updatedPost is null)
    {
        return Results.NotFound(new { error = $"Fant ikke post med id {id}"});
    }

    return Results.Ok(updatedPost);
});

app.MapDelete("/posts/{id:int}", async (int id, IPostRepository repository) =>
{
    bool deleted = await repository.DeleteAsync(id);

    if (!deleted)
    {
        return Results.NotFound(new { error = $"Fant ikke post med id {id}"});
    }

    return Results.NoContent();
});

app.Run("http://localhost:8080");