using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Actividad10_5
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
                Console.WriteLine("1. Cree un usuario y una contraseña");
                Console.WriteLine("2. Veer contraseña de un usuario en específico");
                Console.WriteLine("3. Salir");
                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 1:
                        Console.Write("Cree el usuario: ");
                        string usuario= Console.ReadLine().ToUpper();
                        if (usuarios.ContainsKey(usuario))
                        {
                            Console.WriteLine("Este usuario ya existe--Cree un usuario distinto a este");
                        }
                        else
                        {
                            Console.Write("Cree la contraseña: ");
                            string password= Console.ReadLine();
                            usuarios.Add(usuario, password);
                        }
                        break;
                    case 2:
                        if (usuarios.Count> 0)
                        {
                            Console.Write("Ingrese el usuario: ");
                            string buscar= Console.ReadLine().ToUpper();
                            if (usuarios.ContainsKey(buscar))
                            {
                                Console.WriteLine($"La contraseña es: {usuarios[buscar]}");
                            }
                            else
                            {
                                Console.WriteLine($"Este usuario no existe");
                            }
                        }
                        else
                        {
                            Console.WriteLine("No hay usuarios registrados");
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
