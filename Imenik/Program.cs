using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Imenik
{
    public static class Program
    {
        private static readonly string Putanja =
    Path.Combine(Application.StartupPath, "korisnici.txt");

    public static void ZapisiStringUFajl(List<clsTest> lista)
    {
        using (StreamWriter sw = new StreamWriter(Putanja))
        {
            foreach (clsTest k in lista)
                sw.WriteLine(k.ime + "//" + k.prezime + "//" + k.mail);
        }
    }

    public static List<clsTest> ProcitajIzFajla()
    {
        List<clsTest> rez = new List<clsTest>();
        if (!File.Exists(Putanja)) return rez;

        foreach (string linija in File.ReadAllLines(Putanja))
        {
                string[] delovi = linija.Split(new string[] { "//" }, StringSplitOptions.None);
                if (delovi.Length < 3) continue;
            rez.Add(new clsTest { ime = delovi[0], prezime = delovi[1], mail = delovi[2] });
        }
        return rez;
    }
    
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
