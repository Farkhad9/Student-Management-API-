using StudentManagementApi.Models;

namespace StudentManagementApi.Interfaces;

public interface IGroupRepository
{
    Task<Group> GetByIdAsync(int id);
}