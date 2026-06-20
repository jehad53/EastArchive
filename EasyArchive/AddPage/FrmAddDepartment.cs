using EasyArchive.DB;
using EasyArchive.Messages;
using EasyArchive.Pages;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EasyArchive.AddPage
{
    public partial class FrmAddDepartment : Form
    {
        EasyArchiveEntities db = new EasyArchiveEntities();
        FrmSuccess frmWait = new FrmSuccess();

        Department department;
        public int id;
        public int op; // this Var for Select Add or Edit if equal 0 then add and if equal 1 then edit
        public Pages.UCDepartment DeptPage;
        public FrmAddDepartment()
        {
            InitializeComponent();
            txtDeptName.Focus();
            txtDetails.PlaceholderText = "التفاصيل";
        }

        private async void btnAddDepartment_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtDeptName.Text))
                {
                    FrmAlert frmAlert = new FrmAlert();
                    frmAlert.ShowDialog();
                    txtDeptName.Focus();
                    return;
                }
                else
                {
                    if (op == 0)  // Add
                    {
                        department = new Department { DepartmentName = txtDeptName.Text, Detailes = txtDetails.Text, CreateDate = DateTime.Now };
                        frmWait.Show();
                        await Task.Run(() => db.Departments.Add(department));
                        db.SaveChanges();
                        frmWait.Hide();
                        FrmSuccessful frmSuccess = new FrmSuccessful();
                        frmSuccess.ShowDialog();
                    }
                    else  //Edit
                    {
                        var currentdept = db.Departments.SingleOrDefault(d => d.Id == id);
                        currentdept.DepartmentName = txtDeptName.Text;
                        currentdept.Detailes = txtDetails.Text;
                        frmWait.Hide();
                        FrmSuccessful frmSuccess = new FrmSuccessful();
                        frmSuccess.lbMessage.Text = "تم التعديل بنجاح";
                        frmSuccess.ShowDialog();
                        await Task.Run(() => db.SaveChanges());
                        this.Close();
                    }
                    frmWait.Hide();
                    ClearTools();
                    DeptPage.LoadData();
                }
            }

            catch(SqlException )
            {
                MessageBox.Show("يرجى التحقق من الاتصال بقاعدة البيانات","خطأ في قاعدة البيانات",MessageBoxButtons.OK ,MessageBoxIcon.Error);
                frmWait.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                frmWait.Hide();
            }
       
        }
        private void FrmAddDepartment_Load(object sender, EventArgs e)
        {
        }

        void ClearTools()
        {
            txtDeptName.Clear();
            txtDetails.Clear();
            txtDeptName.Focus();
        }

        private void FrmAddDepartment_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Escape)
            { 
              this.Close();
            }
        }

        private void txtDeptName_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                txtDetails.Focus();
            }
        }

        private void txtDetails_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnAddDepartment.PerformClick();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
