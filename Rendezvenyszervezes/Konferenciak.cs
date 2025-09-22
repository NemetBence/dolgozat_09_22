using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rendezvenyszervezes {
    internal class Konferenciak : Rendezvenyek{
        public string[] EloadokNeve {  get; set; }
		private bool mosdoszunet;

		public bool Mosdoszunet {
			get { return mosdoszunet; }
			set { mosdoszunet = value; }
		}
		public string Tema {  get; set; }
		private const int MOSDOSZUNETHOSSZ = 10;
		public Konferenciak() {
			mosdoszunet = false;
			Tema = "";
			EloadokNeve[0] = "";
		}
		public Konferenciak(DateTime d, string hely, int hsz, int maxlet, string n, int r, string[] eloadok, bool mosdo, string tema) : base(d, hely, hsz, maxlet, n, r) {
			EloadokNeve = eloadok;
			Tema = tema;
			Mosdoszunet = mosdo;
		}
		public string eloadasokHossza() {
			int reszhossz = Hossz / EloadokNeve.Count() - (mosdoszunet ? MOSDOSZUNETHOSSZ : 0);
			string kiiratas = "";
			for (int i = 0; i < EloadokNeve.Count(); i++) {
				kiiratas += $"{EloadokNeve[i]}: {reszhossz} perc\n"; 
			}
			return kiiratas;
		}
	}
}
