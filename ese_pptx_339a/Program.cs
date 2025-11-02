namespace ese_pptx_339a
{
    internal partial class Program
    {
        static void Main(string[] args)
        {
            /*un mese ha un nome, numero e un insieme di giorni. 
              ogni giorno è suddiviso in 3 fasi (0-8  8-16  16-24). 
              ogni fascia ci può essere: sole nuvole pioggia o neve. 
              stampare quali giorni sono stati interemente soleggiati.
              dato un mese, indicare il numero di giorni che è stato nuvoloso in una qualunque fascia
*/

            Mese mese = new Mese();
            mese.Nome = "Gennaio";
            mese.Numero = 1;

            Random rnd = new Random();

            
            for (int i = 1; i <= 10; i++)
            {
                Giorno giorno = new Giorno();
                giorno.Numero = i;


                for (int j = 0; j < 3; j++)
                {
                    giorno.Fasce[j] = (Meteo)rnd.Next(0, 4); //random delle fasce
                }

                mese.Giorni.Add(giorno);
            }


            Console.WriteLine($"--- Meteo del mese di {mese.Nome} ---");
            foreach (Giorno giorno in mese.Giorni)
            {
                Console.Write($"Giorno {giorno.Numero}: ");
                for (int i = 0; i < giorno.Fasce.Length; i++)
                {
                    Console.Write($"{giorno.Fasce[i]} ");
                }
                Console.WriteLine();
            }


            Console.WriteLine("\nGiorni interamente soleggiati:");
            foreach (Giorno giorno in mese.Giorni)
            {
                if (giorno.èSoleggiato())
                    Console.WriteLine($"  Giorno {giorno.Numero}");
            }

          
            int giorniNuvolosi = 0;
            foreach (Giorno giorno in mese.Giorni)
            {
                if (giorno.èNuvoloso())
                    giorniNuvolosi++;
            }

            Console.WriteLine($"\nNumero di giorni con almeno una fascia nuvolosa: {giorniNuvolosi}");

            
        }
    }
}
