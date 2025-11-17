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
    public partial class FormLogin : Form
    {
        public SqlConnection connection = new SqlConnection(koneksi.conn);
        public SqlCommand command;
        public SqlDataAdapter adapter;
        public DataTable tabel;
        public SqlDataReader reader;
        public static string currentUserID;

        public FormLogin()
        {
            InitializeComponent();
        }

        private void btLogin_Click(object sender, EventArgs e)
        {
            try
            {
                connection.Open();

                string sql = "SELECT * FROM [Msemployee] WHERE Email = @Email AND Password = @Password";
                command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@Email", tEmail.Text);
                command.Parameters.AddWithValue("@Password", tPass.Text);

                adapter = new SqlDataAdapter(command);
                tabel = new DataTable();
                adapter.Fill(tabel);

                if (tabel.Rows.Count > 0)
                {
                    foreach (DataRow dr in tabel.Rows)
                    {
                        FormLogin.currentUserID = dr["EmployeeID"].ToString();

                        Model.name = dr["Name"].ToString();

                        if (dr["Position"].ToString() == "Admin")
                        {
                            reader = command.ExecuteReader();
                            reader.Read();


                            this.Hide();
                            new FormAdmNav().Show();
                        }
                        else if (dr["Position"].ToString() == "Chef")
                        {
                            reader = command.ExecuteReader();
                            reader.Read();
                            this.Hide();
                            new FrmChefNav().Show();

                        }

                        else if (dr["Position"].ToString() == "Cashier")
                        {
                            reader = command.ExecuteReader();
                            reader.Read();
                            this.Hide();
                            new FrmCashierNav().Show();
                        }
                    }
                }
                else
                {
                    string sqlMember = "SELECT * FROM [Msmember] WHERE Email = @Email AND Name = @Password";
                    command = new SqlCommand(sqlMember, connection);
                    command.Parameters.AddWithValue("@Email", tEmail.Text);
                    command.Parameters.AddWithValue("@Password", tPass.Text);

                    adapter = new SqlDataAdapter(command);
                    tabel = new DataTable();
                    adapter.Fill(tabel);

                    if (tabel.Rows.Count > 0)
                    {
                        foreach (DataRow dr in tabel.Rows)
                        {
                            FormLogin.currentUserID = dr["MemberID"].ToString();

                            reader = command.ExecuteReader();
                            reader.Read();

                            this.Hide();
                            new FrmOrder().Show();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Email atau password tidak ditemukan!");
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }

        private void btCancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
