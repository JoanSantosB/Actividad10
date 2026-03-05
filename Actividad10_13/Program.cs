using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Actividad10_13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<int, double> estudiantes = new Dictionary<int, double>();
            int opcion = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("1. Agregue id y notas");
                Console.WriteLine("2. Cálculo de promedio");
                Console.WriteLine("3. Salir");
                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 1:
                        Console.Write("Ingrese el Id: ");
                        int id = int.Parse(Console.ReadLine());
                        if (estudiantes.ContainsKey(id))
                        {
                            Console.WriteLine("Registre otro Id");
                        }
                        else
                        {
                            Console.Write("Ingrese la nota: ");
                            double nota=double.Parse(Console.ReadLine());
                            if (nota >= 0 && nota <= 100)
                            {
                                estudiantes.Add(id, nota);
                            }
                            else
                            {
                                Console.WriteLine("La nota es incorrecta, debe ser mayor o igual que 0 y menor o igual que 100");
                            }
                        }
                        break;
                    case 2:
                        if (estudiantes.Count > 0)
                        {
                            double suma=0, promedio=0;
                            foreach (var item in estudiantes)
                            {
                                suma+=item.Value;
                            }
                            promedio = suma / estudiantes.Count;
                            Console.WriteLine($"El promedio es: {promedio}");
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
