using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HomePage
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            #region Connection
            string connectionString = @"Data Source=C:\Users\faizu\source\repos\ilimYayma\database.db;Version=3;";
            using (SQLiteConnection con = new SQLiteConnection(connectionString))
            {
                try
                {
                    con.Open();
                    string checkquery = "SELECT * FROM Login WHERE UserName= @username AND Password=@password";
                    using (SQLiteCommand checkCommand = new SQLiteCommand(checkquery, con))
                    {
                        checkCommand.Parameters.AddWithValue("@username",txtusernam.Text);
                        checkCommand.Parameters.AddWithValue("@password",txtpass.Text);
                        SQLiteDataReader reader = checkCommand.ExecuteReader();


                        if (reader.HasRows)
                        {



                            AnaSayfa ana = new AnaSayfa();
                            ana.Show();
                            this.Hide();

                        }
                        else
                        {
                            MessageBox.Show("Şifre veya kullancıAdı hatalı");
                            return;
                        }

                        

                        
                    }
                    

                
                }
                catch (Exception ex)
                {
                    MessageBox.Show("hata:" + ex.Message);

                }

            }
            #endregion
        }
        private void login_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
           
            if (txtpass.UseSystemPasswordChar == true)
            {

                txtpass.UseSystemPasswordChar = false;
            }
            else
            {
                txtpass.UseSystemPasswordChar = true;
            }
        }
        #region label Forget Password
        private void label3_Click(object sender, EventArgs e)
        {
            ForgetPassword forget = new ForgetPassword();
            forget.Show();
            this.Hide();
        }
        private void label3_MouseHover(object sender, EventArgs e)
        {
            label3.ForeColor = Color.Blue;
        }
        private void label3_MouseLeave(object sender, EventArgs e)
        {
            label3.ForeColor = Color.Black; 
        }
        #endregion

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void pictureBox6_MouseHover(object sender, EventArgs e)
        {
            pictureBox6.BackColor = Color.IndianRed;
        }
        private void pictureBox6_MouseLeave(object sender, EventArgs e)
        {
            pictureBox6.BackColor = Color.White;
        }
        #region label YArdim 
        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void label1_MouseHover(object sender, EventArgs e)
        {
            label1.ForeColor = Color.Blue;
        }
        private void label1_MouseLeave(object sender, EventArgs e)
        {
            label1.ForeColor = Color.Black;
        }
        #endregion

        private void label5_Click(object sender, EventArgs e)
        {
            
                MessageBox.Show("Sanal klavye bulunamadı.");
           

        }
    }
}
