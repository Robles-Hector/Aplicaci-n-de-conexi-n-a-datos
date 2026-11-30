using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindIntegral.Data;
using NorthwindIntegral.Models;

namespace NorthwindIntegral.Controllers;

public class EmployeeTerritoriesController : Controller
{
    private readonly NorthwindContext _context;
    private const int PageSize = 5;

    public EmployeeTerritoriesController(NorthwindContext context)
    {
        _context = context;
    }

    // GET: EmployeeTerritories
    public async Task<IActionResult> Index(int page = 1)
    {
        if (page < 1) page = 1;
        var totalRecords = await _context.EmployeeTerritories.CountAsync();
        var totalPages = (int)Math.Ceiling(totalRecords / (double)PageSize);
        if (totalPages < 1) totalPages = 1;
        if (page > totalPages) page = totalPages;

        var items = await _context.EmployeeTerritories
            .Include(e => e.Employee)
            .Include(e => e.Territory)
                .ThenInclude(t => t.Region)
            .OrderBy(e => e.EmployeeId)
            .ThenBy(e => e.TerritoryId)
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

    // GET: EmployeeTerritories/Details?employeeId=1&territoryId=06897
    public async Task<IActionResult> Details(short? employeeId, string territoryId)
    {
        if (employeeId == null || string.IsNullOrEmpty(territoryId)) return NotFound();

        var employeeTerritory = await _context.EmployeeTerritories
            .Include(e => e.Employee)
            .Include(e => e.Territory)
                .ThenInclude(t => t.Region)
            .FirstOrDefaultAsync(m => m.EmployeeId == employeeId && m.TerritoryId == territoryId);
        if (employeeTerritory == null) return NotFound();

        return View(employeeTerritory);
    }

    // GET: EmployeeTerritories/Create
    public async Task<IActionResult> Create()
    {
        await PopulateDropDowns();
        return View();
    }

    // POST: EmployeeTerritories/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("EmployeeId,TerritoryId")] EmployeeTerritory employeeTerritory)
    {
        if (await _context.EmployeeTerritories.AnyAsync(et => et.EmployeeId == employeeTerritory.EmployeeId && et.TerritoryId == employeeTerritory.TerritoryId))
        {
            ModelState.AddModelError("", "El empleado ya tiene asignado este territorio.");
        }

        if (ModelState.IsValid)
        {
            _context.Add(employeeTerritory);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Territorio asignado al empleado exitosamente.";
            return RedirectToAction(nameof(Index));
        }
        await PopulateDropDowns(employeeTerritory.EmployeeId, employeeTerritory.TerritoryId);
        return View(employeeTerritory);
    }

    // GET: EmployeeTerritories/Delete?employeeId=1&territoryId=06897
    public async Task<IActionResult> Delete(short? employeeId, string territoryId)
    {
        if (employeeId == null || string.IsNullOrEmpty(territoryId)) return NotFound();

        var employeeTerritory = await _context.EmployeeTerritories
            .Include(e => e.Employee)
            .Include(e => e.Territory)
            .FirstOrDefaultAsync(m => m.EmployeeId == employeeId && m.TerritoryId == territoryId);
        if (employeeTerritory == null) return NotFound();

        return View(employeeTerritory);
    }

    // POST: EmployeeTerritories/Delete
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(short employeeId, string territoryId)
    {
        var employeeTerritory = await _context.EmployeeTerritories.FindAsync(employeeId, territoryId);
        if (employeeTerritory != null)
        {
            try
            {
                _context.EmployeeTerritories.Remove(employeeTerritory);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Asignación de territorio eliminada exitosamente.";
            }
            catch (DbUpdateException)
            {
                TempData["ErrorMessage"] = "No se puede eliminar la asignación debido a una restricción de integridad.";
            }
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateDropDowns(short? employeeId = null, string? territoryId = null)
    {
        var employees = await _context.Employees
            .OrderBy(e => e.LastName)
            .Select(e => new { e.EmployeeId, FullName = e.FirstName + " " + e.LastName })
            .ToListAsync();
        var territories = await _context.Territories
            .OrderBy(t => t.TerritoryDescription)
            .Select(t => new { t.TerritoryId, Display = t.TerritoryDescription + " (" + t.TerritoryId + ")" })
            .ToListAsync();

        ViewData["EmployeeId"] = new SelectList(employees, "EmployeeId", "FullName", employeeId);
        ViewData["TerritoryId"] = new SelectList(territories, "TerritoryId", "Display", territoryId);
    }
}
