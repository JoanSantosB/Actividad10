using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Actividad10_10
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
                Console.WriteLine("2. Eliminar productos");
                Console.WriteLine("3. Salir");
                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 1:
                        Console.Write("Ingrese el código: ");
                        int codigo = int.Parse(Console.ReadLine());
                        if (productos.ContainsKey(codigo))
                        {
                            Console.WriteLine("Ingrese un nuevo código");
                        }
                        else
                        {
                            Console.Write("Ingrese la marca del producto: ");
                            string marca = Console.ReadLine().ToUpper();
                            productos.Add(codigo, marca);
                        }
                        break;
                    case 2:
                        if (productos.Count > 0)
                        {
                            Console.Write("Ingrese el código: ");
                            codigo=int.Parse(Console.ReadLine());
                            if (productos.ContainsKey(codigo))
                            {
                                productos.Remove(codigo);
                                Console.WriteLine("Se ha eliminado este producto");
                            }
                            else
                            {
                                Console.WriteLine("Este código no existe");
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
