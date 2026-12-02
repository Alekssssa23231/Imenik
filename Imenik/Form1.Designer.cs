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
            this.panelGore = new System.Windows.Forms.Panel();
            this.dgvKorisnik = new System.Windows.Forms.DataGridView();
            this.colBr = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIme = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrezime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.buttonSacuvaj = new System.Windows.Forms.Button();
            this.buttonOdabrani = new System.Windows.Forms.Button();
            this.panelDole.SuspendLayout();
            this.panelGore.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKorisnik)).BeginInit();
            this.SuspendLayout();
            // 
            // panelDole
            // 
            this.panelDole.Controls.Add(this.buttonOdabrani);
            this.panelDole.Controls.Add(this.buttonSacuvaj);
            this.panelDole.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelDole.Location = new System.Drawing.Point(0, 540);
            this.panelDole.Name = "panelDole";
            this.panelDole.Size = new System.Drawing.Size(1142, 60);
            this.panelDole.TabIndex = 0;
            // 
            // panelGore
            // 
            this.panelGore.Controls.Add(this.dgvKorisnik);
            this.panelGore.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelGore.Location = new System.Drawing.Point(0, 0);
            this.panelGore.Name = "panelGore";
            this.panelGore.Size = new System.Drawing.Size(1142, 540);
            this.panelGore.TabIndex = 1;
            // 
            // dgvKorisnik
            // 
            this.dgvKorisnik.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKorisnik.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colBr,
            this.colIme,
            this.colPrezime,
            this.colMail});
            this.dgvKorisnik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvKorisnik.Location = new System.Drawing.Point(0, 0);
            this.dgvKorisnik.MultiSelect = false;
            this.dgvKorisnik.Name = "dgvKorisnik";
            this.dgvKorisnik.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKorisnik.Size = new System.Drawing.Size(1142, 540);
            this.dgvKorisnik.TabIndex = 0;
            this.dgvKorisnik.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvKorisnik_CellContentClick);
            // 
            // colBr
            // 
            this.colBr.HeaderText = "Br";
            this.colBr.Name = "colBr";
            this.colBr.ReadOnly = true;
            // 
            // colIme
            // 
            this.colIme.HeaderText = "Ime";
            this.colIme.Name = "colIme";
            // 
            // colPrezime
            // 
            this.colPrezime.HeaderText = "Prezime";
            this.colPrezime.Name = "colPrezime";
            // 
            // colMail
            // 
            this.colMail.HeaderText = "Mail";
            this.colMail.Name = "colMail";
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
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1142, 600);
            this.Controls.Add(this.panelGore);
            this.Controls.Add(this.panelDole);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panelDole.ResumeLayout(false);
            this.panelGore.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKorisnik)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelDole;
        private System.Windows.Forms.Panel panelGore;
        private System.Windows.Forms.DataGridView dgvKorisnik;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBr;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIme;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrezime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMail;
        private System.Windows.Forms.Button buttonOdabrani;
        private System.Windows.Forms.Button buttonSacuvaj;
    }
}

