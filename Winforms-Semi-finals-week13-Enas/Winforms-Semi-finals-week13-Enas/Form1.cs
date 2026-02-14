using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Winforms_Semi_finals_week13_Enas
{
    public partial class Form1 : Form
    {

        Dictionary<string, int> _items = new Dictionary<string, int>();
        public Form1()
        {
            InitializeComponent();
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {

            string name = txtName.Text;
            int score = Convert.ToInt32(txtScore.Text);

            Display(name, score);
        }
        void Display(string name, int score)
        {
            lblLeaderboard.Text = name + ": " + score;
            lblHighest.Text = name + ": " + score;
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1.ActiveForm.Close();
        }

        private void helpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Your internet connection might be too slow, or the page might be too busy. U");
        }

        private void tsbStart_Click(object sender, EventArgs e)
        {

        }
    }
}