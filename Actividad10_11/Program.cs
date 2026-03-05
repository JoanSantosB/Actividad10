using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Actividad10_11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<int, string> estudiantes = new Dictionary<int, string>();
            int opcion = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("1. Agregue 5 estudiantes");
                Console.WriteLine("2. Desplegar el diccionario");
                Console.WriteLine("3. Salir");
                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 1:
                        if (estudiantes.Count == 5)
                        {
                            Console.WriteLine("Ya registro 5 estudiantes, no puede exceder de estor 3");
                        }
                        else
                        {
                            for (int i = 0; i < 5; i++)
                            {
                                Console.Write($"Ingrese el Id {i + 1}: ");
                                int id = int.Parse(Console.ReadLine());
                                if (estudiantes.ContainsKey(id))
                                {
                                    Console.WriteLine("Registre otro Id");
                                    i--;
                                }
                                else
                                {
                                    Console.Write("Ingrese el nombre del estudiante: ");
                                    string name = Console.ReadLine().ToUpper();
                                    estudiantes.Add(id, name);
                                }
                            }
                        }
                        break;
                    case 2:
                        if (estudiantes.Count > 0)
                        {
                            foreach(var item in estudiantes)
                            {
                                Console.WriteLine($"{item.Key}---{item.Value}");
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
