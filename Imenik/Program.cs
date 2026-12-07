using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.ComponentModel;

namespace Imenik
{
    public static class Program
    {
        public static BindingList<clsTest> korisnici = new BindingList<clsTest>();

        private static readonly string Putanja =
             Path.Combine(Application.StartupPath, "korisnici.txt");

        public static void ZapisiStringUFajl()
        {
            using (StreamWriter sw = new StreamWriter(Putanja))
            {
                foreach (clsTest k in korisnici)
                    sw.WriteLine(k.ime + "//" + k.prezime + "//" + k.mail + "//" + k.telefon);
            }
        }

        public static void ProcitajIzFajla()
        {
            korisnici.Clear();
            if (!File.Exists(Putanja)) return;

            foreach (string linija in File.ReadAllLines(Putanja))
            {
                string[] delovi = linija.Split(new string[] { "//" }, StringSplitOptions.None);
                if (delovi.Length < 3)
                {
                    Logger.Upisi("Preskocena pokvarena linija: " + linija);
                    continue;
                }

                korisnici.Add(new clsTest
                {
                    ime = delovi[0],
                    prezime = delovi[1],
                    mail = delovi[2],
                    telefon = delovi.Length > 3 ? delovi[3] : ""   
                });
            }
        }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}