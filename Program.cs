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

        static float minore (int[,]M)
        {
            float minoree = 0;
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
            return minoree;
        }

        static float massimo(int[,] M)
        {
            float massimoo=0;
            for(int i=0; i < M.GetLength(0);i++)
            {
                for(int j=0; j < M.GetLength(1);j++)
                {
                    if(M[i, j] > massimoo )
                    {
                        massimoo = M[i, j];
                    }
                }
            }
            return massimoo;
        }
        
        static bool NumeroInterno(int[,] M, int x)
        {
            
            for(int i=0; i< M.GetLength(0);i++)
            {
                for(int j=0; j< M.GetLength(1);j++)
                {
                    if(x== M[i, j])
                    {
                        return true;
                    }
                }

            }

            return false;
            
            
            
        }

        static int[,] MatriceRestituita(int[,] M)
        {
            int[,] M2 = new int[M.GetLength(0), M.GetLength(1)];
            for (int i = 0; i < M.GetLength(0); i++)
            {
                for(int j = 0; j < M.GetLength(1);j++)
                {
                    M[i, j] = M2[i, j];
                }
            }
            return M2;

        static void Main(string[] args)
        {
            int[,] M = { { 5, 3, 4 }, { 2, 9, 8 }, { 1, 10, 12 } };
            int stampasomma=sommaa(M);
            Console.WriteLine("La somma è " + stampasomma);
            float stampamedia=media(M);
            Console.WriteLine("La media è " + stampamedia);
            float stampaminore=minore(M);
            Console.WriteLine("Il minore è " + stampaminore);
            float stampamaggiore=massimo(M);
            Console.WriteLine("Il massimo è " + stampamaggiore);
            Console.WriteLine("Dimmi il numero che vuoi sapere se sta all interno della matrice");
            int x=Convert.ToInt32(Console.ReadLine());

            if(NumeroInterno(M, x)==true)
            {
                Console.WriteLine("Appartiene");
            }
            else
            {
                Console.WriteLine("Non appartiene");
            }


            
            
        }

    }


}
