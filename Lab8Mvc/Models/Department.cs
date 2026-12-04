using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Lab8Mvc.Models;
public partial class Department
{
    [Key]
    public int DepartmentID { get; set; }
    [Required, StringLength(50)]
    public string DepartmentName { get; set; } = string.Empty;
    [Range(typeof(decimal), "0", "9999999999999999.99")]
    public decimal Budget { get; set; }
    [DataType(DataType.Date)]
    public DateTime StartDate { get; set; }
    public ICollection<Course> Courses { get; set; } = new List<Course>();
}