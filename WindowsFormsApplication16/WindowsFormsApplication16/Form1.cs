using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.IO;
using System.Drawing;

namespace WindowsFormsApplication16
{
    public partial class Form1 : Form
    {
        private string secretWord;
        private char[] guessedWord;
        private int lives;
        private int attempts;
        private string lastHistory = "-";

        private List<string> words = new List<string>();
        Random random = new Random();

        public Form1()
        {
            InitializeComponent();

            this.KeyPreview = true;

            LoadWordsFromFile();
            StartGame();

            // ENTER SUPPORT
            txtLetter.KeyDown += TxtLetter_KeyDown;
            txtWordGuess.KeyDown += TxtWordGuess_KeyDown;
        }

        // =========================
        // ENTER -> SLOVO
        // =========================
        private void TxtLetter_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnGuess.PerformClick();
                e.SuppressKeyPress = true;
            }
        }

        // =========================
        // ENTER -> REČ
        // =========================
        private void TxtWordGuess_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnGuessWord.PerformClick();
                e.SuppressKeyPress = true;
            }
        }

        // =========================
        // UCITAVANJE RECI
        // =========================
        private void LoadWordsFromFile()
        {
            try
            {
                string path = "reci.txt";

                if (File.Exists(path))
                {
                    words = File.ReadAllLines(path)
                        .Where(x => !string.IsNullOrWhiteSpace(x))
                        .Select(x => x.Trim().ToUpper())
                        .ToList();
                }
                else
                {
                    words = new List<string> { "DEFAULT" };
                }
            }
            catch
            {
                words = new List<string> { "ERROR" };
            }
        }

        // =========================
        // NOVA IGRA
        // =========================
        private void StartGame()
        {
            secretWord = words[random.Next(words.Count)];

            guessedWord = new char[secretWord.Length];

            for (int i = 0; i < guessedWord.Length; i++)
                guessedWord[i] = '_';

            lives = 6;
            attempts = 0;

            UpdateUI();

            txtLetter.Clear();
            txtWordGuess.Clear();
        }

        // =========================
        // UI UPDATE + GLOW
        // =========================
        private void UpdateUI()
        {
            lblLives.Text = "Životi: " + lives;
            lblWord.Text = string.Join(" ", guessedWord);
            lblHistory.Text = "Poslednja igra: " + lastHistory;

            // GLOW EFEKAT
            lblWord.ForeColor = Color.White;

            if (lives <= 2)
                lblLives.ForeColor = Color.Red;
            else
                lblLives.ForeColor = Color.LightGreen;
        }

        // =========================
        // SHAKE ANIMACIJA
        // =========================
        private void ShakeForm()
        {
            var original = this.Location;

            Random r = new Random();

            for (int i = 0; i < 10; i++)
            {
                this.Location = new Point(original.X + r.Next(-5, 5),
                                          original.Y + r.Next(-5, 5));
                System.Threading.Thread.Sleep(15);
            }

            this.Location = original;
        }

        // =========================
        // POGADJANJE SLOVA
        // =========================
        private void btnGuess_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLetter.Text))
                return;

            attempts++;

            char letter = char.ToUpper(txtLetter.Text[0]);

            bool found = false;

            for (int i = 0; i < secretWord.Length; i++)
            {
                if (secretWord[i] == letter)
                {
                    guessedWord[i] = letter;
                    found = true;
                }
            }

            if (!found)
            {
                lives--;
                ShakeForm();
            }

            UpdateUI();

            txtLetter.Clear();
            txtLetter.Focus();

            if (!guessedWord.Contains('_'))
            {
                lastHistory = secretWord + " | " + attempts + " pokušaja";
                StartGame();
                return;
            }

            if (lives <= 0)
            {
                lastHistory = secretWord + " | izgubljeno";
                StartGame();
            }
        }

        // =========================
        // POGADJANJE RECI
        // =========================
        private void btnGuessWord_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtWordGuess.Text))
                return;

            attempts++;

            string guess = txtWordGuess.Text.ToUpper();

            if (guess == secretWord)
            {
                lastHistory = secretWord + " | " + attempts + " pokušaja";
                StartGame();
            }
            else
            {
                lives--;
                ShakeForm();

                if (lives <= 0)
                {
                    lastHistory = secretWord + " | izgubljeno";
                    StartGame();
                }
            }

            UpdateUI();
            txtWordGuess.Clear();
        }

        // =========================
        // NOVA IGRA
        // =========================
        private void btnNewGame_Click(object sender, EventArgs e)
        {
            StartGame();
        }

        // =========================
        // RESTART (SAMO RESET POLJA)
        // =========================
        private void btnRestart_Click(object sender, EventArgs e)
        {
            guessedWord = new char[secretWord.Length];

            for (int i = 0; i < guessedWord.Length; i++)
                guessedWord[i] = '_';

            attempts = 0;

            UpdateUI();

            txtLetter.Clear();
            txtWordGuess.Clear();
        }
    }
}