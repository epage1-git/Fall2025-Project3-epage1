
using Fall2025_Project3_epage1.Data;
using Fall2025_Project3_epage1.ViewModels;
using Fall2025_Project3_epage1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Fall2025_Project3_epage1.Services;
using VaderSharp2;

namespace Fall2025_Project3_epage1.Controllers
{
    public class MoviesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly AiService _aiService;

        public MoviesController(ApplicationDbContext context, AiService aiService)
        {
            _context = context;
            _aiService = aiService;
            
        }
        public async Task<IActionResult> Index()
        {
            var movies = await _context.Movies.Include(m => m.MovActors).ThenInclude(ma => ma.Act).ToListAsync();
            return View(movies);
        }
        public async Task<IActionResult> Details(int? id)
        {
            if(id == null)
            {
                return NotFound();
            }
            var movie = await _context.Movies.Include(m => m.MovActors)
                .ThenInclude(ma => ma.Act).FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null)
            {
                return NotFound();
            }

            var actors = movie.MovActors.Select(ma => ma.Act).ToList();
            var reviews = await _aiService.GetMovieReviews(movie.Title);
            var analyzer = new SentimentIntensityAnalyzer();
            List<double> sentiments = new();
            foreach (var rev in reviews)
            {
                var sents = analyzer.PolarityScores(rev).Compound;
                sentiments.Add(sents);
            }
            double avg = sentiments.Count > 0 ? sentiments.Average() : 0;

            MovieDetailsVM vm = new()
            {
                Mov = movie,
                Act = actors,
                MovReviews = reviews,
                MovSents = sentiments,
                AvgSent = avg

            };

            return View(vm);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Movies movies, IFormFile postFile)
        {
          if (ModelState.IsValid)
          {
            if(postFile != null && postFile.Length > 0)
            {
                using var ms = new MemoryStream();
                await postFile.CopyToAsync(ms);
                movies.Poster = ms.ToArray();
            }

                _context.Add(movies);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
          }
          return View(movies);
        }
        public async Task<IActionResult> Edit(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie == null)
            {
                return NotFound();
            }
            return View(movie);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Movies movies, IFormFile postFile)
        {
            if (id != movies.Id)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                var movExists = await _context.Movies.FindAsync(id);
                if (movExists == null)
                {
                    return NotFound();
                }

                movExists.Title = movies.Title;
                movExists.Genre = movies.Genre;
                movExists.Year = movies.Year;
                movExists.IMDBlink = movies.IMDBlink;

                if (postFile != null && postFile.Length > 0)
                {
                    using var ms = new MemoryStream();
                    await postFile.CopyToAsync(ms);
                    movExists.Poster = ms.ToArray();
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(movies);
        }
        public async Task<IActionResult> Delete(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie == null)
            {
                return NotFound();
            }
            return View(movie);
        }

        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _context.Movies.Include(m => m.MovActors).FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null)
            {
                return NotFound();
            }
            _context.MovActs.RemoveRange(movie.MovActors);
            _context.Movies.Remove(movie);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}