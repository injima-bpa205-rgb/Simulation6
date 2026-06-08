
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication8.Areas.Admin.ViewModels.Position;
using WebApplication8.DAL;
using WebApplication8.Models;

namespace WebApplication8.Areas.Admin.Controllers
{
    [Area("Admin")]
 
    public class PositionController : Controller
    {
        private readonly AppDbContext _db;

        public PositionController(AppDbContext db)
        {
            _db = db;
        }


        public async Task<IActionResult> Index()
        {
            List<Position> categories = await _db.Positions
                .ToListAsync();

            return View(categories);
        }
        public IActionResult Create()
        {
            return View();
        }



        [HttpPost]
        public async Task<IActionResult> Create(CreatePositionVM categoryVM)
        {
            if (!ModelState.IsValid) return View(categoryVM);
            Position category = new Position()
            {
                Name = categoryVM.Name,
            };
            await _db.Positions.AddAsync(category);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null) return NotFound();
            Position category = await _db.Positions.FindAsync(id);
            if (category == null) return NotFound();
            category.IsDeleted = true;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Restore(int? id)
        {
            if (id is null) return NotFound();
            Position category = await _db.Positions.FindAsync(id);
            if (category == null) return NotFound();
            category.IsDeleted = false;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Update(int? id)
        {
            if (id is null) return NotFound();
            Position category = await _db.Positions.FindAsync(id);
            if (category == null) return NotFound();
            UpdatePositionVM categoryVM = new UpdatePositionVM()
            {
                Id = category.Id,
                Name = category.Name,
            };
            await _db.SaveChangesAsync();
            return View(categoryVM);
        }

        [HttpPost]
        public async Task<IActionResult> Update(UpdatePositionVM categoryVM)
        {
            if (!ModelState.IsValid) return View(categoryVM);
            Position oldcategory = await _db.Positions.FindAsync(categoryVM.Id);
            if (oldcategory == null) return NotFound();
            oldcategory.Name = categoryVM.Name;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
