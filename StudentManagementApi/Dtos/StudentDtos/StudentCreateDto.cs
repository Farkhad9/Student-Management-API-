namespace StudentManagementApi.Dtos
{
    public class StudentCreateDto
    {
        public string FullName { get; set; } = null!;
        public int Age { get; set; }
        public string Email { get; set; } = null!;
        public int GroupId { get; set; }
    }
}
