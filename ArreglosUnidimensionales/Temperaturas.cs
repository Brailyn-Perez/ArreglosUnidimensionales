using System;

namespace ArreglosUnidimensionales
{
    public class Temperaturas
    {
        public void Ejecutar()
        {
            double[] temperaturas = new double[10];
            double suma = 0;
            double max;
            double min;
            int diasMayor30 = 0;

            Console.WriteLine("Ingrese las temperaturas de los 10 días:\n");

            for (int i = 0; i < temperaturas.Length; i++)
            {
                Console.Write($"Día {i + 1}: ");
                temperaturas[i] = double.Parse(Console.ReadLine());
                suma += temperaturas[i];

                if (temperaturas[i] > 30)
                    diasMayor30++;
            }

            max = temperaturas[0];
            min = temperaturas[0];

            for (int i = 1; i < temperaturas.Length; i++)
            {
                if (temperaturas[i] > max)
                    max = temperaturas[i];

                if (temperaturas[i] < min)
                    min = temperaturas[i];
            }

            double promedio = suma / temperaturas.Length;

            Console.WriteLine("\n--- Resultados ---");
            Console.WriteLine($"Temperatura más alta: {max} °C");
            Console.WriteLine($"Temperatura más baja: {min} °C");
            Console.WriteLine($"Promedio de temperaturas: {promedio} °C");
            Console.WriteLine($"Días por encima de 30°C: {diasMayor30}");
        }
    }
}
