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
    public partial class FrmAddArchive : Form
    {
        EasyArchiveEntities db = new EasyArchiveEntities();
        FrmSuccess frmWait = new FrmSuccess();

        Archive archive;
        public int id;
        public int op =0; // this Var for Select Add or Edit if equal 0 then add and if equal 1 then edit
        public Pages.UCArchive archivePage;
        public FrmAddArchive()
        {
            InitializeComponent();
            txtArchiveName.Focus();
            txtDetails.PlaceholderText = "التفاصيل";
        }

        private async void btnAddDepartment_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtArchiveName.Text))
                {
                    FrmAlert frmAlert = new FrmAlert();
                    frmAlert.ShowDialog();
                    txtArchiveName.Focus();
                    return;
                }
                else
                {
                    if (op == 0)  // Add
                    {
                        archive = new Archive { ArchiveName = txtArchiveName.Text, ArchiveDescription = txtDetails.Text , UserName = Properties.Settings.Default.FullName , UserDept = Properties.Settings.Default.UserDept , IdUser = Properties.Settings.Default.UserId , AddDate = DateTime.Now };
                        frmWait.Show();
                        await Task.Run(() => db.Archives.Add(archive));
                        db.SaveChanges();
                        frmWait.Hide();
                        FrmSuccessful frmSuccess = new FrmSuccessful();
                        frmSuccess.ShowDialog();
                    }
                    else  //Edit
                    {
                        var currentarchive = db.Archives.SingleOrDefault(d => d.Id == id);
                        currentarchive.ArchiveName = txtArchiveName.Text;
                        currentarchive.ArchiveDescription = txtDetails.Text;
                        frmWait.Hide();
                        FrmSuccessful frmSuccess = new FrmSuccessful();
                        frmSuccess.lbMessage.Text = "تم التعديل بيانات الملف بنجاح";
                        frmSuccess.ShowDialog();
                        await Task.Run(() => db.SaveChanges());
                        this.Close();
                    }
                    frmWait.Hide();
                    ClearTools();
                    //archivePage.LoadData();
                }
            }

            catch(SqlException )
            {
                MessageBox.Show("يرجى التحقق من الاتصال بقاعدة البيانات","خطأ في قاعدة البيانات",MessageBoxButtons.OK ,MessageBoxIcon.Error);
                frmWait.Hide();
            }
            catch (Exception )
            {
                throw new Exception();
                //MessageBox.Show($"حدث خطأ معين {ex.Message}");
                frmWait.Hide();
            }
       
        }
        private void FrmAddDepartment_Load(object sender, EventArgs e)
        {
        }

        void ClearTools()
        {
            txtArchiveName.Clear();
            txtDetails.Clear();
            txtArchiveName.Focus();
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
                btnAdd.PerformClick();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
