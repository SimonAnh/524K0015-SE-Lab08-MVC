using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Lab8Mvc.Models;
public partial class Enrollment
{
    [Key]
    public int EnrollmentID { get; set; }
    [Range(1, int.MaxValue)]
    public int CourseID { get; set; }
    [Range(1, int.MaxValue)]
    public int StudentID { get; set; }
    [Range(typeof(decimal), "0", "4")]
    public decimal? Grade { get; set; }
    public Course? Course { get; set; }
    public Student? Student { get; set; }
}