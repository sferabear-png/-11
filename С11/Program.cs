namespace С11
{
    internal class Program
    {
        static void Main(string[] args)
        {
 
        {
            static void Main()
            {
                Random rnd = new Random();
                int[] a = new int[10];
                int sum = 0;

                Console.WriteLine("Массив:");

                for (int i = 0; i < a.Length; i++)
                {
                    a[i] = rnd.Next(-20, 21);
                    Console.Write(a[i] + " ");

                    if (a[i] < 0)
                        sum += a[i];
                }

                Console.WriteLine("\nСумма отрицательных элементов = " + sum);
            }
        }
    }
    }
}
