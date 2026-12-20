using Microsoft.AspNetCore.Mvc;

namespace TodoTeamDotnet.Controllers
{
    public class TodoController : Controller
    {
        // Afficher la liste des tâches
        public IActionResult Index()
        {
            return View();
        }

        // Afficher le formulaire d'ajout
        public IActionResult Add()
        {
            return View();
        }
    }
}