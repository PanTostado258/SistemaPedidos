using Microsoft.AspNetCore.Mvc;
using SistemaPedidos.Models;

namespace SistemaPedidos.Controllers
{
    public class RepresentanteController : Controller
    {
        // Lista estática para simular base de datos en memoria
        private static List<RepresentanteVentas> _representantes = new List<RepresentanteVentas>();

        public IActionResult Index()
        {
            return View(_representantes);
        }

        [HttpGet]
        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(RepresentanteVentas modelo)
        {
            try
            {
                // Validaciones adicionales de negocio
                if (ModelState.IsValid)
                {
                    // Verificar si el número de empleado ya existe
                    if (_representantes.Any(r => r.NumEmpl == modelo.NumEmpl))
                    {
                        ModelState.AddModelError("NumEmpl", "El número de empleado ya está registrado");
                        return View(modelo);
                    }

                    // Validar que la fecha de contrato no sea futura
                    if (modelo.FechaContrato > DateTime.Today)
                    {
                        ModelState.AddModelError("FechaContrato", "La fecha de contrato no puede ser futura");
                        return View(modelo);
                    }

                    // Agregar el representante a la lista
                    _representantes.Add(modelo);

                    // Mostrar mensaje de éxito
                    TempData["Mensaje"] = "Representante registrado exitosamente";
                    TempData["TipoMensaje"] = "success";

                    // Limpiar el modelo para el siguiente registro
                    ModelState.Clear();
                    return View(new RepresentanteVentas());
                }
            }
            catch (Exception ex)
            {
                // Manejo de errores
                ModelState.AddModelError("", "Ocurrió un error al guardar los datos: " + ex.Message);
            }

            return View(modelo);
        }

        [HttpGet]
        public IActionResult Detalle(string numEmpl)
        {
            if (string.IsNullOrEmpty(numEmpl))
            {
                return NotFound();
            }

            var representante = _representantes.FirstOrDefault(r => r.NumEmpl == numEmpl);
            if (representante == null)
            {
                return NotFound();
            }

            return View(representante);
        }

        [HttpPost]
        public IActionResult Limpiar()
        {
            return RedirectToAction("Crear");
        }

        // Método para obtener estadísticas (opcional)
        public IActionResult Estadisticas()
        {
            var estadisticas = new
            {
                TotalRepresentantes = _representantes.Count,
                PromedioEdad = _representantes.Any() ? _representantes.Average(r => r.Edad) : 0,
                TotalVentas = _representantes.Sum(r => r.Ventas),
                TotalCuotas = _representantes.Sum(r => r.Cuota)
            };

            return Json(estadisticas);
        }
    }
}