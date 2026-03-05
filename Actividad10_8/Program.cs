using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Actividad10_8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<int, string> empleados = new Dictionary<int, string>();
            int opcion = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("1. Agregue empleados");
                Console.WriteLine("2. Modificar por Id");
                Console.WriteLine("3. Salir");
                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 1:
                        Console.Write("Ingrese el Id: ");
                        int id = int.Parse(Console.ReadLine());
                        if (empleados.ContainsKey(id))
                        {
                            Console.WriteLine("Ingrese un nuevo código");
                        }
                        else
                        {
                            Console.Write("Ingrese el nombre del empleado/a: ");
                            string name = Console.ReadLine().ToUpper();
                            empleados.Add(id, name);
                        }
                        break;
                    case 2:
                        if (empleados.Count > 0)
                        {
                            Console.Write("Ingrese el Id: ");
                            id= int.Parse(Console.ReadLine());
                            if (empleados.ContainsKey(id))
                            {
                                Console.Write("Ingrese el nuevo nombre: ");
                                string name= Console.ReadLine().ToUpper();
                                empleados[id] = name;
                                Console.WriteLine("Se ha hecho el cambio correctamente");
                            }
                            else
                            {
                                Console.WriteLine("El Id no esta resgistrado");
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
