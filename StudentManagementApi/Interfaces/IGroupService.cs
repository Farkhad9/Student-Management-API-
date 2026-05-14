using StudentManagementApi.Models;
using Microsoft.EntityFrameworkCore;
using StudentManagementApi.Dtos.GroupDtos;

namespace StudentManagementApi.Interfaces
{
    public interface IGroupService
    {
        Task<IEnumerable<GroupGetDto>> GetAllGroupsAsync();
        Task<GroupGetDto> GetByIdAsync(int id);
        Task<GroupGetDto> CreateGroupAsync(GroupCreateDto groupDto); 
        Task<GroupGetDto> UpdateGroupAsync(int id, GroupUpdateDto groupDto); 
        Task<bool> DeleteGroupAsync(int id);
    }
}
