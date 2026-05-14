using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentManagementApi.Dtos;
using StudentManagementApi.Dtos.Validators.StudentValidators;
using StudentManagementApi.Interfaces;

namespace StudentManagementApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController(
    IStudentService studentService,
    IValidator<StudentCreateDto> createValidator,
    IValidator<StudentUpdateDto> updateValidator
    ) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAllStudents(string? search, int page = 1, int pageSize = 5)
        {
            var students = await studentService.GetAllStudentsAsync(search, page, pageSize);
            return Ok(students);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudentById(int id)
        {
            var student = await studentService.GetByIdAsync(id);
            if (student == null) return NotFound();
            return Ok(student);
        }


    }
}
