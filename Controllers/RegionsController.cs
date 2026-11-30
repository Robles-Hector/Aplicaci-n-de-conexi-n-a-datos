using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NorthwindIntegral.Data;
using NorthwindIntegral.Models;

namespace NorthwindIntegral.Controllers;

public class RegionsController : Controller
{
    private readonly NorthwindContext _context;
    private const int PageSize = 5;

    public RegionsController(NorthwindContext context)
    {
        _context = context;
    }

    // GET: Regions
    public async Task<IActionResult> Index(int page = 1)
    {
        if (page < 1) page = 1;
        var totalRecords = await _context.Regions.CountAsync();
        var totalPages = (int)Math.Ceiling(totalRecords / (double)PageSize);
        if (totalPages < 1) totalPages = 1;
        if (page > totalPages) page = totalPages;

        var items = await _context.Regions
            .OrderBy(r => r.RegionId)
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

    // GET: Regions/Details/5
    public async Task<IActionResult> Details(short? id)
    {
        if (id == null) return NotFound();

        var region = await _context.Regions
            .Include(r => r.Territories)
            .FirstOrDefaultAsync(m => m.RegionId == id);
        if (region == null) return NotFound();

        return View(region);
    }

    // GET: Regions/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Regions/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("RegionId,RegionDescription")] Region region)
    {
        if (ModelState.IsValid)
        {
            // If RegionId is 0 or sequence is used, check highest ID
            if (region.RegionId == 0)
            {
                short maxId = await _context.Regions.AnyAsync() 
                    ? await _context.Regions.MaxAsync(r => r.RegionId) 
                    : (short)0;
                region.RegionId = (short)(maxId + 1);
            }
            _context.Add(region);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Región creada exitosamente.";
            return RedirectToAction(nameof(Index));
        }
        return View(region);
    }

    // GET: Regions/Edit/5
    public async Task<IActionResult> Edit(short? id)
    {
        if (id == null) return NotFound();

        var region = await _context.Regions.FindAsync(id);
        if (region == null) return NotFound();

        return View(region);
    }

    // POST: Regions/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(short id, [Bind("RegionId,RegionDescription")] Region region)
    {
        if (id != region.RegionId) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(region);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Región actualizada exitosamente.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Regions.AnyAsync(e => e.RegionId == region.RegionId))
                    return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(region);
    }

    // GET: Regions/Delete/5
    public async Task<IActionResult> Delete(short? id)
    {
        if (id == null) return NotFound();

        var region = await _context.Regions
            .FirstOrDefaultAsync(m => m.RegionId == id);
        if (region == null) return NotFound();

        return View(region);
    }

    // POST: Regions/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(short id)
    {
        var region = await _context.Regions.FindAsync(id);
        if (region != null)
        {
            try
            {
                _context.Regions.Remove(region);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Región eliminada exitosamente.";
            }
            catch (DbUpdateException)
            {
                TempData["ErrorMessage"] = "No se puede eliminar la región porque tiene territorios asociados (restricción de clave foránea).";
            }
        }
        return RedirectToAction(nameof(Index));
    }
}
