using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Actividad10_16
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
                Console.WriteLine("1. Agregue id y notas");
                Console.WriteLine("2. Mostrar estudiantes");
                Console.WriteLine("3. Salir");
                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 1:
                        Console.Write("Ingrese el Id: ");
                        int id = int.Parse(Console.ReadLine());
                        if (estudiantes.ContainsKey(id))
                        {
                            Console.WriteLine("Registre otro Id");
                        }
                        else
                        {
                            Console.Write("Ingrese el nombre: ");
                            string name= Console.ReadLine().ToUpper();
                            estudiantes.Add(id, name);
                        }
                        break;
                    case 2:
                        if (estudiantes.Count > 0)
                        {
                            Console.WriteLine("\tEstudiantes registrados");
                            foreach(var item in estudiantes)
                            {
                                Console.WriteLine($"ID: {item.Key} Nombre: {item.Value}");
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
