using Ejercicio_de_Clinica.Entities;

namespace Ejercicio_de_Clinica.Features.Pacientes
{
    public class PacientesAppService
    {
        private List<Paciente> pacientes = new List<Paciente>();
        private PacienteDomainService domain;
        public PacientesAppService()
        {
            Paciente paciente1 = new Paciente();
            paciente1.Id = 1;
            paciente1.Nombre = "Eladio Carrion";
            paciente1.NumeroIdentidad = "0105-2005-00236";
            paciente1.FechaNacimiento = new DateTime(2005, 11, 2);
            paciente1.Telefono = "98114558";
            pacientes.Add(paciente1);


            Paciente paciente2 = new Paciente();
            paciente2.Id = 2;
            paciente2.Nombre = "Lucas Vasquez";
            paciente2.NumeroIdentidad = "0319-1973-00011";
            paciente2.FechaNacimiento = new DateTime(1973, 1, 14);
            paciente2.Telefono = "32194334";
            pacientes.Add(paciente2);


            Paciente paciente3 = new Paciente();
            paciente3.Id = 3;
            paciente3.Nombre = "Desiré Doue";
            paciente3.NumeroIdentidad = "0501-1977-00029";
            paciente3.FechaNacimiento = new DateTime(1977, 2, 13);
            paciente3.Telefono = "97847818";
            pacientes.Add(paciente3);

            domain = new PacienteDomainService();
        }

        public List<Paciente> ObtenerPacientes()
        {
            return pacientes;
        }

        public void GuadarPaciente(Paciente paciente)
        {
            if (domain.GuardarPaciente(paciente))
            {
                return;
            }
            pacientes.Add(paciente);
        }

        public void ActualizarPaciente(Paciente paciente)
        {
            Paciente? pacienteExistente =
                pacientes.Where(x => x.Id == paciente.Id).FirstOrDefault();

            if (pacienteExistente == null)
            {
                return;
            }
            pacienteExistente.Nombre = paciente.Nombre;
            pacienteExistente.NumeroIdentidad = paciente.NumeroIdentidad;
            pacienteExistente.FechaNacimiento = paciente.FechaNacimiento;
            pacienteExistente.Telefono = paciente.Telefono;
        }

        public void EliminarPaciente(int id)
        {
            pacientes.RemoveAll(x => x.Id == id);
        }
    }
}
