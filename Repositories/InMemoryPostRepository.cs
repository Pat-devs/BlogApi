public class InMemoryPostRepository : IPostRepository
{
    private readonly List<Post> _posts = new()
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

    private int _nextId = 4;

    public Task<List<Post>> GetAllAsync(int? userId = null)
    {
        
    }
}