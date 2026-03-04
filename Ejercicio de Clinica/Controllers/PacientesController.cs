using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Ejercicio_de_Clinica.Entities;
using Ejercicio_de_Clinica.Features.Pacientes;

namespace Ejercicio_de_Clinica.Controllers
{
    [Route("api/Pacientes")]
    [ApiController]
    public class PacientesController : ControllerBase
    {
        private readonly PacientesAppService pacientesAppService;
        public PacientesController(PacientesAppService pacientesAppService)
        {
            this.pacientesAppService = pacientesAppService;
        }

        [HttpGet]
        [Route("Pacientes")]
        public IActionResult ObtenerPacientes()
        {
            List<Paciente> pacientes = pacientesAppService.ObtenerPacientes();
            return Ok(pacientes);
        }

        [HttpPost]
        [Route("AgregarPaciente")]
        public IActionResult GuadarPaciente([FromBody] Paciente paciente)
        {
            pacientesAppService.GuadarPaciente(paciente);
            return Ok("Paciente agregado sin ningún problema.");
        }

        [HttpPut]
        [Route("ActualizarPaciente")]
        public IActionResult ActualizarPaciente([FromBody] Paciente paciente)
        {
            pacientesAppService.ActualizarPaciente(paciente);
            return Ok("Paciente renombrado exitosamente");
        }

        [HttpDelete]
        [Route("EliminarPaciente/{id}")]
        public IActionResult EliminarPaciente([FromRoute] int id)
        {
            pacientesAppService.EliminarPaciente(id);
            return Ok("Paciente eliminado exitosamente");
        }
    }
}
