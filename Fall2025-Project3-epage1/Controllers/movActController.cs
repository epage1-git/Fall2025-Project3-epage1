using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Fall2025_Project3_epage1.Data;
using Fall2025_Project3_epage1.Models;
using Fall2025_Project3_epage1.ViewModels;

namespace Fall2025_Project3_epage1.Controllers
{
    public class MovActController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MovActController(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var vm = new MovActDetailsVM
            {
                Relations = await _context.MovActs.Include(ma => ma.Mov).Include(ma => ma.Act).ToListAsync()
            };

            return View(vm);
        }

        public async Task<IActionResult> Create()
        {
            var vm = new MovActDetailsVM
            {
                Movies = await _context.Movies.ToListAsync(),
                Actors = await _context.Actors.ToListAsync()
            };

            return View(vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MovActDetailsVM vm)
        {
            if (!ModelState.IsValid)
            {
                vm.Movies = await _context.Movies.ToListAsync();
                vm.Actors = await _context.Actors.ToListAsync();
                return View(vm);
            }
            bool exists = _context.MovActs.Any(ema => ema.MovieId == vm.MovID && ema.ActorId == vm.ActID);

            if (exists)
            {
                ModelState.AddModelError("", "This Relationship already exists. ");
                vm.Movies = await _context.Movies.ToListAsync();
                vm.Actors = await _context.Actors.ToListAsync();
                return View(vm);
            }
            _context.MovActs.Add(new MovAct { MovieId = vm.MovID, ActorId = vm.ActID });

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Edit(int id)
        {
            var rel = await _context.MovActs.FindAsync(id);
            if(rel == null)
            {
                return NotFound();
            }

            var vm = new MovActDetailsVM
            {
                Id = rel.Id,
                MovID = rel.MovieId,
                ActID = rel.ActorId,
                Movies = await _context.Movies.ToListAsync(),
                Actors = await _context.Actors.ToListAsync()
            };

            return View(vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(MovActDetailsVM vm)
        {
            if (!ModelState.IsValid)
            {
                vm.Movies = await _context.Movies.ToListAsync();
                vm.Actors = await _context.Actors.ToListAsync();
                return View(vm);
            }

            bool vmExists = _context.MovActs.Any(m => m.MovieId == vm.MovID && m.ActorId == vm.ActID);

            if (vmExists)
            {
                ModelState.AddModelError("", "This relationship already exists.");
                vm.Movies = await _context.Movies.ToListAsync();
                vm.Actors = await _context.Actors.ToListAsync();
                return View(vm);
            }

            var rel = await _context.MovActs.FindAsync(vm.Id);
            if(rel == null)
            {
                return NotFound();
            }
            rel.MovieId = vm.MovID;
            rel.ActorId = vm.ActID;

            _context.Update(rel);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Delete(int id)
        {
            var entry = await _context.MovActs.Include(ma => ma.Mov).Include(ma => ma.Act).FirstOrDefaultAsync();
        
            if(entry == null)
            {
                return NotFound();
            }
            return View(entry);
        }
        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var entry = await _context.MovActs.FindAsync(id);
            if(entry != null)
            {
                _context.MovActs.Remove(entry);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}