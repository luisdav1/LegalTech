using System.Web.Mvc;
using System.Web.Security;
using LegalTech.Data;
using LegalTech.Models;
using LegalTech.Security;

namespace LegalTech.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        private readonly AdminRepository _repo = new AdminRepository();

        [AllowAnonymous]
        [HttpGet]
        public ActionResult Login(string returnUrl)
        {
            if (User.Identity.IsAuthenticated)
                return RedirectToAction("Index", "Home");

            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model, string returnUrl)
        {
            if (!ModelState.IsValid)
                return View(model);

            var admin = _repo.GetByUsername(model.NombreUsuario);
            if (admin == null || !admin.Activo ||
                !PasswordHasher.Verify(model.Contrasena, admin.ContrasenaHash))
            {
                ModelState.AddModelError("", "Usuario o contrasena incorrectos.");
                return View(model);
            }

            _repo.TouchUltimoAcceso(admin.Id);
            FormsAuthentication.SetAuthCookie(admin.NombreUsuario, model.Recordarme);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            return RedirectToAction("Login");
        }
    }
}
