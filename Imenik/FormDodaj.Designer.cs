namespace Imenik
{
    partial class FormDodaj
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
            this.groupBoxIme = new System.Windows.Forms.GroupBox();
            this.groupBoxPrezime = new System.Windows.Forms.GroupBox();
            this.groupBoxMail = new System.Windows.Forms.GroupBox();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.groupBoxTelefon = new System.Windows.Forms.GroupBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.buttonDodajKorisnika = new System.Windows.Forms.Button();
            this.groupBoxIme.SuspendLayout();
            this.groupBoxPrezime.SuspendLayout();
            this.groupBoxMail.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.groupBoxTelefon.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBoxIme
            // 
            this.groupBoxIme.Controls.Add(this.textBox1);
            this.groupBoxIme.Location = new System.Drawing.Point(0, 0);
            this.groupBoxIme.Name = "groupBoxIme";
            this.groupBoxIme.Size = new System.Drawing.Size(794, 60);
            this.groupBoxIme.TabIndex = 0;
            this.groupBoxIme.TabStop = false;
            this.groupBoxIme.Text = "Ime";
            // 
            // groupBoxPrezime
            // 
            this.groupBoxPrezime.Controls.Add(this.textBox2);
            this.groupBoxPrezime.Location = new System.Drawing.Point(0, 66);
            this.groupBoxPrezime.Name = "groupBoxPrezime";
            this.groupBoxPrezime.Size = new System.Drawing.Size(794, 56);
            this.groupBoxPrezime.TabIndex = 1;
            this.groupBoxPrezime.TabStop = false;
            this.groupBoxPrezime.Text = "Prezime";
            // 
            // groupBoxMail
            // 
            this.groupBoxMail.Controls.Add(this.textBox3);
            this.groupBoxMail.Location = new System.Drawing.Point(0, 128);
            this.groupBoxMail.Name = "groupBoxMail";
            this.groupBoxMail.Size = new System.Drawing.Size(794, 60);
            this.groupBoxMail.TabIndex = 2;
            this.groupBoxMail.TabStop = false;
            this.groupBoxMail.Text = "Mail";
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Controls.Add(this.buttonDodajKorisnika);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 350);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(800, 100);
            this.flowLayoutPanel1.TabIndex = 0;
            // 
            // groupBoxTelefon
            // 
            this.groupBoxTelefon.Controls.Add(this.textBox4);
            this.groupBoxTelefon.Location = new System.Drawing.Point(0, 195);
            this.groupBoxTelefon.Name = "groupBoxTelefon";
            this.groupBoxTelefon.Size = new System.Drawing.Size(794, 60);
            this.groupBoxTelefon.TabIndex = 3;
            this.groupBoxTelefon.TabStop = false;
            this.groupBoxTelefon.Text = "Telefon";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(13, 20);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(772, 20);
            this.textBox1.TabIndex = 0;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(10, 18);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(775, 20);
            this.textBox2.TabIndex = 1;
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(10, 20);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(775, 20);
            this.textBox3.TabIndex = 1;
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(10, 20);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(775, 20);
            this.textBox4.TabIndex = 1;
            // 
            // buttonDodajKorisnika
            // 
            this.buttonDodajKorisnika.Location = new System.Drawing.Point(3, 3);
            this.buttonDodajKorisnika.Name = "buttonDodajKorisnika";
            this.buttonDodajKorisnika.Size = new System.Drawing.Size(142, 23);
            this.buttonDodajKorisnika.TabIndex = 0;
            this.buttonDodajKorisnika.Text = "Dodaj Korisnika";
            this.buttonDodajKorisnika.UseVisualStyleBackColor = true;
            this.buttonDodajKorisnika.Click += new System.EventHandler(this.buttonDodajKorisnika_Click);
            // 
            // FormDodaj
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.groupBoxTelefon);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.groupBoxMail);
            this.Controls.Add(this.groupBoxPrezime);
            this.Controls.Add(this.groupBoxIme);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormDodaj";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormDodaj";
            this.groupBoxIme.ResumeLayout(false);
            this.groupBoxIme.PerformLayout();
            this.groupBoxPrezime.ResumeLayout(false);
            this.groupBoxPrezime.PerformLayout();
            this.groupBoxMail.ResumeLayout(false);
            this.groupBoxMail.PerformLayout();
            this.flowLayoutPanel1.ResumeLayout(false);
            this.groupBoxTelefon.ResumeLayout(false);
            this.groupBoxTelefon.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxIme;
        private System.Windows.Forms.GroupBox groupBoxPrezime;
        private System.Windows.Forms.GroupBox groupBoxMail;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Button buttonDodajKorisnika;
        private System.Windows.Forms.GroupBox groupBoxTelefon;
        private System.Windows.Forms.TextBox textBox4;
    }
}
