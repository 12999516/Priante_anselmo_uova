using es;
using static System.Console;

namespace es
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Cqueue<Cuovo> codandata = new Cqueue<Cuovo>();
            Cqueue<Cuovo> codaritorno = new Cqueue<Cuovo>();
            SemaphoreSlim sms = new SemaphoreSlim(1, 1);
            int q = 10;
            Canselmo canselmo = new Canselmo(codandata, codaritorno, sms);
            fabbrica_di_uova fab= new fabbrica_di_uova(q, codandata, codaritorno, sms);
            List<Task> tsk = new List<Task>();
            tsk.Add(canselmo.lavora());
            tsk.Add(fab.produci());

            await Task.WhenAll(tsk);

        }
    }
}
