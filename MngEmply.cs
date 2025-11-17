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
    public partial class MngEmply : UserControl
    {
        public SqlConnection connection = new SqlConnection(koneksi.conn);
        public SqlCommand command;
        public SqlDataAdapter adapter;
        public DataTable tabel;
        public SqlDataReader reader;
        public string EmployeeID;

        public MngEmply()
        {
            InitializeComponent();
            tEmployId.Enabled = false;
            showData();
        }

        public void showData()
        {
            try
            {
                connection.Close();
                connection.Open();

                string sql = "SELECT * FROM Msemployee";

                command = new SqlCommand(sql, connection);
                adapter = new SqlDataAdapter(command);
                tabel = new DataTable();
                adapter.Fill(tabel);

                dataGridView1.DataSource = tabel;
                dataGridView1.Columns[0].HeaderText = "EmployeeId";
                dataGridView1.Columns[1].HeaderText = "Name";
                dataGridView1.Columns[2].HeaderText = "Email";
                dataGridView1.Columns[3].HeaderText = "Password";
                dataGridView1.Columns[4].HeaderText = "Handphone";
                dataGridView1.Columns[5].HeaderText = "Position";


                connection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error at: " + ex.Message);
            }
        }

        public void clear()
        {
            tEmployId.Text = "";
            tName.Text = "";
            tEmail.Text = "";
            tPass.Text = "";
            tHp.Text = "";
            cbPosition.Text = "";

        }

        public void insertData()
        {
            if (!string.IsNullOrEmpty(tName.Text) &&
                !string.IsNullOrEmpty(tEmail.Text) &&
                !string.IsNullOrEmpty(tPass.Text) &&
                !string.IsNullOrEmpty(tHp.Text) &&
                !string.IsNullOrEmpty(cbPosition.Text))
            {
                try
                {
                    connection.Close();
                    connection.Open();

                    string sql = "INSERT INTO Msemployee (Name, Email, Password, Handphone, Position) " +
                                 "VALUES (@Name, @Email, @Password, @Handphone, @Position)";
                    command = new SqlCommand(sql, connection);
                    command.Parameters.AddWithValue("@Name", tName.Text);
                    command.Parameters.AddWithValue("@Email", tEmail.Text);
                    command.Parameters.AddWithValue("@Password", tPass.Text);
                    command.Parameters.AddWithValue("@Handphone", tHp.Text);
                    command.Parameters.AddWithValue("@Position", cbPosition.Text);

                    command.ExecuteNonQuery();

                    MessageBox.Show("Successfully inserted!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    clear();
                    showData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error at: " + ex.Message);
                }
                finally
                {
                    connection.Close();
                }
            }
            else
            {
                MessageBox.Show("Please fill all data before insert!");
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            dataGridView1.CurrentRow.Selected = true;

            tEmployId.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();

            tName.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            tEmail.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            tPass.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
            tHp.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
            cbPosition.Text = dataGridView1.CurrentRow.Cells[5].Value.ToString();

        }

        public void updateData()
        {
            if (dataGridView1.CurrentRow.Selected)
            {
                if (!string.IsNullOrEmpty(tName.Text) &&
                !string.IsNullOrEmpty(tEmail.Text) &&
                !string.IsNullOrEmpty(tPass.Text) &&
                !string.IsNullOrEmpty(tHp.Text) &&
                !string.IsNullOrEmpty(cbPosition.Text))
                {
                    DialogResult result = MessageBox.Show("Are you sure to update?", "Confirmation",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        try
                        {
                            connection.Open();
                            string sql = "UPDATE Msemployee SET Name = @Name, Email = @Email, " +
                                         "Password = @Password, Handphone = @Handphone, Position = @Position " +
                                         "WHERE EmployeeID = @EmployeeID";

                            command = new SqlCommand(sql, connection);
                            command.Parameters.AddWithValue("@Name", tName.Text);
                            command.Parameters.AddWithValue("@Email", tEmail.Text);
                            command.Parameters.AddWithValue("@Password", tPass.Text);
                            command.Parameters.AddWithValue("@Handphone", tHp.Text);
                            command.Parameters.AddWithValue("@Position", cbPosition.Text);
                            command.Parameters.AddWithValue("@EmployeeID", tEmployId.Text);

                            command.ExecuteNonQuery();

                            MessageBox.Show("Successfully updated!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            clear();
                            showData();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error at: " + ex.Message);
                        }
                        finally
                        {
                            connection.Close();
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Please fill all data!");
                }
            }
            else
            {
                MessageBox.Show("Please select the data!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void deleteData()
        {
            if (dataGridView1.CurrentRow.Selected)
            {
                DialogResult result = MessageBox.Show("Are you sure to delete?", "Confirmation",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        connection.Open();
                        string sql = "DELETE FROM Msemployee WHERE EmployeeID = @EmployeeID";
                        command = new SqlCommand(sql, connection);
                        command.Parameters.AddWithValue("@EmployeeID", tEmployId.Text);

                        command.ExecuteNonQuery();

                        MessageBox.Show("Successfully deleted!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        clear();
                        showData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error at: " + ex.Message);
                    }
                    finally
                    {
                        connection.Close();
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select data to delete!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            insertData();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            updateData();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            deleteData();
        }
    }
    }

