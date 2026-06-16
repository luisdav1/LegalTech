using System.Data.SqlClient;
using System.Web.Mvc;
using LegalTech.Data;
using LegalTech.Models;

namespace LegalTech.Controllers
{
    [Authorize]
    public class JuezController : Controller
    {
        private readonly JuezRepository _repo = new JuezRepository();

        public ActionResult Index()
        {
            return View(_repo.GetAll());
        }

        public ActionResult Details(int id)
        {
            var e = _repo.GetById(id);
            if (e == null) return HttpNotFound();
            return View(e);
        }

        public ActionResult Create()
        {
            return View(new Juez());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Juez model)
        {
            if (!ModelState.IsValid) return View(model);
            try
            {
                _repo.Insert(model);
            }
            catch (SqlException ex) when (SqlErrorHelper.IsUniqueViolation(ex))
            {
                ModelState.AddModelError("", SqlErrorHelper.DescribeUnique(ex));
                return View(model);
            }
            TempData["Exito"] = "Juez creado correctamente.";
            return RedirectToAction("Index");
        }

        public ActionResult Edit(int id)
        {
            var e = _repo.GetById(id);
            if (e == null) return HttpNotFound();
            return View(e);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Juez model)
        {
            if (!ModelState.IsValid) return View(model);
            try
            {
                _repo.Update(model);
            }
            catch (SqlException ex) when (SqlErrorHelper.IsUniqueViolation(ex))
            {
                ModelState.AddModelError("", SqlErrorHelper.DescribeUnique(ex));
                return View(model);
            }
            TempData["Exito"] = "Juez actualizado correctamente.";
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            var e = _repo.GetById(id);
            if (e == null) return HttpNotFound();
            return View(e);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            _repo.Delete(id);
            TempData["Exito"] = "Juez eliminado correctamente.";
            return RedirectToAction("Index");
        }
    }
}
