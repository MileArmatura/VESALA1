namespace VesalaGUI
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblRec = new System.Windows.Forms.Label();
            this.lblPokusaji = new System.Windows.Forms.Label();
            this.lblKoriscena = new System.Windows.Forms.Label();
            this.txtSlovo = new System.Windows.Forms.TextBox();
            this.btnSlovo = new System.Windows.Forms.Button();
            this.txtRec = new System.Windows.Forms.TextBox();
            this.btnRec = new System.Windows.Forms.Button();
            this.btnNova = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // lblRec
            this.lblRec.Font = new System.Drawing.Font("Arial", 20F);
            this.lblRec.Location = new System.Drawing.Point(30, 20);
            this.lblRec.Size = new System.Drawing.Size(400, 40);

            // lblPokusaji
            this.lblPokusaji.Location = new System.Drawing.Point(30, 70);
            this.lblPokusaji.Size = new System.Drawing.Size(200, 20);

            // lblKoriscena
            this.lblKoriscena.Location = new System.Drawing.Point(30, 100);
            this.lblKoriscena.Size = new System.Drawing.Size(400, 20);

            // txtSlovo
            this.txtSlovo.Location = new System.Drawing.Point(30, 140);
            this.txtSlovo.MaxLength = 1;

            // btnSlovo
            this.btnSlovo.Location = new System.Drawing.Point(120, 138);
            this.btnSlovo.Text = "Pogodi slovo";
            this.btnSlovo.Click += new System.EventHandler(this.btnSlovo_Click);

            // txtRec
            this.txtRec.Location = new System.Drawing.Point(30, 180);

            // btnRec
            this.btnRec.Location = new System.Drawing.Point(120, 178);
            this.btnRec.Text = "Pogodi reč";
            this.btnRec.Click += new System.EventHandler(this.btnRec_Click);

            // btnNova
            this.btnNova.Location = new System.Drawing.Point(30, 220);
            this.btnNova.Text = "Nova igra";
            this.btnNova.Click += new System.EventHandler(this.btnNova_Click);

            // Form
            this.ClientSize = new System.Drawing.Size(450, 300);
            this.Controls.Add(this.lblRec);
            this.Controls.Add(this.lblPokusaji);
            this.Controls.Add(this.lblKoriscena);
            this.Controls.Add(this.txtSlovo);
            this.Controls.Add(this.btnSlovo);
            this.Controls.Add(this.txtRec);
            this.Controls.Add(this.btnRec);
            this.Controls.Add(this.btnNova);
            this.Text = "Vešala";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblRec;
        private System.Windows.Forms.Label lblPokusaji;
        private System.Windows.Forms.Label lblKoriscena;
        private System.Windows.Forms.TextBox txtSlovo;
        private System.Windows.Forms.Button btnSlovo;
        private System.Windows.Forms.TextBox txtRec;
        private System.Windows.Forms.Button btnRec;
        private System.Windows.Forms.Button btnNova;
    }
}