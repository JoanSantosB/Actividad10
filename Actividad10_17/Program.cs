using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Actividad10_17
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<int,string> productos=new Dictionary<int,string>();
            int opcion = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("1. Agregue productos");
                Console.WriteLine("2. Elimine productos");
                Console.WriteLine("3. Mostrar productos");
                Console.WriteLine("4. Salir");
                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 1:
                        Console.Write("Ingrese el código: ");
                        int codigo=int.Parse(Console.ReadLine());
                        if (productos.ContainsKey(codigo))
                        {
                            Console.WriteLine("Registre otro código");
                        }
                        else
                        {
                            Console.Write("Ingrese el nombre del producto: ");
                            string name=Console.ReadLine();
                            productos.Add(codigo, name);
                        }
                    break;
                    case 2:
                        if (productos.Count > 0)
                        {
                            Console.Write("Ingrese el código ha eliminar: ");
                            codigo = int.Parse(Console.ReadLine());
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
                        if(productos.Count > 0)
                        {
                            foreach(var item in productos)
                            {
                                Console.WriteLine($"Código: {item.Key}--Nombre: {item.Value}");
                            }
                        }
                        else
                        {
                            Console.WriteLine("No hay productos registrados");
                        }
                    break;
                    case 4:
                        Console.WriteLine("Gracias por tulizar este programa");
                    break;
                    default:
                        Console.WriteLine("Error esta opción no existe");
                    break;
                }
                Console.ReadKey();
            } while (opcion != 4);
        }
    }
}
