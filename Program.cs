namespace Matrici1
{
    internal class Program
    {
        static int sommaa(int[,]M)
        {
            int somma = 0;
            for (int i = 0; i < M.GetLength(0); i++)
            {

                for (int j = 0; j < M.GetLength(1); j++)
                {
                    somma = somma + M[i, j];
                }
            }
           
            return somma;
        }

        static float media(int[,] M)
        {
            float media = 0;
            float somma = 0;
            for (int i = 0; i < M.GetLength(0); i++)
            {
                for (int j = 0; j < M.GetLength(1); j++)
                {
                    somma = somma + M[i, j];
                }
            }
            media = somma / M.Length;
            return media;
        }

        static int minore (int[,]M)
        {
            int minoree = 0;
            for(int i = 0;i < M.GetLength(0); i++)
            {
                for (int j = 0; j < M.GetLength(1); j++)
                {
                    if( M[i, j] < minoree )
                    {
                        minoree = M[i, j];
                    }
                }
            }
        }

        static void Main(string[] args)
        {
            int[,] M = { { 5, 3, 4 }, { 2, 9, 8 }, { 1, 10, 12 } };
            int stampasomma=sommaa(M);
            Console.WriteLine("La somma è " + stampasomma);
            float stampamedia=media(M);
            Console.WriteLine("La media è " + stampamedia);

           
        }
    }


}
