using System;
using System.Collections.Generic;
using System.Media;
using System.Text;

namespace ChatBot
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            SoundPlayer player = new SoundPlayer("david.wav");
            player.Play();
        }
        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            logoArt.Text = File.ReadAllText("ASCII Logo.txt");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            messageInterface messageinterface = new messageInterface();
            messageinterface.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
