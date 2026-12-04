using Microsoft.EntityFrameworkCore;
using Lab8Mvc.Models;
namespace Lab8Mvc.Data;
public static class DemoData {
    public static async Task SeedAsync(SchoolContext db) {
        if(await db.Departments.AnyAsync()) return;
        var d=new Department { DepartmentName="Computer Science", Budget=120000, StartDate=new DateTime(2023,1,1) };
        var s=new Student { FirstName="Hoàng Anh", LastName="Trần", EnrollmentDate=new DateTime(2024,9,1) };
        var c=new Course {Title="Database Systems",Credits=3,Department=d};
        db.AddRange(d,s,c,new Instructor { FirstName="Minh",LastName="Nguyen",HireDate=new DateTime(2020,8,15) });
        db.Enrollments.Add(new Enrollment {Course=c,Student=s,Grade=3.5m});
        await db.SaveChangesAsync();
    }
}
