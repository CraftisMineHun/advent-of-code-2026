namespace random_feladatok
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] t = new int[2012];
            for (int i = 0; i < 2012; i++)
            {
                int.TryParse(Console.ReadLine(), out t[i]);
            }

            int[] output = new int[1000];

            for (int i = 0; i < 2012; i++)
            {
                output[t[i]]++;
            }

            Console.WriteLine("\n\n\n");
            for (int m = 0; m < 3; m++)
            {
                int maxind = 0;
                int maxert = output[0];
                for (int i = 1; i < 1000; i++)
                {
                    if (output[i] > maxert)
                    {
                        maxind = i;
                        maxert = output[i];
                    }
                }
                Console.WriteLine(maxind);
                output[maxind] = 0;
            }

            Console.WriteLine("\n\n\n");
            for (int m = 0; m < 3; m++)
            {
                int maxind = 100000000;
                int maxert = output[501];
                for (int i = 1; i < 1000; i++)
                {
                    if (output[i] < maxert && output[i] != 0)
                    {
                        maxind = i;
                        maxert = output[i];
                    }
                }
                Console.WriteLine(maxind);
                output[maxind] = 0;
            }
        }
    }
}
