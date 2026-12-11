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
    public partial class FormDodaj : Form
    {
        public FormDodaj()
        {
            InitializeComponent();
        }

        private void buttonDodajKorisnika_Click(object sender, EventArgs e)
        {
            string ime = textBox1.Text.Trim();
            string prezime = textBox2.Text.Trim();
            string mail = textBox3.Text.Trim();
            string telefon = textBox4.Text.Trim();

            if (ime == "" || prezime == "")
            {
                MessageBox.Show("Ime i prezime su obavezni.");
                return;
            }

            if (ime.Contains("//") || prezime.Contains("//") || mail.Contains("//") || telefon.Contains("//"))
            {
                MessageBox.Show("Polja ne smeju sadržati znakove //");
                return;
            }

            if (!Program.MailJeValidan(mail))
            {
                Logger.Upisi(ime + " " + prezime + " - Nevalidan mail pri dodavanju: " + mail);
                MessageBox.Show("Mail nije validan. Mora da sadrži @ i domen.");
                return;
            }

            if (!Program.TelefonJeValidan(telefon))
            {
                Logger.Upisi(ime + " " + prezime + " - Nevalidan telefon pri dodavanju: " + telefon);
                MessageBox.Show("Telefon nije validan. Mora da sadrži samo cifre.");
                return;
            }

            DialogResult odgovor = MessageBox.Show(
                "Da li želite da dodate korisnika " + ime + " " + prezime + "?",
                "Potvrda",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (odgovor == DialogResult.Yes)
            {
                Program.DodajKorisnika(ime, prezime, mail, telefon);
                MessageBox.Show("Korisnik je dodat.");

                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
                textBox4.Clear();
                textBox1.Focus();
            }
           
        }

    }
    
}
