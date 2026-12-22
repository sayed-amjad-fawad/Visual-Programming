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

namespace HomePage.Sidebars
{
    public partial class AnaSayfaUser : UserControl
    {
        private AnaSayfa parentForm;
        public AnaSayfaUser(AnaSayfa form)
        {
            parentForm = form;
            InitializeComponent();
            Load += AnaSayfa_Load;
        }
        
        private void AnaSayfa_Load(object sender, EventArgs e)
        {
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

        private void label4_Click(object sender, EventArgs e)
        {
            parentForm.LoadUserControl(new OgrenciYonetemi(parentForm));

        }

        private void label6_Click(object sender, EventArgs e)
        {
            parentForm.LoadUserControl(new OdaYonetemi(parentForm));
        }

        private void label8_Click(object sender, EventArgs e)
        {
            parentForm.LoadUserControl(new OdemeYonetemi(parentForm));
        }

        private void label10_Click(object sender, EventArgs e)
        {
            Gorevli gorevli = new Gorevli();
            gorevli.Show();
            this.Hide();
        }

        private void panel11_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {
   

        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
