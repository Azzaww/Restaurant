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

namespace SMK_Resto
{
    public partial class ViewOrder : UserControl
    {
        private SqlConnection connection = new SqlConnection(koneksi.conn);
        private SqlCommand command;
        private SqlDataAdapter adapter;
        private DataTable tabel;

        public ViewOrder()
        {
            InitializeComponent();
            ShowOrderID();
        }

        private void ShowOrderID()
        {
            try
            {
                connection.Open();
                string sql = "SELECT OrderID FROM HeaderOrder";
                command = new SqlCommand(sql, connection);
                adapter = new SqlDataAdapter(command);
                tabel = new DataTable();
                adapter.Fill(tabel);

                cbOrderId.DataSource = tabel;
                cbOrderId.DisplayMember = "OrderID";
                cbOrderId.ValueMember = "OrderID";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat OrderID: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }

        private void ShowDetailOrder(string orderId)
        {
            try
            {
                connection.Close();
                connection.Open();
                string sql = @"
                    SELECT 
                        M.Name AS Menu,
                        D.Qty,
                        D.Status
                    FROM DetailOrder D
                    JOIN Msmenu M ON D.MenuID = M.MenuID
                    WHERE D.OrderID = @id";

                command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@id", orderId);
                adapter = new SqlDataAdapter(command);
                tabel = new DataTable();
                adapter.Fill(tabel);

                dataGridView1.DataSource = tabel;

                // Hapus kolom combo lama kalau ada
                if (dataGridView1.Columns.Contains("Action"))
                    dataGridView1.Columns.Remove("Action");

                // Tambahkan kolom ComboBox
                DataGridViewComboBoxColumn combo = new DataGridViewComboBoxColumn();
                combo.HeaderText = "Action";
                combo.Name = "Action";
                combo.Items.AddRange("Pending", "Cooking", "Deliver");
                combo.FlatStyle = FlatStyle.Flat;
                dataGridView1.Columns.Add(combo);

                // Isi combo sesuai status awal
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.Cells["Status"].Value != null)
                        row.Cells["Action"].Value = row.Cells["Status"].Value.ToString();
                }

                // Sembunyikan kolom status asli
                if (dataGridView1.Columns.Contains("Status"))
                    dataGridView1.Columns["Status"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal load detail order: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }

        private void cbOrderId_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbOrderId.SelectedValue != null)
            {
                ShowDetailOrder(cbOrderId.SelectedValue.ToString());
            }
        }

        private void btSave_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Tidak ada data untuk disimpan!");
                return;
            }

            try
            {
                connection.Open();
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.IsNewRow) continue;

                    string menuName = row.Cells["Menu"].Value.ToString();
                    string action = row.Cells["Action"].Value?.ToString();

                    if (string.IsNullOrEmpty(action)) continue;

                    string sql = @"
                        UPDATE D
                        SET D.Status = @status
                        FROM DetailOrder D
                        JOIN Msmenu M ON D.MenuID = M.MenuID
                        WHERE D.OrderID = @oid AND M.Name = @mname";

                    command = new SqlCommand(sql, connection);
                    command.Parameters.AddWithValue("@status", action);
                    command.Parameters.AddWithValue("@oid", cbOrderId.SelectedValue.ToString());
                    command.Parameters.AddWithValue("@mname", menuName);
                    command.ExecuteNonQuery();
                }

                MessageBox.Show("Status order berhasil diperbarui!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal update status: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }
    }
}
