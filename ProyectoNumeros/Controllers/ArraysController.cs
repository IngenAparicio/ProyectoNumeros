using Microsoft.AspNetCore.Mvc;
using ProyectoNumeros.Models;
using ProyectoNumeros.Services;

namespace ProyectoNumeros.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ArraysController : ControllerBase
    {
        private readonly IArrayStorageService _service;

        public ArraysController(IArrayStorageService service)
        {
            _service = service;
        }

        /// <summary>
        /// Agrega un nuevo array de números enteros al almacenamiento en memoria.
        /// POST /api/arrays
        /// Body: { "numbers": [70, 15, 25, 10] }
        /// </summary>
        [HttpPost]
        public IActionResult Add([FromBody] AddArrayRequest request)
        {
            if (request?.Numbers is null || request.Numbers.Count == 0)
            {
                return BadRequest(new { Message = "Debe enviar un array de números enteros no vacío en 'numbers'." });
            }

            int id = _service.AddArray(request.Numbers);

            return Ok(new
            {
                Id = id,
                Numbers = request.Numbers
            });
        }

        /// <summary>
        /// Lista todos los arrays guardados.
        /// GET /api/arrays
        /// </summary>
        [HttpGet]
        public IActionResult GetAll()
        {
            var arrays = _service.GetArrays()
                .Select((numbers, id) => new { Id = id, Numbers = numbers });

            return Ok(arrays);
        }
    }
}
