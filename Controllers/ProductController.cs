using Microsoft.AspNetCore.Mvc;
using ProductManagement.Models;
using ProductManagement.Repository;

namespace ProductManagement.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductRepository _repo;

        public ProductController(IProductRepository repo)
        {
            _repo = repo;
        }

        private bool IsUserLoggedIn()
        {
            return HttpContext.Session.GetString("IsLoggedIn") == "true";
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.IsLoggedIn = IsUserLoggedIn();
            var data = await _repo.GetAllAsync();
            return View(data);
        }

        public IActionResult Create()
        {
            if (!IsUserLoggedIn())
                return RedirectToAction("Login", "Account");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Product p)
        {
            if (!IsUserLoggedIn())
                return RedirectToAction("Login", "Account");

            if (ModelState.IsValid)
            {
                await _repo.AddAsync(p);
                return RedirectToAction("Index");
            }
            return View(p);
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (!IsUserLoggedIn())
                return RedirectToAction("Login", "Account");

            var product = await _repo.GetByIdAsync(id);
            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Product p)
        {
            if (!IsUserLoggedIn())
                return RedirectToAction("Login", "Account");

            await _repo.UpdateAsync(id, p);
            return RedirectToAction("Index");
        }

      
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsUserLoggedIn())
                return RedirectToAction("Login", "Account");

            await _repo.DeleteAsync(id);
            return RedirectToAction("Index");
        }
    }
}
