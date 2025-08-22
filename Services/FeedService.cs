using Social_Media.Models;
using Microsoft.EntityFrameworkCore;

namespace Social_Media.Services;

public class FeedService
{
    private readonly ApplicationDbContext _context;

    public FeedService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<FeedItem>> GetFeedAsync()
    {
        var posts = await _context.Posts.ToListAsync();
        var users = await _context.Users.ToListAsync();
        var comments = await _context.Comments.ToListAsync();
        var likes = await _context.Likes.ToListAsync();

        var feedItems = posts.Select(post =>
        {
            var user = users.FirstOrDefault(u => u.UserID == post.UserID);
            var postComments = comments.Where(c => c.PostID == post.PostID).ToList();
            var postLikes = likes.Where(l => l.PostID == post.PostID).ToList();

            return new FeedItem
            {
                PostID = post.PostID,
                UserID = post.UserID,
                UserName = user?.UserName ?? "Unknown User",
                Content = post.Content,
                CreatedAt = DateTime.Now, // Since we don't have CreatedAt in current schema
                LikesCount = postLikes.Count,
                CommentsCount = postComments.Count,
                Comments = postComments.Select(c =>
                {
                    var commentUser = users.FirstOrDefault(u => u.UserID == c.UserID);
                    return new FeedComment
                    {
                        CommentID = c.CommentID,
                        UserID = c.UserID,
                        UserName = commentUser?.UserName ?? "Unknown User",
                        Content = c.Content,
                        CreatedAt = DateTime.Now
                    };
                }).ToList(),
                Likes = postLikes.Select(l =>
                {
                    var likeUser = users.FirstOrDefault(u => u.UserID == l.UserID);
                    return new FeedLike
                    {
                        LikeID = l.LikeID,
                        UserID = l.UserID,
                        UserName = likeUser?.UserName ?? "Unknown User"
                    };
                }).ToList()
            };
        }).OrderByDescending(f => f.CreatedAt).ToList();

        return feedItems;
    }
}
