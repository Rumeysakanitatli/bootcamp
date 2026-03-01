using Basic.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace Basic.Controllers
{
    public class BootcampKayitController : Controller
    {
        private readonly DataContext _context;

        public BootcampKayitController(DataContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var Bootcampkayitları =await _context.BootcampKayit.Include(x=>x.Bootcamp).Include(x=>x.Ogrenci).ToListAsync();
            return View(Bootcampkayitları);
        }
        // GET: Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Ogrenciler = new SelectList(await _context.Ogrenciler.ToListAsync(),"OgrenciId","AdSoyad");
            ViewBag.Bootcampler = new SelectList(
                await _context.Bootcamps.ToListAsync(),
                "BootcampId",
                "BootcampName"
            );

            return View();
        }

        // POST: Create
        [HttpPost]
        public async Task<IActionResult> Create(BootcampKayit model)
        {
            if (ModelState.IsValid)
            {
                model.KayitTarihi = DateTime.Now;

                _context.BootcampKayit.Add(model);
                await _context.SaveChangesAsync();

                return RedirectToAction("Index");
            }

            return View(model);
        }
    }
}
