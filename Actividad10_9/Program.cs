using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Actividad10_9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, double> estudiantes = new Dictionary<string, double>();
            int opcion = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("1. Ingrese estudiantes y sus notas");
                Console.WriteLine("2. Busqueda de estudiante por nombre");
                Console.WriteLine("3. Salir");
                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 1:
                        Console.Write("Ingrese el nombre: ");
                        string nombre = Console.ReadLine().ToUpper();
                        if (estudiantes.ContainsKey(nombre))
                        {
                            Console.WriteLine("Este nombre ya existe vuelva a intentarlo");
                        }
                        else
                        {
                            Console.Write($"Ingrese la nota de {nombre}: ");
                            double nota = double.Parse(Console.ReadLine());
                            if (nota >= 0 && nota <= 100)
                            {
                                estudiantes.Add(nombre, nota);
                            }
                            else
                            {
                                Console.WriteLine("Debe ingresar una nota entre 0-100");
                            }
                        }
                        break;
                    case 2:
                        if (estudiantes.Count > 0)
                        {
                            Console.Write("Ingrese el nombre del estudiante: ");
                            string buscar = Console.ReadLine().ToUpper();
                            if (estudiantes.ContainsKey(buscar))
                            {
                                Console.WriteLine($"El/La estudiente {buscar}---tiene una nota de: {estudiantes[buscar]}");
                            }
                            else
                            {
                                Console.WriteLine($"El estudiente {buscar} no esta registrado");
                            }
                        }
                        else
                        {
                            Console.WriteLine("No hay estudiantes registrados");
                        }
                        break;
                    case 3:
                        Console.WriteLine("Gracias por utilizar el programa");
                        break;
                    default:
                        Console.WriteLine("Esta opción no existe");
                        break;
                }
                Console.ReadKey();
            } while (opcion != 3);
        }
    }
}
