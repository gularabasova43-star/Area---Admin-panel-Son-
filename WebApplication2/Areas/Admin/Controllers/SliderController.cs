using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Areas.Admin.ViewModels.CategoryVMs;
using WebApplication2.Areas.Admin.ViewModels.SliderVMs;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SliderController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public SliderController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            IEnumerable<Slider> sliders = await _context.Sliders.Where(m => !m.IsDeleted).ToListAsync();

            IEnumerable<GetAllSliderVM> getAllSliderVMs = sliders.Select(m =>
         new GetAllSliderVM()
         {
             Id = m.Id,
             Image = m.Image

         });

            return View(getAllSliderVMs);
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateSliderVM request)
        {
            string fileName = Guid.NewGuid().ToString()+"_" + request.Photo.FileName;

            string path = Path.Combine(_env.WebRootPath, "img", fileName);

            using (FileStream fileStream = new(path, FileMode.Create))
            {
                request.Photo.CopyTo(fileStream);
            }
            Slider newslider = new()
            {
                Image = fileName
            };

            await _context.Sliders.AddAsync(newslider);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
