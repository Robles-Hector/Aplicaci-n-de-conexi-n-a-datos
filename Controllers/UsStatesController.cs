using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NorthwindIntegral.Data;
using NorthwindIntegral.Models;

namespace NorthwindIntegral.Controllers;

public class UsStatesController : Controller
{
    private readonly NorthwindContext _context;
    private const int PageSize = 5;

    public UsStatesController(NorthwindContext context)
    {
        _context = context;
    }

    // GET: UsStates
    public async Task<IActionResult> Index(int page = 1)
    {
        if (page < 1) page = 1;
        var totalRecords = await _context.UsStates.CountAsync();
        var totalPages = (int)Math.Ceiling(totalRecords / (double)PageSize);
        if (totalPages < 1) totalPages = 1;
        if (page > totalPages) page = totalPages;

        var items = await _context.UsStates
            .OrderBy(s => s.StateId)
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

    // GET: UsStates/Details/5
    public async Task<IActionResult> Details(short? id)
    {
        if (id == null) return NotFound();

        var usState = await _context.UsStates
            .FirstOrDefaultAsync(m => m.StateId == id);
        if (usState == null) return NotFound();

        return View(usState);
    }

    // GET: UsStates/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: UsStates/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("StateName,StateAbbr,StateRegion")] UsState usState)
    {
        if (ModelState.IsValid)
        {
            _context.Add(usState);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Estado de EE.UU. creado exitosamente.";
            return RedirectToAction(nameof(Index));
        }
        return View(usState);
    }

    // GET: UsStates/Edit/5
    public async Task<IActionResult> Edit(short? id)
    {
        if (id == null) return NotFound();

        var usState = await _context.UsStates.FindAsync(id);
        if (usState == null) return NotFound();

        return View(usState);
    }

    // POST: UsStates/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(short id, [Bind("StateId,StateName,StateAbbr,StateRegion")] UsState usState)
    {
        if (id != usState.StateId) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(usState);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Estado de EE.UU. actualizado exitosamente.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.UsStates.AnyAsync(e => e.StateId == usState.StateId))
                    return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(usState);
    }

    // GET: UsStates/Delete/5
    public async Task<IActionResult> Delete(short? id)
    {
        if (id == null) return NotFound();

        var usState = await _context.UsStates
            .FirstOrDefaultAsync(m => m.StateId == id);
        if (usState == null) return NotFound();

        return View(usState);
    }

    // POST: UsStates/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(short id)
    {
        var usState = await _context.UsStates.FindAsync(id);
        if (usState != null)
        {
            try
            {
                _context.UsStates.Remove(usState);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Estado de EE.UU. eliminado exitosamente.";
            }
            catch (DbUpdateException)
            {
                TempData["ErrorMessage"] = "No se puede eliminar el estado debido a restricciones de integridad.";
            }
        }
        return RedirectToAction(nameof(Index));
    }
}
