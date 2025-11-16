using Fall2025_Project3_epage1.Data;
using Fall2025_Project3_epage1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Fall2025_Project3_epage1.Services;
using VaderSharp2;
using Fall2025_Project3_epage1.ViewModels;

namespace Fall2025_Project3_epage1.Controllers
{
    public class ActorsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly AiService _aiService;

        public ActorsController(ApplicationDbContext context, AiService aiService)
        {
            _context = context;
            _aiService = aiService;
        }

        public async Task<IActionResult> Index()
        {
            var actors = await _context.Actors.Include(a => a.MovActors).ThenInclude(ma => ma.Mov).ToListAsync();
            return View(actors);
        }

        public async Task<IActionResult> Details(int? id)
        {
            var actor = await _context.Actors
                .Include(a => a.MovActors)
                .ThenInclude(ma => ma.Mov)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (actor == null)
            {
                return NotFound();
            }

            var tweets = await _aiService.GetActorTweets(actor.Name);
            var analyzer = new SentimentIntensityAnalyzer();
            List<double> sentiments = new();
            foreach (var t in tweets)
            {
                sentiments.Add(analyzer.PolarityScores(t).Compound);
            }
            double avgSent = sentiments.Count > 0 ? sentiments[0] : 0;

            var vm = new actDetailsVM
            {
                Acts = actor,
                Movs = actor.MovActors.Select(ma => ma.Mov).ToList(),
                ActTwts = tweets,
                ActSents = sentiments,
                AvgSent = avgSent
            };

            return View(vm);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Actors actor, IFormFile photoFile)
        {
            if (ModelState.IsValid)
            {
                if(photoFile != null && photoFile.Length > 0)
                {
                    using var ms = new MemoryStream();
                    await photoFile.CopyToAsync(ms);
                    actor.Photo = ms.ToArray(); ;
                }

                _context.Actors.Add(actor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(actor);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var actor = await _context.Actors.FindAsync(id);
            if (actor == null)
            {
                return NotFound();
            }
            return View(actor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Actors actor, IFormFile photoFile)
        {
            if (id != actor.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var actorExist = await _context.Actors.FindAsync(id);
                if (actorExist == null)
                {
                    return NotFound();
                }

                actorExist.Name = actor.Name;
                actorExist.Age = actor.Age;
                actorExist.Gender = actor.Gender;
                actorExist.IMDBlink = actor.IMDBlink;

                if(photoFile != null && photoFile.Length > 0)
                {
                    using var ms = new MemoryStream();
                    await photoFile.CopyToAsync(ms);
                    actorExist.Photo = ms.ToArray();
                }
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(actor);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if(id == null)
            {
                return NotFound();
            }
            var actor = await _context.Actors.Include(a => a.MovActors).FirstOrDefaultAsync(a => a.Id == id);
            if (actor == null)
            {
                return NotFound();
            }
            return View(actor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var actor = await _context.Actors
                .Include(a => a.MovActors)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (actor != null)
            {
                _context.MovActs.RemoveRange(actor.MovActors);
                _context.Actors.Remove(actor);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
