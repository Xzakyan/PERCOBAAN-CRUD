using Microsoft.AspNetCore.Mvc;

namespace PERCOBAAN_CRUD.Controllers
{
    public class KategoriController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Create()
        {
            return View();
        }

        public IActionResult Detail(int id)
        {
            ViewData["Id"] = id;
            return View();
        }

        public IActionResult Edit(int id)
        {
            ViewData["Id"] = id;
            return View();
        }

        public IActionResult Delete(int id)
        {
            ViewData["Id"] = id;
            return View();
        }
    }
}
