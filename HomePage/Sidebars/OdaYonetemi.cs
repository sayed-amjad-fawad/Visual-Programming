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
    public partial class OdaYonetemi : UserControl
    {
        private AnaSayfa parentForm;
        public OdaYonetemi(AnaSayfa form)
        {
            parentForm = form;
            InitializeComponent();
            Load += OdaYonetemi_Load;
        }

        private void OdaYonetemi_Load(object sender, EventArgs e)
        {
           
        }
        private void button10_Click(object sender, EventArgs e)
        {
            label5.Text = "101";                                      
            string connectionString = @"Data Source=C:\Users\faizu\source\repos\ilimYayma\database.db;Version=3;";
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT No,TC, Isim, Soyisim, dogumTarihi, vatandas, Bolum, Oda, posta, telefonNo FROM StudentsManagement WHERE Oda= 101; ";


                    SQLiteCommand command = new SQLiteCommand(query, connection);
                    SQLiteDataAdapter adapter = new SQLiteDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridView1.DataSource = dataTable;


                    dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    dataGridView1.Columns["NO"].Width = 40;
                    dataGridView1.Columns["Oda"].Width = 60;
                    dataGridView1.Columns["telefonNo"].Width = 110;
                    dataGridView1.Columns["TC"].Width = 110;
                    dataGridView1.Columns["Bolum"].Width = 170;




                    connection.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error!" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button9_Click_1(object sender, EventArgs e)
        {
            label5.Text = "102";
            string connectionString = @"Data Source=C:\Users\faizu\source\repos\ilimYayma\database.db;Version=3;";
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT No,TC, Isim, Soyisim, dogumTarihi, vatandas, Bolum, Oda, posta, telefonNo FROM StudentsManagement WHERE Oda= 102; ";


                    SQLiteCommand command = new SQLiteCommand(query, connection);
                    SQLiteDataAdapter adapter = new SQLiteDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridView1.DataSource = dataTable;


                    dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    dataGridView1.Columns["NO"].Width = 40;
                    dataGridView1.Columns["Oda"].Width = 60;
                    dataGridView1.Columns["telefonNo"].Width = 110;
                    dataGridView1.Columns["TC"].Width = 110;
                    dataGridView1.Columns["Bolum"].Width = 170;




                    connection.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error!" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button8_Click_1(object sender, EventArgs e)
        {
            label5.Text = "103";
            string connectionString = @"Data Source=C:\Users\faizu\source\repos\ilimYayma\database.db;Version=3;";
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT No,TC, Isim, Soyisim, dogumTarihi, vatandas, Bolum, Oda, posta, telefonNo FROM StudentsManagement WHERE Oda= 103; ";


                    SQLiteCommand command = new SQLiteCommand(query, connection);
                    SQLiteDataAdapter adapter = new SQLiteDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridView1.DataSource = dataTable;


                    dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    dataGridView1.Columns["NO"].Width = 40;
                    dataGridView1.Columns["Oda"].Width = 60;
                    dataGridView1.Columns["telefonNo"].Width = 110;
                    dataGridView1.Columns["TC"].Width = 110;
                    dataGridView1.Columns["Bolum"].Width = 170;




                    connection.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error!" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button7_Click_1(object sender, EventArgs e)
        {
            label5.Text = "104";
            string connectionString = @"Data Source=C:\Users\faizu\source\repos\ilimYayma\database.db;Version=3;";
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT No,TC, Isim, Soyisim, dogumTarihi, vatandas, Bolum, Oda, posta, telefonNo FROM StudentsManagement WHERE Oda= 104; ";


                    SQLiteCommand command = new SQLiteCommand(query, connection);
                    SQLiteDataAdapter adapter = new SQLiteDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridView1.DataSource = dataTable;


                    dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    dataGridView1.Columns["NO"].Width = 40;
                    dataGridView1.Columns["Oda"].Width = 60;
                    dataGridView1.Columns["telefonNo"].Width = 110;
                    dataGridView1.Columns["TC"].Width = 110;
                    dataGridView1.Columns["Bolum"].Width = 170;




                    connection.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error!" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            label5.Text = "105";
            string connectionString = @"Data Source=C:\Users\faizu\source\repos\ilimYayma\database.db;Version=3;";
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT No,TC, Isim, Soyisim, dogumTarihi, vatandas, Bolum, Oda, posta, telefonNo FROM StudentsManagement WHERE Oda= 105; ";


                    SQLiteCommand command = new SQLiteCommand(query, connection);
                    SQLiteDataAdapter adapter = new SQLiteDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridView1.DataSource = dataTable;


                    dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    dataGridView1.Columns["NO"].Width = 40;
                    dataGridView1.Columns["Oda"].Width = 60;
                    dataGridView1.Columns["telefonNo"].Width = 110;
                    dataGridView1.Columns["TC"].Width = 110;
                    dataGridView1.Columns["Bolum"].Width = 170;




                    connection.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error!" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            label5.Text = "106";
            string connectionString = @"Data Source=C:\Users\faizu\source\repos\ilimYayma\database.db;Version=3;";
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT No,TC, Isim, Soyisim, dogumTarihi, vatandas, Bolum, Oda, posta, telefonNo FROM StudentsManagement WHERE Oda= 106; ";


                    SQLiteCommand command = new SQLiteCommand(query, connection);
                    SQLiteDataAdapter adapter = new SQLiteDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridView1.DataSource = dataTable;


                    dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    dataGridView1.Columns["NO"].Width = 40;
                    dataGridView1.Columns["Oda"].Width = 60;
                    dataGridView1.Columns["telefonNo"].Width = 110;
                    dataGridView1.Columns["TC"].Width = 110;
                    dataGridView1.Columns["Bolum"].Width = 170;




                    connection.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error!" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            label5.Text = "107";
            string connectionString = @"Data Source=C:\Users\faizu\source\repos\ilimYayma\database.db;Version=3;";
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT No,TC, Isim, Soyisim, dogumTarihi, vatandas, Bolum, Oda, posta, telefonNo FROM StudentsManagement WHERE Oda= 107; ";


                    SQLiteCommand command = new SQLiteCommand(query, connection);
                    SQLiteDataAdapter adapter = new SQLiteDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridView1.DataSource = dataTable;


                    dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    dataGridView1.Columns["NO"].Width = 40;
                    dataGridView1.Columns["Oda"].Width = 60;
                    dataGridView1.Columns["telefonNo"].Width = 110;
                    dataGridView1.Columns["TC"].Width = 110;
                    dataGridView1.Columns["Bolum"].Width = 170;




                    connection.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error!" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            label5.Text = "108";
            string connectionString = @"Data Source=C:\Users\faizu\source\repos\ilimYayma\database.db;Version=3;";
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT No,TC, Isim, Soyisim, dogumTarihi, vatandas, Bolum, Oda, posta, telefonNo FROM StudentsManagement WHERE Oda= 108; ";


                    SQLiteCommand command = new SQLiteCommand(query, connection);
                    SQLiteDataAdapter adapter = new SQLiteDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridView1.DataSource = dataTable;


                    dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    dataGridView1.Columns["NO"].Width = 40;
                    dataGridView1.Columns["Oda"].Width = 60;
                    dataGridView1.Columns["telefonNo"].Width = 110;
                    dataGridView1.Columns["TC"].Width = 110;
                    dataGridView1.Columns["Bolum"].Width = 170;




                    connection.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error!" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            label5.Text = "109";
            string connectionString = @"Data Source=C:\Users\faizu\source\repos\ilimYayma\database.db;Version=3;";
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT No,TC, Isim, Soyisim, dogumTarihi, vatandas, Bolum, Oda, posta, telefonNo FROM StudentsManagement WHERE Oda= 109; ";


                    SQLiteCommand command = new SQLiteCommand(query, connection);
                    SQLiteDataAdapter adapter = new SQLiteDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridView1.DataSource = dataTable;


                    dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    dataGridView1.Columns["NO"].Width = 40;
                    dataGridView1.Columns["Oda"].Width = 60;
                    dataGridView1.Columns["telefonNo"].Width = 110;
                    dataGridView1.Columns["TC"].Width = 110;
                    dataGridView1.Columns["Bolum"].Width = 170;




                    connection.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error!" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            label5.Text = "110";
            string connectionString = @"Data Source=C:\Users\faizu\source\repos\ilimYayma\database.db;Version=3;";
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT No,TC, Isim, Soyisim, dogumTarihi, vatandas, Bolum, Oda, posta, telefonNo FROM StudentsManagement WHERE Oda= 110; ";


                    SQLiteCommand command = new SQLiteCommand(query, connection);
                    SQLiteDataAdapter adapter = new SQLiteDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridView1.DataSource = dataTable;


                    dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    dataGridView1.Columns["NO"].Width = 40;
                    dataGridView1.Columns["Oda"].Width = 60;
                    dataGridView1.Columns["telefonNo"].Width = 110;
                    dataGridView1.Columns["TC"].Width = 110;
                    dataGridView1.Columns["Bolum"].Width = 170;




                    connection.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error!" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button20_Click_1(object sender, EventArgs e)
        {
            label5.Text = "201";
            string connectionString = @"Data Source=C:\Users\faizu\source\repos\ilimYayma\database.db;Version=3;";
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT No,TC, Isim, Soyisim, dogumTarihi, vatandas, Bolum, Oda, posta, telefonNo FROM StudentsManagement WHERE Oda= 201; ";


                    SQLiteCommand command = new SQLiteCommand(query, connection);
                    SQLiteDataAdapter adapter = new SQLiteDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridView1.DataSource = dataTable;


                    dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    dataGridView1.Columns["NO"].Width = 40;
                    dataGridView1.Columns["Oda"].Width = 60;
                    dataGridView1.Columns["telefonNo"].Width = 110;
                    dataGridView1.Columns["TC"].Width = 110;
                    dataGridView1.Columns["Bolum"].Width = 170;




                    connection.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error!" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button19_Click_1(object sender, EventArgs e)
        {
            label5.Text = "202";
            string connectionString = @"Data Source=C:\Users\faizu\source\repos\ilimYayma\database.db;Version=3;";
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT No,TC, Isim, Soyisim, dogumTarihi, vatandas, Bolum, Oda, posta, telefonNo FROM StudentsManagement WHERE Oda= 202; ";


                    SQLiteCommand command = new SQLiteCommand(query, connection);
                    SQLiteDataAdapter adapter = new SQLiteDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridView1.DataSource = dataTable;


                    dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    dataGridView1.Columns["NO"].Width = 40;
                    dataGridView1.Columns["Oda"].Width = 60;
                    dataGridView1.Columns["telefonNo"].Width = 110;
                    dataGridView1.Columns["TC"].Width = 110;
                    dataGridView1.Columns["Bolum"].Width = 170;




                    connection.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error!" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button17_Click_1(object sender, EventArgs e)
        {
            label5.Text = "203";
            string connectionString = @"Data Source=C:\Users\faizu\source\repos\ilimYayma\database.db;Version=3;";
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT No,TC, Isim, Soyisim, dogumTarihi, vatandas, Bolum, Oda, posta, telefonNo FROM StudentsManagement WHERE Oda= 203; ";


                    SQLiteCommand command = new SQLiteCommand(query, connection);
                    SQLiteDataAdapter adapter = new SQLiteDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridView1.DataSource = dataTable;


                    dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    dataGridView1.Columns["NO"].Width = 40;
                    dataGridView1.Columns["Oda"].Width = 60;
                    dataGridView1.Columns["telefonNo"].Width = 110;
                    dataGridView1.Columns["TC"].Width = 110;
                    dataGridView1.Columns["Bolum"].Width = 170;




                    connection.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error!" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button15_Click_1(object sender, EventArgs e)
        {
            label5.Text = "204";
            string connectionString = @"Data Source=C:\Users\faizu\source\repos\ilimYayma\database.db;Version=3;";
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT No,TC, Isim, Soyisim, dogumTarihi, vatandas, Bolum, Oda, posta, telefonNo FROM StudentsManagement WHERE Oda= 204; ";


                    SQLiteCommand command = new SQLiteCommand(query, connection);
                    SQLiteDataAdapter adapter = new SQLiteDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridView1.DataSource = dataTable;


                    dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    dataGridView1.Columns["NO"].Width = 40;
                    dataGridView1.Columns["Oda"].Width = 60;
                    dataGridView1.Columns["telefonNo"].Width = 110;
                    dataGridView1.Columns["TC"].Width = 110;
                    dataGridView1.Columns["Bolum"].Width = 170;




                    connection.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error!" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button13_Click_1(object sender, EventArgs e)
        {
            label5.Text = "205";
            string connectionString = @"Data Source=C:\Users\faizu\source\repos\ilimYayma\database.db;Version=3;";
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT No,TC, Isim, Soyisim, dogumTarihi, vatandas, Bolum, Oda, posta, telefonNo FROM StudentsManagement WHERE Oda= 205; ";


                    SQLiteCommand command = new SQLiteCommand(query, connection);
                    SQLiteDataAdapter adapter = new SQLiteDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridView1.DataSource = dataTable;


                    dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    dataGridView1.Columns["NO"].Width = 40;
                    dataGridView1.Columns["Oda"].Width = 60;
                    dataGridView1.Columns["telefonNo"].Width = 110;
                    dataGridView1.Columns["TC"].Width = 110;
                    dataGridView1.Columns["Bolum"].Width = 170;




                    connection.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error!" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button11_Click_1(object sender, EventArgs e)
        {
            label5.Text = "206";
            string connectionString = @"Data Source=C:\Users\faizu\source\repos\ilimYayma\database.db;Version=3;";
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT No,TC, Isim, Soyisim, dogumTarihi, vatandas, Bolum, Oda, posta, telefonNo FROM StudentsManagement WHERE Oda= 206; ";


                    SQLiteCommand command = new SQLiteCommand(query, connection);
                    SQLiteDataAdapter adapter = new SQLiteDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridView1.DataSource = dataTable;


                    dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    dataGridView1.Columns["NO"].Width = 40;
                    dataGridView1.Columns["Oda"].Width = 60;
                    dataGridView1.Columns["telefonNo"].Width = 110;
                    dataGridView1.Columns["TC"].Width = 110;
                    dataGridView1.Columns["Bolum"].Width = 170;




                    connection.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error!" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button12_Click_1(object sender, EventArgs e)
        {
            label5.Text = "207";
            string connectionString = @"Data Source=C:\Users\faizu\source\repos\ilimYayma\database.db;Version=3;";
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT No,TC, Isim, Soyisim, dogumTarihi, vatandas, Bolum, Oda, posta, telefonNo FROM StudentsManagement WHERE Oda= 207; ";


                    SQLiteCommand command = new SQLiteCommand(query, connection);
                    SQLiteDataAdapter adapter = new SQLiteDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridView1.DataSource = dataTable;


                    dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    dataGridView1.Columns["NO"].Width = 40;
                    dataGridView1.Columns["Oda"].Width = 60;
                    dataGridView1.Columns["telefonNo"].Width = 110;
                    dataGridView1.Columns["TC"].Width = 110;
                    dataGridView1.Columns["Bolum"].Width = 170;




                    connection.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error!" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button14_Click_1(object sender, EventArgs e)
        {
            label5.Text = "208";
            string connectionString = @"Data Source=C:\Users\faizu\source\repos\ilimYayma\database.db;Version=3;";
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT No,TC, Isim, Soyisim, dogumTarihi, vatandas, Bolum, Oda, posta, telefonNo FROM StudentsManagement WHERE Oda= 208; ";


                    SQLiteCommand command = new SQLiteCommand(query, connection);
                    SQLiteDataAdapter adapter = new SQLiteDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridView1.DataSource = dataTable;


                    dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    dataGridView1.Columns["NO"].Width = 40;
                    dataGridView1.Columns["Oda"].Width = 60;
                    dataGridView1.Columns["telefonNo"].Width = 110;
                    dataGridView1.Columns["TC"].Width = 110;
                    dataGridView1.Columns["Bolum"].Width = 170;




                    connection.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error!" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button16_Click_1(object sender, EventArgs e)
        {
            label5.Text = "209";
            string connectionString = @"Data Source=C:\Users\faizu\source\repos\ilimYayma\database.db;Version=3;";
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT No,TC, Isim, Soyisim, dogumTarihi, vatandas, Bolum, Oda, posta, telefonNo FROM StudentsManagement WHERE Oda= 209; ";


                    SQLiteCommand command = new SQLiteCommand(query, connection);
                    SQLiteDataAdapter adapter = new SQLiteDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridView1.DataSource = dataTable;


                    dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    dataGridView1.Columns["NO"].Width = 40;
                    dataGridView1.Columns["Oda"].Width = 60;
                    dataGridView1.Columns["telefonNo"].Width = 110;
                    dataGridView1.Columns["TC"].Width = 110;
                    dataGridView1.Columns["Bolum"].Width = 170;




                    connection.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error!" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button18_Click_1(object sender, EventArgs e)
        {
            label5.Text = "210";
            string connectionString = @"Data Source=C:\Users\faizu\source\repos\ilimYayma\database.db;Version=3;";
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT No,TC, Isim, Soyisim, dogumTarihi, vatandas, Bolum, Oda, posta, telefonNo FROM StudentsManagement WHERE Oda= 210; ";


                    SQLiteCommand command = new SQLiteCommand(query, connection);
                    SQLiteDataAdapter adapter = new SQLiteDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridView1.DataSource = dataTable;


                    dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    dataGridView1.Columns["NO"].Width = 40;
                    dataGridView1.Columns["Oda"].Width = 60;
                    dataGridView1.Columns["telefonNo"].Width = 110;
                    dataGridView1.Columns["TC"].Width = 110;
                    dataGridView1.Columns["Bolum"].Width = 170;




                    connection.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error!" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button30_Click_1(object sender, EventArgs e)
        {
            label5.Text = "301";
            string connectionString = @"Data Source=C:\Users\faizu\source\repos\ilimYayma\database.db;Version=3;";
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT No,TC, Isim, Soyisim, dogumTarihi, vatandas, Bolum, Oda, posta, telefonNo FROM StudentsManagement WHERE Oda= 301; ";


                    SQLiteCommand command = new SQLiteCommand(query, connection);
                    SQLiteDataAdapter adapter = new SQLiteDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridView1.DataSource = dataTable;


                    dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    dataGridView1.Columns["NO"].Width = 40;
                    dataGridView1.Columns["Oda"].Width = 60;
                    dataGridView1.Columns["telefonNo"].Width = 110;
                    dataGridView1.Columns["TC"].Width = 110;
                    dataGridView1.Columns["Bolum"].Width = 170;




                    connection.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error!" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button29_Click_1(object sender, EventArgs e)
        {
            label5.Text = "302";
            string connectionString = @"Data Source=C:\Users\faizu\source\repos\ilimYayma\database.db;Version=3;";
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT No,TC, Isim, Soyisim, dogumTarihi, vatandas, Bolum, Oda, posta, telefonNo FROM StudentsManagement WHERE Oda= 302; ";


                    SQLiteCommand command = new SQLiteCommand(query, connection);
                    SQLiteDataAdapter adapter = new SQLiteDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridView1.DataSource = dataTable;


                    dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    dataGridView1.Columns["NO"].Width = 40;
                    dataGridView1.Columns["Oda"].Width = 60;
                    dataGridView1.Columns["telefonNo"].Width = 110;
                    dataGridView1.Columns["TC"].Width = 110;
                    dataGridView1.Columns["Bolum"].Width = 170;




                    connection.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error!" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button27_Click_1(object sender, EventArgs e)
        {
            label5.Text = "303";
            string connectionString = @"Data Source=C:\Users\faizu\source\repos\ilimYayma\database.db;Version=3;";
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT No,TC, Isim, Soyisim, dogumTarihi, vatandas, Bolum, Oda, posta, telefonNo FROM StudentsManagement WHERE Oda= 303; ";


                    SQLiteCommand command = new SQLiteCommand(query, connection);
                    SQLiteDataAdapter adapter = new SQLiteDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridView1.DataSource = dataTable;


                    dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    dataGridView1.Columns["NO"].Width = 40;
                    dataGridView1.Columns["Oda"].Width = 60;
                    dataGridView1.Columns["telefonNo"].Width = 110;
                    dataGridView1.Columns["TC"].Width = 110;
                    dataGridView1.Columns["Bolum"].Width = 170;




                    connection.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error!" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button25_Click_1(object sender, EventArgs e)
        {
            label5.Text = "304";
            string connectionString = @"Data Source=C:\Users\faizu\source\repos\ilimYayma\database.db;Version=3;";
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT No,TC, Isim, Soyisim, dogumTarihi, vatandas, Bolum, Oda, posta, telefonNo FROM StudentsManagement WHERE Oda= 304; ";


                    SQLiteCommand command = new SQLiteCommand(query, connection);
                    SQLiteDataAdapter adapter = new SQLiteDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridView1.DataSource = dataTable;


                    dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    dataGridView1.Columns["NO"].Width = 40;
                    dataGridView1.Columns["Oda"].Width = 60;
                    dataGridView1.Columns["telefonNo"].Width = 110;
                    dataGridView1.Columns["TC"].Width = 110;
                    dataGridView1.Columns["Bolum"].Width = 170;




                    connection.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error!" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button23_Click_1(object sender, EventArgs e)
        {
            label5.Text = "305";
            string connectionString = @"Data Source=C:\Users\faizu\source\repos\ilimYayma\database.db;Version=3;";
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT No,TC, Isim, Soyisim, dogumTarihi, vatandas, Bolum, Oda, posta, telefonNo FROM StudentsManagement WHERE Oda= 305; ";


                    SQLiteCommand command = new SQLiteCommand(query, connection);
                    SQLiteDataAdapter adapter = new SQLiteDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridView1.DataSource = dataTable;


                    dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    dataGridView1.Columns["NO"].Width = 40;
                    dataGridView1.Columns["Oda"].Width = 60;
                    dataGridView1.Columns["telefonNo"].Width = 110;
                    dataGridView1.Columns["TC"].Width = 110;
                    dataGridView1.Columns["Bolum"].Width = 170;




                    connection.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error!" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button21_Click_1(object sender, EventArgs e)
        {
            label5.Text = "306";
            string connectionString = @"Data Source=C:\Users\faizu\source\repos\ilimYayma\database.db;Version=3;";
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT No,TC, Isim, Soyisim, dogumTarihi, vatandas, Bolum, Oda, posta, telefonNo FROM StudentsManagement WHERE Oda= 306; ";


                    SQLiteCommand command = new SQLiteCommand(query, connection);
                    SQLiteDataAdapter adapter = new SQLiteDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridView1.DataSource = dataTable;


                    dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    dataGridView1.Columns["NO"].Width = 40;
                    dataGridView1.Columns["Oda"].Width = 60;
                    dataGridView1.Columns["telefonNo"].Width = 110;
                    dataGridView1.Columns["TC"].Width = 110;
                    dataGridView1.Columns["Bolum"].Width = 170;




                    connection.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error!" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button22_Click_1(object sender, EventArgs e)
        {
            label5.Text = "307";
            string connectionString = @"Data Source=C:\Users\faizu\source\repos\ilimYayma\database.db;Version=3;";
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT No,TC, Isim, Soyisim, dogumTarihi, vatandas, Bolum, Oda, posta, telefonNo FROM StudentsManagement WHERE Oda= 307; ";


                    SQLiteCommand command = new SQLiteCommand(query, connection);
                    SQLiteDataAdapter adapter = new SQLiteDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridView1.DataSource = dataTable;


                    dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    dataGridView1.Columns["NO"].Width = 40;
                    dataGridView1.Columns["Oda"].Width = 60;
                    dataGridView1.Columns["telefonNo"].Width = 110;
                    dataGridView1.Columns["TC"].Width = 110;
                    dataGridView1.Columns["Bolum"].Width = 170;




                    connection.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error!" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button24_Click_1(object sender, EventArgs e)
        {
            label5.Text = "308";
            string connectionString = @"Data Source=C:\Users\faizu\source\repos\ilimYayma\database.db;Version=3;";
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT No,TC, Isim, Soyisim, dogumTarihi, vatandas, Bolum, Oda, posta, telefonNo FROM StudentsManagement WHERE Oda= 308; ";


                    SQLiteCommand command = new SQLiteCommand(query, connection);
                    SQLiteDataAdapter adapter = new SQLiteDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridView1.DataSource = dataTable;


                    dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    dataGridView1.Columns["NO"].Width = 40;
                    dataGridView1.Columns["Oda"].Width = 60;
                    dataGridView1.Columns["telefonNo"].Width = 110;
                    dataGridView1.Columns["TC"].Width = 110;
                    dataGridView1.Columns["Bolum"].Width = 170;




                    connection.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error!" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button26_Click_1(object sender, EventArgs e)
        {
            label5.Text = "309";
            string connectionString = @"Data Source=C:\Users\faizu\source\repos\ilimYayma\database.db;Version=3;";
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT No,TC, Isim, Soyisim, dogumTarihi, vatandas, Bolum, Oda, posta, telefonNo FROM StudentsManagement WHERE Oda= 309; ";


                    SQLiteCommand command = new SQLiteCommand(query, connection);
                    SQLiteDataAdapter adapter = new SQLiteDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridView1.DataSource = dataTable;


                    dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    dataGridView1.Columns["NO"].Width = 40;
                    dataGridView1.Columns["Oda"].Width = 60;
                    dataGridView1.Columns["telefonNo"].Width = 110;
                    dataGridView1.Columns["TC"].Width = 110;
                    dataGridView1.Columns["Bolum"].Width = 170;




                    connection.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error!" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button28_Click_1(object sender, EventArgs e)
        {
            label5.Text = "310";
            string connectionString = @"Data Source=C:\Users\faizu\source\repos\ilimYayma\database.db;Version=3;";
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT No,TC, Isim, Soyisim, dogumTarihi, vatandas, Bolum, Oda, posta, telefonNo FROM StudentsManagement WHERE Oda= 310; ";


                    SQLiteCommand command = new SQLiteCommand(query, connection);
                    SQLiteDataAdapter adapter = new SQLiteDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridView1.DataSource = dataTable;


                    dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    dataGridView1.Columns["NO"].Width = 40;
                    dataGridView1.Columns["Oda"].Width = 60;
                    dataGridView1.Columns["telefonNo"].Width = 110;
                    dataGridView1.Columns["TC"].Width = 110;
                    dataGridView1.Columns["Bolum"].Width = 170;




                    connection.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error!" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
