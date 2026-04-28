using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsCasaEditrice
{
    public class CasaEditrice
    {
        public List<Rivista> Riviste = new List<Rivista>();
        public List<Abbonato> Abbonati = new List<Abbonato>();
        public List<Abbonamento> Abbonamenti = new List<Abbonamento>();
        public List<Istituto> Istituti = new List<Istituto>();
        public List<Ordine> Ordini = new List<Ordine>();

        public void AbbonateSpagna()
        {
            for (int i = 0; i < Abbonati.Count; i++)
            {
                Abbonato a = Abbonati[i];
                if (a.Genere == "F" && a.Nazione == "Spagna")
                {
                    Console.WriteLine(a.Nome + " " + a.Cognome + " - " + a.Telefono);
                }
            }
        }

        public void AbbonamentiGiugno2009()
        {
            for (int i = 0; i < Abbonamenti.Count; i++)
            {
                Abbonamento a = Abbonamenti[i];

                if (a.DataInizio.Month == 6 && a.DataInizio.Year == 2009)
                {
                    Console.WriteLine(a.DataScadenza + " - " +
                                      a.Abbonato.Nome + " " + a.Abbonato.Cognome +
                                      " - " + a.Abbonato.Email);
                }
            }
        }

        public void IstitutiFrancesi2008()
        {
            for (int i = 0; i < Ordini.Count; i++)
            {
                Ordine o = Ordini[i];

                if (o.DataOrdine.Year == 2008 &&
                    o.Istituto.Nazione == "Francia" &&
                    o.Rivista.Periodicita == Periodicita.Bimestrale &&
                    o.Rivista.AmbitoDisciplinare == "Chimica industriale")
                {
                    Console.WriteLine(o.Istituto.Nome + " - " + o.Istituto.Indirizzo);
                }
            }
        }

        public int TotaleRivistePolitecnico()
        {
            int totale = 0;
            int annoCorrente = DateTime.Now.Year;

            for (int i = 0; i < Ordini.Count; i++)
            {
                Ordine o = Ordini[i];

                if (o.Istituto.Nome == "Politecnico di Torino" &&
                    o.DataOrdine.Year == annoCorrente)
                {
                    totale += o.Quantita;
                }
            }

            return totale;
        }

        public List<Abbonamento> Scadenze(int mese, int anno)
        {
            List<Abbonamento> risultato = new List<Abbonamento>();

            for (int i = 0; i < Abbonamenti.Count; i++)
            {
                Abbonamento a = Abbonamenti[i];

                if (a.DataScadenza.Month == mese &&
                    a.DataScadenza.Year == anno)
                {
                    risultato.Add(a);
                }
            }

            return risultato;
        }

        public bool EStatoRinnovato(Abbonamento abb)
        {
            for (int i = 0; i < Abbonamenti.Count; i++)
            {
                Abbonamento a = Abbonamenti[i];

                if (a.Abbonato == abb.Abbonato &&
                    a.Rivista == abb.Rivista &&
                    a.DataInizio > abb.DataScadenza)
                {
                    return true;
                }
            }

            return false;
        }

        public List<Abbonamento> NonRinnovati(int mese, int anno)
        {
            List<Abbonamento> scaduti = Scadenze(mese, anno);
            List<Abbonamento> risultato = new List<Abbonamento>();

            for (int i = 0; i < scaduti.Count; i++)
            {
                if (!EStatoRinnovato(scaduti[i]))
                {
                    risultato.Add(scaduti[i]);
                }
            }

            return risultato;
        }

        public double TotaleOrdini(Istituto istituto, int anno)
        {
            double totale = 0;

            for (int i = 0; i < Ordini.Count; i++)
            {
                Ordine o = Ordini[i];

                if (o.Istituto == istituto &&
                    o.DataOrdine.Year == anno)
                {
                    totale += o.Quantita * o.Rivista.Prezzo;
                }
            }

            return totale;
        }

        public Rivista RivistaPiuCostosa()
        {
            if (Riviste.Count == 0) return null;

            Rivista max = Riviste[0];

            for (int i = 1; i < Riviste.Count; i++)
            {
                if (Riviste[i].Prezzo > max.Prezzo)
                {
                    max = Riviste[i];
                }
            }

            return max;
        }

        public List<Rivista> RivistePerAnnoEAmbito(int anno, string ambito)
        {
            List<Rivista> risultato = new List<Rivista>();

            for (int i = 0; i < Riviste.Count; i++)
            {
                Rivista r = Riviste[i];

                if (r.AnnoPubblicazione == anno &&
                    r.AmbitoDisciplinare == ambito)
                {
                    risultato.Add(r);
                }
            }

            return risultato;
        }
    }
}