public class InMemoryPostRepository : IPostRepository
{
    private readonly object _lock = new();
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
        lock(_lock)
        {
            IEnumerable<Post> query = _posts;

            if (userId is not null)
            {
                query = query.Where(p => p.UserId == userId.Value);
            }

            List<Post> result = query.Select(Clone).ToList();

            return Task.FromResult(result);
        }
    }
    public Task<Post> GetByIdAsync(int id)
    {
        lock (_lock)
        {
            Post? post = _posts.Find(p => p.Id == id);
            return Task.FromResult(post is null ? null : Clone(post));
        }
    }
    public Task<Post> CreateAsync(Post post)
    {
        lock (_lock)
        {
            Post created = new()
            {
                Id = _nextId++,
                UserId = post.UserId,
                Title = post.Title,
                Body = post.Body
            };

            _posts.Add(created);
            return Task.FromResult(Clone(created));
        }
    }
    public Task<Post?> UpdateAsync(int id, Post updatedPost) // update resets id to 0 for some reason?
    {
        lock (_lock)
        {
            Post? existing = _posts.Find(p => p.Id == id);
            if (existing is null)
            {
                return Task.FromResult<Post?>(null);
            }

            existing.Id = updatedPost.Id;
            existing.Title = updatedPost.Title;
            existing.Body = updatedPost.Body;

            return Task.FromResult<Post?>(Clone(existing));
        }
    }
    public Task<Post?> PatchTitleAsync(int id, string newTitle)
    {
        lock (_lock)
        {
            Post? existing = _posts.Find(p => p.Id == id);
            if (existing is null)
            {
                return Task.FromResult<Post?>(null);
            }

            existing.Title = newTitle;
            return Task.FromResult<Post?>(Clone(existing));
        }
    }
    public Task<bool> DeleteAsync(int id)
    {
        lock (_lock)
        {
            Post? existing = _posts.Find(p => p.Id == id);
            if (existing is null)
            {
                return Task.FromResult(false);
            }

            _posts.Remove(existing);
            return Task.FromResult(true);
        }
    }

    private static Post Clone(Post post) => new()
    {
        Id = post.Id,
        UserId = post.UserId,
        Title = post.Title,
        Body = post.Body
    };
}