using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Lab8Mvc.Models;
public partial class Course
{
    [Key]
    public int CourseID { get; set; }
    [Required, StringLength(100)]
    public string Title { get; set; } = string.Empty;
    [Range(1, 10)]
    public int Credits { get; set; }
    [Range(1, int.MaxValue)]
    public int DepartmentID { get; set; }
    public Department? Department { get; set; }
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}