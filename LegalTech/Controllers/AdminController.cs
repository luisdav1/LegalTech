using System.Data.SqlClient;
using System.Web.Mvc;
using LegalTech.Data;
using LegalTech.Models;
using LegalTech.Security;

namespace LegalTech.Controllers
{
    [Authorize]
    public class AdminController : Controller
    {
        private readonly AdminRepository _repo = new AdminRepository();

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
            return View(new Admin());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Admin model)
        {
            if (string.IsNullOrEmpty(model.Contrasena))
                ModelState.AddModelError("Contrasena", "La contrasena es obligatoria.");

            if (!ModelState.IsValid)
                return View(model);

            model.ContrasenaHash = PasswordHasher.Hash(model.Contrasena);
            try
            {
                _repo.Insert(model);
            }
            catch (SqlException ex) when (SqlErrorHelper.IsUniqueViolation(ex))
            {
                ModelState.AddModelError("", SqlErrorHelper.DescribeUnique(ex));
                return View(model);
            }

            TempData["Exito"] = "Administrador creado correctamente.";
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
        public ActionResult Edit(Admin model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Si se deja la contrasena en blanco, se conserva la actual.
            string nuevoHash = string.IsNullOrEmpty(model.Contrasena)
                ? null
                : PasswordHasher.Hash(model.Contrasena);
            try
            {
                _repo.Update(model, nuevoHash);
            }
            catch (SqlException ex) when (SqlErrorHelper.IsUniqueViolation(ex))
            {
                ModelState.AddModelError("", SqlErrorHelper.DescribeUnique(ex));
                return View(model);
            }

            TempData["Exito"] = "Administrador actualizado correctamente.";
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
            TempData["Exito"] = "Administrador eliminado correctamente.";
            return RedirectToAction("Index");
        }
    }
}
