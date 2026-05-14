using FluentValidation;
using StudentManagementApi.Interfaces;


namespace StudentManagementApi.Dtos.Validators.StudentValidators;

public class StudentUpdateDtoValidator : AbstractValidator<StudentUpdateDto>
{
    public StudentUpdateDtoValidator(
        IStudentRepository studentRepository,
        IGroupRepository groupRepository)
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Full name is required.")
            .MinimumLength(3).WithMessage("Full name must be at least 3 characters long.")
            .MaximumLength(100).WithMessage("Full name cannot exceed 100 characters.");

        RuleFor(x => x.Age)
            .InclusiveBetween(16, 60).WithMessage("Age must be between 16 and 60.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Invalid email format.")
            .MustAsync(async (dto, email, cancellation) =>
            {
                var student = await studentRepository.GetByEmailAsync(email);
                return student == null || student.Id == dto.Id;
            }).WithMessage("A student with this email already exists.");

        RuleFor(x => x.GroupId)
            .NotEmpty().WithMessage("GroupId is required.")
            .MustAsync(async (groupId, cancellation) =>
            {
                var group = await groupRepository.GetByIdAsync(groupId);
                return group != null;
            }).WithMessage("Group does not exist.");
    }
}