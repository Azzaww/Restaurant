using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace SMK_Resto
{
    public partial class FrmOrder : Form
    {
        private SqlConnection connection = new SqlConnection(koneksi.conn);
        private SqlCommand command;
        private SqlDataAdapter adapter;
        private DataTable tabel;
        private int selectedMenuID = -1;

        public FrmOrder()
        {
            InitializeComponent();
            showMenu();
            setupCart();
            tMenuName.Enabled = false;
            Price.Enabled = false;
        }

        private void showMenu()
        {
            try
            {
                connection.Open();
                string sql = "SELECT MenuID, Name, Price, Photo FROM Msmenu";
                command = new SqlCommand(sql, connection);
                adapter = new SqlDataAdapter(command);
                tabel = new DataTable();
                adapter.Fill(tabel);
                dataGridView1.DataSource = tabel;

                // Atur kolom
                dataGridView1.Columns["MenuID"].Visible = false;
                dataGridView1.Columns["Name"].HeaderText = "Menu";
                dataGridView1.Columns["Price"].HeaderText = "Price";
                dataGridView1.Columns["Photo"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal load menu: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }

        private void setupCart()
        {
            if (dataGridView2.Columns.Count == 0)
            {
                dataGridView2.Columns.Add("MenuID", "MenuID");
                dataGridView2.Columns.Add("MenuName", "Menu");
                dataGridView2.Columns.Add("Qty", "Qty");
                dataGridView2.Columns.Add("Price", "Price");
                dataGridView2.Columns.Add("Total", "Total");
                dataGridView2.Columns["MenuID"].Visible = false;
            }
        }


        private void hitungTotal()
        {
            int total = 0;
            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                if (row.Cells["Total"].Value != null)
                    total += Convert.ToInt32(row.Cells["Total"].Value);
            }
            lTotal.Text = total.ToString("N0");
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
            selectedMenuID = Convert.ToInt32(row.Cells["MenuID"].Value);
            tMenuName.Text = row.Cells["Name"].Value.ToString();
            Price.Text = row.Cells["Price"].Value.ToString();

            string photoFile = row.Cells["Photo"].Value.ToString();
            string imagePath = Path.Combine(Application.StartupPath, "images", photoFile);

            if (File.Exists(imagePath))
                pictMenu.Image = Image.FromFile(imagePath);
            else
                pictMenu.Image = null;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (selectedMenuID == -1 || string.IsNullOrWhiteSpace(Qty.Text))
            {
                MessageBox.Show("Pilih menu dan isi jumlah!");
                return;
            }

            if (!int.TryParse(Qty.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Qty harus berupa angka positif!");
                return;
            }


            bool itemExists = false;
            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                if (row.Cells["MenuID"].Value != null && Convert.ToInt32(row.Cells["MenuID"].Value) == selectedMenuID)
                {
                    int currentQty = Convert.ToInt32(row.Cells["Qty"].Value);
                    int price = Convert.ToInt32(row.Cells["Price"].Value);
                    row.Cells["Qty"].Value = currentQty + qty;
                    row.Cells["Total"].Value = (currentQty + qty) * price;
                    itemExists = true;
                    break;
                }
            }

            if (!itemExists)
            {
                int price = int.Parse(Price.Text);
                int total = qty * price;
                dataGridView2.Rows.Add(selectedMenuID, tMenuName.Text, qty, price, total);
            }

            hitungTotal();
            Qty.Clear();
            tMenuName.Clear();
            Price.Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView2.CurrentRow != null)
            {
                dataGridView2.Rows.Remove(dataGridView2.CurrentRow);
                hitungTotal();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // 🔹 Cek isi keranjang
            if (dataGridView2.Rows.Count == 0 || dataGridView2.Rows.Cast<DataGridViewRow>().All(r => r.IsNewRow))
            {
                MessageBox.Show("Keranjang masih kosong!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(koneksi.conn))
            {
                conn.Open();
                SqlTransaction trans = conn.BeginTransaction();

                try
                {
                    // 🔹 Ambil ID dari login
                    string memberID = FormLogin.currentUserID; // ID member dari login
                    string employeeID = "E0003"; // ID pegawai default (misal kasir sistem)

                    // 🔹 Simpan HeaderOrder (OrderID otomatis oleh trigger)
                    string sqlHead = @"
                INSERT INTO HeaderOrder (EmployeeID, MemberID, Date, Payment, Bank)
                VALUES (@emp, @mem, GETDATE(), 'Cash', '-')";

                    SqlCommand cmdHead = new SqlCommand(sqlHead, conn, trans);
                    cmdHead.Parameters.AddWithValue("@emp", employeeID);
                    cmdHead.Parameters.AddWithValue("@mem", memberID);
                    cmdHead.ExecuteNonQuery();

                    // 🔹 Ambil OrderID terbaru
                    string sqlGetID = @"
                SELECT TOP 1 OrderID 
                FROM HeaderOrder 
                WHERE EmployeeID = @emp AND MemberID = @mem
                ORDER BY Date DESC";

                    SqlCommand cmdGetID = new SqlCommand(sqlGetID, conn, trans);
                    cmdGetID.Parameters.AddWithValue("@emp", employeeID);
                    cmdGetID.Parameters.AddWithValue("@mem", memberID);
                    string orderid = cmdGetID.ExecuteScalar()?.ToString();

                    if (string.IsNullOrEmpty(orderid))
                        throw new Exception("Gagal mengambil OrderID terbaru dari HeaderOrder.");

                    // 🔹 Simpan DetailOrder
                    foreach (DataGridViewRow row in dataGridView2.Rows)
                    {
                        if (row.IsNewRow) continue;

                        string sqlDetail = @"
                    INSERT INTO DetailOrder (OrderID, MenuID, Qty, Price, Status)
                    VALUES (@oid, @mid, @qty, @price, 'Pending')";

                        SqlCommand cmdDetail = new SqlCommand(sqlDetail, conn, trans);
                        cmdDetail.Parameters.AddWithValue("@oid", orderid);
                        cmdDetail.Parameters.AddWithValue("@mid", row.Cells["MenuID"].Value);
                        cmdDetail.Parameters.AddWithValue("@qty", row.Cells["Qty"].Value);
                        cmdDetail.Parameters.AddWithValue("@price", row.Cells["Price"].Value);
                        cmdDetail.ExecuteNonQuery();
                    }

                    trans.Commit();
                    MessageBox.Show("Order berhasil disimpan!");
                    dataGridView2.Rows.Clear();
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    MessageBox.Show("Gagal menyimpan order: " + ex.Message);
                }
            }

        }
    }
}
