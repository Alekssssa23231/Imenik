using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.ComponentModel;
using System.Net.Mail;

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
            Izmenjeno = false;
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
            Izmenjeno = false;
        }
          
        public static bool Izmenjeno = false;

        static Program()

        {
            korisnici.ListChanged += (s, e) => Izmenjeno = true;
        }

        public static void DodajKorisnika(string ime, string prezime, string mail, string telefon)
        {
            korisnici.Add(new clsTest { ime = ime, prezime = prezime, mail = mail, telefon = telefon });
        }

        public static void ObrisiKorisnika(clsTest k)
        {
            korisnici.Remove(k);
        }

        public static bool MailJeValidan(string mail)
        {
            if (string.IsNullOrEmpty(mail)) return false;

            mail = mail.Trim();
            int at = mail.IndexOf('@');

            return at > 0                          // nešto ispred @
                && at == mail.LastIndexOf('@')     // tačno jedan @
                && mail.IndexOf('.', at) > at + 1  // tačka posle @, ne odmah uz njega
                && !mail.EndsWith(".")             // ne završava se tačkom
                && !mail.Contains(" ");            // bez razmaka
        }

        public static bool TelefonJeValidan(string telefon)
        {
            if (string.IsNullOrEmpty(telefon)) return false;
            foreach (char c in telefon)
                if (c < '0' || c > '9') return false;
            return true;
        }

        public static void Sortiraj(int kolona, bool rastuce)
        {
            Func<clsTest, string> kljuc;
            switch (kolona)
            {
                case 1: kljuc = k => k.ime ?? ""; break;
                case 2: kljuc = k => k.prezime ?? ""; break;
                case 3: kljuc = k => k.mail ?? ""; break;
                case 4: kljuc = k => (k.telefon ?? "").PadLeft(30, '0'); break;
                default: return;
            }

            List<clsTest> sortirano = rastuce
                ?korisnici.OrderBy(kljuc, StringComparer.CurrentCultureIgnoreCase).ToList()
                : korisnici.OrderByDescending(kljuc, StringComparer.CurrentCultureIgnoreCase).ToList();

            korisnici.RaiseListChangedEvents = false;
            korisnici.Clear();
            foreach (clsTest k in sortirano)
                korisnici.Add(k);
            korisnici.RaiseListChangedEvents = true;
            korisnici.ResetBindings();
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