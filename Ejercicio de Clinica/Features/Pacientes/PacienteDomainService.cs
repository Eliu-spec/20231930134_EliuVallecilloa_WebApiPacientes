using Ejercicio_de_Clinica.Entities;

namespace Ejercicio_de_Clinica.Features.Pacientes
{
    public class PacienteDomainService
    {
        public PacienteDomainService() { }

        public bool GuardarPaciente(Paciente paciente)
        {
            if (string.IsNullOrWhiteSpace(paciente.Nombre))
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(paciente.NumeroIdentidad) ||
                paciente.NumeroIdentidad.Length != 13)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(paciente.Telefono) ||
                paciente.Telefono.Length < 8)
            {
                return false;
            }
            if (paciente.FechaNacimiento > DateTime.Now)
            {
                return false;
            }

            return true;
        }

    }
}
