namespace Social_Media.Models;

public class ContentModerationResult
{
    public bool IsValid { get; set; }
    public string Message { get; set; }
    public List<string> BannedWordsFound { get; set; } = new List<string>();
}
