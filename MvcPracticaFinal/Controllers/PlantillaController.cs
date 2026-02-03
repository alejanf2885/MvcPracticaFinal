using Microsoft.AspNetCore.Mvc;
using MvcPracticaFinal.Models;
using MvcPracticaFinal.Repositories;

namespace MvcPracticaFinal.Controllers
{
    public class PlantillaController : Controller
    {
        PlantillaRepository repo;

        public PlantillaController()
        {
            this.repo = new PlantillaRepository();
        }
        public IActionResult Index()
        {
            List<Plantilla> model = this.repo.GetPlantillas();
            return View(model);
        }

        public IActionResult Details(int id)
        {
            Plantilla model = this.repo.GetPlantilla(id);
            return View(model);
        }

        public async Task<IActionResult> Delete(int id)
        {
            await this.repo.DeletePlantilla(id);
            return RedirectToAction("Index");
        }

        public IActionResult CreateUpdate()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateUpdate
            (int hospitalcod, int salacod, int empleadono, string apellido,
            string funcion, string t, int salario)
        {
            await this.repo.CreateOrUpdateAsync(hospitalcod,
                salacod, empleadono, apellido, funcion, t, salario);

            return RedirectToAction("Index");
        }

        public IActionResult Buscador()
        {
            Funciones model = new Funciones();
            model.Fun = this.repo.GetFunciones();
            return View(model);
        }

        [HttpPost]
        public IActionResult Buscador(string funcion)
        {
            Funciones model = this.repo.GetPlantillasByFuncion(funcion);
            model.Fun = this.repo.GetFunciones();
            return View(model);
        }
    }
}
