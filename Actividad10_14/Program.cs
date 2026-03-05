using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Actividad10_14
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
                Console.WriteLine("1. Agregue ciudades");
                Console.WriteLine("2. Desplegar claves y valores");
                Console.WriteLine("3. Salir");
                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 1:
                        Console.Write("Ingrese el codigo: ");
                        int codigo = int.Parse(Console.ReadLine());
                        if (ciudades.ContainsKey(codigo))
                        {
                            Console.WriteLine("Registre otro codigo");
                        }
                        else
                        {
                            Console.Write("Ingrese el nombre de la ciudad: ");
                            string ciudad = Console.ReadLine().ToUpper();
                            ciudades.Add(codigo, ciudad);
                        }
                        break;
                    case 2:
                        if (ciudades.Count > 0)
                        {
                            Console.WriteLine("\tCiudades registradas");
                            foreach(var item in ciudades)
                            {
                                Console.Write($"{item.Key} ");
                            }
                            Console.WriteLine();
                            foreach (var item in ciudades)
                            {
                                Console.Write($"{item.Value} ");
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
