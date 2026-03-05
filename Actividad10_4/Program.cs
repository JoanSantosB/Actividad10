using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Actividad10_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<int, string> ciudades = new Dictionary<int, string>();
            int opcion = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("1. Agregue 5 ciudades");
                Console.WriteLine("2. Busqueda de ciudad por clave");
                Console.WriteLine("3. Salir");
                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 1:
                        if (ciudades.Count == 5)
                        {
                            Console.WriteLine("Ya registro 5 estudiantes, no puede exceder de estor 3");
                        }
                        else
                        {
                            for (int i = 0; i < 5; i++)
                            {
                                Console.Write($"Ingrese el codigo {i+1}: ");
                                int codigo=int.Parse(Console.ReadLine());
                                if (ciudades.ContainsKey(codigo))
                                {
                                    Console.WriteLine("Registre otro codigo");
                                    i--;
                                }
                                else
                                {
                                    Console.Write("Ingrese el nombre de la ciudad: ");
                                    string ciudad=Console.ReadLine().ToUpper();
                                    ciudades.Add(codigo, ciudad);
                                }
                            }
                        }
                        break;
                    case 2:
                        if (ciudades.Count > 0)
                        {
                            Console.Write("Ingrese el código de la ciudad: ");
                            int buscar =int.Parse(Console.ReadLine());
                            if (ciudades.ContainsKey(buscar))
                            {
                                Console.WriteLine($"El código: {buscar} pertenece a la ciudad de: {ciudades[buscar]}");
                            }
                            else
                            {
                                Console.WriteLine($"Este código no existe");
                            }
                        }
                        else
                        {
                            Console.WriteLine("No hay ciudades registradas");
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
