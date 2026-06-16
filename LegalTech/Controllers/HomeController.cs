using System.Web.Mvc;
using LegalTech.Data;

namespace LegalTech.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.TotalAdmins = new AdminRepository().GetAll().Count;
            ViewBag.TotalAbogados = new AbogadoRepository().GetAll().Count;
            ViewBag.TotalClientes = new ClienteRepository().GetAll().Count;
            ViewBag.TotalJueces = new JuezRepository().GetAll().Count;
            ViewBag.TotalSecretarios = new SecretarioRepository().GetAll().Count;
            ViewBag.TotalInvestigadores = new InvestigadorRepository().GetAll().Count;
            ViewBag.TotalAuditores = new AuditorRepository().GetAll().Count;
            return View();
        }
    }
}
