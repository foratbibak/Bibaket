using Bibaket.Ifra.Data.Context;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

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
            string url="";

            if (Request.Cookies.TryGetValue("SlideVisit", out string? jsonSlideVisit) && !string.IsNullOrEmpty(jsonSlideVisit))
            {
                var list = JsonSerializer.Deserialize<List<string>>(jsonSlideVisit);
                if (!list.Any(s => s == id.ToString()))
                {
                    list.Add(id.ToString());
                    var cookieOptions = new CookieOptions
                    {
                        Expires = DateTime.Now.AddDays(7),
                        HttpOnly = true,
                        Secure = true,
                        SameSite = SameSiteMode.Strict,

                    };
                    string json = JsonSerializer.Serialize(list);
                    Response.Cookies.Append("SlideVisit", json, cookieOptions);
                    url=VisitSlide(id, true);
                }
                else
                {
                    url = VisitSlide(id, false);

                }

            }
            else
            {
                List<string> list = new List<string>();

                list.Add(id.ToString());
                url = VisitSlide(id, true);

                var cookieOptions = new CookieOptions
                {
                    Expires = DateTime.Now.AddDays(7),
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,

                };
                string json = JsonSerializer.Serialize(list);
                Response.Cookies.Append("SlideVisit", json, cookieOptions);

            }
            return Redirect(url);
        }
        public string VisitSlide(int id, bool icrement)
        {
            var slide = _context.Sliders.FirstOrDefault(s => s.Id == id && s.IsActive);
            if (slide == null)
            {
                return "";

            }
            if (icrement)
            {
                slide.VisitCount += 1;
                _context.SaveChanges();
            }
           
            return slide.Url;
        }
    }
}
