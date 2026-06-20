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
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EasyArchive.AddPage
{
    public partial class FrmAddFile : Form
    {
        EasyArchiveEntities db = new EasyArchiveEntities();
        private List<string> DeptName;
        FrmSuccess frmWait = new FrmSuccess();
        ArchiveFile archiveFile;
        public UCManagmentFiles Filepage;
        public int op = 0;
        public int id;
        public int deptId;
        public string deptName;

        public FrmAddFile()
        {
            InitializeComponent();
            LoadDeptName();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void btnAddOrEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtTitle.Text))
                {
                    FrmAlert frmAlert = new FrmAlert();
                    frmAlert.lbText.Text = "يرجى إدخال عنوان الملف";
                    frmAlert.ShowDialog();
                    return;
                }
                else
                {
                    if (op == 0)  // Add
                    {
                        archiveFile = new ArchiveFile { ArchiveTitle = txtTitle.Text, ArchiveNum = txtNum.Text,ArchiveDate = FileDate.Value, ArchiveSender = txtSender.Text ,ArchiveReciver = txtReciver.Text, ArchiveDetailes = txtDetails.Text, ArchiveId = deptId , ArchiveDept = deptName };
                        frmWait.Show();
                        await Task.Run(() => db.ArchiveFiles.Add(archiveFile));
                        db.SaveChanges();
                        frmWait.Hide();
                        FrmSuccessful frmSuccess = new FrmSuccessful();
                        frmSuccess.lbMessage.Text = "تم إضافة المستند بنجاح"; 
                        frmSuccess.ShowDialog();
                    }
                    else if( op == 1)   //Edit
                    {
                        var currentuser = db.Users.SingleOrDefault(d => d.Id == id);
                       // currentuser.FullName = txtFullName.Text;
                       // currentuser.UserName = txtUsername.Text;
                      //  currentuser.UserPass = txtPassword.Text;
                        currentuser.DptId = deptId;
                   //     currentuser.DeptName = cmbDept.Text;
                       // currentuser.UserRole = cmbRole.Text; 
                        // Department
                        frmWait.Hide();
                        FrmSuccessful frmSuccess = new FrmSuccessful();
                        frmSuccess.lbMessage.Text = "تم التعديل بنجاح";
                        frmSuccess.ShowDialog();
                        await Task.Run(() => db.SaveChanges());
                        this.Close();
                    }
                  //  frmWait.Hide();
                    ClearTools();
                    Filepage.LoadArchiveData(deptName);
                }
            }

            catch (SqlException )
            {
                MessageBox.Show("يرجى التحقق من الاتصال بقاعدة البيانات", "خطأ في قاعدة البيانات", MessageBoxButtons.OK, MessageBoxIcon.Error);
                frmWait.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                frmWait.Hide();
            }
        }

        private void ClearTools()
        {
          //  txtFullName.Clear();
           // txtUsername.Clear();
           // txtPassword.Clear();
           
        }

        private void btnClose2_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        void LoadDeptName()
        {
            try 
            {
              db = new EasyArchiveEntities();
              DeptName = db.Departments.Select(d => d.DepartmentName).ToList();
              //cmbDept.DataSource = DeptName;
            }
            catch { }
        }

        private async void FrmUsers_Load(object sender, EventArgs e)
        {
           await Task.Run(()=> LoadDeptName());
        }

        private void cmbDept_SelectedIndexChanged(object sender, EventArgs e)
        {
            try 
            {
               // var NameSelect = cmbDept.Text;
              //  deptId = db.Departments.Where(d => d.DepartmentName == NameSelect).Select(d => d.Id).FirstOrDefault();
            }
            catch 
            {
                return;
            }
        }

        private void cmbDept_Click(object sender, EventArgs e)
        {
            
        }

        private async void cmbDept_DropDown(object sender, EventArgs e)
        {

        }
    }
}
