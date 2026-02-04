using System;

namespace ArreglosUnidimensionales
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("===== MENU PRINCIPAL =====");
                Console.WriteLine("1. Invertir un arreglo");
                Console.WriteLine("2. Ventas diarias (7 días)");
                Console.WriteLine("3. Temperaturas (10 días)");
                Console.WriteLine("0. Salir");
                Console.Write("\nSeleccione una opción: ");

                opcion = int.Parse(Console.ReadLine());

                Console.Clear();

                switch (opcion)
                {
                    case 1:
                        EjecutarArrayInverso();
                        break;

                    case 2:
                        var ventas = new VentasDiarias();
                        ventas.Ejecutar();
                        break;

                    case 3:
                        var temperaturas = new Temperaturas();
                        temperaturas.Ejecutar();
                        break;

                    case 0:
                        Console.WriteLine("Saliendo del programa...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }

                if (opcion != 0)
                {
                    Console.WriteLine("\nPresione una tecla para volver al menú...");
                    Console.ReadKey();
                }

            } while (opcion != 0);
        }

        static void EjecutarArrayInverso()
        {
            var array = new int[] { 1, 2, 3, 4, 5, 6 };

            Console.WriteLine("Arreglo original:");
            Console.WriteLine(string.Join(",", array));

            var arrayInvertido = ArrayInverso.InvertirArray(array);

            Console.WriteLine("\nArreglo invertido:");
            Console.WriteLine(string.Join(",", arrayInvertido));
        }
    }
}
