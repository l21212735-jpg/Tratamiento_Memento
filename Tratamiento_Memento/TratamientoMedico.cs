using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tratamiento_Memento
{
    public class TratamientoMedico
    {
        // Propiedad para guardar el nombre del paciente
        public string Paciente { get; set; }

        // Propiedad para guardar el medicamento principal recetado
        public string MedicamentoPrescrito { get; set; }

        // Propiedad para guardar el horario del tratamiento
        public string Horario { get; set; }

        // Propiedad para guardar la duración del tratamiento
        public string TiempoTratamiento { get; set; }

        // Propiedad para guardar la dosis
        public string Dosis { get; set; }

        // Propiedad para guardar la vía de administración
        public string ViaAdministracion { get; set; }

        // Propiedad para guardar el nombre del médico tratante
        public string MedicoTratante { get; set; }

        // Propiedad para guardar la receta médica escrita
        public string RecetaMedica { get; set; }

        // Propiedad para guardar una lista de medicamentos relacionados
        public List<string> ListaMedicamentos { get; set; }

        // Constructor para inicializar el tratamiento vacío
        public TratamientoMedico()
        {
            Paciente = "";
            MedicamentoPrescrito = "";
            Horario = "";
            TiempoTratamiento = "";
            Dosis = "";
            ViaAdministracion = "";
            MedicoTratante = "";
            RecetaMedica = "";
            ListaMedicamentos = new List<string>();
        }

        // ------------------------------------------------------------
        // Método para crear un memento con el estado actual.
        // ------------------------------------------------------------
        public TratamientoMemento CrearMemento(string descripcion)
        {
            return new TratamientoMemento(
                Paciente,
                MedicamentoPrescrito,
                Horario,
                TiempoTratamiento,
                Dosis,
                ViaAdministracion,
                MedicoTratante,
                RecetaMedica,
                new List<string>(ListaMedicamentos),
                descripcion,
                DateTime.Now
            );
        }

        // ------------------------------------------------------------
        // Método para restaurar el tratamiento desde un memento.
        // ------------------------------------------------------------
        public void RestaurarMemento(TratamientoMemento memento)
        {
            Paciente = memento.Paciente;
            MedicamentoPrescrito = memento.MedicamentoPrescrito;
            Horario = memento.Horario;
            TiempoTratamiento = memento.TiempoTratamiento;
            Dosis = memento.Dosis;
            ViaAdministracion = memento.ViaAdministracion;
            MedicoTratante = memento.MedicoTratante;
            RecetaMedica = memento.RecetaMedica;
            ListaMedicamentos = new List<string>(memento.ListaMedicamentos);
        }

        // ------------------------------------------------------------
        // Método para mostrar en pantalla el tratamiento actual.
        // ------------------------------------------------------------
        public void MostrarEstadoActual()
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine("      TRATAMIENTO MÉDICO ACTUAL");
            Console.WriteLine("========================================");
            Console.WriteLine($"Paciente: {Paciente}");
            Console.WriteLine($"Medicamento prescrito: {MedicamentoPrescrito}");
            Console.WriteLine($"Horario: {Horario}");
            Console.WriteLine($"Tiempo del tratamiento: {TiempoTratamiento}");
            Console.WriteLine($"Dosis: {Dosis}");
            Console.WriteLine($"Vía de administración: {ViaAdministracion}");
            Console.WriteLine($"Médico tratante: {MedicoTratante}");
            Console.WriteLine($"Receta médica: {RecetaMedica}");

            // Mostrar la lista de medicamentos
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

            Console.WriteLine("========================================\n");
        }
    }
}