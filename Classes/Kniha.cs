using System;

namespace Katalog_knih.Classes
{
    public class Kniha
    {
        //třída reprezentující knihu s vlastnostmi pro název, počet stran a stav přečtení
        public string Nazev { get; set; }
        public int PocetStran { get; set; }
        public bool JePrectena { get; set; }

        //konstruktor pro inicializaci knihy s danými hodnotami
        public Kniha(string nazev, int pocetStran, bool jePrectena)
        {
            Nazev = nazev;
            PocetStran = pocetStran;
            JePrectena = jePrectena;
        }

        //přepsání metody ToString pro zobrazení informací o knize ve formátu "Název - Počet stran (Přečteno/Nepřečteno)"
        public override string ToString()
        {
            string stav = JePrectena ? "Přečteno" : "Nepřečteno";
            return $"{Nazev} - {PocetStran} stran ({stav})";
        }
    }
}