namespace ese_pptx_339a
{
    internal partial class Program
    {
        class Giorno
        {
        public int Numero { get; set; }
        public Meteo[] Fasce { get; set; } = new Meteo[3];

        public bool èSoleggiato()
        {
            foreach (Meteo f in Fasce)
            {
                if (f != Meteo.Sole)
                {
                    return false;
                }
            }
                return true;
            }

        public bool èNuvoloso()
        {
            foreach (Meteo f in Fasce)
            {
                if (f == Meteo.Nuvole)
                {
                    return true;
                }
            }
            return false;
        }

    }
    }
}
