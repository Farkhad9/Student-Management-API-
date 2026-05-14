using StudentManagementApi.Data;
using StudentManagementApi.Interfaces;
using Microsoft.EntityFrameworkCore;
using StudentManagementApi.Models;

namespace StudentManagementApi.Services
{
    public class GroupService(StudentDbContext studentDbContext) : IGroupService
    {
        public async Task<Group> CreateGroupAsync(Group group)
        {
            await studentDbContext.Groups.AddAsync(group);
            await studentDbContext.SaveChangesAsync();
            return group;
        }

        public async Task<bool> DeleteGroupAsync(int id)
        {
            if (id <= 0) return false;
            var group = await studentDbContext.Groups.FindAsync(id);
            if (group == null) return false;
            studentDbContext.Groups.Remove(group);
            await studentDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Group>> GetAllGroupsAsync()
        {
            return await studentDbContext.Groups.ToListAsync();
        }

        public async Task<Group> GetByIdAsync(int id)
        {
            if (id <= 0) return null;
            var group = await studentDbContext.Groups.FindAsync(id);
            return group;
        }

        public async Task<Group> UpdateGroupAsync(Group group)
        {
         var existingGroup = await studentDbContext.Groups.FindAsync(group.Id);
            if (existingGroup == null) return null;
            existingGroup.Name = group.Name;
            await studentDbContext.SaveChangesAsync();
            return existingGroup;
        }
    }
}
