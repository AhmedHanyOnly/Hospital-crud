using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Hospital.Controllers
{
    public class MVXTestController : Controller
    {
        // GET: MVXTestController
        public ActionResult Index()
        {
            return View();
        }

        // GET: MVXTestController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: MVXTestController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: MVXTestController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: MVXTestController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: MVXTestController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: MVXTestController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: MVXTestController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
