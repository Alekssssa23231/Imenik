using System;
using System.Windows.Forms;

namespace Imenik
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelDole = new System.Windows.Forms.Panel();
            this.buttonOdabrani = new System.Windows.Forms.Button();
            this.buttonSacuvaj = new System.Windows.Forms.Button();
            this.panelGore = new System.Windows.Forms.Panel();
            this.dgvKorisnik = new System.Windows.Forms.DataGridView();
            this.colBr = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIme = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrezime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTelefon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.flowLayoutPanelGore = new System.Windows.Forms.FlowLayoutPanel();
            this.textBoxPretrazivac = new System.Windows.Forms.TextBox();
            this.buttonPretrazi = new System.Windows.Forms.Button();
            this.buttonDodaj = new System.Windows.Forms.Button();
            this.buttonObrisi = new System.Windows.Forms.Button();
            this.panelDole.SuspendLayout();
            this.panelGore.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKorisnik)).BeginInit();
            this.flowLayoutPanelGore.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelDole
            // 
            this.panelDole.Controls.Add(this.buttonObrisi);
            this.panelDole.Controls.Add(this.buttonDodaj);
            this.panelDole.Controls.Add(this.buttonOdabrani);
            this.panelDole.Controls.Add(this.buttonSacuvaj);
            this.panelDole.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelDole.Location = new System.Drawing.Point(0, 540);
            this.panelDole.Name = "panelDole";
            this.panelDole.Size = new System.Drawing.Size(1142, 60);
            this.panelDole.TabIndex = 0;
            // 
            // buttonOdabrani
            // 
            this.buttonOdabrani.Location = new System.Drawing.Point(881, 25);
            this.buttonOdabrani.Name = "buttonOdabrani";
            this.buttonOdabrani.Size = new System.Drawing.Size(75, 23);
            this.buttonOdabrani.TabIndex = 1;
            this.buttonOdabrani.Text = "Prikazi odabranog";
            this.buttonOdabrani.UseVisualStyleBackColor = true;
            this.buttonOdabrani.Click += new System.EventHandler(this.buttonOdabrani_Click);
            // 
            // buttonSacuvaj
            // 
            this.buttonSacuvaj.Location = new System.Drawing.Point(1042, 25);
            this.buttonSacuvaj.Name = "buttonSacuvaj";
            this.buttonSacuvaj.Size = new System.Drawing.Size(75, 23);
            this.buttonSacuvaj.TabIndex = 0;
            this.buttonSacuvaj.Text = "Sacuvaj";
            this.buttonSacuvaj.UseVisualStyleBackColor = true;
            this.buttonSacuvaj.Click += new System.EventHandler(this.buttonSacuvaj_Click);
            // 
            // panelGore
            // 
            this.panelGore.Controls.Add(this.dgvKorisnik);
            this.panelGore.Controls.Add(this.flowLayoutPanelGore);
            this.panelGore.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelGore.Location = new System.Drawing.Point(0, 0);
            this.panelGore.Name = "panelGore";
            this.panelGore.Size = new System.Drawing.Size(1142, 540);
            this.panelGore.TabIndex = 1;
            // 
            // dgvKorisnik
            // 
            this.dgvKorisnik.AllowUserToAddRows = false;
            this.dgvKorisnik.AllowUserToDeleteRows = false;
            this.dgvKorisnik.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKorisnik.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colBr,
            this.colIme,
            this.colPrezime,
            this.colMail,
            this.colTelefon});
            this.dgvKorisnik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvKorisnik.Location = new System.Drawing.Point(0, 100);
            this.dgvKorisnik.MultiSelect = false;
            this.dgvKorisnik.Name = "dgvKorisnik";
            this.dgvKorisnik.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKorisnik.Size = new System.Drawing.Size(1142, 440);
            this.dgvKorisnik.TabIndex = 0;
            this.dgvKorisnik.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvKorisnik_CellContentClick);
            this.dgvKorisnik.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvKorisnik_CellEndEdit);
            this.dgvKorisnik.ColumnHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvKorisnik_ColumnHeaderMouseClick);
            this.dgvKorisnik.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgvKorisnik_EditingControlShowing);
            // 
            // colBr
            // 
            this.colBr.HeaderText = "Br";
            this.colBr.Name = "colBr";
            this.colBr.ReadOnly = true;
            this.colBr.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
            // 
            // colIme
            // 
            this.colIme.DataPropertyName = "ime";
            this.colIme.HeaderText = "Ime";
            this.colIme.Name = "colIme";
            this.colIme.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
            // 
            // colPrezime
            // 
            this.colPrezime.DataPropertyName = "prezime";
            this.colPrezime.HeaderText = "Prezime";
            this.colPrezime.Name = "colPrezime";
            this.colPrezime.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
            // 
            // colMail
            // 
            this.colMail.DataPropertyName = "mail";
            this.colMail.HeaderText = "Mail";
            this.colMail.Name = "colMail";
            this.colMail.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
            // 
            // colTelefon
            // 
            this.colTelefon.DataPropertyName = "telefon";
            this.colTelefon.HeaderText = "Telefon";
            this.colTelefon.Name = "colTelefon";
            this.colTelefon.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
            // 
            // flowLayoutPanelGore
            // 
            this.flowLayoutPanelGore.Controls.Add(this.textBoxPretrazivac);
            this.flowLayoutPanelGore.Controls.Add(this.buttonPretrazi);
            this.flowLayoutPanelGore.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowLayoutPanelGore.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutPanelGore.Name = "flowLayoutPanelGore";
            this.flowLayoutPanelGore.Size = new System.Drawing.Size(1142, 100);
            this.flowLayoutPanelGore.TabIndex = 1;
            // 
            // textBoxPretrazivac
            // 
            this.textBoxPretrazivac.Location = new System.Drawing.Point(3, 3);
            this.textBoxPretrazivac.Name = "textBoxPretrazivac";
            this.textBoxPretrazivac.Size = new System.Drawing.Size(323, 20);
            this.textBoxPretrazivac.TabIndex = 0;
            this.textBoxPretrazivac.TextChanged += new System.EventHandler(this.textBoxPretrazivac_TextChanged);
            // 
            // buttonPretrazi
            // 
            this.buttonPretrazi.Location = new System.Drawing.Point(332, 3);
            this.buttonPretrazi.Name = "buttonPretrazi";
            this.buttonPretrazi.Size = new System.Drawing.Size(121, 23);
            this.buttonPretrazi.TabIndex = 1;
            this.buttonPretrazi.Text = "Pretrazi korisnika";
            this.buttonPretrazi.UseVisualStyleBackColor = true;
            this.buttonPretrazi.Click += new System.EventHandler(this.buttonPretrazi_Click);
            // 
            // buttonDodaj
            // 
            this.buttonDodaj.Location = new System.Drawing.Point(12, 25);
            this.buttonDodaj.Name = "buttonDodaj";
            this.buttonDodaj.Size = new System.Drawing.Size(156, 23);
            this.buttonDodaj.TabIndex = 2;
            this.buttonDodaj.Text = "Dodaj Korisnika";
            this.buttonDodaj.UseVisualStyleBackColor = true;
            this.buttonDodaj.Click += new System.EventHandler(this.buttonDodaj_Click);
            // 
            // buttonObrisi
            // 
            this.buttonObrisi.Location = new System.Drawing.Point(201, 25);
            this.buttonObrisi.Name = "buttonObrisi";
            this.buttonObrisi.Size = new System.Drawing.Size(156, 23);
            this.buttonObrisi.TabIndex = 3;
            this.buttonObrisi.Text = "Obrisi Korisnika";
            this.buttonObrisi.UseVisualStyleBackColor = true;
            this.buttonObrisi.Click += new System.EventHandler(this.buttonObrisi_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1142, 600);
            this.Controls.Add(this.panelGore);
            this.Controls.Add(this.panelDole);
            this.Name = "Form1";
            this.Text = "Form1";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panelDole.ResumeLayout(false);
            this.panelGore.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKorisnik)).EndInit();
            this.flowLayoutPanelGore.ResumeLayout(false);
            this.flowLayoutPanelGore.PerformLayout();
            this.ResumeLayout(false);

        }


        #endregion

        private System.Windows.Forms.Panel panelDole;
        private System.Windows.Forms.Panel panelGore;
        private System.Windows.Forms.DataGridView dgvKorisnik;
        private System.Windows.Forms.Button buttonOdabrani;
        private System.Windows.Forms.Button buttonSacuvaj;
        private DataGridViewTextBoxColumn colBr;
        private DataGridViewTextBoxColumn colIme;
        private DataGridViewTextBoxColumn colPrezime;
        private DataGridViewTextBoxColumn colMail;
        private DataGridViewTextBoxColumn colTelefon;
        private FlowLayoutPanel flowLayoutPanelGore;
        private TextBox textBoxPretrazivac;
        private Button buttonPretrazi;
        private Button buttonObrisi;
        private Button buttonDodaj;
    }
}

