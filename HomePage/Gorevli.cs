using HomePage;
using HomePage.Sidebars;
using System;
using System.Windows.Forms;

namespace LoginForm
{
    public partial class Gorevli : Form
    {
        public Gorevli()
        {
            InitializeComponent();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            AnaSayfa anaSayfa = new AnaSayfa();
            anaSayfa.Show();
            this.Close();
        }
    }
}
