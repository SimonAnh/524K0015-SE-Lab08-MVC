using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Lab8Mvc.Data;
using Lab8Mvc.Models;
namespace Lab8Mvc.Controllers;
public class CoursesController(SchoolContext db) : Controller {
    private async Task<CourseForm> Form(Course? item=null) {
        var form=new CourseForm {Item=item ?? new Course()};
        form.DepartmentIDOptions = new(await db.Departments.AsNoTracking().ToListAsync(),"DepartmentID","DepartmentName", item?.DepartmentID);
        await Task.CompletedTask;
        return form;
    }
    public async Task<IActionResult> Index() => View(await db.Courses.Include(x=>x.Department).AsNoTracking().OrderBy(x=>x.CourseID).ToListAsync());
    public async Task<IActionResult> Details(int id) {var item=await db.Courses.AsNoTracking().FirstOrDefaultAsync(x=>x.CourseID==id); return item==null?NotFound():View(item);}
    public async Task<IActionResult> Create() => View(await Form());
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("CourseID,Title,Credits,DepartmentID",Prefix="Item")] Course item) {
        if (!await db.Departments.AnyAsync(x=>x.DepartmentID==item.DepartmentID)) ModelState.AddModelError("Item.DepartmentID","Select an existing department.");
        if(!ModelState.IsValid) return View(await Form(item));
        item.CourseID=0; db.Add(item);
        try {await db.SaveChangesAsync();return RedirectToAction(nameof(Index));}
        catch(DbUpdateException) {ModelState.AddModelError("","Save failed. Check references and values.");return View(await Form(item));}
    }
    public async Task<IActionResult> Edit(int id) {var item=await db.Courses.FindAsync(id);return item==null?NotFound():View(await Form(item));}
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id,[Bind("CourseID,Title,Credits,DepartmentID",Prefix="Item")] Course item) {
        if(id!=item.CourseID) return BadRequest();
        if (!await db.Departments.AnyAsync(x=>x.DepartmentID==item.DepartmentID)) ModelState.AddModelError("Item.DepartmentID","Select an existing department.");
        if(!ModelState.IsValid) return View(await Form(item));
        var current=await db.Courses.FindAsync(id);if(current==null)return NotFound();
        current.Title=item.Title;
        current.Credits=item.Credits;
        current.DepartmentID=item.DepartmentID;
        try {await db.SaveChangesAsync();return RedirectToAction(nameof(Index));}
        catch(DbUpdateException) {ModelState.AddModelError("","Update failed. Reload and retry.");return View(await Form(item));}
    }
    public async Task<IActionResult> Delete(int id) {var item=await db.Courses.FindAsync(id);return item==null?NotFound():View(item);}
    [HttpPost,ActionName("Delete"),ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id) {
        var item=await db.Courses.FindAsync(id);if(item==null)return NotFound();
        db.Remove(item);try {await db.SaveChangesAsync();return RedirectToAction(nameof(Index));}
        catch(DbUpdateException) {ModelState.AddModelError("","This record is referenced by another record. Remove its dependencies first.");return View("Delete",item);}
    }
}
