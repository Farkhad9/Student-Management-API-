namespace StudentManagementApi.Models
{
    public class Group : BaseEntity
    {
        public string Name { get; set; } = null!;
        public List<Student>? Students { get; set; }
    }   
}
