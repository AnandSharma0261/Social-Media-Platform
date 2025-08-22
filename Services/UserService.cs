using Microsoft.EntityFrameworkCore;
using Social_Media.Models;

namespace Social_Media.Services;

public class UserService
{
    private readonly ApplicationDbContext _context;
    private readonly List<string> _bannedWords = new List<string>
    {
        "monolith", "spaghettiCode", "goto", "hack", "architrixs", 
        "quickAndDirty", "cowboy", "yo", "globalVariable", 
        "recursiveHell", "backdoor", "hotfix", "leakyAbstraction", 
        "mockup", "singleton", "silverBullet", "technicalDebt"
    };

    public UserService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<User>> GetUsersAsync()
    {
        return await _context.Users.ToListAsync();
    }

    public async Task<User> GetUserByIdAsync(int id)
    {
        return await _context.Users.FindAsync(id);
    }

    public async Task<User> CreateUserAsync(User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<User> UpdateUserAsync(User user)
    {
        _context.Entry(user).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!UserExists(user.UserID))
            {
                return null;
            }
            else
            {
                throw;
            }
        }

        return user;
    }

    public async Task<User> DeleteUserAsync(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null)
        {
            return null;
        }

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();

        return user;
    }

    private bool UserExists(int id)
    {
        return _context.Users.Any(e => e.UserID == id);
    }

    public async Task<IEnumerable<UserEngagement>> GetUserEngagementScoresAsync()
    {
        var users = await _context.Users.ToListAsync();
        var userEngagements = new List<UserEngagement>();

        foreach (var user in users)
        {
            var postsCount = await _context.Posts.CountAsync(p => p.UserID == user.UserID);
            var likesCount = await _context.Likes.CountAsync(l => l.UserID == user.UserID);
            var commentsCount = await _context.Comments.CountAsync(c => c.UserID == user.UserID);

            var engagementScore = (postsCount * 5) + (likesCount * 2) + (commentsCount * 3);

            userEngagements.Add(new UserEngagement
            {
                UserID = user.UserID,
                UserName = user.UserName,
                PostsCount = postsCount,
                LikesCount = likesCount,
                CommentsCount = commentsCount,
                EngagementScore = engagementScore
            });
        }

        return userEngagements.OrderByDescending(ue => ue.EngagementScore);
    }

    public ContentModerationResult ModerateContent(string content)
    {
        if (string.IsNullOrEmpty(content))
        {
            return new ContentModerationResult
            {
                IsValid = false,
                Message = "Content cannot be empty."
            };
        }

        var contentLower = content.ToLower();
        var foundBannedWords = _bannedWords.Where(word => contentLower.Contains(word.ToLower())).ToList();

        if (foundBannedWords.Any())
        {
            return new ContentModerationResult
            {
                IsValid = false,
                Message = $"Content contains inappropriate words: {string.Join(", ", foundBannedWords)}",
                BannedWordsFound = foundBannedWords
            };
        }

        return new ContentModerationResult
        {
            IsValid = true,
            Message = "Content is appropriate."
        };
    }
}