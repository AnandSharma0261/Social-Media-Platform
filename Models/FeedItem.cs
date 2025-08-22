namespace Social_Media.Models;

public class FeedItem
{
    public int PostID { get; set; }
    public int UserID { get; set; }
    public string UserName { get; set; }
    public string Content { get; set; }
    public DateTime CreatedAt { get; set; }
    public int LikesCount { get; set; }
    public int CommentsCount { get; set; }
    public List<FeedComment> Comments { get; set; } = new List<FeedComment>();
    public List<FeedLike> Likes { get; set; } = new List<FeedLike>();
}

public class FeedComment
{
    public int CommentID { get; set; }
    public int UserID { get; set; }
    public string UserName { get; set; }
    public string Content { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class FeedLike
{
    public int LikeID { get; set; }
    public int UserID { get; set; }
    public string UserName { get; set; }
}
