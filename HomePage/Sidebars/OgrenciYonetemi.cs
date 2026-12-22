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
    public partial class OgrenciYonetemi : UserControl
    {
        private AnaSayfa parentForm;

        public OgrenciYonetemi(AnaSayfa form)
        {
            parentForm = form;
            InitializeComponent();
            Load += OgrenciYonetemi_Load1;
        }

        private void OgrenciYonetemi_Load1(object sender, EventArgs e)
        {
            #region database connection and DataGridview

            SQLiteConnection connection = new SQLiteConnection(@"Data Source= C:\Users\faizu\source\repos\ilimYayma\database.db; version=3");
            try
            {
                connection.Open();
                string query = "Select *  From StudentsManagement ";
                SQLiteCommand command = new SQLiteCommand(query, connection);
                SQLiteDataAdapter adapter = new SQLiteDataAdapter(command);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                command.ExecuteNonQuery();

                dataGridView1.DataSource = dataTable;

                dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                dataGridView1.Columns["NO"].Width = 30;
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


        }

        private void dataGridView1_SelectionChanged(object sender ,DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {                                           //TC, Isim, Soyisim, dogumTarihi, vatandas, Sinif, Bolum, odeme, ogrenimTuru, Oda, posta, telefonNo
                DataGridViewRow row = this.dataGridView1.Rows[e.RowIndex];

                txtTc.Text = row.Cells["TC"].Value.ToString();
                txtisim.Text = row.Cells["Isim"].Value.ToString();
                txtSoyisim.Text = row.Cells["Soyisim"].Value.ToString();
               // dateTimePickerAdd.Text = row.Cells["dogumTarihi"].Value.ToString();
                txtUlke.Text = row.Cells["vatandas"].Value.ToString();
                comboBoxSinifAdd.Text = row.Cells["Sinif"].Value.ToString();
                txtBolum.Text = row.Cells["Bolum"].Value.ToString();
                comboBoxOgrenimAdd.Text = row.Cells["ogrenimTuru"].Value.ToString();
                txtOdaNumara.Text = row.Cells["Oda"].Value.ToString();
                txtEposta.Text = row.Cells["posta"].Value.ToString();
                txtTelefon.Text = row.Cells["telefonNo"].Value.ToString();
                comboBoxOdeme.Text = row.Cells["odeme"].Value.ToString();


            }
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void TxtTc_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtisim_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSoyisim_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtUlke_TextChanged(object sender, EventArgs e)
        {

        }

        private void OgrenciYonetemi_Load(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            AddStudent();
            dataGridView1.Refresh();
           
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            UpdateStudent();
            dataGridView1.Refresh();
            
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            #region Clear textBoxs
            // Clear table 
            txtTc.Text = string.Empty;
            txtisim.Text = string.Empty;
            txtSoyisim.Text = string.Empty;
            dateTimePickerAdd.Text = string.Empty;
            txtUlke.Text = string.Empty;
            comboBoxSinifAdd.Text = string.Empty;
            txtBolum.Text = string.Empty;
            comboBoxOgrenimAdd.Text = string.Empty;
            txtOdaNumara.Text = string.Empty;
            txtEposta.Text = string.Empty;
            txtTelefon.Text = string.Empty;
            comboBoxOdeme.Text = string.Empty;

            #endregion
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DeleteStudent();
            dataGridView1.Refresh();
        }




        private void AddStudent()
        {

            //is it empty or not! 
            if (string.IsNullOrWhiteSpace(txtTc.Text) || string.IsNullOrWhiteSpace(txtisim.Text) ||
                string.IsNullOrWhiteSpace(txtSoyisim.Text) || string.IsNullOrWhiteSpace(txtUlke.Text) ||
                string.IsNullOrWhiteSpace(comboBoxSinifAdd.Text) || string.IsNullOrWhiteSpace(txtBolum.Text) ||
                string.IsNullOrWhiteSpace(comboBoxOgrenimAdd.Text) || string.IsNullOrWhiteSpace(txtOdaNumara.Text) ||
                string.IsNullOrWhiteSpace(comboBoxOdeme.Text) || string.IsNullOrWhiteSpace(txtEposta.Text) ||
                string.IsNullOrWhiteSpace(txtTelefon.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }






            // daha onceden var mi bu ogrenci controlu 
            string connectionString = @"Data Source=C:\Users\faizu\source\repos\ilimYayma\database.db;Version=3;";
            using (SQLiteConnection con = new SQLiteConnection(connectionString))
            {
                try
                {
                    con.Open();
                    using (SQLiteTransaction transaction = con.BeginTransaction()) // Transaction başlat
                    {
                        //check student query 
                        string checkquery = "SELECT COUNT(*) FROM StudentsManagement WHERE TC=@TC";
                        using (SQLiteCommand checkCommand = new SQLiteCommand(checkquery, con))
                        {
                            checkCommand.Parameters.AddWithValue("@TC", txtTc.Text);
                            int count = Convert.ToInt32(checkCommand.ExecuteScalar());

                            if (count > 0)
                            {
                                MessageBox.Show("Bu öğrenci zaten ekli!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                        }





                        // bos Oda da mi ekleniyor? 
                        string checkOdaquery = "SELECT COUNT(*) FROM StudentsManagement WHERE Oda=@Oda";
                        using (SQLiteCommand checkCommand = new SQLiteCommand(checkOdaquery, con))
                        {
                            checkCommand.Parameters.AddWithValue("@Oda", txtOdaNumara.Text);
                            int countOda = Convert.ToInt32(checkCommand.ExecuteScalar());

                            if (countOda >= 4)
                            {
                                MessageBox.Show($"Oda {txtOdaNumara.Text} dolu! Lütfen başka bir oda seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                        }


                        // inset Student 
                        string addStudentQuery = @"
                        INSERT INTO StudentsManagement (TC, Isim, Soyisim, dogumTarihi, vatandas, Sinif, Bolum, ogrenimTuru, Oda, odeme, posta, telefonNo)
                        VALUES (@TC, @Isim, @Soyisim, @dogumTarihi, @vatandas, @Sinif, @Bolum, @ogrenimTuru, @Oda, @odeme, @posta, @telefonNo)";

                     


                        try
                        {
                            // Öğrenci ekleme
                            string birthday = dateTimePickerAdd.Value.ToString("yyyy-MM-dd");
                            using (SQLiteCommand cmd = new SQLiteCommand(addStudentQuery, con))
                            {
                                cmd.Parameters.AddWithValue("@TC", txtTc.Text);
                                cmd.Parameters.AddWithValue("@Isim", txtisim.Text);
                                cmd.Parameters.AddWithValue("@Soyisim", txtSoyisim.Text);
                                cmd.Parameters.AddWithValue("@dogumTarihi", birthday);
                                cmd.Parameters.AddWithValue("@vatandas", txtUlke.Text);
                                cmd.Parameters.AddWithValue("@Sinif", comboBoxSinifAdd.Text);
                                cmd.Parameters.AddWithValue("@Bolum", txtBolum.Text);
                                cmd.Parameters.AddWithValue("@ogrenimTuru", comboBoxOgrenimAdd.Text);
                                cmd.Parameters.AddWithValue("@Oda", txtOdaNumara.Text);
                                cmd.Parameters.AddWithValue("@odeme", "Yapılmadı");
                                cmd.Parameters.AddWithValue("@posta", txtEposta.Text);
                                cmd.Parameters.AddWithValue("@telefonNo", txtTelefon.Text);

                                cmd.ExecuteNonQuery();
                            }

                            // `StudentTC` için AyOdeme tablosuna kayıt ekleme
                          /*  using (SQLiteCommand ayCmd = new SQLiteCommand(addAyOdemeQuery, con))
                            {
                                ayCmd.Parameters.AddWithValue("@StudentTC", txtTc.Text);
                                ayCmd.ExecuteNonQuery();
                            }
                          */
                            transaction.Commit();

                            MessageBox.Show("Öğrenci başarıyla eklendi ve ödeme bilgileri oluşturuldu.");
                        }
                        catch (Exception ex)
                        {

                            MessageBox.Show("Hata: " + ex.Message);
                        }

                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);

                }
            }

        }       
 
        private void UpdateStudent()
        {
            if (string.IsNullOrWhiteSpace(txtTc.Text))
            {
                MessageBox.Show("Lütfen güncellenecek öğrenci TC'sini girin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            // bos Oda da mi ekleniyor? 
            string connectionString = @"Data Source=C:\Users\faizu\source\repos\ilimYayma\database.db;Version=3;";
            SQLiteConnection connection = new SQLiteConnection(connectionString);
            connection.Open();
            string checkOdaquery = "SELECT COUNT(*) FROM StudentsManagement WHERE Oda=@Oda";
            using (SQLiteCommand checkCommand = new SQLiteCommand(checkOdaquery,connection))
            {
                checkCommand.Parameters.AddWithValue("@Oda", txtOdaNumara.Text);
                int countOda = Convert.ToInt32(checkCommand.ExecuteScalar());

                if (countOda >= 4)
                {
                    MessageBox.Show($"Oda {txtOdaNumara.Text} dolu! Lütfen başka bir oda seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }


            string updateQuery = @"
                UPDATE StudentsManagement
                SET Isim = @Isim, Soyisim = @Soyisim, dogumTarihi = @dogumTarihi, vatandas = @vatandas,
                    Sinif = @Sinif, Bolum = @Bolum, ogrenimTuru = @ogrenimTuru, Oda = @Oda,
                    odeme = @odeme, posta = @posta, telefonNo = @telefonNo
                WHERE TC = @TC";

            using (SQLiteConnection con = new SQLiteConnection(@"Data Source=C:\Users\faizu\source\repos\ilimYayma\database.db;Version=3;"))
            {
                con.Open();
                using (SQLiteCommand cmd = new SQLiteCommand(updateQuery, con))
                {
                    cmd.Parameters.AddWithValue("@TC", txtTc.Text);
                    cmd.Parameters.AddWithValue("@Isim", txtisim.Text);
                    cmd.Parameters.AddWithValue("@Soyisim", txtSoyisim.Text);
                    cmd.Parameters.AddWithValue("@dogumTarihi", dateTimePickerAdd.Value.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@vatandas", txtUlke.Text);
                    cmd.Parameters.AddWithValue("@Sinif", comboBoxSinifAdd.Text);
                    cmd.Parameters.AddWithValue("@Bolum", txtBolum.Text);
                    cmd.Parameters.AddWithValue("@ogrenimTuru", comboBoxOgrenimAdd.Text);
                    cmd.Parameters.AddWithValue("@Oda", txtOdaNumara.Text);
                    cmd.Parameters.AddWithValue("@odeme", comboBoxOdeme.Text);
                    cmd.Parameters.AddWithValue("@posta", txtEposta.Text);
                    cmd.Parameters.AddWithValue("@telefonNo", txtTelefon.Text);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    MessageBox.Show(rowsAffected > 0 ? "Öğrenci başarıyla güncellendi." : "Güncelleme işlemi başarısız oldu!");
                }
            }
        }

        private void DeleteStudent()
        {
            if (string.IsNullOrWhiteSpace(txtTc.Text))
            {
                MessageBox.Show("Lütfen silinecek öğrenci TC'sini girin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string deleteQuery = "DELETE FROM StudentsManagement WHERE TC = @TC";

            using (SQLiteConnection con = new SQLiteConnection(@"Data Source=C:\Users\faizu\source\repos\ilimYayma\database.db;Version=3;"))
            {
                con.Open();
                using (SQLiteCommand cmd = new SQLiteCommand(deleteQuery, con))
                {
                    cmd.Parameters.AddWithValue("@TC", txtTc.Text);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    MessageBox.Show(rowsAffected > 0 ? "Öğrenci başarıyla silindi." : "Silme işlemi başarısız oldu!");
                }
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            #region SearchBox 
            string search = textBox1.Text;
            try
            {
                SQLiteConnection connection = new SQLiteConnection(@"Data Source= C:\Users\faizu\source\repos\ilimYayma\database.db; version=3");
                connection.Open();

                SQLiteCommand command = new SQLiteCommand("SELECT * From StudentsManagement WHERE Isim LIKE @search OR Soyisim LIKE @search OR TC LIKE @search ", connection);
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

        
        
    }
}
