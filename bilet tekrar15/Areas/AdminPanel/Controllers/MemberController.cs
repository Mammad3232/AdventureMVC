using bilet_tekrar15.Areas.AdminPanel.ViewModels;
using bilet_tekrar15.DAL;
using bilet_tekrar15.Models;
using Microsoft.AspNetCore.Mvc;

namespace bilet_tekrar15.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    public class MemberController : Controller
    {
        private readonly AppDbContext _context;
        public MemberController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View(_context.products.Where(x=>!x.IsDeleted));
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public  async Task<IActionResult> Create(CreateVM vm)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(vm);
            }
                Products product = new Products
                {
                    ImageURL = vm.ImageURL,
                    Name = vm.Name,
                    Title = vm.Title,
                    IsDeleted = false
                };
            if (vm.imageFile != null)
            {
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(vm.imageFile.FileName);
                string filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", fileName);
                using (FileStream stream = new FileStream(filePath, FileMode.Create))
                {
                    await vm.imageFile.CopyToAsync(stream);
                }
                product.ImageURL = fileName;
            }
             await _context.products.AddAsync(product);
                await _context.SaveChangesAsync();
            return RedirectToAction("Index");



            if (vm == null)
            {
                return NotFound();  

            }

          
            }
        public async Task<IActionResult> Delete(int? id)
        {

            if(id == null)
            {
                return BadRequest();
            }

            Products product=_context.products.Where(x=>!x.IsDeleted).FirstOrDefault(c=>c.Id==id);
            if (product == null)
            {
                return NotFound();

            }
            product.IsDeleted = true;
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");   


            }


        }

    }
