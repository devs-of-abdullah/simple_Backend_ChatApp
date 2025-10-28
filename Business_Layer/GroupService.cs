

using Data_Layer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer.Query.Internal;

namespace Business_Layer
{
    public class GroupService
    {

        private readonly AppDbContext _context;

        public GroupService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<ChatGroup> CreateGroupAsync(string Name)
        {
            var group = new ChatGroup()
            {
                Name = Name
            };
            _context.Groups.Add(group);
            await _context.SaveChangesAsync();
            return group;
        }
        public async Task<List<ChatGroup>> GetAllGroupsAsync()
        {
            return await _context.Groups.ToListAsync();
        }
        public async Task<ChatGroup?> GetGroupByIdAsync(int Id)
        {
            return await _context.Groups.Include(g=> g.GroupUsers).ThenInclude(g => g.GroupId).FirstOrDefaultAsync(gu => gu.Id == Id);
        }
        public async Task<bool> UpdateGroupNameAsync(int Id, string NewGroupName)
        {
            var Groub = await _context.Groups.FindAsync(Id);
            if (Groub == null) return false;
            var newGroup = new ChatGroup()
            {
                Name = NewGroupName
            };
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> DeleteGroupAsync(int Id)
        {
            var Groub = await _context.Groups.FindAsync(Id);
            if (Groub == null) return false;

            _context.Groups.Remove(Groub);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
