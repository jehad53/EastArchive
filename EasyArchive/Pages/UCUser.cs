using EasyArchive.AddPage;
using EasyArchive.DB;
using EasyArchive.Messages;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.Core;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EasyArchive.Pages
{
    public partial class UCUser : UserControl
    {

        EasyArchiveEntities db = new EasyArchiveEntities();
        public UCUser()
        {
            InitializeComponent();
            LoadData();
        }

        private void dgvDepartments_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try 
            { 
            if (e.RowIndex >= 0)
            {
                btnEdit.Enabled = true;
                btnDelete.Enabled = true;
            }
            else
            {
                MessageBox.Show("يرجى التأكد من اختيار المستخدم", "خطأ في تحديد البيانات", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            }
            catch 
            {
              return;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            FrmUsers frmAddUser = new FrmUsers();

            frmAddUser.op = 0;
            frmAddUser.userpage = this;
            frmAddUser.ShowDialog();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            FrmUsers frmUser = new FrmUsers();
            frmUser.btnAddOrEdit.Text = "تعديل بيانات المستخدم";
            frmUser.op = 1;
            frmUser.id = int.Parse(dgvUsers.CurrentRow.Cells[0].Value.ToString());
            frmUser.userpage = this;
            frmUser.txtFullName.Text = dgvUsers.CurrentRow.Cells[1].Value.ToString();
            frmUser.txtUsername.Text = dgvUsers.CurrentRow.Cells[2].Value.ToString();
            frmUser.txtPassword.Text = dgvUsers.CurrentRow.Cells[3].Value.ToString();
            frmUser.cmbDept.Text = dgvUsers.CurrentRow.Cells[4].Value.ToString();
            frmUser.cmbRole.Text = dgvUsers.CurrentRow.Cells[5].Value.ToString();
            frmUser.ShowDialog();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        // Method for Refresh Data
        public async void LoadData()
        {
            try
            {
              await Task.Run(() =>this.usersTableAdapter.Fill(this.easyArchiveDataSet1.Users));
            }
            catch(EntitySqlException ) 
            {
                MessageBox.Show("خطأ في تحميل البيانات من الخادم", "تحميل البيانات", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception )
            {
                MessageBox.Show("خطأ في تحميل البيانات", "تحميل البيانات", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvDepartments_DoubleClick(object sender, EventArgs e)
        {
          
        }

        private void dgvDepartments_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0 )
                {
                    btnEdit.Enabled = true;
                    btnDelete.Enabled = true;
                }
                else
                {
                    MessageBox.Show("يرجى التأكد من اختيار القسم", "خطأ في تحديد البيانات", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
            catch
            {

            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
           int id = int.Parse(dgvUsers.CurrentRow.Cells[0].Value.ToString());
            var currentDept = db.Departments.SingleOrDefault(d => d.Id == id);
           if (id > 0 && currentDept != null)
            {
                // Message for Check Delete
                FrmSuccess frmWait = new FrmSuccess();
                frmWait.Show();
                await Task.Run( ()=>  db.Departments.Remove(currentDept)); 
                db.SaveChanges();
                frmWait.Close();
                FrmSuccessful frm = new FrmSuccessful();
                frm.lbMessage.Text = "تم حذف القسم بنجاح";
                frm.ShowDialog();
                LoadData();
                btnEdit.Enabled = false;
                btnDelete.Enabled = false;
            }
        }

        private void btnSetDefaultValues_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.UserId = int.Parse(dgvUsers.CurrentRow.Cells[0].Value.ToString());
            Properties.Settings.Default.FullName = dgvUsers.CurrentRow.Cells[1].Value.ToString();
            Properties.Settings.Default.UserName = dgvUsers.CurrentRow.Cells[2].Value.ToString();
            Properties.Settings.Default.UserDept = dgvUsers.CurrentRow.Cells[4].Value.ToString();
            Properties.Settings.Default.UserRole = dgvUsers.CurrentRow.Cells[5].Value.ToString();
            Properties.Settings.Default.Save();
            MessageBox.Show($"User Id {Properties.Settings.Default.UserId} \n FullName{Properties.Settings.Default.FullName} \n UserName {Properties.Settings.Default.UserName} \n UserDept {Properties.Settings.Default.UserDept} \n UserRole{Properties.Settings.Default.UserRole} ");
        }

        private void usersBindingSource_CurrentChanged(object sender, EventArgs e)
        {

        }
    }
}
