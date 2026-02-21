using Basic.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Basic.Controllers
{
    public class BootcampController : Controller
    {
        private readonly DataContext _context;
        public BootcampController(DataContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index(string searchString)
        {
            var bootcamp = _context.Bootcamps.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                ViewBag.SearchString = searchString;

                bootcamp = bootcamp
                    .Where(o => o.BootcampName!.Contains(searchString));
            }

            return View(await bootcamp.ToListAsync());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        
        [HttpPost]
        public async Task<IActionResult> Create(Bootcamp model, IFormFile imageFile)
        {
            var allowedExtensions = new[] { ".jpg", ".png", ".jpeg" };
            var extensions = Path.GetExtension(imageFile.FileName);
            var randomFileName = string.Format($"{Guid.NewGuid().ToString()}{extensions}");
            var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img", randomFileName);

            if (imageFile != null)
            {
                if (!allowedExtensions.Contains(extensions))
                {
                    ModelState.AddModelError("", "Lütfen geçerli bir format giriniz!.");
                }
            }
            if (ModelState.IsValid)
            {
                if (imageFile != null)
                {
                    using (var stream = new FileStream(path, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }
                }
                model.Image = randomFileName;
                _context.Bootcamps.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "Bootcamp");
            }
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var ogr = await _context.Bootcamps.FindAsync(id);
            if (ogr == null)
            {
                return NotFound();
            }
            return View(ogr);

        }


        [HttpPost]
        public async Task<IActionResult> Edit(int? id, Bootcamp model, IFormFile? imageFile)
        {
            if (id != model.BootcampId)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                if (imageFile != null)
                {
                    var allowedExtensions = new[] { ".jpg", ".png", ".jpeg" };
                    var extensions = Path.GetExtension(imageFile.FileName);
                    var randomFileName = string.Format($"{Guid.NewGuid().ToString()}{extensions}");
                    var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img", randomFileName);
                    if (path != null)
                    {
                        var fullPath = Path.Combine(path, randomFileName);
                        if (fullPath != null)
                        {
                            using (var stream = new FileStream(path, FileMode.Create))
                            {
                                await imageFile.CopyToAsync(stream);
                            }
                            model.Image = randomFileName;
                        }
                    }
                }
                else
                {
                    var existingImage = _context.Bootcamps.Where(c => c.BootcampId == id).Select(c => c.Image).FirstOrDefault();
                    model.Image = existingImage;
                }
                _context.Update(model);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View();
        }

        // Details Page

        [HttpGet]
        public async Task<IActionResult> Profile(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var ogr = await _context.Bootcamps.FindAsync(id);
            if (ogr == null)
            {
                return NotFound();
            }
            return View(ogr);

        }
    
        // DELETE 
        [HttpPost]
        public async Task <IActionResult>Delete(int id)
        {
            var bootcamp = await _context.Bootcamps.FindAsync(id);
            if(bootcamp == null)
            {
                return NotFound();
            }
            _context.Bootcamps.Remove(bootcamp);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    
    }
}