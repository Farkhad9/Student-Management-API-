using StudentManagementApi.Data;
using StudentManagementApi.Interfaces;
using StudentManagementApi.Models;
using Microsoft.EntityFrameworkCore;
using StudentManagementApi.Dtos;
using AutoMapper;
namespace StudentManagementApi.Services
{
    public class StudentService(StudentDbContext context, IMapper mapper) : IStudentService
    {
        public async Task<StudentGetDto> CreateStudentAsync(StudentCreateDto studentDto)
        {
            var student = mapper.Map<Student>(studentDto);
            await context.Students.AddAsync(student);
            await context.SaveChangesAsync();
            return mapper.Map<StudentGetDto>(student);
        }

        public async Task<bool> DeleteStudentAsync(int id)
        {
           var student = await context.Students.FindAsync(id);
            if (student == null) return false;
            context.Students.Remove(student);
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<StudentGetDto>> GetAllStudentsAsync(string? search, int page, int pageSize)
        {
         var query = context.Students
                .Include(s => s.Group)
                .AsQueryable();
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(s => s.FullName.Contains(search) || s.Email.Contains(search));
            }
            var students = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
            return mapper.Map<IEnumerable<StudentGetDto>>(students);
        }


        public async Task<StudentGetDto> GetByIdAsync(int id)
        {
            if (id <= 0) return null;
            var student = await context.Students.FindAsync(id);
            return mapper.Map<StudentGetDto>(student);
        }

        public async Task<StudentGetDto> UpdateStudentAsync(int id, StudentUpdateDto studentDto)
        {
            var existingStudent = await context.Students.FindAsync(id);
            if (existingStudent == null) return null;

            var groupExists = await context.Groups.AnyAsync(g => g.Id == studentDto.GroupId);
            if (!groupExists) return null;

            mapper.Map(studentDto, existingStudent);
            await context.SaveChangesAsync();

            var studentWithGroup = await context.Students
                .Include(s => s.Group)
                .FirstOrDefaultAsync(s => s.Id == id);

            return mapper.Map<StudentGetDto>(studentWithGroup);
        }
    }
}
