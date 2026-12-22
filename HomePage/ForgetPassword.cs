using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HomePage
{
    public partial class ForgetPassword : Form
    {
        public ForgetPassword()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {
            login login = new login();
            login.Show();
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

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            login login = new login();
            login.Show();
            this.Hide();
        }
        private void pictureBox4_MouseHover(object sender, EventArgs e)
        {
            pictureBox4.BackColor = Color.IndianRed;
        }
        private void pictureBox4_MouseLeave(object sender, EventArgs e)
        {
            pictureBox4.BackColor = Color.White;
        }
        ///fgfrdgfdgtrghtgt
        private void awal_Click(object sender, EventArgs e)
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
        private void dowm_Click(object sender, EventArgs e)
        {
            if (txtpass2.UseSystemPasswordChar == true)
            {
                txtpass2.UseSystemPasswordChar = false;
            }
            else
            {
                txtpass2.UseSystemPasswordChar = true;
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            #region Connection
            string connectionString = @"Data Source=C:\Users\faizu\source\repos\ilimYayma\database.db;Version=3;";
            using (SQLiteConnection con = new SQLiteConnection(connectionString))
            {
                try
                {


                    if (txtpass.Text != txtpass2.Text)
                    {

                        MessageBox.Show("Şifreler uyuşmuyor! Lütfen tekrar deneyin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }




                    con.Open();
                    string checkquery = "UPDATE Login SET Password = @password WHERE UserName = @username";
                    using (SQLiteCommand checkCommand = new SQLiteCommand(checkquery, con))
                    {
                        checkCommand.Parameters.AddWithValue("@username", txtusernam.Text);
                        checkCommand.Parameters.AddWithValue("@password", txtpass.Text);


                        checkCommand.ExecuteNonQuery();
                        MessageBox.Show("Şifre sıfırleme başarlı!", "başarlı", MessageBoxButtons.OK,MessageBoxIcon.Information);

                        login login = new login();
                        login.Show();
                        this.Hide();
                    }


                   
                }
                catch (Exception ex)
                {
                    MessageBox.Show("hata:" + ex.Message);

                }

            }
            #endregion
        }
        private void txtpass_TextChanged(object sender, EventArgs e)
        {
            UpdatePasswordStatus();
        }

        private void txtConfirmPass_TextChanged(object sender, EventArgs e)
        {
            UpdatePasswordStatus();
        }

        private void UpdatePasswordStatus()
        {
            string password = txtpass.Text;
            string confirmPassword = txtpass2.Text;

            // Şifre gücü kontrolü
            if (string.IsNullOrWhiteSpace(password))
            {
                lblconfirm.Text = "Şifre boş olamaz.";
                lblconfirm.ForeColor = Color.Red;
            }
            else if (password.Length < 4)
            {
                lblconfirm.Text = "Şifre çok zayıf.";
                lblconfirm.ForeColor = Color.OrangeRed;
            }
            else if (!password.Any(char.IsUpper) || !password.Any(char.IsLower) || !password.Any(char.IsDigit))
            {
                lblconfirm.Text = "Şifre orta düzeyde.";
                lblconfirm.ForeColor = Color.Orange;
            }
            else
            {
                lblconfirm.Text = "Şifre güçlü.";
                lblconfirm.ForeColor = Color.Green;
            }

            // Şifre uyuşma kontrolü
            if (!string.IsNullOrEmpty(confirmPassword))
            {
                if (password != confirmPassword)
                {
                    lblconfirm.Text = "Şifreler uyuşmuyor.";
                    lblconfirm.ForeColor = Color.Red;
                }
                else if (lblconfirm.Text == "Şifre güçlü.")
                {
                    lblconfirm.Text = "Şifreler eşleşiyor.";
                    lblconfirm.ForeColor = Color.Green;
                }
            }
        }
        private void ForgetPassword_Load(object sender, EventArgs e)
        {

        }
    }
}
