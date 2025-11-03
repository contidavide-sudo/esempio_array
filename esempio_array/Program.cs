namespace esempio_array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = 6;

            int[] numeri; //dichiarazione
            numeri=new int[n]; //creazione

            int[] numeri2 = new int[6]; //dichiarazione e creazione

            //input utente sul vettore
            for (int i = 0; i < n; i++)
            {
                numeri[i] = Convert.ToInt32(Console.ReadLine());
            }

            for(int i=0; i < n; i++)
            {
                Console.Write("[" + numeri[i] + "]");
            }
        }
    }
}
