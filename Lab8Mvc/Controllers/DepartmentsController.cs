using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Lab8Mvc.Data;
using Lab8Mvc.Models;
namespace Lab8Mvc.Controllers;
public class DepartmentsController(SchoolContext db) : Controller {
    private async Task<DepartmentForm> Form(Department? item=null) {
        var form=new DepartmentForm {Item=item ?? new Department()};

        await Task.CompletedTask;
        return form;
    }
    public async Task<IActionResult> Index() => View(await db.Departments.AsNoTracking().OrderBy(x=>x.DepartmentID).ToListAsync());
    public async Task<IActionResult> Details(int id) {var item=await db.Departments.AsNoTracking().FirstOrDefaultAsync(x=>x.DepartmentID==id); return item==null?NotFound():View(item);}
    public async Task<IActionResult> Create() => View(await Form());
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("DepartmentID,DepartmentName,Budget,StartDate",Prefix="Item")] Department item) {

        if(!ModelState.IsValid) return View(await Form(item));
        item.DepartmentID=0; db.Add(item);
        try {await db.SaveChangesAsync();return RedirectToAction(nameof(Index));}
        catch(DbUpdateException) {ModelState.AddModelError("","Save failed. Check references and values.");return View(await Form(item));}
    }
    public async Task<IActionResult> Edit(int id) {var item=await db.Departments.FindAsync(id);return item==null?NotFound():View(await Form(item));}
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id,[Bind("DepartmentID,DepartmentName,Budget,StartDate",Prefix="Item")] Department item) {
        if(id!=item.DepartmentID) return BadRequest();

        if(!ModelState.IsValid) return View(await Form(item));
        var current=await db.Departments.FindAsync(id);if(current==null)return NotFound();
        current.DepartmentName=item.DepartmentName;
        current.Budget=item.Budget;
        current.StartDate=item.StartDate;
        try {await db.SaveChangesAsync();return RedirectToAction(nameof(Index));}
        catch(DbUpdateException) {ModelState.AddModelError("","Update failed. Reload and retry.");return View(await Form(item));}
    }
    public async Task<IActionResult> Delete(int id) {var item=await db.Departments.FindAsync(id);return item==null?NotFound():View(item);}
    [HttpPost,ActionName("Delete"),ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id) {
        var item=await db.Departments.FindAsync(id);if(item==null)return NotFound();
        db.Remove(item);try {await db.SaveChangesAsync();return RedirectToAction(nameof(Index));}
        catch(DbUpdateException) {ModelState.AddModelError("","This record is referenced by another record. Remove its dependencies first.");return View("Delete",item);}
    }
}
