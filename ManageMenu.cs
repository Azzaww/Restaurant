using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;

namespace SMK_Resto
{
    public partial class ManageMenu : UserControl
    {
        public SqlConnection connection = new SqlConnection(koneksi.conn);
        public SqlCommand command;
        public SqlDataAdapter adapter;
        public DataTable tabel;
        public SqlDataReader reader;
        public int MenuID;
        string selectedImagePath = "";
        string ImageFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images");

        public ManageMenu()
        {
            InitializeComponent();
            tMenuId.Enabled = false;
            tPhoto.Enabled = false;
            showMenu();
        }

        public void showMenu()
        {
            try
            {
                connection.Close();
                connection.Open();

                string sql = "SELECT * FROM Msmenu";

                command = new SqlCommand(sql, connection);
                adapter = new SqlDataAdapter(command);
                tabel = new DataTable();
                adapter.Fill(tabel);

                dataGridView1.DataSource = tabel;
                dataGridView1.Columns[0].HeaderText = "MenuId";
                dataGridView1.Columns[1].HeaderText = "Name";
                dataGridView1.Columns[2].HeaderText = "Price";
                dataGridView1.Columns[3].HeaderText = "Photo";


                connection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error at: " + ex.Message);
            }
        }

        public void clear()
        {
            tMenuId.Text = "";
            tName.Text = "";
            tPrice.Text = "";
            pictMenu.Image = null;
            selectedImagePath = "";

        }

        public void insertData()
        {
            if (!string.IsNullOrEmpty(tName.Text) &&
                !string.IsNullOrEmpty(tPrice.Text) &&
                !string.IsNullOrEmpty(tPhoto.Text))
            {
                try
                {
                    connection.Close();
                    connection.Open();

                    string sql = "INSERT INTO Msmenu (Name, Price, Photo) VALUES (@Name, @Price, @Photo)";
                    command = new SqlCommand(sql, connection);
                    command.Parameters.AddWithValue("@Name", tName.Text);
                    command.Parameters.AddWithValue("@Price", Convert.ToInt32(tPrice.Text));
                    command.Parameters.AddWithValue("@Photo", Path.GetFileName(selectedImagePath));

                    command.ExecuteNonQuery();

                    MessageBox.Show("Successfully inserted!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CopyImageToFolder();
                    clear();
                    showMenu();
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

            tMenuId.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            tName.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            tPrice.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            tPhoto.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();

            string imagePath = Path.Combine(ImageFolder, tPhoto.Text);
            if (File.Exists(imagePath))
            {
                pictMenu.Image = Image.FromFile(imagePath);
            }
            else
            {
                pictMenu.Image = null;
                
            }
        }

        public void updateData()
        {
            if (dataGridView1.CurrentRow.Selected)
            {
                if (!string.IsNullOrEmpty(tName.Text) &&
                    !string.IsNullOrEmpty(tPrice.Text) &&
                    !string.IsNullOrEmpty(tPhoto.Text))
                {
                    DialogResult result = MessageBox.Show("Are you sure to update?", "Confirmation",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        try
                        {
                            connection.Open();

                            // Tentukan nama foto yang akan disimpan
                            string photoFileName;
                            if (!string.IsNullOrEmpty(selectedImagePath))
                                photoFileName = Path.GetFileName(selectedImagePath); // gambar baru dipilih
                            else
                                photoFileName = tPhoto.Text; // tetap gunakan gambar lama

                            string sql = "UPDATE Msmenu SET Name = @Name, Price = @Price, Photo = @Photo WHERE MenuID = @MenuID";
                            command = new SqlCommand(sql, connection);
                            command.Parameters.AddWithValue("@Name", tName.Text);
                            command.Parameters.AddWithValue("@Price", Convert.ToInt32(tPrice.Text));
                            command.Parameters.AddWithValue("@Photo", photoFileName);
                            command.Parameters.AddWithValue("@MenuID", tMenuId.Text);

                            command.ExecuteNonQuery();

                            // Salin gambar hanya jika user memilih yang baru
                            if (!string.IsNullOrEmpty(selectedImagePath))
                                CopyImageToFolder();

                            MessageBox.Show("Successfully updated!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            clear();
                            showMenu();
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
                        string sql = "DELETE FROM Msmenu WHERE MenuID = @MenuID";
                        command = new SqlCommand(sql, connection);
                        command.Parameters.AddWithValue("@MenuID", tMenuId.Text);

                        command.ExecuteNonQuery();

                        MessageBox.Show("Successfully deleted!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        clear();
                        showMenu();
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

        void CopyImageToFolder()
        {
            if (selectedImagePath != "")
            {
                if (!Directory.Exists(ImageFolder))
                    Directory.CreateDirectory(ImageFolder);

                string destPath = Path.Combine(ImageFolder, Path.GetFileName(selectedImagePath));
                File.Copy(selectedImagePath, destPath, true);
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

        private void btBrowser_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
            ofd.Title = "Select Menu Image";
            ofd.InitialDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images"); 
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                selectedImagePath = ofd.FileName;
                tPhoto.Text = Path.GetFileName(selectedImagePath);
                pictMenu.Image = Image.FromFile(selectedImagePath);
            }
        }
    }
}
