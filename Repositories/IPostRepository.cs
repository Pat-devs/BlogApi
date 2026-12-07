public interface IPostRepository
{
    Task<List<Post>> GetAllAsync(int? userId = null);
    Task<Post?> GetByIdAsync(int id);
    Task<Post> CreateAsync(Post post);
    Task<Post?> UpdateAsync(int id, Post post);
    Task<Post?> PatchTitleAsync(int id, string newTitle);
    Task<bool> DeleteAsync(int id);
}