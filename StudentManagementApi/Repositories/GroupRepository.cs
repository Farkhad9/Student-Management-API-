using StudentManagementApi.Data;
using StudentManagementApi.Interfaces;
using StudentManagementApi.Models;
using Microsoft.EntityFrameworkCore;

namespace StudentManagementApi.Repositories
{
    public class GroupRepository(StudentDbContext _context) : IGroupRepository
    {
        public async Task<Group> GetByIdAsync(int id)
        {
           return await _context.Groups.FirstOrDefaultAsync(g => g.Id == id);
        }
    }
}
