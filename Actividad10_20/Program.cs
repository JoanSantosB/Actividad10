using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Actividad10_20
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<int,(string Nombre,int Edad,string Carrera)> estudiantes = new Dictionary<int,(string,int,string)>();
            int opcion = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("1. Ingrese 3 estudiantes");
                Console.WriteLine("2. Busqueda de estudiante");
                Console.WriteLine("3. Salir");
                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());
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
                                Console.Write($"Ingrese el carné {i + 1}: ");
                                int carnet = int.Parse(Console.ReadLine());
                                if (estudiantes.ContainsKey(carnet))
                                {
                                    Console.WriteLine($"Este carné {carnet} ya existe, ingrese otro");
                                    i--;
                                }
                                else
                                {
                                    Console.Write("Ingrese el nombre: ");
                                    string name = Console.ReadLine().ToUpper();
                                    Console.Write("Ingrese una edad: ");
                                    int edad=int.Parse(Console.ReadLine());
                                    if (edad > 0&&edad<=50)
                                    {
                                        Console.Write("Ingrese la carrera que estudia: ");
                                        string carrera=Console.ReadLine().ToUpper();
                                        estudiantes.Add(carnet, (name,edad,carrera));
                                    }
                                    else
                                    {
                                        i--;
                                        Console.WriteLine("Esta edad es incorrecta");
                                    }
                                }
                            }
                        }
                        break;
                    case 2:
                        if (estudiantes.Count > 0)
                        {
                            Console.WriteLine("\tEstudiantes Registrados");
                            foreach(var item in estudiantes)
                            {
                                Console.WriteLine($"Carné: {item.Key}-- Nombre: {item.Value.Nombre}-- Edad: {item.Value.Edad}-- Carrera: {item.Value.Carrera}");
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
