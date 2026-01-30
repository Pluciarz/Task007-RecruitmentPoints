using System;
using System.Collections.Generic;
using System.Linq;

namespace Punkty_rekrutacyjne
{
    internal class Uczen
    {
        public string Nazwisko { get; set; }
        public string Imie { get; set; }
        public int Osiagniecia { get; set; }
        public int Zachowanie { get; set; }
        public Dictionary<string, int> Przedmioty { get; set; } = new();
        public Dictionary<string, int> Egzaminy { get; set; } = new();

        internal Uczen()
        {
            this.Nazwisko = "";
            this.Imie = "";
            this.Osiagniecia = 0;
            this.Zachowanie = 0;
            this.Przedmioty["JP"] = 0;
            this.Przedmioty["Mat"] = 0;
            this.Przedmioty["Biol"] = 0;
            this.Przedmioty["Geog"] = 0;
            this.Egzaminy["GHP"] = 0;
            this.Egzaminy["GHH"] = 0;
            this.Egzaminy["GMM"] = 0;
            this.Egzaminy["GMP"] = 0;
            this.Egzaminy["GJP"] = 0;
        }

        internal double ObliczPunktyZaEgzamin()
        {
            return (Egzaminy["GHP"] + Egzaminy["GHH"] + Egzaminy["GMM"] + Egzaminy["GMP"] + Egzaminy["GJP"]) / 10.0;
        }

        internal double ObliczPunktyZaSwiadectwoIOsiagniecia()
        {
            int[] wagi = new int[] { 0, 4, 6, 8, 10 };
            int[] oceny = new int[] { Przedmioty["JP"], Przedmioty["Mat"], Przedmioty["Biol"], Przedmioty["Geog"] };
            int swiadectwo = 0;
            foreach (int ocena in oceny)
            {
                switch (ocena)
                {
                    case 2: swiadectwo += wagi[0]; break;
                    case 3: swiadectwo += wagi[1]; break;
                    case 4: swiadectwo += wagi[2]; break;
                    case 5: swiadectwo += wagi[3]; break;
                    case 6: swiadectwo += wagi[4]; break;
                }
            }
            int dodatkowe = (Zachowanie == 6) ? 2 : 0;
            return swiadectwo + Osiagniecia + dodatkowe;
        }

        internal double ObliczPunkty()
        {
            return ObliczPunktyZaEgzamin() + ObliczPunktyZaSwiadectwoIOsiagniecia();
        }
    }
}
