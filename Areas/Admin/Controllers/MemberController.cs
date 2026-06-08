using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication8.Areas.Admin.ViewModels.Member;
using WebApplication8.DAL;
using WebApplication8.Models;


namespace WebApplication8.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MemberController : Controller
    {
        private readonly AppDbContext _context;

        public MemberController(AppDbContext context)
        {
            _context = context;
        }


        public async Task<IActionResult> Index()
        {
            var members = await _context.Members
                .Include(m => m.Position)
                .OrderBy(m => m.Name)
                .ToListAsync();

            return View(members);
        }

        public async Task<IActionResult> Create()
        {
           
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMemberVM vm)
        {
            if (!ModelState.IsValid)
            {
                
                return View(vm);
            }

            var member = new Member
            {
                Name = vm.Name,
                Surname = vm.Surname,
                Description = vm.Description,
                ImageUrl = vm.ImageUrl,
                PositionId = vm.PositionId
            };

            _context.Members.Add(member);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> Update(int? id)
        {
            if (id is null) return NotFound();

            var member = await _context.Members.FindAsync(id.Value);
            if (member == null) return NotFound();

            var vm = new UpdateMemberVM
            {
                Id = member.Id,
                Name = member.Name,
                Surname = member.Surname,
                Description = member.Description,
                ImageUrl = member.ImageUrl,
                PositionId = member.PositionId
            };

            
            return View(vm);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int id, UpdateMemberVM vm)
        {
            if (id != vm.Id) return BadRequest();

            if (!ModelState.IsValid)
            {
               
                return View(vm);
            }

            var member = await _context.Members.FindAsync(id);
            if (member == null) return NotFound();

            member.Name = vm.Name;
            member.Surname = vm.Surname;
            member.Description = vm.Description;
            member.ImageUrl = vm.ImageUrl;
            member.PositionId = vm.PositionId;

            _context.Members.Update(member);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> Details(int? id)
        {
            if (id is null) return NotFound();

            var member = await _context.Members
                .Include(m => m.Position)
                .FirstOrDefaultAsync(m => m.Id == id.Value);

            if (member == null) return NotFound();
            return View(member);
        }


        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null) return NotFound();

            var member = await _context.Members
                .Include(m => m.Position)
                .FirstOrDefaultAsync(m => m.Id == id.Value);

            if (member == null) return NotFound();
            return View(member);
        }
    }
}


       