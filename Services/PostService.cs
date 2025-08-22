using Social_Media.Models;
using Microsoft.EntityFrameworkCore;

namespace Social_Media.Services;

public class PostService
{
    private readonly ApplicationDbContext _context;
    private readonly UserService _userService;

    public PostService(ApplicationDbContext context, UserService userService)
    {
        _context = context;
        _userService = userService;
    }

    public async Task<IEnumerable<Post>> GetPostsAsync()
    {
        return await _context.Posts.ToListAsync();
    }

    public async Task<Post?> GetPostByIdAsync(int id)
    {
        return await _context.Posts.FindAsync(id);
    }

    public async Task<(bool Success, string Message, Post? Post)> CreatePostAsync(Post post)
    {
        // Content moderation check
        var moderationResult = _userService.ModerateContent(post.Content);
        if (!moderationResult.IsValid)
        {
            return (false, moderationResult.Message, null);
        }

        _context.Posts.Add(post);
        await _context.SaveChangesAsync();
        return (true, "Post created successfully.", post);
    }

    public async Task<Post?> UpdatePostAsync(Post post)
    {
        _context.Entry(post).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!PostExists(post.PostID))
            {
                return null;
            }
            else
            {
                throw;
            }
        }

        return post;
    }

    public async Task<Post?> DeletePostAsync(int id)
    {
        var post = await _context.Posts.FindAsync(id);
        if (post == null)
        {
            return null;
        }

        _context.Posts.Remove(post);
        await _context.SaveChangesAsync();

        return post;
    }

    private bool PostExists(int id)
    {
        return _context.Posts.Any(e => e.PostID == id);
    }
}