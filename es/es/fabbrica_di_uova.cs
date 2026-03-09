using es;
using static System.Console;
using System.Threading;
using System.Threading.Tasks;

namespace es
{
    internal class fabbrica_di_uova
    {
        Cqueue<Cuovo> codandata;
        Cqueue<Cuovo> codaritorno;
        Random rnd;
        string[] colors;
        int qufare;
        SemaphoreSlim sems;

        public fabbrica_di_uova()
        {
            codandata = new Cqueue<Cuovo>();
            codaritorno = new Cqueue<Cuovo>();
            rnd = new Random();
            colors = new string[] { "magenta", "verde", "giallo", "azzurro", "rosa", "arancione", "viola" };
            this.sems = new SemaphoreSlim(0);
        }

        public fabbrica_di_uova(int qufare, Cqueue<Cuovo> codandata, Cqueue<Cuovo> codaritorno, SemaphoreSlim sems)
        {
            this.qufare = qufare;
            this.codandata = codandata;
            this.codaritorno = codaritorno;
            colors = new string[] { "rosso", "verde", "giallo", "blu", "viola", "arancione", "viola" };
            rnd = new Random();
            this.sems = sems;
        }

        private async Task entra()
        {
            await sems.WaitAsync();
        }

        private void repaint(Cuovo uovodaridipingere)
        {
            string color1 = uovodaridipingere.dimmicolore1();
            string color2 = uovodaridipingere.dimmicolore2();
            string nuovocolore1;
            string nuovocolore2;
            bool coloriok;

            do
            {
                nuovocolore1 = colors[rnd.Next(0, colors.Length)];
                nuovocolore2 = colors[rnd.Next(0, colors.Length)];

                if (nuovocolore1 != color1 && nuovocolore1 != color2 && nuovocolore2 != color1 && nuovocolore2 != color2)
                {
                    coloriok = true;
                }
                else
                {
                    coloriok = false;
                }

            } while (!coloriok);

            codandata.enqueue(new Cuovo(nuovocolore1, nuovocolore2));
        }

        public async Task produci()
        {
            colors = new string[] { "Verde", "Magenta", "Azzurro", "Giallo", "Arancione", "Rosa", "Viola" };

            while (true)
            {
                await sems.WaitAsync();

                if (codaritorno.isempty())
                {
                    codandata.enqueue(new Cuovo(colors[rnd.Next(0, 7)], colors[rnd.Next(0, 7)]));
                }
                else
                {
                    repaint(codaritorno.dequeue());
                }

                sems.Release();
                await Task.Delay(50); // Small delay to avoid tight loop
            }
        }
    }
}