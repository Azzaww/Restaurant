using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SMK_Resto
{
    public partial class FrmCashierNav : Form
    {
        public FrmCashierNav()
        {
            InitializeComponent();
            CashierName.Text = Model.name;
            SidePanel.Height = button1.Height;
            SidePanel.Top = button1.Top;
            payment1.BringToFront();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SidePanel.Height = button1.Height;
            SidePanel.Top = button1.Top;
            payment1.BringToFront();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SidePanel.Height = button1.Height;
            SidePanel.Top = button1.Top;
            changePass1.BringToFront();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
    "Apakah kamu yakin ingin logout?",
    "Konfirmasi Logout",
    MessageBoxButtons.YesNo,
    MessageBoxIcon.Question
);

            if (result == DialogResult.Yes)
            {
                // (Opsional) Hapus session login
                FormLogin.currentUserID = null;

                // Tampilkan kembali form login
                FormLogin loginForm = new FormLogin();
                loginForm.Show();

                // Tutup form saat ini
                this.Close();
            }
        }
    }
}
