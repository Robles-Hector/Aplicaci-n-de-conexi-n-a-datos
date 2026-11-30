using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindIntegral.Data;
using NorthwindIntegral.Models;

namespace NorthwindIntegral.Controllers;

public class EmployeesController : Controller
{
    private readonly NorthwindContext _context;
    private const int PageSize = 5;

    public EmployeesController(NorthwindContext context)
    {
        _context = context;
    }

    // GET: Employees
    public async Task<IActionResult> Index(int page = 1)
    {
        if (page < 1) page = 1;
        var totalRecords = await _context.Employees.CountAsync();
        var totalPages = (int)Math.Ceiling(totalRecords / (double)PageSize);
        if (totalPages < 1) totalPages = 1;
        if (page > totalPages) page = totalPages;

        var items = await _context.Employees
            .Include(e => e.ReportsToNavigation)
            .OrderBy(e => e.EmployeeId)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = totalPages;
        ViewBag.TotalRecords = totalRecords;
        ViewBag.HasPreviousPage = page > 1;
        ViewBag.HasNextPage = page < totalPages;

        return View(items);
    }

    // GET: Employees/Details/5
    public async Task<IActionResult> Details(short? id)
    {
        if (id == null) return NotFound();

        var employee = await _context.Employees
            .Include(e => e.ReportsToNavigation)
            .Include(e => e.Orders)
            .Include(e => e.EmployeeTerritories)
                .ThenInclude(et => et.Territory)
            .FirstOrDefaultAsync(m => m.EmployeeId == id);
        if (employee == null) return NotFound();

        return View(employee);
    }

    // GET: Employees/Create
    public async Task<IActionResult> Create()
    {
        var managers = await _context.Employees
            .Select(e => new { e.EmployeeId, FullName = e.FirstName + " " + e.LastName })
            .ToListAsync();
        ViewData["ReportsTo"] = new SelectList(managers, "EmployeeId", "FullName");
        return View();
    }

    // POST: Employees/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("LastName,FirstName,Title,TitleOfCourtesy,BirthDate,HireDate,Address,City,Region,PostalCode,Country,HomePhone,Extension,Notes,ReportsTo,PhotoPath")] Employee employee)
    {
        if (ModelState.IsValid)
        {
            _context.Add(employee);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Empleado creado exitosamente.";
            return RedirectToAction(nameof(Index));
        }
        var managers = await _context.Employees
            .Select(e => new { e.EmployeeId, FullName = e.FirstName + " " + e.LastName })
            .ToListAsync();
        ViewData["ReportsTo"] = new SelectList(managers, "EmployeeId", "FullName", employee.ReportsTo);
        return View(employee);
    }

    // GET: Employees/Edit/5
    public async Task<IActionResult> Edit(short? id)
    {
        if (id == null) return NotFound();

        var employee = await _context.Employees.FindAsync(id);
        if (employee == null) return NotFound();

        var managers = await _context.Employees
            .Where(e => e.EmployeeId != id)
            .Select(e => new { e.EmployeeId, FullName = e.FirstName + " " + e.LastName })
            .ToListAsync();
        ViewData["ReportsTo"] = new SelectList(managers, "EmployeeId", "FullName", employee.ReportsTo);
        return View(employee);
    }

    // POST: Employees/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(short id, [Bind("EmployeeId,LastName,FirstName,Title,TitleOfCourtesy,BirthDate,HireDate,Address,City,Region,PostalCode,Country,HomePhone,Extension,Notes,ReportsTo,PhotoPath")] Employee employee)
    {
        if (id != employee.EmployeeId) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(employee);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Empleado actualizado exitosamente.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Employees.AnyAsync(e => e.EmployeeId == employee.EmployeeId))
                    return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }
        var managers = await _context.Employees
            .Where(e => e.EmployeeId != id)
            .Select(e => new { e.EmployeeId, FullName = e.FirstName + " " + e.LastName })
            .ToListAsync();
        ViewData["ReportsTo"] = new SelectList(managers, "EmployeeId", "FullName", employee.ReportsTo);
        return View(employee);
    }

    // GET: Employees/Delete/5
    public async Task<IActionResult> Delete(short? id)
    {
        if (id == null) return NotFound();

        var employee = await _context.Employees
            .Include(e => e.ReportsToNavigation)
            .FirstOrDefaultAsync(m => m.EmployeeId == id);
        if (employee == null) return NotFound();

        return View(employee);
    }

    // POST: Employees/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(short id)
    {
        var employee = await _context.Employees.FindAsync(id);
        if (employee != null)
        {
            try
            {
                _context.Employees.Remove(employee);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Empleado eliminado exitosamente.";
            }
            catch (DbUpdateException)
            {
                TempData["ErrorMessage"] = "No se puede eliminar el empleado porque tiene órdenes o subordinados asignados (restricción de clave foránea).";
            }
        }
        return RedirectToAction(nameof(Index));
    }
}
