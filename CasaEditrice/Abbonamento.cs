using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsCasaEditrice
{
    public class Abbonamento
    {
        public Abbonato Abbonato;
        public Rivista Rivista;
        public DateTime DataInizio;
        public DateTime DataScadenza;
        public int DurataAnni; // 1 o 3
    }
}
