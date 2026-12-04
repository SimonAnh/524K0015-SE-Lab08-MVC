namespace Lab8Mvc.Models;
public class EnrollmentForm {
    public Enrollment Item {get;set;}=new();
    public Microsoft.AspNetCore.Mvc.Rendering.SelectList CourseIDOptions {get;set;} = null!;
    public Microsoft.AspNetCore.Mvc.Rendering.SelectList StudentIDOptions {get;set;} = null!;
}