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
    public partial class UCDepartment : UserControl
    {

        EasyArchiveEntities db = new EasyArchiveEntities();
        public UCDepartment()
        {
            InitializeComponent();
        }

        private void dgvDepartments_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            FrmAddDepartment frmadddept = new FrmAddDepartment();
            frmadddept.btnAddDepartment.Text = "إضافة القسم";
            frmadddept.op = 0;
            frmadddept.DeptPage = this;
            frmadddept.ShowDialog();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            FrmAddDepartment frmadddept = new FrmAddDepartment();
            frmadddept.btnAddDepartment.Text = "تعديل بيانات القسم";
            frmadddept.op = 1;
            frmadddept.id = int.Parse(dgvDepartments.CurrentRow.Cells[0].Value.ToString());
            frmadddept.DeptPage = this;
            frmadddept.txtDeptName.Text = dgvDepartments.CurrentRow.Cells[1].Value.ToString();
            frmadddept.txtDetails.Text = dgvDepartments.CurrentRow.Cells[2].Value.ToString();
            frmadddept.ShowDialog();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        // Method for Refresh Data
        public void LoadData()
        {
            try
            {
              this.departmentsTableAdapter.Fill(this.easyArchiveDataSet.Departments);

            }
            catch (EntitySqlException ) 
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
           int id = int.Parse(dgvDepartments.CurrentRow.Cells[0].Value.ToString());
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

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void UCDepartment_Load(object sender, EventArgs e)
        {
             LoadData();
        }
    }
}
