using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tratamiento_Memento
{
    public class HistorialTratamiento
    {
        // Lista interna donde se guardan los mementos
        private readonly List<TratamientoMemento> _mementos = new List<TratamientoMemento>();

        // Método para agregar un nuevo memento al historial
        public void AgregarMemento(TratamientoMemento memento)
        {
            _mementos.Add(memento);
        }

        // Método para obtener un memento por posición
        public TratamientoMemento ObtenerMemento(int indice)
        {
            if (indice < 0 || indice >= _mementos.Count)
            {
                throw new IndexOutOfRangeException("El índice seleccionado no existe en el historial.");
            }

            return _mementos[indice];
        }

        // Método para saber cuántos tratamientos guardados existen
        public int CantidadMementos()
        {
            return _mementos.Count;
        }

        // Método para mostrar el historial resumido
        public void MostrarHistorial()
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine("         HISTORIAL DE TRATAMIENTOS");
            Console.WriteLine("========================================");

            if (_mementos.Count == 0)
            {
                Console.WriteLine("No hay tratamientos guardados.");
            }
            else
            {
                for (int i = 0; i < _mementos.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {_mementos[i].Descripcion} - {_mementos[i].FechaGuardado:dd/MM/yyyy HH:mm:ss}");
                }
            }

            Console.WriteLine("========================================\n");
        }

        // Método para mostrar el detalle completo de un memento
        public void MostrarDetalleMemento(int indice)
        {
            if (indice < 0 || indice >= _mementos.Count)
            {
                Console.WriteLine("Ese tratamiento no existe en el historial.");
                return;
            }

            _mementos[indice].MostrarResumen(indice);
        }
    }
}
