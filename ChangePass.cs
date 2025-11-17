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
    public partial class ChangePass : UserControl
    {
        public SqlConnection connection = new SqlConnection(koneksi.conn);
        public SqlCommand command;
        public SqlDataReader reader;

        public ChangePass()
        {
            InitializeComponent();
        }

        private void btSave_Click(object sender, EventArgs e)
        {
            string oldPass = tOldPass.Text.Trim();
            string newPass = tNwPass.Text.Trim();
            string confirmPass = tConfPass.Text.Trim();


            if (string.IsNullOrEmpty(oldPass) || string.IsNullOrEmpty(newPass) || string.IsNullOrEmpty(confirmPass))
            {
                MessageBox.Show("Please fill all fields!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (newPass != confirmPass)
            {
                MessageBox.Show("New password and confirmation do not match!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                connection.Open();

                // Cek apakah old password benar 
                string sqlCheck = "SELECT Password FROM Msemployee WHERE EmployeeID = @EmployeeID";
                command = new SqlCommand(sqlCheck, connection);
                command.Parameters.AddWithValue("@EmployeeID", FormLogin.currentUserID);

                string currentPass = command.ExecuteScalar()?.ToString();

                if (currentPass == null)
                {
                    MessageBox.Show("Employee not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (currentPass != oldPass)
                {
                    MessageBox.Show("Old password is incorrect!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Update password
                string sqlUpdate = "UPDATE Msemployee SET Password = @NewPassword WHERE EmployeeID = @EmployeeID";
                command = new SqlCommand(sqlUpdate, connection);
                command.Parameters.AddWithValue("@NewPassword", newPass);
                command.Parameters.AddWithValue("@EmployeeID", FormLogin.currentUserID);

                command.ExecuteNonQuery();

                MessageBox.Show("Password successfully changed!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

                tOldPass.Clear();
                tNwPass.Clear();
                tConfPass.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error at: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                connection.Close();
            }
        }
    }
}
