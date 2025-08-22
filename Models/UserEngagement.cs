namespace Social_Media.Models;

public class UserEngagement
{
    public int UserID { get; set; }
    public string UserName { get; set; }
    public int PostsCount { get; set; }
    public int LikesCount { get; set; }
    public int CommentsCount { get; set; }
    public int EngagementScore { get; set; }
}
