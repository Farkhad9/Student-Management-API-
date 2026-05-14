using StudentManagementApi.Models;
using Microsoft.EntityFrameworkCore;

namespace StudentManagementApi.Interfaces
{
    public interface IGroupService
    {
        Task<IEnumerable<Group>>GetAllGroupsAsync();
        Task<Group> GetByIdAsync(int id);
        Task<Group> CreateGroupAsync(Group group);
        Task<Group> UpdateGroupAsync(Group group);
        Task<bool> DeleteGroupAsync(int id);
    }
}
