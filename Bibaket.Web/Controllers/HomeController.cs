using Bibaket.Ifra.Data.Context;
using Microsoft.AspNetCore.Mvc;

namespace Bibaket.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly EshopDbContext _context;

        public HomeController(EshopDbContext context)
        {
            this._context = context;
        }
        public IActionResult Index()
        {
            return View();
        }
        [Route("About-Us")]
        public IActionResult AboutUs()
        {
            return View();
        }
        [Route("Contact-Us")]
        public IActionResult ContactUs()
        {
            return View();
        }
        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult NotFound()
        {
            return View();
        }
        [Route("SlideShow/{Id}")]
        public IActionResult SlideShow(int id)
        {
            var slide = _context.Sliders.FirstOrDefault(s=>s.Id==id&& s.IsActive);
            if(slide == null)
            {
                return NotFound();
            }
            slide.VisitCount += 20;
            _context.SaveChanges();
            return RedirectPermanent(slide.Url);
        }
    }
}
