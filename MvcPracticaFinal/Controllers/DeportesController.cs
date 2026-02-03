using Microsoft.AspNetCore.Mvc;
using MvcPracticaFinal.Models.Marta;
using MvcPracticaFinal.Repositories;

namespace MvcPracticaFinal.Controllers
{
    public class DeportesController : Controller
    {
        DeportesRepository repo;

        public DeportesController()
        {
            this.repo = new DeportesRepository();
        }
        public IActionResult Index()
        {
            List<Alumno> model = this.repo.GetAlumnos();

            return View(model);
        }
        public IActionResult Details(int id)
        {
            Alumno alumno = this.repo.GetAlumnoV2(id);
            return View(alumno);
        }
    }
}
