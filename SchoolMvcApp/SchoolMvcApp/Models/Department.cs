namespace SchoolMvcApp.Models
{
    public class Department
    {
        public int Id { get; set; }
        public string DeptName { get; set; }
        public List<Student>? Students { get; set; }
    }
}
