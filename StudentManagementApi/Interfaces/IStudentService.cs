using StudentManagementApi.Dtos;
using StudentManagementApi.Models;

namespace StudentManagementApi.Interfaces
{
    public interface IStudentService
    {
        Task<IEnumerable<StudentGetDto>> GetAllStudentsAsync(string? search, int page, int pageSize);
        Task<StudentGetDto> GetByIdAsync(int id);
        Task<StudentGetDto> CreateStudentAsync(StudentCreateDto student);
        Task<StudentGetDto> UpdateStudentAsync(int id, StudentUpdateDto studentDto);
        Task<bool> DeleteStudentAsync(int id);
    }
}
