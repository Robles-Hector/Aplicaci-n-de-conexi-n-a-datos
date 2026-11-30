using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindIntegral.Data;
using NorthwindIntegral.Models;

namespace NorthwindIntegral.Controllers;

public class OrderDetailsController : Controller
{
    private readonly NorthwindContext _context;
    private const int PageSize = 5;

    public OrderDetailsController(NorthwindContext context)
    {
        _context = context;
    }

    // GET: OrderDetails
    public async Task<IActionResult> Index(int page = 1)
    {
        if (page < 1) page = 1;
        var totalRecords = await _context.OrderDetails.CountAsync();
        var totalPages = (int)Math.Ceiling(totalRecords / (double)PageSize);
        if (totalPages < 1) totalPages = 1;
        if (page > totalPages) page = totalPages;

        var items = await _context.OrderDetails
            .Include(o => o.Order)
                .ThenInclude(ord => ord.Customer)
            .Include(o => o.Product)
            .OrderBy(o => o.OrderId)
            .ThenBy(o => o.ProductId)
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

    // GET: OrderDetails/Details?orderId=10248&productId=11
    public async Task<IActionResult> Details(short? orderId, short? productId)
    {
        if (orderId == null || productId == null) return NotFound();

        var orderDetail = await _context.OrderDetails
            .Include(o => o.Order)
                .ThenInclude(ord => ord.Customer)
            .Include(o => o.Product)
            .FirstOrDefaultAsync(m => m.OrderId == orderId && m.ProductId == productId);
        if (orderDetail == null) return NotFound();

        return View(orderDetail);
    }

    // GET: OrderDetails/Create
    public async Task<IActionResult> Create()
    {
        await PopulateDropDowns();
        return View();
    }

    // POST: OrderDetails/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("OrderId,ProductId,UnitPrice,Quantity,Discount")] OrderDetail orderDetail)
    {
        if (await _context.OrderDetails.AnyAsync(od => od.OrderId == orderDetail.OrderId && od.ProductId == orderDetail.ProductId))
        {
            ModelState.AddModelError("", "Ya existe este producto registrado en la orden seleccionada.");
        }

        if (ModelState.IsValid)
        {
            _context.Add(orderDetail);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Detalle de orden agregado exitosamente.";
            return RedirectToAction(nameof(Index));
        }
        await PopulateDropDowns(orderDetail.OrderId, orderDetail.ProductId);
        return View(orderDetail);
    }

    // GET: OrderDetails/Edit?orderId=10248&productId=11
    public async Task<IActionResult> Edit(short? orderId, short? productId)
    {
        if (orderId == null || productId == null) return NotFound();

        var orderDetail = await _context.OrderDetails
            .Include(od => od.Order)
            .Include(od => od.Product)
            .FirstOrDefaultAsync(od => od.OrderId == orderId && od.ProductId == productId);
        if (orderDetail == null) return NotFound();

        return View(orderDetail);
    }

    // POST: OrderDetails/Edit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(short orderId, short productId, [Bind("OrderId,ProductId,UnitPrice,Quantity,Discount")] OrderDetail orderDetail)
    {
        if (orderId != orderDetail.OrderId || productId != orderDetail.ProductId) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(orderDetail);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Detalle de orden modificado exitosamente.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.OrderDetails.AnyAsync(e => e.OrderId == orderDetail.OrderId && e.ProductId == orderDetail.ProductId))
                    return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(orderDetail);
    }

    // GET: OrderDetails/Delete?orderId=10248&productId=11
    public async Task<IActionResult> Delete(short? orderId, short? productId)
    {
        if (orderId == null || productId == null) return NotFound();

        var orderDetail = await _context.OrderDetails
            .Include(o => o.Order)
            .Include(o => o.Product)
            .FirstOrDefaultAsync(m => m.OrderId == orderId && m.ProductId == productId);
        if (orderDetail == null) return NotFound();

        return View(orderDetail);
    }

    // POST: OrderDetails/Delete
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(short orderId, short productId)
    {
        var orderDetail = await _context.OrderDetails.FindAsync(orderId, productId);
        if (orderDetail != null)
        {
            try
            {
                _context.OrderDetails.Remove(orderDetail);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Detalle de orden eliminado exitosamente.";
            }
            catch (DbUpdateException)
            {
                TempData["ErrorMessage"] = "No se puede eliminar el detalle debido a restricciones de integridad.";
            }
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateDropDowns(short? orderId = null, short? productId = null)
    {
        var orders = await _context.Orders
            .OrderByDescending(o => o.OrderId)
            .Take(100)
            .Select(o => new { o.OrderId, Display = "Orden #" + o.OrderId + " (" + (o.Customer != null ? o.Customer.CompanyName : "Sin cliente") + ")" })
            .ToListAsync();
        var products = await _context.Products
            .OrderBy(p => p.ProductName)
            .Select(p => new { p.ProductId, Display = p.ProductName + " ($" + p.UnitPrice + ")" })
            .ToListAsync();

        ViewData["OrderId"] = new SelectList(orders, "OrderId", "Display", orderId);
        ViewData["ProductId"] = new SelectList(products, "ProductId", "Display", productId);
    }
}
