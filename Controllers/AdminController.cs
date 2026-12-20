
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeloraStore.Data;
using VeloraStore.Models;
using VeloraStore.ViewModels;

namespace VeloraStore.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController(
    ApplicationDbContext db,
    IWebHostEnvironment env) : Controller
{
    // ADMIN DASHBOARD
    public async Task<IActionResult> Index()
    {
        ViewBag.Customers = await db.Users.CountAsync();
        ViewBag.Products = await db.Products.CountAsync();
        ViewBag.Orders = await db.Orders.CountAsync();

        ViewBag.Sales = await db.Orders
            .Where(x => x.Status != "Cancelled")
            .SumAsync(x => (decimal?)x.Total) ?? 0;

        ViewBag.Pending = await db.Orders
            .CountAsync(x => x.Status == "Pending");

        return View();
    }

    // PRODUCT LIST
    public async Task<IActionResult> Products()
    {
        var products = await db.Products
            .Include(x => x.Category)
            .ToListAsync();

        return View(products);
    }

    // ADD / EDIT PRODUCT - GET
    [HttpGet]
    public async Task<IActionResult> Product(int? id)
    {
        var p = id.HasValue
            ? await db.Products.FindAsync(id)
            : new Product();

        if (p == null)
            return NotFound();

        ViewBag.Categories = await db.Categories.ToListAsync();

        return View(new ProductVm
        {
            Id = p.Id,
            Name = p.Name ?? "",
            Description = p.Description ?? "",
            Price = p.Price,
            Stock = p.Stock,
            CategoryId = p.CategoryId,
            ImageUrl = p.ImageUrl,
            IsActive = p.IsActive
        });
    }

    // ADD / EDIT PRODUCT - POST
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Product(ProductVm vm)
    {
        ViewBag.Categories = await db.Categories.ToListAsync();

        if (!ModelState.IsValid)
            return View(vm);

        var p = vm.Id == 0
            ? new Product()
            : await db.Products.FindAsync(vm.Id);

        if (p == null)
            return NotFound();

        p.Name = vm.Name;
        p.Description = vm.Description;
        p.Price = vm.Price;
        p.Stock = vm.Stock;
        p.CategoryId = vm.CategoryId;
        p.IsActive = vm.IsActive;

        if (vm.ImageFile != null && vm.ImageFile.Length > 0)
        {
            var ext = Path.GetExtension(vm.ImageFile.FileName)
                .ToLowerInvariant();

            if (!new[] { ".jpg", ".jpeg", ".png", ".webp" }
                .Contains(ext))
            {
                ModelState.AddModelError(
                    "ImageFile",
                    "Use JPG, PNG or WEBP."
                );

                return View(vm);
            }

            var name = Guid.NewGuid() + ext;

            var folder = Path.Combine(
                env.WebRootPath,
                "uploads"
            );

            Directory.CreateDirectory(folder);

            using var fs = new FileStream(
                Path.Combine(folder, name),
                FileMode.Create
            );

            await vm.ImageFile.CopyToAsync(fs);

            p.ImageUrl = "/uploads/" + name;
        }
        else if (!string.IsNullOrWhiteSpace(vm.ImageUrl))
        {
            p.ImageUrl = vm.ImageUrl;
        }

        if (vm.Id == 0)
            db.Products.Add(p);

        await db.SaveChangesAsync();

        TempData["Success"] = "Product saved successfully!";

        return RedirectToAction("Products");
    }

    // HIDE PRODUCT
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> HideProduct(int id)
    {
        var p = await db.Products.FindAsync(id);

        if (p == null)
            return NotFound();

        p.IsActive = false;

        await db.SaveChangesAsync();

        TempData["Success"] = "Product hidden successfully!";

        return RedirectToAction("Products");
    }

    // SHOW PRODUCT
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ShowProduct(int id)
    {
        var p = await db.Products.FindAsync(id);

        if (p == null)
            return NotFound();

        p.IsActive = true;

        await db.SaveChangesAsync();

        TempData["Success"] = "Product activated successfully!";

        return RedirectToAction("Products");
    }

    // PERMANENT DELETE PRODUCT
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var p = await db.Products.FindAsync(id);

        if (p == null)
            return NotFound();

        try
        {
            db.Products.Remove(p);
            await db.SaveChangesAsync();

            TempData["Success"] = "Product deleted successfully!";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] =
                "Cannot delete this product because it is linked to existing orders. Please hide it instead.";
        }

        return RedirectToAction("Products");
    }

    // CATEGORIES
    public async Task<IActionResult> Categories()
    {
        return View(await db.Categories
            .Include(x => x.Products)
            .ToListAsync());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveCategory(
        int? id,
        string name,
        string? description)
    {
        if (string.IsNullOrWhiteSpace(name))
            return RedirectToAction("Categories");

        var c = id.HasValue
            ? await db.Categories.FindAsync(id)
            : new Category();

        if (c == null)
            return NotFound();

        c.Name = name.Trim();
        c.Description = description;

        if (!id.HasValue)
            db.Categories.Add(c);

        await db.SaveChangesAsync();

        return RedirectToAction("Categories");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var c = await db.Categories
            .Include(x => x.Products)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (c != null && c.Products.Count == 0)
        {
            db.Categories.Remove(c);
            await db.SaveChangesAsync();
        }

        return RedirectToAction("Categories");
    }

    // ORDERS
    public async Task<IActionResult> Orders()
    {
        return View(await db.Orders
            .Include(x => x.User)
            .Include(x => x.Items)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(
        int id,
        string status)
    {
        var allowed = new[]
        {
            "Pending",
            "Confirmed",
            "Processing",
            "Shipped",
            "Delivered",
            "Cancelled"
        };

        var o = await db.Orders
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (o != null && allowed.Contains(status))
        {
            if (status == "Cancelled" &&
                o.Status != "Cancelled")
            {
                foreach (var i in o.Items)
                {
                    var p = await db.Products.FindAsync(i.ProductId);

                    if (p != null)
                        p.Stock += i.Quantity;
                }
            }

            o.Status = status;

            await db.SaveChangesAsync();
        }

        return RedirectToAction("Orders");
    }

    // CUSTOMERS
    public async Task<IActionResult> Customers()
    {
        return View(await db.Users.ToListAsync());
    }

    // REPORTS
    public async Task<IActionResult> Reports()
    {
        ViewBag.Sales = await db.Orders
            .Where(x => x.Status != "Cancelled")
            .SumAsync(x => (decimal?)x.Total) ?? 0;

        ViewBag.Best = await db.OrderItems
            .GroupBy(x => x.ProductName)
            .Select(g => new
            {
                Product = g.Key,
                Units = g.Sum(x => x.Quantity),
                Revenue = g.Sum(x => x.Quantity * x.UnitPrice)
            })
            .OrderByDescending(x => x.Units)
            .Take(10)
            .ToListAsync();

        return View();
    }

    // REVIEWS
    public async Task<IActionResult> Reviews()
    {
        return View(await db.Reviews
            .Include(x => x.Product)
            .Include(x => x.User)
            .ToListAsync());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ModerateReview(
        int id,
        bool approve)
    {
        var r = await db.Reviews.FindAsync(id);

        if (r != null)
        {
            if (approve)
                r.IsApproved = true;
            else
                db.Reviews.Remove(r);

            await db.SaveChangesAsync();
        }

        return RedirectToAction("Reviews");
    }
}
