using System;

namespace ArreglosUnidimensionales
{
    public class VentasDiarias
    {
        public void Ejecutar()
        {
            decimal[] ventas = new decimal[7];
            decimal total = 0;
            decimal promedio;
            decimal ventaMaxima;
            int diaVentaMaxima = 0;

            Console.WriteLine("Ingrese las ventas de los 7 días:\n");

            for (int i = 0; i < ventas.Length; i++)
            {
                Console.Write($"Día {i + 1}: ");
                ventas[i] = decimal.Parse(Console.ReadLine());
                total += ventas[i];
            }

            promedio = total / ventas.Length;

            ventaMaxima = ventas[0];
            for (int i = 1; i < ventas.Length; i++)
            {
                if (ventas[i] > ventaMaxima)
                {
                    ventaMaxima = ventas[i];
                    diaVentaMaxima = i;
                }
            }

            Console.WriteLine("\n--- Resultados ---");
            Console.WriteLine($"Total vendido en la semana: {total}");
            Console.WriteLine($"Promedio diario: {promedio}");
            Console.WriteLine($"Día con la venta máxima: Día {diaVentaMaxima + 1} ( {ventaMaxima} )");
        }
    }
}
