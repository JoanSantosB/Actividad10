using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Actividad10_2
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
                Console.WriteLine("1. Ingrese 3 productos");
                Console.WriteLine("2. Ver los productos registrados");
                Console.WriteLine("3. Salir");
                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 1:
                        if (productos.Count == 3)
                        {
                            Console.WriteLine("Ya registro 3 estudiantes, no puede exceder de estor 3");
                        }
                        else
                        {
                            for (int i = 0; i < 3; i++)
                            {
                                Console.Write($"Ingrese el código {i + 1}: ");
                                int codigo = int.Parse(Console.ReadLine());
                                if (productos.ContainsKey(codigo))
                                {
                                    Console.WriteLine("Ingrese un nuevo código");
                                    i--;
                                }
                                else
                                {
                                    Console.Write("Ingrese la marca del producto: ");
                                    string marca = Console.ReadLine().ToUpper();
                                    productos.Add(codigo, marca);
                                }
                            }
                        }
                        break;
                    case 2:
                        if (productos.Count > 0)
                        {
                            foreach(var i in productos)
                            {
                                Console.WriteLine($"Codigo: {i.Key}---Marca: {i.Value}");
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
