using Social_Media.Models;
using Microsoft.EntityFrameworkCore;

namespace Social_Media.Services;

public class LikeService
{
    private readonly ApplicationDbContext _context;

    public LikeService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Like>> GetLikesAsync()
    {
        return await _context.Likes.ToListAsync();
    }

    public async Task<IEnumerable<Like>> GetLikesByPostIdAsync(int postId)
    {
        return await _context.Likes.Where(l => l.PostID == postId).ToListAsync();
    }

    public async Task<Like?> GetLikeByUserAndPostAsync(int userId, int postId)
    {
        return await _context.Likes.FirstOrDefaultAsync(l => l.UserID == userId && l.PostID == postId);
    }

    public async Task<Like> CreateLikeAsync(Like like)
    {
        // Check if user already liked this post
        var existingLike = await GetLikeByUserAndPostAsync(like.UserID, like.PostID);
        if (existingLike != null)
        {
            throw new InvalidOperationException("User has already liked this post.");
        }

        _context.Likes.Add(like);
        await _context.SaveChangesAsync();
        return like;
    }

    public async Task<bool> DeleteLikeAsync(int userId, int postId)
    {
        var like = await GetLikeByUserAndPostAsync(userId, postId);
        if (like == null)
            return false;

        _context.Likes.Remove(like);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<int> GetLikesCountByPostIdAsync(int postId)
    {
        return await _context.Likes.CountAsync(l => l.PostID == postId);
    }
}
