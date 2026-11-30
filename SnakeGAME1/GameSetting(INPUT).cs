using System;
using System.Windows.Forms;
using Microsoft.VisualBasic; // For InputBox

namespace SnakeGAME1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Ask player name if not saved
            if (string.IsNullOrEmpty(Properties.Settings.Default.PlayerName))
            {
                string name = Interaction.InputBox("Enter Player Name 👇", "Snake Game");

                if (string.IsNullOrEmpty(name))
                    Application.Exit();

                Properties.Settings.Default.PlayerName = name;
                Properties.Settings.Default.Save();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Always ask player name
            string playerName = Interaction.InputBox("Enter Player Name 👇", "Snake Game");

            if (string.IsNullOrEmpty(playerName))
                return; // Do nothing if cancelled

            int snakeSize = 1;       // Start with 1 segment
            bool walls = true;
            int speed = 100;         // Timer interval in ms

            Form2 game = new Form2(playerName, snakeSize, walls, speed);
            game.FormClosed += (s, args) => this.Show();
            game.Show();
            this.Hide();
        }
    }
    }

