using Data_Layer.Entities;
using Microsoft.EntityFrameworkCore;

public class GroupUserService
{
    private readonly AppDbContext _context;

    public GroupUserService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> JoinGroupAsync(int userId, int groupId)
    {
        var exists = await _context.GroupUsers
            .AnyAsync(gu => gu.UserId == userId && gu.GroupId == groupId);

        if (exists) return false;

        _context.GroupUsers.Add(new GroupUser { UserId = userId, GroupId = groupId });
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> LeaveGroupAsync(int userId, int groupId)
    {
        var membership = await _context.GroupUsers
            .FirstOrDefaultAsync(gu => gu.UserId == userId && gu.GroupId == groupId);

        if (membership == null) return false;

        _context.GroupUsers.Remove(membership);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<ChatGroup>> GetUserGroupsAsync(int userId)
    {
        return await _context.GroupUsers
            .Where(gu => gu.UserId == userId)
            .Select(gu => gu.Group)
            .ToListAsync();
    }

    public async Task<List<User>> GetGroupMembersAsync(int groupId)
    {
        return await _context.GroupUsers
            .Where(gu => gu.GroupId == groupId)
            .Select(gu => gu.User)
            .ToListAsync();
    }
}
