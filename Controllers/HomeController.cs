using Microsoft.AspNetCore.Mvc;using Microsoft.EntityFrameworkCore;using VeloraStore.Data;
namespace VeloraStore.Controllers; public class HomeController(ApplicationDbContext db):Controller{public async Task<IActionResult> Index()=>View(await db.Products.Include(p=>p.Category).Where(p=>p.IsActive).OrderByDescending(p=>p.Id).Take(8).ToListAsync());public IActionResult Error()=>View();}
