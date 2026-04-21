using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tratamiento_Memento
{
    public class TratamientoMemento
    {
        public string Paciente { get; }
        public string MedicamentoPrescrito { get; }
        public string Horario { get; }
        public string TiempoTratamiento { get; }
        public string Dosis { get; }
        public string ViaAdministracion { get; }
        public string MedicoTratante { get; }
        public string RecetaMedica { get; }
        public List<string> ListaMedicamentos { get; }
        public string Descripcion { get; }
        public DateTime FechaGuardado { get; }

        // Constructor del memento
        public TratamientoMemento(
            string paciente,
            string medicamentoPrescrito,
            string horario,
            string tiempoTratamiento,
            string dosis,
            string viaAdministracion,
            string medicoTratante,
            string recetaMedica,
            List<string> listaMedicamentos,
            string descripcion,
            DateTime fechaGuardado)
        {
            Paciente = paciente;
            MedicamentoPrescrito = medicamentoPrescrito;
            Horario = horario;
            TiempoTratamiento = tiempoTratamiento;
            Dosis = dosis;
            ViaAdministracion = viaAdministracion;
            MedicoTratante = medicoTratante;
            RecetaMedica = recetaMedica;
            ListaMedicamentos = new List<string>(listaMedicamentos);
            Descripcion = descripcion;
            FechaGuardado = fechaGuardado;
        }

        // Método para mostrar el contenido del memento sin restaurarlo
        public void MostrarResumen(int indice)
        {
            Console.WriteLine($"\n--- Tratamiento #{indice + 1} ---");
            Console.WriteLine($"Descripción: {Descripcion}");
            Console.WriteLine($"Fecha: {FechaGuardado:dd/MM/yyyy HH:mm:ss}");
            Console.WriteLine($"Paciente: {Paciente}");
            Console.WriteLine($"Medicamento: {MedicamentoPrescrito}");
            Console.WriteLine($"Horario: {Horario}");
            Console.WriteLine($"Dosis: {Dosis}");
            Console.WriteLine($"Tiempo: {TiempoTratamiento}");
            Console.WriteLine($"Vía: {ViaAdministracion}");
            Console.WriteLine($"Médico: {MedicoTratante}");
            Console.WriteLine($"Receta: {RecetaMedica}");

            if (ListaMedicamentos.Count > 0)
            {
                Console.WriteLine("Lista de medicamentos:");
                for (int i = 0; i < ListaMedicamentos.Count; i++)
                {
                    Console.WriteLine($"  {i + 1}. {ListaMedicamentos[i]}");
                }
            }
            else
            {
                Console.WriteLine("Lista de medicamentos: Sin registros");
            }
        }
    }
}
