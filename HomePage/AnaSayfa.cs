using HomePage.Sidebars;
using LoginForm;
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
    public partial class AnaSayfa : Form
    {
       
        #region SideBars
        //Sidebars.AnaSayfaUser anaSayfa = new Sidebars.AnaSayfaUser();
        //Sidebars.OdaYonetemi odaYonetemi = new Sidebars.OdaYonetemi();
       // Sidebars.OdemeYonetemi odemeYonetemi  = new Sidebars.OdemeYonetemi();
      //  Sidebars.OgrenciYonetemi ogrenciYonetemi = new Sidebars.OgrenciYonetemi();

        #endregion

        public AnaSayfa( )
        {
            
            InitializeComponent();
          
        }

        
        private void AnaSayfa_Load(object sender, EventArgs e)
        {
            

            #region iyiGunler  Masaji

            DateTime currentTime = DateTime.Now;

            if (currentTime.Hour >= 1 && currentTime.Hour < 11) label13.Text = "Günaydın,";
            else if (currentTime.Hour >= 11 && currentTime.Hour < 17) label13.Text = "İyi günler,";
            else label13.Text = "İyi akşamlar,";








            #endregion
            #region database connection and DataGridview

            SQLiteConnection connection = new SQLiteConnection(@"Data Source= C:\Users\faizu\source\repos\ilimYayma\database.db; version=3");
            try
            {
                connection.Open();
                string query = "Select  TC,Isim,Soyisim, dogumTarihi, vatandas, Bolum ,Oda, telefonNo,posta  From StudentsManagement ";
                SQLiteCommand command = new SQLiteCommand(query, connection);
                SQLiteDataAdapter adapter = new SQLiteDataAdapter(command);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                command.ExecuteNonQuery();

                dataGridView1.DataSource = dataTable;

                dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

               
                dataGridView1.Columns["Isim"].Width = 160;
                dataGridView1.Columns["Soyisim"].Width = 130;
                dataGridView1.Columns["Oda"].Width = 45;
                dataGridView1.Columns["telefonNo"].Width = 110;
                dataGridView1.Columns["TC"].Width = 110;
                dataGridView1.Columns["Bolum"].Width = 170;
                dataGridView1.Columns["vatandas"].Width = 100;
                dataGridView1.Columns["dogumTarihi"].Width = 110;


            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata", ex.Message);
            }
            #endregion
            #region Count Student
            int countStudent = 0;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {

                if (!row.IsNewRow)
                {
                    countStudent++;
                }




            }
            label4.Text = countStudent.ToString();
            #endregion
        }
        public void LoadUserControl(UserControl userControl)
        {
            panel3.Controls.Clear(); 
            userControl.Dock = DockStyle.Fill; 
            panel3.Controls.Add(userControl); 
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            login login = new login();
            login.Show();
            this.Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            #region SearchBox 
            string search = textBox1.Text;
            try
            {
                SQLiteConnection connection = new SQLiteConnection(@"Data Source= C:\Users\faizu\source\repos\ilimYayma\database.db; version=3");
                connection.Open();

                SQLiteCommand command = new SQLiteCommand("SELECT NO, TC,Isim,Soyisim, dogumTarihi, vatandas, Bolum ,Oda, telefonNo,posta  From StudentsManagement WHERE Isim LIKE @search OR Soyisim LIKE @search OR TC LIKE @search ", connection);
                command.Parameters.AddWithValue("@search", search + "%");
                command.Parameters.AddWithValue("@search", search + "%");
                SQLiteDataAdapter adapter = new SQLiteDataAdapter(command);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                connection.Close();


                dataGridView1.DataSource = dataTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "Hatasi!");
            }
            #endregion
        }








       


        private void btnAnaSayfa_Click(object sender, EventArgs e)
        {
            anabtn.BackColor = Color.IndianRed;
            odembtn.BackColor = SystemColors.Control;
            ogrencibtn.BackColor = SystemColors.Control;
            odabtn.BackColor = SystemColors.Control;

            LoadUserControl(new AnaSayfaUser(this));
           
        }

        private void btnOdaYonetemi_Click(object sender, EventArgs e)
        {
            odabtn.BackColor = Color.IndianRed;
            anabtn.BackColor = SystemColors.Control;
            ogrencibtn.BackColor = SystemColors.Control;
            odembtn.BackColor = SystemColors.Control;



            LoadUserControl(new OdaYonetemi(this));
        }

        private void btnodeme_Click(object sender, EventArgs e)
        {
            odembtn.BackColor = Color.IndianRed;
            anabtn.BackColor =SystemColors.Control;
            ogrencibtn.BackColor = SystemColors.Control;
            odabtn.BackColor = SystemColors.Control;

            
       
            LoadUserControl(new OdemeYonetemi(this));
        }

        private void btnOgrenciYonetemi_Click(object sender, EventArgs e)
        {
            ogrencibtn.BackColor = Color.IndianRed;
            anabtn.BackColor =SystemColors.Control;
            odembtn.BackColor = SystemColors.Control;
            odabtn.BackColor = SystemColors.Control;

            LoadUserControl(new OgrenciYonetemi(this));
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {
            Gorevli gorevli = new Gorevli();
            gorevli.Show();
            this.Close();
            
         
        }

        private void label6_Click(object sender, EventArgs e)
        {
           
        }

        private void label12_Click(object sender, EventArgs e)
        {

        }
    }
}
