using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindIntegral.Data;
using NorthwindIntegral.Models;

namespace NorthwindIntegral.Controllers;

public class OrdersController : Controller
{
    private readonly NorthwindContext _context;
    private const int PageSize = 5;

    public OrdersController(NorthwindContext context)
    {
        _context = context;
    }

    // GET: Orders
    public async Task<IActionResult> Index(int page = 1)
    {
        if (page < 1) page = 1;
        var totalRecords = await _context.Orders.CountAsync();
        var totalPages = (int)Math.Ceiling(totalRecords / (double)PageSize);
        if (totalPages < 1) totalPages = 1;
        if (page > totalPages) page = totalPages;

        var items = await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.Employee)
            .Include(o => o.ShipViaNavigation)
            .OrderBy(o => o.OrderId)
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

    // GET: Orders/Details/5
    public async Task<IActionResult> Details(short? id)
    {
        if (id == null) return NotFound();

        var order = await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.Employee)
            .Include(o => o.ShipViaNavigation)
            .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
            .FirstOrDefaultAsync(m => m.OrderId == id);
        if (order == null) return NotFound();

        return View(order);
    }

    // GET: Orders/Create
    public async Task<IActionResult> Create()
    {
        await PopulateDropDowns();
        return View();
    }

    // POST: Orders/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("CustomerId,EmployeeId,OrderDate,RequiredDate,ShippedDate,ShipVia,Freight,ShipName,ShipAddress,ShipCity,ShipRegion,ShipPostalCode,ShipCountry")] Order order)
    {
        if (ModelState.IsValid)
        {
            _context.Add(order);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Orden creada exitosamente.";
            return RedirectToAction(nameof(Index));
        }
        await PopulateDropDowns(order.CustomerId, order.EmployeeId, order.ShipVia);
        return View(order);
    }

    // GET: Orders/Edit/5
    public async Task<IActionResult> Edit(short? id)
    {
        if (id == null) return NotFound();

        var order = await _context.Orders.FindAsync(id);
        if (order == null) return NotFound();

        await PopulateDropDowns(order.CustomerId, order.EmployeeId, order.ShipVia);
        return View(order);
    }

    // POST: Orders/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(short id, [Bind("OrderId,CustomerId,EmployeeId,OrderDate,RequiredDate,ShippedDate,ShipVia,Freight,ShipName,ShipAddress,ShipCity,ShipRegion,ShipPostalCode,ShipCountry")] Order order)
    {
        if (id != order.OrderId) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(order);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Orden actualizada exitosamente.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Orders.AnyAsync(e => e.OrderId == order.OrderId))
                    return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }
        await PopulateDropDowns(order.CustomerId, order.EmployeeId, order.ShipVia);
        return View(order);
    }

    // GET: Orders/Delete/5
    public async Task<IActionResult> Delete(short? id)
    {
        if (id == null) return NotFound();

        var order = await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.Employee)
            .Include(o => o.ShipViaNavigation)
            .FirstOrDefaultAsync(m => m.OrderId == id);
        if (order == null) return NotFound();

        return View(order);
    }

    // POST: Orders/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(short id)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order != null)
        {
            try
            {
                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Orden eliminada exitosamente.";
            }
            catch (DbUpdateException)
            {
                TempData["ErrorMessage"] = "No se puede eliminar la orden porque contiene detalles de productos asociados (restricción de clave foránea).";
            }
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateDropDowns(string? customerId = null, short? employeeId = null, short? shipVia = null)
    {
        var customers = await _context.Customers
            .OrderBy(c => c.CompanyName)
            .Select(c => new { c.CustomerId, Name = c.CustomerId + " - " + c.CompanyName })
            .ToListAsync();
        var employees = await _context.Employees
            .OrderBy(e => e.LastName)
            .Select(e => new { e.EmployeeId, FullName = e.FirstName + " " + e.LastName })
            .ToListAsync();
        var shippers = await _context.Shippers
            .OrderBy(s => s.CompanyName)
            .ToListAsync();

        ViewData["CustomerId"] = new SelectList(customers, "CustomerId", "Name", customerId);
        ViewData["EmployeeId"] = new SelectList(employees, "EmployeeId", "FullName", employeeId);
        ViewData["ShipVia"] = new SelectList(shippers, "ShipperId", "CompanyName", shipVia);
    }
}
