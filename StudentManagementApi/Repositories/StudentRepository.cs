using StudentManagementApi.Data;
using StudentManagementApi.Interfaces;
using StudentManagementApi.Models;
using Microsoft.EntityFrameworkCore;

namespace StudentManagementApi.Repositories
{
    public class StudentRepository(StudentDbContext _context) : IStudentRepository
    {
        public async Task<Student> GetByEmailAsync(string email)
        {
           return await _context.Students.FirstOrDefaultAsync(s => s.Email == email);
        }

        public async Task<Student> GetByIdAsync(int id)
        {
            return await _context.Students.FirstOrDefaultAsync(s => s.Id == id);
        }
    }
}
