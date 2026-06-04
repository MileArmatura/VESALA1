namespace WindowsFormsApplication16
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblTitle;

        private System.Windows.Forms.Label lblWord;
        private System.Windows.Forms.Label lblLives;
        private System.Windows.Forms.Label lblHistory;

        private System.Windows.Forms.TextBox txtLetter;
        private System.Windows.Forms.TextBox txtWordGuess;

        private System.Windows.Forms.Button btnGuess;
        private System.Windows.Forms.Button btnGuessWord;
        private System.Windows.Forms.Button btnNewGame;
        private System.Windows.Forms.Button btnRestart;

        private System.Windows.Forms.Panel panelGame;
        private System.Windows.Forms.Panel panelInput;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();

            this.panelGame = new System.Windows.Forms.Panel();
            this.panelInput = new System.Windows.Forms.Panel();

            this.lblWord = new System.Windows.Forms.Label();
            this.lblLives = new System.Windows.Forms.Label();
            this.lblHistory = new System.Windows.Forms.Label();

            this.txtLetter = new System.Windows.Forms.TextBox();
            this.txtWordGuess = new System.Windows.Forms.TextBox();

            this.btnGuess = new System.Windows.Forms.Button();
            this.btnGuessWord = new System.Windows.Forms.Button();
            this.btnNewGame = new System.Windows.Forms.Button();
            this.btnRestart = new System.Windows.Forms.Button();

            this.SuspendLayout();

            // =========================
            // FORM
            // =========================
            this.BackColor = System.Drawing.Color.FromArgb(18, 18, 30);
            this.ClientSize = new System.Drawing.Size(700, 450);
            this.Text = "Vešala - Game";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // =========================
            // TOP PANEL
            // =========================
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(30, 30, 50);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Height = 70;

            this.lblTitle.Text = "VEŠALA GAME";
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(20, 15);

            this.panelTop.Controls.Add(this.lblTitle);

            // =========================
            // GAME PANEL
            // =========================
            this.panelGame.Location = new System.Drawing.Point(20, 90);
            this.panelGame.Size = new System.Drawing.Size(650, 180);
            this.panelGame.BackColor = System.Drawing.Color.FromArgb(25, 25, 40);

            // WORD
            this.lblWord.Text = "_ _ _ _ _";
            this.lblWord.ForeColor = System.Drawing.Color.White;
            this.lblWord.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblWord.AutoSize = true;
            this.lblWord.Location = new System.Drawing.Point(20, 30);

            // =========================
            // TOP RIGHT HUD (FIX)
            // =========================
            this.lblLives.Text = "Životi: 6";
            this.lblLives.ForeColor = System.Drawing.Color.LightGreen;
            this.lblLives.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblLives.AutoSize = true;
            this.lblLives.Location = new System.Drawing.Point(500, 20);

            this.lblHistory.Text = "Poslednja igra: -";
            this.lblHistory.ForeColor = System.Drawing.Color.Gray;
            this.lblHistory.AutoSize = true;
            this.lblHistory.Location = new System.Drawing.Point(500, 45);

            this.panelGame.Controls.Add(this.lblWord);
            this.panelGame.Controls.Add(this.lblLives);
            this.panelGame.Controls.Add(this.lblHistory);

            // =========================
            // INPUT PANEL
            // =========================
            this.panelInput.Location = new System.Drawing.Point(20, 290);
            this.panelInput.Size = new System.Drawing.Size(650, 130);
            this.panelInput.BackColor = System.Drawing.Color.FromArgb(20, 20, 35);

            // LETTER
            this.txtLetter.Location = new System.Drawing.Point(20, 20);
            this.txtLetter.Size = new System.Drawing.Size(60, 30);
            this.txtLetter.MaxLength = 1;
            this.txtLetter.Font = new System.Drawing.Font("Segoe UI", 14F);

            this.btnGuess.Text = "Pogodi slovo";
            this.btnGuess.Location = new System.Drawing.Point(100, 18);
            this.btnGuess.Size = new System.Drawing.Size(140, 35);
            this.btnGuess.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.btnGuess.ForeColor = System.Drawing.Color.White;
            this.btnGuess.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuess.Click += new System.EventHandler(this.btnGuess_Click);

            // WORD GUESS
            this.txtWordGuess.Location = new System.Drawing.Point(20, 70);
            this.txtWordGuess.Size = new System.Drawing.Size(220, 30);
            this.txtWordGuess.Font = new System.Drawing.Font("Segoe UI", 12F);

            this.btnGuessWord.Text = "Pogodi reč";
            this.btnGuessWord.Location = new System.Drawing.Point(260, 68);
            this.btnGuessWord.Size = new System.Drawing.Size(120, 35);
            this.btnGuessWord.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnGuessWord.ForeColor = System.Drawing.Color.White;
            this.btnGuessWord.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuessWord.Click += new System.EventHandler(this.btnGuessWord_Click);

            // NEW GAME
            this.btnNewGame.Text = "Nova igra";
            this.btnNewGame.Location = new System.Drawing.Point(420, 18);
            this.btnNewGame.Size = new System.Drawing.Size(100, 35);
            this.btnNewGame.BackColor = System.Drawing.Color.Orange;
            this.btnNewGame.ForeColor = System.Drawing.Color.White;
            this.btnNewGame.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewGame.Click += new System.EventHandler(this.btnNewGame_Click);

            // RESTART
            this.btnRestart.Text = "Restart";
            this.btnRestart.Location = new System.Drawing.Point(530, 18);
            this.btnRestart.Size = new System.Drawing.Size(100, 35);
            this.btnRestart.BackColor = System.Drawing.Color.IndianRed;
            this.btnRestart.ForeColor = System.Drawing.Color.White;
            this.btnRestart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRestart.Click += new System.EventHandler(this.btnRestart_Click);

            this.panelInput.Controls.Add(this.txtLetter);
            this.panelInput.Controls.Add(this.btnGuess);
            this.panelInput.Controls.Add(this.txtWordGuess);
            this.panelInput.Controls.Add(this.btnGuessWord);
            this.panelInput.Controls.Add(this.btnNewGame);
            this.panelInput.Controls.Add(this.btnRestart);

            // =========================
            // FORM ADD
            // =========================
            this.Controls.Add(this.panelInput);
            this.Controls.Add(this.panelGame);
            this.Controls.Add(this.panelTop);

            this.ResumeLayout(false);
        }
    }
}