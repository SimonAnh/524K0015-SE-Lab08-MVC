using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Lab8Mvc.Data;
using Lab8Mvc.Models;
namespace Lab8Mvc.Controllers;
public class EnrollmentsController(SchoolContext db) : Controller {
    private async Task<EnrollmentForm> Form(Enrollment? item=null) {
        var form=new EnrollmentForm {Item=item ?? new Enrollment()};
        form.CourseIDOptions = new(await db.Courses.AsNoTracking().ToListAsync(),"CourseID","Title", item?.CourseID);
        form.StudentIDOptions = new(await db.Students.AsNoTracking().ToListAsync(),"StudentID","FirstName", item?.StudentID);
        await Task.CompletedTask;
        return form;
    }
    public async Task<IActionResult> Index() => View(await db.Enrollments.Include(x=>x.Course).Include(x=>x.Student).AsNoTracking().OrderBy(x=>x.EnrollmentID).ToListAsync());
    public async Task<IActionResult> Details(int id) {var item=await db.Enrollments.AsNoTracking().FirstOrDefaultAsync(x=>x.EnrollmentID==id); return item==null?NotFound():View(item);}
    public async Task<IActionResult> Create() => View(await Form());
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("EnrollmentID,CourseID,StudentID,Grade",Prefix="Item")] Enrollment item) {
        if (!await db.Courses.AnyAsync(x=>x.CourseID==item.CourseID)) ModelState.AddModelError("Item.CourseID","Select an existing course.");
        if (!await db.Students.AnyAsync(x=>x.StudentID==item.StudentID)) ModelState.AddModelError("Item.StudentID","Select an existing student.");
        if(!ModelState.IsValid) return View(await Form(item));
        item.EnrollmentID=0; db.Add(item);
        try {await db.SaveChangesAsync();return RedirectToAction(nameof(Index));}
        catch(DbUpdateException) {ModelState.AddModelError("","Save failed. Check references and values.");return View(await Form(item));}
    }
    public async Task<IActionResult> Edit(int id) {var item=await db.Enrollments.FindAsync(id);return item==null?NotFound():View(await Form(item));}
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id,[Bind("EnrollmentID,CourseID,StudentID,Grade",Prefix="Item")] Enrollment item) {
        if(id!=item.EnrollmentID) return BadRequest();
        if (!await db.Courses.AnyAsync(x=>x.CourseID==item.CourseID)) ModelState.AddModelError("Item.CourseID","Select an existing course.");
        if (!await db.Students.AnyAsync(x=>x.StudentID==item.StudentID)) ModelState.AddModelError("Item.StudentID","Select an existing student.");
        if(!ModelState.IsValid) return View(await Form(item));
        var current=await db.Enrollments.FindAsync(id);if(current==null)return NotFound();
        current.CourseID=item.CourseID;
        current.StudentID=item.StudentID;
        current.Grade=item.Grade;
        try {await db.SaveChangesAsync();return RedirectToAction(nameof(Index));}
        catch(DbUpdateException) {ModelState.AddModelError("","Update failed. Reload and retry.");return View(await Form(item));}
    }
    public async Task<IActionResult> Delete(int id) {var item=await db.Enrollments.FindAsync(id);return item==null?NotFound():View(item);}
    [HttpPost,ActionName("Delete"),ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id) {
        var item=await db.Enrollments.FindAsync(id);if(item==null)return NotFound();
        db.Remove(item);try {await db.SaveChangesAsync();return RedirectToAction(nameof(Index));}
        catch(DbUpdateException) {ModelState.AddModelError("","This record is referenced by another record. Remove its dependencies first.");return View("Delete",item);}
    }
}
