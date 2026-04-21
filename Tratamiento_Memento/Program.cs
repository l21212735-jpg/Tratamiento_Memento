namespace Tratamiento_Memento
{
    public class Program
    {
        static void Main(string[] args)
        {
            // Objeto que representa el tratamiento actual
            TratamientoMedico tratamientoActual = new TratamientoMedico();

            // Objeto que guarda el historial de mementos
            HistorialTratamiento historial = new HistorialTratamiento();

            // Variable para controlar el ciclo del menú
            bool salir = false;

            // Ciclo principal del programa
            while (!salir)
            {
                Console.WriteLine("========================================");
                Console.WriteLine(" SISTEMA DE RECETA Y TRATAMIENTO MÉDICO ");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Capturar/editar receta médica");
                Console.WriteLine("2. Guardar tratamiento actual");
                Console.WriteLine("3. Ver tratamiento actual");
                Console.WriteLine("4. Ver historial de tratamientos");
                Console.WriteLine("5. Ver detalle de un tratamiento guardado");
                Console.WriteLine("6. Restaurar un tratamiento guardado");
                Console.WriteLine("7. Salir");
                Console.Write("Selecciona una opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        CapturarTratamiento(tratamientoActual);
                        Console.WriteLine("Presione Enter para continuar");
                        Console.ReadLine();
                        Console.Clear();
                        break;

                    case "2":
                        GuardarTratamiento(tratamientoActual, historial);
                        Console.WriteLine("Presione Enter para continuar");
                        Console.ReadLine();
                        Console.Clear();
                        break;

                    case "3":
                        tratamientoActual.MostrarEstadoActual();
                        Console.WriteLine("Presione Enter para continuar");
                        Console.ReadLine();
                        Console.Clear();
                        break;

                    case "4":
                        historial.MostrarHistorial();
                        Console.WriteLine("Presione Enter para continuar");
                        Console.ReadLine();
                        Console.Clear();
                        break;

                    case "5":
                        VerDetalleTratamiento(historial);
                        Console.WriteLine("Presione Enter para continuar");
                        Console.ReadLine();
                        Console.Clear();
                        break;

                    case "6":
                        RestaurarTratamiento(tratamientoActual, historial);
                        Console.WriteLine("Presione Enter para continuar");
                        Console.ReadLine();
                        Console.Clear();
                        break;

                    case "7":
                        salir = true;
                        Console.WriteLine("Programa finalizado.");
                        break;

                    default:
                        Console.WriteLine("Opción no válida.\n");
                        break;
                }
            }
        }

        // ------------------------------------------------------------
        // Método para capturar los datos del tratamiento actual.
        // ------------------------------------------------------------
        static void CapturarTratamiento(TratamientoMedico tratamiento)
        {
            Console.WriteLine("\n--- CAPTURA DE RECETA MÉDICA ---");

            Console.Write("Nombre del paciente: ");
            tratamiento.Paciente = Console.ReadLine();

            Console.Write("Medicamento prescrito: ");
            tratamiento.MedicamentoPrescrito = Console.ReadLine();

            Console.Write("Horario (ejemplo: Cada 8 horas): ");
            tratamiento.Horario = Console.ReadLine();

            Console.Write("Tiempo del tratamiento (ejemplo: 5 días): ");
            tratamiento.TiempoTratamiento = Console.ReadLine();

            Console.Write("Dosis (ejemplo: 500 mg): ");
            tratamiento.Dosis = Console.ReadLine();

            Console.Write("Vía de administración (ejemplo: Oral, Intravenosa): ");
            tratamiento.ViaAdministracion = Console.ReadLine();

            Console.Write("Médico tratante: ");
            tratamiento.MedicoTratante = Console.ReadLine();

            Console.Write("Escribe la receta médica: ");
            tratamiento.RecetaMedica = Console.ReadLine();

            // Limpiar la lista actual antes de volver a capturarla
            tratamiento.ListaMedicamentos.Clear();

            Console.Write("¿Cuántos medicamentos deseas agregar a la lista?: ");
            string entradaCantidad = Console.ReadLine();

            int cantidadMedicamentos;
            if (int.TryParse(entradaCantidad, out cantidadMedicamentos) && cantidadMedicamentos > 0)
            {
                for (int i = 0; i < cantidadMedicamentos; i++)
                {
                    Console.Write($"Medicamento #{i + 1}: ");
                    string medicamento = Console.ReadLine();

                    if (!string.IsNullOrWhiteSpace(medicamento))
                    {
                        tratamiento.ListaMedicamentos.Add(medicamento);
                    }
                }
            }

            Console.WriteLine("Receta médica capturada correctamente.\n");
        }

        // ------------------------------------------------------------
        // Método para guardar el tratamiento actual en el historial.
        // ------------------------------------------------------------
        static void GuardarTratamiento(TratamientoMedico tratamiento, HistorialTratamiento historial)
        {
            // Validar que exista al menos un paciente o un medicamento antes de guardar
            if (string.IsNullOrWhiteSpace(tratamiento.Paciente) &&
                string.IsNullOrWhiteSpace(tratamiento.MedicamentoPrescrito))
            {
                Console.WriteLine("No hay información suficiente para guardar un tratamiento.\n");
                return;
            }

            Console.Write("Escribe una descripción para este tratamiento guardado: ");
            string descripcion = Console.ReadLine();

            // Si el usuario no escribe descripción, se usa una automática
            if (string.IsNullOrWhiteSpace(descripcion))
            {
                descripcion = $"Tratamiento #{historial.CantidadMementos() + 1}";
            }

            // Guardar el memento dentro del historial
            historial.AgregarMemento(tratamiento.CrearMemento(descripcion));

            Console.WriteLine("Tratamiento guardado correctamente en el historial.\n");
        }

        // ------------------------------------------------------------
        // Método para ver el detalle de un tratamiento guardado.
        // ------------------------------------------------------------
        static void VerDetalleTratamiento(HistorialTratamiento historial)
        {
            if (historial.CantidadMementos() == 0)
            {
                Console.WriteLine("No hay tratamientos guardados.\n");
                return;
            }

            historial.MostrarHistorial();

            Console.Write("Ingresa el número del tratamiento que deseas ver: ");
            string entrada = Console.ReadLine();

            int numero;
            if (int.TryParse(entrada, out numero))
            {
                historial.MostrarDetalleMemento(numero - 1);
                Console.WriteLine();
            }
            else
            {
                Console.WriteLine("Número no válido.\n");
            }
        }

        // ------------------------------------------------------------
        // Método para restaurar el tratamiento actual desde historial.
        // ------------------------------------------------------------
        static void RestaurarTratamiento(TratamientoMedico tratamiento, HistorialTratamiento historial)
        {
            if (historial.CantidadMementos() == 0)
            {
                Console.WriteLine("No hay tratamientos guardados para restaurar.\n");
                return;
            }

            historial.MostrarHistorial();

            Console.Write("Ingresa el número del tratamiento que deseas restaurar: ");
            string entrada = Console.ReadLine();

            int numero;
            if (int.TryParse(entrada, out numero))
            {
                int indice = numero - 1;

                try
                {
                    TratamientoMemento memento = historial.ObtenerMemento(indice);
                    tratamiento.RestaurarMemento(memento);
                    Console.WriteLine("Tratamiento restaurado correctamente.\n");
                    tratamiento.MostrarEstadoActual();
                }
                catch (IndexOutOfRangeException ex)
                {
                    Console.WriteLine($"{ex.Message}\n");
                }
            }
            else
            {
                Console.WriteLine("Número no válido.\n");
            }
        }
    }
}
