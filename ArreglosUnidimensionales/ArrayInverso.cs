namespace ArreglosUnidimensionales
{
    public class ArrayInverso
    {
        public static int[] InvertirArray(int[] array)
        {
            try
            {
                if (array.Length != 6)
                    throw new ArgumentException("El arreglo debe de ser obligatoriamente de 6 parametros");

                var arrayInvertido = new int[array.Length];
                var j = 0;

                for (int i = array.Length - 1; i >= 0; i--)
                {
                    arrayInvertido[j] = array[i];
                    j++;
                }

                return arrayInvertido;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
                return null;
            }
        }
    }
}
