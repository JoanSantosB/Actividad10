using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization.Formatters;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Actividad10_19
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<int, double> notas = new Dictionary<int, double>();
            int opcion = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("1. Agregue notas");
                Console.WriteLine("2. Modificar notas");
                Console.WriteLine("3. Mostrar notas");
                Console.WriteLine("4. Salir");
                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 1:
                        Console.Write("Ingrese el carnet: ");
                        int carnet = int.Parse(Console.ReadLine());
                        if (notas.ContainsKey(carnet))
                        {
                            Console.WriteLine($"Este carnet {carnet} ya existe, ingrese otro carnet");
                        }
                        else
                        {
                            Console.Write("Ingrese una nota: ");
                            double nota = double.Parse(Console.ReadLine());
                            if (nota >= 0 && nota <= 100)
                            {
                                notas.Add(carnet, nota);
                            }
                            else
                            {
                                Console.WriteLine("No se puede registrar esta nota, de estar entre 0 y 100");
                            }
                        }
                        break;
                    case 2:
                        if (notas.Count > 0)
                        {
                            Console.WriteLine("\tModifique la nota");
                            Console.Write("Ingrese el carnet: ");
                            carnet = int.Parse(Console.ReadLine());
                            if (notas.ContainsKey(carnet))
                            {
                                Console.Write("Ingrese la nueva nota: ");
                                double nuevaNota = double.Parse(Console.ReadLine());
                                if (nuevaNota >= 0 && nuevaNota <= 100)
                                {
                                    notas[carnet] = nuevaNota;
                                }
                                else
                                {
                                    Console.WriteLine("No se puede registrar esta nota, de estar entre 0 y 100");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Este carnet no existe");
                            }
                        }
                        else
                        {
                            Console.WriteLine("No hay notas registradas");
                        }
                        break;
                    case 3:
                        if(notas.Count > 0)
                        {
                            Console.WriteLine("\tNotas registradas");
                            foreach(var item in notas)
                            {
                                Console.WriteLine(item.Value);
                            }
                        }
                        else
                        {
                            Console.WriteLine("No hay notas registradas");
                        }
                    break;
                    case 4:
                        Console.WriteLine("Gracias por utilizar este programa");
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
