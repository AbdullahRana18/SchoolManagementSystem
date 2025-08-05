using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace SchoolApi.Models

{
    public class Student
    {
        [Key]
        public int Id  { get; set; }
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, ErrorMessage ="Name can't be longer then 100 char")]
        public string Name { get; set; }

        [Required(ErrorMessage ="Age is required")]
        public int Age { get; set; }

        [ForeignKey("Department")]
        public int DepartmentId {  get; set; }

        public Department? Department { get; set; }

    }
}
