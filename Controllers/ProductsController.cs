using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindIntegral.Data;
using NorthwindIntegral.Models;

namespace NorthwindIntegral.Controllers;

public class ProductsController : Controller
{
    private readonly NorthwindContext _context;
    private const int PageSize = 5;

    public ProductsController(NorthwindContext context)
    {
        _context = context;
    }

    // GET: Products
    public async Task<IActionResult> Index(int page = 1)
    {
        if (page < 1) page = 1;
        var totalRecords = await _context.Products.CountAsync();
        var totalPages = (int)Math.Ceiling(totalRecords / (double)PageSize);
        if (totalPages < 1) totalPages = 1;
        if (page > totalPages) page = totalPages;

        var items = await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Supplier)
            .OrderBy(p => p.ProductId)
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

    // GET: Products/Details/5
    public async Task<IActionResult> Details(short? id)
    {
        if (id == null) return NotFound();

        var product = await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Supplier)
            .Include(p => p.OrderDetails)
                .ThenInclude(od => od.Order)
            .FirstOrDefaultAsync(m => m.ProductId == id);
        if (product == null) return NotFound();

        return View(product);
    }

    // GET: Products/Create
    public async Task<IActionResult> Create()
    {
        var categories = await _context.Categories.OrderBy(c => c.CategoryName).ToListAsync();
        var suppliers = await _context.Suppliers.OrderBy(s => s.CompanyName).ToListAsync();
        ViewData["CategoryId"] = new SelectList(categories, "CategoryId", "CategoryName");
        ViewData["SupplierId"] = new SelectList(suppliers, "SupplierId", "CompanyName");
        return View();
    }

    // POST: Products/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ProductName,SupplierId,CategoryId,QuantityPerUnit,UnitPrice,UnitsInStock,UnitsOnOrder,ReorderLevel,Discontinued")] Product product)
    {
        if (ModelState.IsValid)
        {
            _context.Add(product);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Producto creado exitosamente.";
            return RedirectToAction(nameof(Index));
        }
        var categories = await _context.Categories.OrderBy(c => c.CategoryName).ToListAsync();
        var suppliers = await _context.Suppliers.OrderBy(s => s.CompanyName).ToListAsync();
        ViewData["CategoryId"] = new SelectList(categories, "CategoryId", "CategoryName", product.CategoryId);
        ViewData["SupplierId"] = new SelectList(suppliers, "SupplierId", "CompanyName", product.SupplierId);
        return View(product);
    }

    // GET: Products/Edit/5
    public async Task<IActionResult> Edit(short? id)
    {
        if (id == null) return NotFound();

        var product = await _context.Products.FindAsync(id);
        if (product == null) return NotFound();

        var categories = await _context.Categories.OrderBy(c => c.CategoryName).ToListAsync();
        var suppliers = await _context.Suppliers.OrderBy(s => s.CompanyName).ToListAsync();
        ViewData["CategoryId"] = new SelectList(categories, "CategoryId", "CategoryName", product.CategoryId);
        ViewData["SupplierId"] = new SelectList(suppliers, "SupplierId", "CompanyName", product.SupplierId);
        return View(product);
    }

    // POST: Products/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(short id, [Bind("ProductId,ProductName,SupplierId,CategoryId,QuantityPerUnit,UnitPrice,UnitsInStock,UnitsOnOrder,ReorderLevel,Discontinued")] Product product)
    {
        if (id != product.ProductId) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(product);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Producto actualizado exitosamente.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Products.AnyAsync(e => e.ProductId == product.ProductId))
                    return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }
        var categories = await _context.Categories.OrderBy(c => c.CategoryName).ToListAsync();
        var suppliers = await _context.Suppliers.OrderBy(s => s.CompanyName).ToListAsync();
        ViewData["CategoryId"] = new SelectList(categories, "CategoryId", "CategoryName", product.CategoryId);
        ViewData["SupplierId"] = new SelectList(suppliers, "SupplierId", "CompanyName", product.SupplierId);
        return View(product);
    }

    // GET: Products/Delete/5
    public async Task<IActionResult> Delete(short? id)
    {
        if (id == null) return NotFound();

        var product = await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Supplier)
            .FirstOrDefaultAsync(m => m.ProductId == id);
        if (product == null) return NotFound();

        return View(product);
    }

    // POST: Products/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(short id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product != null)
        {
            try
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Producto eliminado exitosamente.";
            }
            catch (DbUpdateException)
            {
                TempData["ErrorMessage"] = "No se puede eliminar el producto porque se encuentra registrado en órdenes de compra (restricción de clave foránea).";
            }
        }
        return RedirectToAction(nameof(Index));
    }
}
