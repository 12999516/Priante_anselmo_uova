using System;
using System.Collections.Generic;
using System.Text;

namespace es
{
    internal class Cuovo
    {
        string colore1;
        string colore2;
        bool rimands;

        public Cuovo(string colore1, string colore2)
        {
            this.colore1 = colore1;
            this.colore2 = colore2;
            rimands = false;
        }

        public void gay()
        {
            rimands = !rimands;
        }

        public string dimmicolore1()
        {
            return colore1;
        }

        public string dimmicolore2()
        {
            return colore2;
        }

        public bool hasbeenreturned()
        {
            return rimands;
        }
    }
}
