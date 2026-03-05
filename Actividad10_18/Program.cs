using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Actividad10_18
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, string> usuarios = new Dictionary<string, string>();
            int opcion = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("1. Agregue Usuarios");
                Console.WriteLine("2. Mostrar Usuarios");
                Console.WriteLine("3. Salir");
                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 1:
                        Console.Write("Ingrese su usuario: ");
                        string usuario= Console.ReadLine();
                        if (usuarios.ContainsKey(usuario))
                        {
                            Console.WriteLine($"Este usuario {usuario} ya existe, ingrese o cree otro usuario");
                        }
                        else
                        {
                            Console.Write("Ingrese la contraseña: ");
                            string password = Console.ReadLine();
                            usuarios.Add(usuario, password);
                        }
                        break;
                    case 2:
                        if (usuarios.Count > 0)
                        {
                            foreach(var item in usuarios)
                            {
                                Console.WriteLine($"Usuario: {item.Key}-Contraseña: {item.Key}");
                            }
                        }
                        else
                        {
                            Console.WriteLine("No hay usuarios registrados");
                        }
                        break;
                    case 3:
                        Console.WriteLine("Gracias por utilizar este programa");
                        break;
                    default:
                        Console.WriteLine("Error esta opción no existe");
                        break;
                }
                Console.ReadKey();
            } while (opcion != 3);
        }
    }
}
