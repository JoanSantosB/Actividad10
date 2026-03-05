using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Actividad10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<int,string> estudiantes=new Dictionary<int,string>();
            int opcion = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("1. Ingrese 3 estudiantes");
                Console.WriteLine("2. Busqueda de estudiante");
                Console.WriteLine("3. Salir");
                Console.Write("Seleccione una opción: ");
                opcion=int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 1:
                        if (estudiantes.Count == 3)
                        {
                            Console.WriteLine("Ya registro 3 estudiantes, no puede exceder de estor 3");
                        }
                        else
                        {
                            for (int i = 0; i < 3; i++)
                            {
                                Console.Write($"Ingrese el Id {i + 1}: ");
                                int id = int.Parse(Console.ReadLine());
                                if (estudiantes.ContainsKey(id))
                                {
                                    Console.WriteLine("Ingrese un nuevo ID");
                                    i--;
                                }
                                else
                                {
                                    Console.Write("Ingrese el nombre: ");
                                    string name = Console.ReadLine().ToUpper();
                                    estudiantes.Add(id, name);
                                }
                            }
                        }
                    break;
                    case 2:
                        if(estudiantes.Count > 0)
                        {
                            Console.Write("Ingrese el Id del estudiante: ");
                            int buscar = int.Parse(Console.ReadLine());
                            if (estudiantes.ContainsKey(buscar))
                            {
                                Console.WriteLine($"Estudiente con el Id: {buscar} es: {estudiantes[buscar]}");
                            }
                            else
                            {
                                Console.WriteLine("El Id no existe");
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
