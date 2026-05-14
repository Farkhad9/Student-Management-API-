using StudentManagementApi.Data;
using StudentManagementApi.Interfaces;
using Microsoft.EntityFrameworkCore;
using StudentManagementApi.Models;
using StudentManagementApi.Dtos.GroupDtos;
using AutoMapper;

namespace StudentManagementApi.Services
{
    public class GroupService(StudentDbContext studentDbContext, IMapper mapper) : IGroupService
    {
        public async Task<GroupGetDto> CreateGroupAsync(GroupCreateDto groupDto) 
        {
            var group = mapper.Map<Group>(groupDto); 
            await studentDbContext.Groups.AddAsync(group);
            await studentDbContext.SaveChangesAsync();
            return mapper.Map<GroupGetDto>(group); 
        }

        public async Task<GroupGetDto> UpdateGroupAsync(int id, GroupUpdateDto groupDto) 
        {
            var existingGroup = await studentDbContext.Groups.FindAsync(id);
            if (existingGroup == null) return null;
            mapper.Map(groupDto, existingGroup);
            await studentDbContext.SaveChangesAsync();
            return mapper.Map<GroupGetDto>(existingGroup);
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

        public async Task<IEnumerable<GroupGetDto>> GetAllGroupsAsync()
        {
            var groups = await studentDbContext.Groups.ToListAsync();
            return groups.Select(g => mapper.Map<GroupGetDto>(g));
        }

        public async Task<GroupGetDto> GetByIdAsync(int id)
        {
            if (id <= 0) return null;
            var group = await studentDbContext.Groups.FindAsync(id);
            return mapper.Map<GroupGetDto>(group);
        }
    }
}
