using AutoMapper;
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
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudent(int id, StudentUpdateDto studentDto)
        {
            var student = await studentService.UpdateStudentAsync(id, studentDto);
            if (student == null) return NotFound();
            return Ok(student);
        }

        [HttpPost]
        public async Task<IActionResult> CreateStudent(StudentCreateDto studentDto)
        {
            var validationResult = await createValidator.ValidateAsync(studentDto);
            if (!validationResult.IsValid)  return BadRequest(validationResult.Errors);
            var createdStudent = await studentService.CreateStudentAsync(studentDto);
            return CreatedAtAction(nameof(GetStudentById), new { id = createdStudent.Id }, createdStudent);

        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var result = await studentService.DeleteStudentAsync(id);
            if (!result) return NotFound();
            return NoContent();

        }
    }
}
