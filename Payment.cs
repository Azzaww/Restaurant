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
    public partial class Payment : UserControl
    {
        private SqlConnection connection = new SqlConnection(koneksi.conn);
        private SqlCommand command;
        private SqlDataAdapter adapter;
        private DataTable tabel;

        public Payment()
        {
            InitializeComponent();
            ShowOrderID();
            setupPaymentType();
        }

        private void ShowOrderID()
        {
            try
            {
                connection.Open();
                string sql = "SELECT OrderID FROM HeaderOrder ORDER BY OrderID DESC";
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
                connection.Close ();
                connection.Open();
                string sql = @"
                    SELECT 
                        M.Name AS Menu,
                        D.Qty,
                        D.Price,
                        (D.Qty * D.Price) AS Total
                    FROM DetailOrder D
                    JOIN Msmenu M ON D.MenuID = M.MenuID
                    WHERE D.OrderID = @id";

                command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@id", orderId);
                adapter = new SqlDataAdapter(command);
                tabel = new DataTable();
                adapter.Fill(tabel);

                dataGridView1.DataSource = tabel;

                dataGridView1.Columns[0].HeaderText = "Menu";
                dataGridView1.Columns[1].HeaderText = "Qty";
                dataGridView1.Columns[2].HeaderText = "Price";
                dataGridView1.Columns[3].HeaderText = "Total";

                hitungTotal();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat detail order: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }

        private void hitungTotal()
        {
            int total = 0;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["Total"].Value != null)
                    total += Convert.ToInt32(row.Cells["Total"].Value);
            }

            lTotal.Text = total.ToString("N0");
        }

        private void setupPaymentType()
        {
            cbPay.Items.AddRange(new string[] { "Cash", "Card" });
            cbPay.SelectedIndexChanged += cbPay_SelectedIndexChanged;
            tCardNum.Enabled = false;
            cbBank.Enabled = false;
        }

        private void cbPay_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbPay.SelectedItem.ToString() == "Card")
            {
                tCardNum.Enabled = true;
                cbBank.Enabled = true;
            }
            else
            {
                tCardNum.Enabled = false;
                cbBank.Enabled = false;
                tCardNum.Clear();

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
            if (cbOrderId.SelectedValue == null)
            {
                MessageBox.Show("Pilih Order ID terlebih dahulu!");
                return;
            }

            if (cbPay.SelectedItem == null)
            {
                MessageBox.Show("Pilih tipe pembayaran!");
                return;
            }

            string payment = cbPay.SelectedItem.ToString();
            string bank = payment == "Card" ? cbBank.Text : "-";
            string card = payment == "Card" ? tCardNum.Text : "-";

            try
            {
                connection.Open();

                string sql = @"
                    UPDATE HeaderOrder
                    SET Payment = @pay, Bank = @bank
                    WHERE OrderID = @id";

                command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@pay", payment);
                command.Parameters.AddWithValue("@bank", bank);
                command.Parameters.AddWithValue("@id", cbOrderId.SelectedValue.ToString());
                command.ExecuteNonQuery();

                MessageBox.Show("Pembayaran berhasil disimpan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menyimpan pembayaran: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }
    }
}
