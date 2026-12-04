namespace Lab8Mvc.Models;
public class CourseForm {
    public Course Item {get;set;}=new();
    public Microsoft.AspNetCore.Mvc.Rendering.SelectList DepartmentIDOptions {get;set;} = null!;
}