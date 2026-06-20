using EasyArchive.Messages;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EasyArchive
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void FrmLogin_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
        }

        private void txtUserName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            { 
                txtPasswWord.Focus();
            }
        }

        private void txtPasswWord_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnLogin.PerformClick();
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
         FrmMain frmMain = new FrmMain();
         FrmSuccessful frmSuccess = new FrmSuccessful();
         frmSuccess.lbMessage.Text = "تم تسجيل الدخول بنجاح";
         frmSuccess.ShowDialog();
         frmMain.ShowDialog();
         this.Close();
        }
    }
}
