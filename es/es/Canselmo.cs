using es;
using static System.Console;

namespace es
{
    internal class Canselmo
    {
        Cqueue<Cuovo> codandata;
        Cqueue<Cuovo> codaritorno;
        Cqueue<Cuovo> codaprato;
        SemaphoreSlim? sem;
        string? lstcl1;
        string? lstcl2;
        
        public Canselmo()
        {
            codandata = new Cqueue<Cuovo>();
            codaritorno = new Cqueue<Cuovo>();
            lstcl1 = null;
            lstcl2 = null;
            sem = new SemaphoreSlim(1, 1);
            codaprato = new Cqueue<Cuovo>();
        }

        public Canselmo(Cqueue<Cuovo> codandata, Cqueue<Cuovo> codaritorno, SemaphoreSlim sem)
        {
            this.codandata = codandata;
            this.codaritorno = codaritorno;
            lstcl1 = null;
            lstcl2 = null;
            this.sem = sem;
            codaprato = new Cqueue<Cuovo>();
        }

        public async Task lavora()
        {
            int nascoste = 0;
            await Task.Delay(1000);
            while (nascoste < 10)
            {
                await sem.WaitAsync();

                if (!codandata.isempty())
                {
                    Cuovo uovodaimballare = codandata.dequeue();
                    sem.Release();

                    if (lstcl1 == null || lstcl2 == null)
                    {
                        WriteLine($"L'uovo con colori {uovodaimballare.dimmicolore1()} e {uovodaimballare.dimmicolore2()} viene nascosto nel prato (Primo uovo)");
                        lstcl1 = uovodaimballare.dimmicolore1();
                        lstcl2 = uovodaimballare.dimmicolore2();
                        codaprato.enqueue(uovodaimballare);
                        nascoste++;
                    }
                    else if (lstcl1 == uovodaimballare.dimmicolore1() || lstcl2 == uovodaimballare.dimmicolore2() || 
                             lstcl1 == uovodaimballare.dimmicolore2() || lstcl2 == uovodaimballare.dimmicolore1())
                    {
                        WriteLine($"L'uovo con colori {uovodaimballare.dimmicolore1()} e {uovodaimballare.dimmicolore2()} viene nascosto nel prato (Match con {lstcl1}/{lstcl2})");
                        lstcl1 = uovodaimballare.dimmicolore1();
                        lstcl2 = uovodaimballare.dimmicolore2();
                        codaprato.enqueue(uovodaimballare);
                        nascoste++;
                    }
                    else
                    {
                        WriteLine($"L'uovo con colori {uovodaimballare.dimmicolore1()} e {uovodaimballare.dimmicolore2()} non rispetta le regole e viene rimandato alla fabbrica");
                        await sem.WaitAsync();
                        codaritorno.enqueue(uovodaimballare);
                        sem.Release();
                    }
                }
                else
                {
                    sem.Release();
                    await Task.Delay(100);
                }
            }
            WriteLine("\nAnselmo ha finito di nascondere 10 uova!");
        }
    }
}
