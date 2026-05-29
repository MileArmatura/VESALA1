using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace VesalaGUI
{
    public partial class Form1 : Form
    {
        List<string> reci = new List<string>()
        {
            "programiranje","kompjuter","vesala","algoritam","internet",
            "matematika","fudbal","telefon","monitor","tastatura",
            "student","profesor","banana","jagoda","narandza"
        };

        string tajnaRec;
        char[] pogodjeno;
        List<char> koriscena = new List<char>();
        int pokusaji = 6;

        public Form1()
        {
            InitializeComponent();
            NovaIgra();
        }

        void NovaIgra()
        {
            Random rnd = new Random();
            tajnaRec = reci[rnd.Next(reci.Count)];

            pogodjeno = new string('_', tajnaRec.Length).ToCharArray();
            koriscena.Clear();
            pokusaji = 6;

            UpdateUI();
        }

        void UpdateUI()
        {
            lblRec.Text = string.Join(" ", pogodjeno);
            lblPokusaji.Text = "Pokušaji: " + pokusaji;
            lblKoriscena.Text = "Korišćena slova: " + string.Join(" ", koriscena);
        }

        void CheckGame()
        {
            if (new string(pogodjeno) == tajnaRec)
            {
                MessageBox.Show("POBEDIO SI!");
                NovaIgra();
            }

            if (pokusaji <= 0)
            {
                MessageBox.Show("IZGUBIO SI! Reč je bila: " + tajnaRec);
                NovaIgra();
            }
        }

        private void btnSlovo_Click(object sender, EventArgs e)
        {
            if (txtSlovo.Text == "") return;

            char slovo = txtSlovo.Text.ToLower()[0];
            txtSlovo.Clear();

            if (koriscena.Contains(slovo))
            {
                MessageBox.Show("Već si koristio to slovo!");
                return;
            }

            koriscena.Add(slovo);

            bool pogodak = false;

            for (int i = 0; i < tajnaRec.Length; i++)
            {
                if (tajnaRec[i] == slovo)
                {
                    pogodjeno[i] = slovo;
                    pogodak = true;
                }
            }

            if (!pogodak)
                pokusaji--;

            UpdateUI();
            CheckGame();
        }

        private void btnRec_Click(object sender, EventArgs e)
        {
            if (txtRec.Text == "") return;

            if (txtRec.Text.ToLower() == tajnaRec)
            {
                pogodjeno = tajnaRec.ToCharArray();
                UpdateUI();
                MessageBox.Show("POBEDIO SI!");
                NovaIgra();
            }
            else
            {
                pokusaji--;
                UpdateUI();
                CheckGame();
            }

            txtRec.Clear();
        }

        private void btnNova_Click(object sender, EventArgs e)
        {
            NovaIgra();
        }
    }
}