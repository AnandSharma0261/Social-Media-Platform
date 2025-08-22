using Social_Media.Models;
using Microsoft.EntityFrameworkCore;

namespace Social_Media.Services;

public class CommentService
{
    private readonly ApplicationDbContext _context;
    private readonly UserService _userService;

    public CommentService(ApplicationDbContext context, UserService userService)
    {
        _context = context;
        _userService = userService;
    }

    public async Task<IEnumerable<Comment>> GetCommentsAsync()
    {
        return await _context.Comments.ToListAsync();
    }

    public async Task<IEnumerable<Comment>> GetCommentsByPostIdAsync(int postId)
    {
        return await _context.Comments.Where(c => c.PostID == postId).ToListAsync();
    }

    public async Task<Comment?> GetCommentByIdAsync(int id)
    {
        return await _context.Comments.FindAsync(id);
    }

    public async Task<(bool Success, string Message, Comment? Comment)> CreateCommentAsync(Comment comment)
    {
        // Content moderation check
        var moderationResult = _userService.ModerateContent(comment.Content);
        if (!moderationResult.IsValid)
        {
            return (false, moderationResult.Message, null);
        }

        _context.Comments.Add(comment);
        await _context.SaveChangesAsync();
        return (true, "Comment created successfully.", comment);
    }

    public async Task<(bool Success, string Message, Comment? Comment)> UpdateCommentAsync(int id, Comment comment)
    {
        var existingComment = await _context.Comments.FindAsync(id);
        if (existingComment == null)
            return (false, "Comment not found.", null);

        // Content moderation check
        var moderationResult = _userService.ModerateContent(comment.Content);
        if (!moderationResult.IsValid)
        {
            return (false, moderationResult.Message, null);
        }

        existingComment.Content = comment.Content;
        await _context.SaveChangesAsync();
        return (true, "Comment updated successfully.", existingComment);
    }

    public async Task<bool> DeleteCommentAsync(int id)
    {
        var comment = await _context.Comments.FindAsync(id);
        if (comment == null)
            return false;

        _context.Comments.Remove(comment);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<int> GetCommentsCountByPostIdAsync(int postId)
    {
        return await _context.Comments.CountAsync(c => c.PostID == postId);
    }
}
