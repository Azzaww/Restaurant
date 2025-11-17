using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace SMK_Resto
{
    public partial class Report : UserControl
    {
        private SqlConnection connection = new SqlConnection(koneksi.conn);
        private SqlCommand command;
        private SqlDataAdapter adapter;
        private DataTable table;

        public Report()
        {
            InitializeComponent();
            IsiBulan();
            setupChart();
        }

        private void IsiBulan()
        {
            string[] months = System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.MonthNames;
            var validMonths = months.Where(m => !string.IsNullOrEmpty(m)).ToArray();

            cbFrom.Items.AddRange(validMonths);
            cbTo.Items.AddRange(validMonths);

            cbFrom.SelectedIndex = 0;
            cbTo.SelectedIndex = 1;
        }

        private void setupChart()
        {
            chartIncome.Series.Clear();
            chartIncome.Titles.Clear();
            chartIncome.Titles.Add("Income In Million");

            chartIncome.ChartAreas[0].AxisX.Title = "Months";
            chartIncome.ChartAreas[0].AxisY.Title = "Income In Million";
            chartIncome.ChartAreas[0].AxisX.Interval = 1;

        }

        private void btSave_Click(object sender, EventArgs e)
        {
            if (cbFrom.SelectedIndex > cbTo.SelectedIndex)
            {
                MessageBox.Show("Bulan 'From' tidak boleh besar dari 'To' !");
                return;
            }

            int fromMonth = cbFrom.SelectedIndex + 1;
            int toMonth = cbTo.SelectedIndex + 1;

            ShowReport(fromMonth, toMonth);
        }

        private void ShowReport(int fromMonth, int toMonth)
        {
            try
            {
                connection.Open();

                string sql = @"
                    SELECT 
                        DATENAME(MONTH, H.Date) AS [Month],
                        SUM(D.Qty * D.Price) AS [Income]
                    FROM HeaderOrder H
                    JOIN DetailOrder D ON H.OrderID = D.OrderID
                    WHERE MONTH(H.Date) BETWEEN @from AND @to
                    GROUP BY DATENAME(MONTH, H.Date), MONTH(H.Date)
                    ORDER BY MONTH(H.Date)";

                command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@from", fromMonth);
                command.Parameters.AddWithValue("@to", toMonth);

                adapter = new SqlDataAdapter(command);
                table = new DataTable();
                adapter.Fill(table);

                dataGridView1.DataSource = table;
                dataGridView1.Columns[0].HeaderText = "Months";
                dataGridView1.Columns[1].HeaderText = "Income";

                chartIncome.Series.Clear();
                Series series = new Series("Income");
                series.ChartType = SeriesChartType.Column;
                series.Color = System.Drawing.Color.SkyBlue;
                series.IsValueShownAsLabel = true;

                foreach (DataRow row in table.Rows)
                {
                    string month = row["Month"].ToString();
                    decimal income = Convert.ToDecimal(row["Income"]);
                    series.Points.AddXY(month.Substring(0, 3), income);
                }

                chartIncome.Series.Add(series);

            }

            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat laporan" + ex.Message);
            }

            finally
            {
                connection.Close();
            }

        }
    }
}
