using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindIntegral.Data;
using NorthwindIntegral.Models;

namespace NorthwindIntegral.Controllers;

public class TerritoriesController : Controller
{
    private readonly NorthwindContext _context;
    private const int PageSize = 5;

    public TerritoriesController(NorthwindContext context)
    {
        _context = context;
    }

    // GET: Territories
    public async Task<IActionResult> Index(int page = 1)
    {
        if (page < 1) page = 1;
        var totalRecords = await _context.Territories.CountAsync();
        var totalPages = (int)Math.Ceiling(totalRecords / (double)PageSize);
        if (totalPages < 1) totalPages = 1;
        if (page > totalPages) page = totalPages;

        var items = await _context.Territories
            .Include(t => t.Region)
            .OrderBy(t => t.TerritoryId)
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

    // GET: Territories/Details/5
    public async Task<IActionResult> Details(string id)
    {
        if (string.IsNullOrEmpty(id)) return NotFound();

        var territory = await _context.Territories
            .Include(t => t.Region)
            .Include(t => t.EmployeeTerritories)
                .ThenInclude(et => et.Employee)
            .FirstOrDefaultAsync(m => m.TerritoryId == id);
        if (territory == null) return NotFound();

        return View(territory);
    }

    // GET: Territories/Create
    public async Task<IActionResult> Create()
    {
        var regions = await _context.Regions
            .OrderBy(r => r.RegionDescription)
            .ToListAsync();
        ViewData["RegionId"] = new SelectList(regions, "RegionId", "RegionDescription");
        return View();
    }

    // POST: Territories/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("TerritoryId,TerritoryDescription,RegionId")] Territory territory)
    {
        if (string.IsNullOrWhiteSpace(territory.TerritoryId))
        {
            ModelState.AddModelError("TerritoryId", "El código de territorio es obligatorio.");
        }
        else if (await _context.Territories.AnyAsync(t => t.TerritoryId == territory.TerritoryId))
        {
            ModelState.AddModelError("TerritoryId", "El código de territorio ya existe.");
        }

        if (ModelState.IsValid)
        {
            territory.TerritoryId = territory.TerritoryId.Trim();
            _context.Add(territory);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Territorio creado exitosamente.";
            return RedirectToAction(nameof(Index));
        }
        var regions = await _context.Regions
            .OrderBy(r => r.RegionDescription)
            .ToListAsync();
        ViewData["RegionId"] = new SelectList(regions, "RegionId", "RegionDescription", territory.RegionId);
        return View(territory);
    }

    // GET: Territories/Edit/5
    public async Task<IActionResult> Edit(string id)
    {
        if (string.IsNullOrEmpty(id)) return NotFound();

        var territory = await _context.Territories.FindAsync(id);
        if (territory == null) return NotFound();

        var regions = await _context.Regions
            .OrderBy(r => r.RegionDescription)
            .ToListAsync();
        ViewData["RegionId"] = new SelectList(regions, "RegionId", "RegionDescription", territory.RegionId);
        return View(territory);
    }

    // POST: Territories/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, [Bind("TerritoryId,TerritoryDescription,RegionId")] Territory territory)
    {
        if (id != territory.TerritoryId) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(territory);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Territorio actualizado exitosamente.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Territories.AnyAsync(e => e.TerritoryId == territory.TerritoryId))
                    return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }
        var regions = await _context.Regions
            .OrderBy(r => r.RegionDescription)
            .ToListAsync();
        ViewData["RegionId"] = new SelectList(regions, "RegionId", "RegionDescription", territory.RegionId);
        return View(territory);
    }

    // GET: Territories/Delete/5
    public async Task<IActionResult> Delete(string id)
    {
        if (string.IsNullOrEmpty(id)) return NotFound();

        var territory = await _context.Territories
            .Include(t => t.Region)
            .FirstOrDefaultAsync(m => m.TerritoryId == id);
        if (territory == null) return NotFound();

        return View(territory);
    }

    // POST: Territories/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        var territory = await _context.Territories.FindAsync(id);
        if (territory != null)
        {
            try
            {
                _context.Territories.Remove(territory);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Territorio eliminado exitosamente.";
            }
            catch (DbUpdateException)
            {
                TempData["ErrorMessage"] = "No se puede eliminar el territorio porque tiene empleados asignados (restricción de clave foránea).";
            }
        }
        return RedirectToAction(nameof(Index));
    }
}
