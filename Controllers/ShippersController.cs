using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NorthwindIntegral.Data;
using NorthwindIntegral.Models;

namespace NorthwindIntegral.Controllers;

public class ShippersController : Controller
{
    private readonly NorthwindContext _context;
    private const int PageSize = 5;

    public ShippersController(NorthwindContext context)
    {
        _context = context;
    }

    // GET: Shippers
    public async Task<IActionResult> Index(int page = 1)
    {
        if (page < 1) page = 1;
        var totalRecords = await _context.Shippers.CountAsync();
        var totalPages = (int)Math.Ceiling(totalRecords / (double)PageSize);
        if (totalPages < 1) totalPages = 1;
        if (page > totalPages) page = totalPages;

        var items = await _context.Shippers
            .OrderBy(s => s.ShipperId)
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

    // GET: Shippers/Details/5
    public async Task<IActionResult> Details(short? id)
    {
        if (id == null) return NotFound();

        var shipper = await _context.Shippers
            .Include(s => s.Orders)
            .FirstOrDefaultAsync(m => m.ShipperId == id);
        if (shipper == null) return NotFound();

        return View(shipper);
    }

    // GET: Shippers/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Shippers/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("CompanyName,Phone")] Shipper shipper)
    {
        if (ModelState.IsValid)
        {
            _context.Add(shipper);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Transportista creado exitosamente.";
            return RedirectToAction(nameof(Index));
        }
        return View(shipper);
    }

    // GET: Shippers/Edit/5
    public async Task<IActionResult> Edit(short? id)
    {
        if (id == null) return NotFound();

        var shipper = await _context.Shippers.FindAsync(id);
        if (shipper == null) return NotFound();

        return View(shipper);
    }

    // POST: Shippers/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(short id, [Bind("ShipperId,CompanyName,Phone")] Shipper shipper)
    {
        if (id != shipper.ShipperId) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(shipper);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Transportista actualizado exitosamente.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Shippers.AnyAsync(e => e.ShipperId == shipper.ShipperId))
                    return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(shipper);
    }

    // GET: Shippers/Delete/5
    public async Task<IActionResult> Delete(short? id)
    {
        if (id == null) return NotFound();

        var shipper = await _context.Shippers
            .FirstOrDefaultAsync(m => m.ShipperId == id);
        if (shipper == null) return NotFound();

        return View(shipper);
    }

    // POST: Shippers/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(short id)
    {
        var shipper = await _context.Shippers.FindAsync(id);
        if (shipper != null)
        {
            try
            {
                _context.Shippers.Remove(shipper);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Transportista eliminado exitosamente.";
            }
            catch (DbUpdateException)
            {
                TempData["ErrorMessage"] = "No se puede eliminar el transportista porque tiene órdenes asociadas (restricción de clave foránea).";
            }
        }
        return RedirectToAction(nameof(Index));
    }
}
