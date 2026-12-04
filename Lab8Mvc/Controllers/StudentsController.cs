using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Lab8Mvc.Data;
using Lab8Mvc.Models;
namespace Lab8Mvc.Controllers;
public class StudentsController(SchoolContext db) : Controller {
    private async Task<StudentForm> Form(Student? item=null) {
        var form=new StudentForm {Item=item ?? new Student()};

        await Task.CompletedTask;
        return form;
    }
    public async Task<IActionResult> Index() => View(await db.Students.AsNoTracking().OrderBy(x=>x.StudentID).ToListAsync());
    public async Task<IActionResult> Details(int id) {var item=await db.Students.AsNoTracking().FirstOrDefaultAsync(x=>x.StudentID==id); return item==null?NotFound():View(item);}
    public async Task<IActionResult> Create() => View(await Form());
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("StudentID,FirstName,LastName,EnrollmentDate",Prefix="Item")] Student item) {

        if(!ModelState.IsValid) return View(await Form(item));
        item.StudentID=0; db.Add(item);
        try {await db.SaveChangesAsync();return RedirectToAction(nameof(Index));}
        catch(DbUpdateException) {ModelState.AddModelError("","Save failed. Check references and values.");return View(await Form(item));}
    }
    public async Task<IActionResult> Edit(int id) {var item=await db.Students.FindAsync(id);return item==null?NotFound():View(await Form(item));}
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id,[Bind("StudentID,FirstName,LastName,EnrollmentDate",Prefix="Item")] Student item) {
        if(id!=item.StudentID) return BadRequest();

        if(!ModelState.IsValid) return View(await Form(item));
        var current=await db.Students.FindAsync(id);if(current==null)return NotFound();
        current.FirstName=item.FirstName;
        current.LastName=item.LastName;
        current.EnrollmentDate=item.EnrollmentDate;
        try {await db.SaveChangesAsync();return RedirectToAction(nameof(Index));}
        catch(DbUpdateException) {ModelState.AddModelError("","Update failed. Reload and retry.");return View(await Form(item));}
    }
    public async Task<IActionResult> Delete(int id) {var item=await db.Students.FindAsync(id);return item==null?NotFound():View(item);}
    [HttpPost,ActionName("Delete"),ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id) {
        var item=await db.Students.FindAsync(id);if(item==null)return NotFound();
        db.Remove(item);try {await db.SaveChangesAsync();return RedirectToAction(nameof(Index));}
        catch(DbUpdateException) {ModelState.AddModelError("","This record is referenced by another record. Remove its dependencies first.");return View("Delete",item);}
    }
}
