using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace HomePage.Sidebars
{
    public partial class OdemeYonetemi : UserControl
    {
        private AnaSayfa parentForm;
        


        public OdemeYonetemi(AnaSayfa form)
        {
            parentForm = form;
            InitializeComponent();
            Load += OdemeYonetemi_Load;

            


        }
       
        private string selectedMonth = "";

        private void OdemeYonetemi_Load(object sender, EventArgs e)
        {
            #region database connection and DataGridview

            SQLiteConnection connection = new SQLiteConnection(@"Data Source= C:\Users\faizu\source\repos\ilimYayma\database.db; version=3");
            try
            {
                connection.Open();
                string query = "Select TC,Isim,Soyisim, dogumTarihi, vatandas, Bolum ,Oda, telefonNo,posta,odeme From StudentsManagement ";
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

           

            AddButtonColumnToDataGridView();
            LoadPieChart();


        }
       








        private void UpdateChart(string month)
        {
            
            using (SQLiteConnection connection = new SQLiteConnection(@"Data Source= C:\Users\faizu\source\repos\ilimYayma\database.db; version=3"))
            {
                connection.Open();
              
                
                string query = $@" SELECT SUM(CASE WHEN {month} = 'Yapıldı' THEN 1 ELSE 0 END) AS Odenen, SUM(CASE WHEN {month} = 'Yapılmadı' THEN 1 ELSE 0 END) AS Odenmeyen  FROM AyOdeme;";

                SQLiteCommand command = new SQLiteCommand(query, connection);

               
                using (SQLiteDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int odenen = reader.GetInt32(0);   
                        int odenmeyen = reader.GetInt32(1); 

                       
                        UpdatePieChart(odenen, odenmeyen);
                    }
                }
            }
        }
        private void UpdatePieChart(int odenen, int odenmeyen)
        {
            
            chart1.Series.Clear();
            chart1.ChartAreas.Clear();

           
            ChartArea chartArea = new ChartArea("MainArea");
            chart1.ChartAreas.Add(chartArea);

            Series series = new Series("Ödeme Durumu")
            {
                ChartType = SeriesChartType.Pie
            };

            series.Points.AddXY("Ödeyen", odenen);
           series.Points.AddXY("Ödemeyen", odenmeyen);
            

            chart1.Width = 350;  
            chart1.Height = 230; 


            chart1.Palette = ChartColorPalette.BrightPastel;

            
          series.IsValueShownAsLabel = true;
          series.LabelFormat = "#PERCENT"; 
            
           
           chart1.Series.Add(series);
        }

        private void LoadPieChart()
        {
           
            chart1.Series.Clear();
            chart1.ChartAreas.Clear();

          
            ChartArea chartArea = new ChartArea("MainArea");
            chart1.ChartAreas.Add(chartArea);

          
            Series series = new Series("Ödeme Durumu")
            {
                ChartType = SeriesChartType.Pie 
            };

            series.Points.AddXY("Ödeyen", 25);  
            series.Points.AddXY("Ödemeyen", 15);

            chart1.Width = 350;  
            chart1.Height = 230; 

           
            chart1.Series.Add(series);

        
            series.IsValueShownAsLabel = true;
            series.LabelFormat = "#PERCENT"; 


            chart1.Palette = ChartColorPalette.BrightPastel;

            
        }

       
        private void AddButtonColumnToDataGridView()
        {
         
            DataGridViewButtonColumn buttonColumn = new DataGridViewButtonColumn
            {
                Name = "ButtonColumn",
                HeaderText = "Ödeme Yap",
                Text = "Öde",
                UseColumnTextForButtonValue = true
            };

            dataGridView1.Columns.Add(buttonColumn);
            dataGridView1.Columns["ButtonColumn"].DisplayIndex = dataGridView1.Columns.Count - 1;
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
            if (e.ColumnIndex == dataGridView1.Columns["ButtonColumn"].Index && e.RowIndex >= 0)
            {
                
                var studentTC = dataGridView1.Rows[e.RowIndex].Cells["TC"].Value.ToString();

                
                string[] validMonths = {
                                        "Ocak", "Subat", "Mart", "Nisan", "Mayis", "Haziran",
                                         "Temmuz", "Agustos", "Eylul", "Ekim", "Kasim", "Aralık" };

               


               
                UpdatePaymentStatus(studentTC, selectedMonth);

               
                MessageBox.Show($"Ödeme durumu {selectedMonth} ayı için 'Yapıldı' olarak güncellendi.","Ödeme",MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
        }
       

        private void UpdatePaymentStatus(string studentTC, string month)
        {
            string updateQuery = $@"  UPDATE AyOdeme SET {month} = 'Yapıldı'  WHERE StudentTC = @StudentTC";

            using (SQLiteConnection con = new SQLiteConnection(@"Data Source= C:\Users\faizu\source\repos\ilimYayma\database.db; version=3"))
            {
                using (SQLiteCommand cmd = new SQLiteCommand(updateQuery, con))
                {
                    
                    cmd.Parameters.AddWithValue("@StudentTC", studentTC);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

       


        private void LoadPaymentsByMonth(string ay)
        {
            string query = $@"
        SELECT  sm.TC, sm.Isim, sm.Soyisim,sm.dogumTarihi,sm.vatandas, sm.Bolum,sm.oda, sm.telefonNo, sm.posta, ao.{ay} AS OdemeDurumu
        FROM StudentsManagement sm
        INNER JOIN AyOdeme ao ON sm.TC = ao.StudentTC";

            using (SQLiteConnection con = new SQLiteConnection(@"Data Source= C:\Users\faizu\source\repos\ilimYayma\database.db; version=3"))
            {
                using (SQLiteCommand cmd = new SQLiteCommand(query, con))
                {
                    con.Open();
                    using (SQLiteDataAdapter da = new SQLiteDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                       
                        
                        dataGridView1.DataSource = dt;
                        int lastColumnIndex = dataGridView1.Columns.Count - 1;
                        dataGridView1.Columns[lastColumnIndex].DisplayIndex = dataGridView1.Columns.Count - 1;
                        dataGridView1.Columns["ButtonColumn"].DisplayIndex = dataGridView1.Columns.Count - 1;

                    }
                }
            }
            
        }
       









        private void OCAK_Click(object sender, EventArgs e)
        {
            selectedMonth = "Ocak";
            LoadPaymentsByMonth("Ocak");
            UpdateChart("Ocak");


        }

        private void ŞUBAT_Click(object sender, EventArgs e)
        {
            LoadPaymentsByMonth("Subat");
            selectedMonth = "Subat";
            UpdateChart("Subat");
        }

        private void MART_Click(object sender, EventArgs e)
        {
            LoadPaymentsByMonth("Mart");
            selectedMonth = "Mart";
            UpdateChart("Mart");
        }

        private void NİSAN_Click(object sender, EventArgs e)
        {
            LoadPaymentsByMonth("Nisan");
            selectedMonth = "Nisan";
            UpdateChart("Nisan");
        }

        private void MAYIS_Click(object sender, EventArgs e)
        {
            LoadPaymentsByMonth("Mayis");
            selectedMonth = "Mayis";
            UpdateChart("Mayis");

        }

        private void HAZİRAN_Click(object sender, EventArgs e)
        {
            LoadPaymentsByMonth("Haziran");
            selectedMonth = "Haziran";
            UpdateChart("Haziran");
        }

        private void TEMMUZ_Click(object sender, EventArgs e)
        {
            LoadPaymentsByMonth("Temmuz");
            selectedMonth = "Temmuz";
            UpdateChart("Temmuz");
        }

        private void AĞUSTOS_Click(object sender, EventArgs e)
        {
            LoadPaymentsByMonth("Agustos");
            selectedMonth = "Agustos";
            UpdateChart("Agustos");
        }

        private void EYLÜL_Click(object sender, EventArgs e)
        {
            LoadPaymentsByMonth("Eylul");
            selectedMonth = "Eylul";
            UpdateChart("Eylul");
        }

        private void EKİM_Click(object sender, EventArgs e)
        {
            LoadPaymentsByMonth("Ekim");
            selectedMonth = "Ekim";
            UpdateChart("Ekim");
        }

        private void KASIM_Click(object sender, EventArgs e)
        {
            LoadPaymentsByMonth("Kasim");
            selectedMonth = "Kasim";
            UpdateChart("Kasim");
        }

        private void ARALIK_Click(object sender, EventArgs e)
        {
            LoadPaymentsByMonth("Aralik");
            selectedMonth = "Aralik";
            UpdateChart("Aralik");
        }

       

        private void panel3_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }
    }
}
