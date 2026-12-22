namespace SocialNetworkApp;

public class UserProfile
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public int Age { get; set; }
    public string? Bio { get; set; }
    public List<WallPost> WallPosts { get; set; } = new();
}

public class Friendship
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int FriendId { get; set; }
}

public class Message
{
    public int Id { get; set; }
    public int SenderId { get; set; }
    public int ReceiverId { get; set; }
    public string Text { get; set; } = string.Empty;
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
    public bool DeletedBySender { get; set; }
    public bool DeletedByReceiver { get; set; }
}

public class WallPost
{
    public int Id { get; set; }
    public int ProfileOwnerId { get; set; }
    public int AuthorId { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public UserProfile ProfileOwner { get; set; } = null!;
}