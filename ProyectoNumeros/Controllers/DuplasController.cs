using Microsoft.AspNetCore.Mvc;
using ProyectoNumeros.Models;
using ProyectoNumeros.Services;

namespace ProyectoNumeros.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DuplasController : ControllerBase
    {
        private readonly IArrayStorageService _service;

        public DuplasController(IArrayStorageService service)
        {
            _service = service;
        }

        /// <summary>
        /// Recibe una dupla de números, ubica a qué array pertenece cada uno,
        /// y devuelve el último número de la secuencia inicial que se repite
        /// en ambos arrays (comparando desde la posición 0).
        /// POST /api/duplas
        /// Body: { "numero1": 2, "numero2": 10 }
        /// </summary>
        [HttpPost]
        public IActionResult FindMatch([FromBody] AddDuplaRequest request)
        {
            if (request is null)
            {
                return BadRequest(new { Message = "Debe enviar 'numero1' y 'numero2' en el cuerpo de la petición." });
            }

            var resultado = _service.ProcessDupla(request.Numero1, request.Numero2);

            if (!resultado.Found)
            {
                return NotFound(new
                {
                    resultado.Message,
                    resultado.Array1,
                    resultado.Array2
                });
            }

            return Ok(new
            {
                Resultado = resultado.Resultado,
                Array1 = resultado.Array1,
                Array2 = resultado.Array2,
                SecuenciaComun = resultado.SecuenciaComun
            });
        }
    }
}
