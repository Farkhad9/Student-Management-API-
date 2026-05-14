using StudentManagementApi.Models;

namespace StudentManagementApi.Interfaces;

public interface IStudentRepository
{
    Task<Student> GetByEmailAsync(string email);
    Task<Student> GetByIdAsync(int id);
}