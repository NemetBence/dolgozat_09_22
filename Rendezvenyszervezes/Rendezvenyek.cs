using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rendezvenyszervezes {
    internal class Rendezvenyek {
        public DateTime Datum { get; set; }
        public string HelyszinCime {  get; set; }
        protected int Hossz {  get; set; }
        private int maxLetszam;

        public int MaxLetszam {
            get { return maxLetszam; }
            set { maxLetszam = value; }
        }
        public string Nev { get; set; }
        private int resztvevokSzama;

        public int ResztvevokSzama {
            get { return resztvevokSzama; }
            set { resztvevokSzama = value; }
        }

        public Rendezvenyek() { 
            Datum = DateTime.Now;
            HelyszinCime = "";
            Hossz = 0;
            MaxLetszam = 0;
            Nev = "";
            resztvevokSzama = 0;

        }
        public Rendezvenyek(DateTime d, string hely, int hsz, int maxlet, string n, int r) {
            Datum = d;
            HelyszinCime = hely;
            Hossz = hsz;
            MaxLetszam=maxlet;
            Nev = n;
            ResztvevokSzama = r;
        }
        public string RendezvenyInfo(string felhasznalo) {
            return $"Kedves {felhasznalo}, a {Nev} rendezvény {(Datum - DateTime.Now).Days} nap múlva lesz, {(resztvevokSzama < maxLetszam ? "még van férőhely.":"már teltház van.")}";
        }
        public string ResztvevotHozzad(int extraResztvevo) {
            return $"{(resztvevokSzama + extraResztvevo <= maxLetszam ? "Mindenki befért." : $"Még {maxLetszam - resztvevokSzama} befért, de teltház miatt további {resztvevokSzama + extraResztvevo - maxLetszam} nem fért be a {Nev} eseményre!")}";
        }
    }
}
