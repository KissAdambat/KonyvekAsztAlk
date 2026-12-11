using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace KonyvekAsztAlk
{
    public class Kiado
    {
        public string nev { get; set; }
        public int kiadas_eve { get; set; }
        public string orszag { get; set; }

        public override string ToString()
        {
            return $"{nev} ({kiadas_eve}, {orszag})";
        }
        public Kiado(string nev, int kiadas_eve, string orszag)
        {
            this.nev = nev;
            this.kiadas_eve = kiadas_eve;
            this.orszag = orszag;
        }
    }
    public class Konyv
    {
        public string cim { get; set; }
        public List<string> szerzok { get; set; }
        public Kiado kiado { get; set; }
        public int oldalszam { get; set; }
        public List<string> kategoriak { get; set; }
        public int ar { get; set; }
        public bool elkeszult { get; set; }
        public Konyv(string cim, List<string> szerzok, Kiado kiado, int oldalszam, List<string> kategoriak, int ar, bool elkeszult)
        {
            this.cim = cim;
            this.szerzok = szerzok;
            this.kiado = kiado;
            this.oldalszam = oldalszam;
            this.kategoriak = kategoriak;
            this.ar = ar;
            this.elkeszult = elkeszult;
        }
        [JsonIgnore]
        public string SzerzokSzoveg => string.Join(", ", szerzok);

        [JsonIgnore]
        public string KategoriakSzoveg => string.Join(", ", kategoriak);
    }
}
