using Microsoft.EntityFrameworkCore;

namespace SocialNetworkApp;

public class SocialService(SocialDbContext db)
{
    public async Task InitSeedAsync()
    {
        await db.Database.EnsureCreatedAsync();
        if (!await db.Users.AnyAsync())
        {
            db.Users.AddRange(
                new UserProfile { UserName = "Alex", Age = 22, Bio = "C# dev" },
                new UserProfile { UserName = "Maria", Age = 21, Bio = "Designer" },
                new UserProfile { UserName = "Oleg", Age = 24, Bio = "QA" }
            );
            await db.SaveChangesAsync();
        }
    }

    public async Task<List<UserProfile>> SearchFriendsAsync(int userId, string query)
    {
        var friendIds = await db.Friendships.Where(f => f.UserId == userId).Select(f => f.FriendId).ToListAsync();
        return await db.Users.AsNoTracking()
            .Where(u => friendIds.Contains(u.Id) && u.UserName.Contains(query))
            .ToListAsync();
    }

    public async Task<List<UserProfile>> SearchStrangersAsync(int userId, string query)
    {
        var friendIds = await db.Friendships.Where(f => f.UserId == userId).Select(f => f.FriendId).ToListAsync();
        return await db.Users.AsNoTracking()
            .Where(u => u.Id != userId && !friendIds.Contains(u.Id) && u.UserName.Contains(query))
            .ToListAsync();
    }

    public Task<UserProfile?> GetProfileWithWallAsync(int profileId) =>
        db.Users.AsNoTracking()
            .Include(u => u.WallPosts.OrderByDescending(p => p.CreatedAt))
            .FirstOrDefaultAsync(u => u.Id == profileId);

    public async Task AddFriendAsync(int userId, int friendId)
    {
        if (userId == friendId) return;
        var exists = await db.Friendships.AnyAsync(f => f.UserId == userId && f.FriendId == friendId);
        if (exists) return;

        db.Friendships.AddRange(
            new Friendship { UserId = userId, FriendId = friendId },
            new Friendship { UserId = friendId, FriendId = userId });
        await db.SaveChangesAsync();
    }

    public async Task RemoveFriendAsync(int userId, int friendId)
    {
        var rows = await db.Friendships
            .Where(f => (f.UserId == userId && f.FriendId == friendId) || (f.UserId == friendId && f.FriendId == userId))
            .ToListAsync();
        db.Friendships.RemoveRange(rows);
        await db.SaveChangesAsync();
    }

    public async Task SendMessageAsync(int senderId, int receiverId, string text)
    {
        db.Messages.Add(new Message { SenderId = senderId, ReceiverId = receiverId, Text = text });
        await db.SaveChangesAsync();
    }

    public Task<List<Message>> GetMessagesAsync(int userId) =>
        db.Messages.AsNoTracking()
            .Where(m => (m.ReceiverId == userId && !m.DeletedByReceiver) || (m.SenderId == userId && !m.DeletedBySender))
            .OrderByDescending(m => m.SentAt)
            .ToListAsync();

    public Task<List<Message>> SearchMessagesAsync(int userId, string keyword) =>
        db.Messages.AsNoTracking()
            .Where(m => ((m.ReceiverId == userId && !m.DeletedByReceiver) || (m.SenderId == userId && !m.DeletedBySender))
                     && m.Text.Contains(keyword))
            .ToListAsync();

    public async Task DeleteMessageAsync(int userId, int messageId)
    {
        var msg = await db.Messages.FindAsync(messageId);
        if (msg is null) return;
        if (msg.ReceiverId == userId) msg.DeletedByReceiver = true;
        if (msg.SenderId == userId) msg.DeletedBySender = true;
        await db.SaveChangesAsync();
    }

    public async Task UpdateProfileAsync(int userId, string name, int age, string? bio)
    {
        var user = await db.Users.FindAsync(userId);
        if (user is null) return;
        user.UserName = name;
        user.Age = age;
        user.Bio = bio;
        await db.SaveChangesAsync();
    }

    public async Task<bool> AddWallPostAsync(int currentUserId, int profileOwnerId, string content)
    {
        if (currentUserId != profileOwnerId) return false;
        db.WallPosts.Add(new WallPost { ProfileOwnerId = profileOwnerId, AuthorId = currentUserId, Content = content });
        await db.SaveChangesAsync();
        return true;
    }
}