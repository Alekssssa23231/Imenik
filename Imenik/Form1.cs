using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Imenik
{
    public partial class Form1 : Form
    {
        private int poslednjaKolona = -1;
        private bool sortRastuce = true;
        private string prezime;

        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            Program.ProcitajIzFajla();
            dgvKorisnik.AutoGenerateColumns = false;
            dgvKorisnik.DataSource = Program.korisnici;
            dgvKorisnik.DataBindingComplete += (s, ev) => OsveziBrojeve();
            dgvKorisnik.UserDeletedRow += (s, ev) => OsveziBrojeve();
        }
        private void OsveziBrojeve()
        {
            int broj = 1;
            foreach (DataGridViewRow row in dgvKorisnik.Rows)
                if (!row.IsNewRow && row.Visible)
                    row.Cells[0].Value = broj++;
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
        private bool Sacuvaj()
        {
            dgvKorisnik.EndEdit();
            try
            {
                for (int i = Program.korisnici.Count - 1; i >= 0; i--)
                {
                    clsTest k = Program.korisnici[i];
                    if (string.IsNullOrWhiteSpace(k.ime)
               && string.IsNullOrWhiteSpace(k.prezime)
               && string.IsNullOrWhiteSpace(k.mail)
               && string.IsNullOrWhiteSpace(k.telefon))
                        Program.korisnici.RemoveAt(i);
                }
                foreach (clsTest k in Program.korisnici)
                {
                    string ime = k.ime ?? "";
                    string preszime = k.prezime ?? "";
                    string mail = k.mail ?? "";
                    string telefon = k.telefon ?? "";

                    if (ime.Contains("//") || preszime.Contains("//") || mail.Contains("//") || telefon.Contains("//")) 
                    {
                        Logger.Upisi(ime + " " + prezime + " - Polje sadrži separator");
                        MessageBox.Show("Polja ne smeju da sadrže \"//\" (korisnik " + ime + " " + prezime + ").");
                        return false;
                    }
                    if (!Program.MailJeValidan(mail))
                    {
                        Logger.Upisi(ime + " " + prezime + " - Nevalidan mail pri čuvanju: " + mail);
                        MessageBox.Show("Nevalidan mail: \"" + mail + "\" (korisnik " + ime + " " + prezime + ").\nMail mora da sadrži @ i domen.");
                        return false;
                    }

                    if (!Program.TelefonJeValidan(telefon))
                    {
                        Logger.Upisi(ime + " " + prezime + " - Nevalidan telefon pri čuvanju: " + telefon);
                        MessageBox.Show("Telefon sme da sadrži samo brojeve (korisnik " + ime + " " + prezime + ").");
                        return false;
                    }
                }

                Program.ZapisiStringUFajl();
                return true;
            }
            catch (Exception ex)
            {
                Logger.Upisi("Greška prilikom čuvanja podataka.", ex);
                MessageBox.Show("Greška prilikom čuvanja podataka: " + ex.Message);
                return false;
            }
        }
               





        private void buttonSacuvaj_Click(object sender, EventArgs e)
        {
            {
                if (Sacuvaj())
                    MessageBox.Show("Sačuvano.");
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
            MessageBox.Show(r.Cells[1].Value + " " + r.Cells[2].Value + " " + r.Cells[3].Value + " " + r.Cells[4].Value);
        }

        private bool TelefonJeValidan(string telefon)
        {
            if (string.IsNullOrEmpty(telefon)) return false;
            foreach (char c in telefon)
                if (c < '0' || c > '9') return false;
            return true;
        }
        private void dgvKorisnik_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.ColumnIndex == 0) return; // Br se ne sortira

            if (e.ColumnIndex == poslednjaKolona)
                sortRastuce = !sortRastuce;
            else
            {
                poslednjaKolona = e.ColumnIndex;
                sortRastuce = true;
            }

            Program.Sortiraj(e.ColumnIndex, sortRastuce);
            PrimeniFilter();
        
        Func<clsTest, string> kljuc;
            switch (e.ColumnIndex)
            {
                case 1: kljuc = k => k.ime ?? ""; break;
                case 2: kljuc = k => k.prezime ?? ""; break;
                case 3: kljuc = k => k.mail ?? ""; break;
                case 4: kljuc = k => (k.telefon ?? "").PadLeft(30, '0'); break;
                default: return;
            }
 
        }

        private void dgvKorisnik_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            TextBox tb = e.Control as TextBox;
            if (tb == null) return;

            tb.KeyPress -= Telefon_KeyPress;
            if (dgvKorisnik.CurrentCell.ColumnIndex == 4)  
                tb.KeyPress += Telefon_KeyPress;
        }

        private void Telefon_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && (e.KeyChar < '0' || e.KeyChar > '9'))
                e.Handled = true;
        }
        private void dgvKorisnik_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            clsTest k = dgvKorisnik.Rows[e.RowIndex].DataBoundItem as clsTest;
            if (k == null) return;

            Program.Izmenjeno = true;

            string vrednost = Convert.ToString(dgvKorisnik.Rows[e.RowIndex].Cells[e.ColumnIndex].Value);
            switch (e.ColumnIndex)
            {
                case 1: k.ime = vrednost; break;
                case 2: k.prezime = vrednost; break;
                case 3: k.mail = vrednost; break;
                case 4: k.telefon = vrednost; break;
            }

            if (e.ColumnIndex == 3 && vrednost != "" && !MailJeValidan(vrednost))
            {
                Logger.Upisi(k.ime + " " + k.prezime + " - Nevalidan mail pri unosu: " + vrednost);
                MessageBox.Show("Mail nije validan. Mora da sadrži @ i domen.");
            }

            if (e.ColumnIndex == 4 && !TelefonJeValidan(vrednost))
            {
                Logger.Upisi(k.ime + " " + k.prezime + " - Nevalidan telefon pri unosu: " + vrednost);
                MessageBox.Show("Telefon sme da sadrži samo brojeve.");
                k.telefon = "";
                dgvKorisnik.Rows[e.RowIndex].Cells[4].Value = "";
            }

            OsveziBrojeve();
        }
        private void PrimeniFilter()
        {
            string tekst = textBoxPretrazivac.Text.Trim();

            CurrencyManager cm = (CurrencyManager)BindingContext[dgvKorisnik.DataSource];
            cm.SuspendBinding();

            foreach (DataGridViewRow row in dgvKorisnik.Rows)
            {
                if (row.IsNewRow) continue;

                clsTest k = row.DataBoundItem as clsTest;
                    bool prikazi = tekst == ""
                    || (k !=null && (
                       (k.ime ?? "").IndexOf(tekst, StringComparison.CurrentCultureIgnoreCase) >= 0
                || (k.prezime ?? "").IndexOf(tekst, StringComparison.CurrentCultureIgnoreCase) >= 0
                || (k.mail ?? "").IndexOf(tekst, StringComparison.CurrentCultureIgnoreCase) >= 0));

                row.Visible = prikazi;
            }

            cm.ResumeBinding();
            OsveziBrojeve();
        }

        private void buttonPretrazi_Click(object sender, EventArgs e)
        {
            PrimeniFilter();
        }

        private void textBoxPretrazivac_TextChanged(object sender, EventArgs e)
        {
            PrimeniFilter();
        }

        private void buttonDodaj_Click(object sender, EventArgs e)
        {
            using (FormDodaj f = new FormDodaj())
            {
                f.ShowDialog(this);
            }
            OsveziBrojeve();
            PrimeniFilter();
        }

        private void buttonObrisi_Click(object sender, EventArgs e)
        {
            if (dgvKorisnik.SelectedRows.Count == 0)
            {
                MessageBox.Show("Izaberi red koji želiš da obrišeš.");
                return;
            }

            clsTest k = dgvKorisnik.SelectedRows[0].DataBoundItem as clsTest;
            if (k == null) return;

            DialogResult odgovor = MessageBox.Show(
                "Da li želite da obrišete korisnika " + k.ime + " " + k.prezime + "?",
                "Brisanje",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (odgovor != DialogResult.Yes) return;

            Program.ObrisiKorisnika(k);
            OsveziBrojeve();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            dgvKorisnik.EndEdit();
            if (!Program.Izmenjeno) return;

            DialogResult odgovor = MessageBox.Show(
                "Podaci su izmenjeni. Da li želite da sačuvate promene?",
                "Potvrda",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (odgovor == DialogResult.Cancel)
                e.Cancel = true;
            else if (odgovor == DialogResult.Yes)
            { 
                if (!Sacuvaj())
                    e.Cancel = true;
            }
        }
    }
    }
