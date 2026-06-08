using bilet_tekrar15.DAL;
using Microsoft.AspNetCore.Mvc;

namespace bilet_tekrar15.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        public HomeController(AppDbContext context)
        {
            _context = context;
        }
    
        public IActionResult Index()
        {

            return View(_context.products.Where(x=>!x.IsDeleted).ToList());
        }
    }
}
