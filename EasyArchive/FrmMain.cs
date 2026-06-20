using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using EasyArchive.Pages;
namespace EasyArchive
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
            LoadHome();
        }

        private void LoadHome()
        {
            UCDashboard ucDashboard = new UCDashboard();
            LoadPages(ucDashboard);
        }

        private void guna2ShadowPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void FrmMain_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            { 
                Application.Exit();             
            }
        }

        private void btnMain_Click(object sender, EventArgs e)
        {
           UCDashboard ucDashboard = new UCDashboard();
            LoadPages(ucDashboard);
        }

        public void LoadPages(UserControl uc)
        {
            pnContainer.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            pnContainer.Controls.Add(uc);
        }

        private void pnContainer_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnDepartment_Click(object sender, EventArgs e)
        {
            UCDepartment uCDepartment = new UCDepartment();
            LoadPages(uCDepartment);
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            UCUser uCUser = new UCUser();
            LoadPages(uCUser);
        }

        private void btnArchive_Click(object sender, EventArgs e)
        {
            UCArchive ucArchive = new UCArchive();
            LoadPages(ucArchive);
        }
    }
}
