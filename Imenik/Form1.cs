using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Imenik
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            List<clsTest> lista = Program.ProcitajIzFajla();
            for (int i = 0; i < lista.Count; i++)
                dgvKorisnik.Rows.Add(i + 1, lista[i].ime, lista[i].prezime, lista[i].mail);     
        }

        private List<clsTest> UzmiIzTabele()
        {
            List<clsTest> lista = new List<clsTest>();
            foreach (DataGridViewRow row in dgvKorisnik.Rows)
            {
                if (row.IsNewRow) continue;
                string ime = Convert.ToString(row.Cells[1].Value);
                string prezime = Convert.ToString(row.Cells[2].Value);
                string mail = Convert.ToString(row.Cells[3].Value);
                if (ime == "" && prezime == "" && mail == "") continue;

                lista.Add(new clsTest { ime = ime, prezime = prezime, mail = mail });
            }
            return lista;
        }
        private void dgvKorisnik_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private bool MailJeValidan(string mail)
        {
            mail = mail.Trim();
            int at = mail.IndexOf('@');

            return at > 0                          // nešto ispred @
                && at == mail.LastIndexOf('@')     // tačno jedan @
                && mail.IndexOf('.', at) > at + 1  // tačka posle @, ne odmah uz njega
                && !mail.EndsWith(".")             // ne završava se tačkom
                && !mail.Contains(" ");            // bez razmaka
        }
        private void buttonSacuvaj_Click(object sender, EventArgs e)

        {
            try
            {
                List<clsTest> lista = UzmiIzTabele();

                foreach (clsTest k in lista)
                {
                    if (!MailJeValidan(k.mail))
                    {
                        Logger.Upisi(k.ime + " " + k.prezime + " - Nevalidan mail pri čuvanju: " + k.mail);
                        MessageBox.Show("Nevalidan mail: \"" + k.mail + "\" (korisnik " + k.ime + " " + k.prezime + ").\nMail mora da sadrži @ i domen.");
                        return;
                    }
                }

                Program.ZapisiStringUFajl(lista);
                MessageBox.Show("Sačuvano.");
            }
            catch (Exception ex)
            {
                Logger.Upisi("Greška pri čuvanju", ex);
                MessageBox.Show("Greška pri čuvanju: " + ex.Message);
            }
        }

        private void buttonOdabrani_Click(object sender, EventArgs e)
        {
            if (dgvKorisnik.SelectedRows.Count == 0)
            {
                MessageBox.Show("Izaberi red.");
                return;
            }
            DataGridViewRow r = dgvKorisnik.SelectedRows[0];
            MessageBox.Show(r.Cells[1].Value + " " + r.Cells[2].Value + " " + r.Cells[3].Value);
        }
    }
}
