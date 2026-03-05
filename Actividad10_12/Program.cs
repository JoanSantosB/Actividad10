using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Actividad10_12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<int, string> productos = new Dictionary<int, string>();
            int opcion = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("1. Agregue productos");
                Console.WriteLine("2. Desplegar Códigos y nombres");
                Console.WriteLine("3. Salir");
                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 1:
                        Console.Write("Ingrese el Id: ");
                        int codigo = int.Parse(Console.ReadLine());
                        if (productos.ContainsKey(codigo))
                        {
                            Console.WriteLine("Registre otro código");
                        }
                        else
                        {
                            Console.Write("Ingrese el nombre del producto: ");
                            string name = Console.ReadLine().ToUpper();
                            productos.Add(codigo, name);
                        }
                        break;
                    case 2:
                        if (productos.Count > 0)
                        {
                            Console.WriteLine("\tProductos registrados");
                            foreach (var item in productos)
                            {
                                Console.WriteLine($"{item.Key}---{item.Value}");
                            }
                        }
                        else
                        {
                            Console.WriteLine("No hay productos registrados");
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
