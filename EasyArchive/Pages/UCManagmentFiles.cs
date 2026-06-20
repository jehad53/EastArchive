using EasyArchive.AddPage;
using EasyArchive.DB;
using EasyArchive.EasyArchiveDataSet1TableAdapters;
using EasyArchive.Messages;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.Core;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EasyArchive.Pages
{
    public partial class UCManagmentFiles : UserControl
    {
        EasyArchiveEntities db = new EasyArchiveEntities();
        int pageNumber = 1;     // رقم الصفحة الحالية (تبدأ من 1)
        int pageSize = 10;      // عدد الصفحات/الأسطر المراد عرضها في الصفحة الواحدة
        int totalPages = 0;     // إجمالي عدد الصفحات المتوفرة (سيتم احتسابه تلقائياً)
        public int IdDept { get; set; }
        public string DepName { get; set; }
        public UCManagmentFiles()
        {
            InitializeComponent();
            //LoadArchiveData();
        }

        public async Task LoadArchiveData(string DetpName)
        {
            FrmSuccess waiting = new FrmSuccess();
            waiting.lbMessage.Text = "جاري تحميل الملفات ..";
            waiting.Show();
            waiting.Refresh();

            try
            {
                string currentUserDept = Properties.Settings.Default.UserDept;
                bool isAdmin = Properties.Settings.Default.UserRole.Trim() == "مدير";

                // 1. حساب إجمالي السجلات المتوفرة في قاعدة البيانات لمعرفة عدد الصفحات
                int totalRecords = 0;
                if (isAdmin)
                {
                    totalRecords = await Task.Run(() => db.ArchiveFiles.Count());
                }
                else
                {
                    totalRecords = await Task.Run(() => db.ArchiveFiles.Where(a => a.ArchiveDept == currentUserDept).Count());
                }

                // حساب إجمالي الصفحات (مثلاً: 25 سجل تقسيم 10 = 3 صفحات)
                totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
                if (totalPages == 0) totalPages = 1; // لضمان عدم ظهور صفحة 0

                // تحديث نص حالة الصفحات للمستخدم
                lbPageStatus.Text = $"صفحة {pageNumber} من {totalPages}";

                // 2. معادلة التخطي (Skip): لمعرفة من أي سطر نبدأ الجلب
                int skipRows = (pageNumber - 1) * pageSize;

                // 3. جلب بيانات الصفحة الحالية فقط
                List<ArchiveFile> listArchive = new List<ArchiveFile>();

                if (isAdmin)
                {
                    listArchive = await Task.Run(() => db.ArchiveFiles
                        .Where(a => a.ArchiveDept == DepName)
                        .OrderBy(a => a.Id) // الترتيب إلزامي قبل استخدام Skip
                        .Skip(skipRows)
                        .Take(pageSize)
                        .ToList());
                }
                else
                {
                    listArchive = await Task.Run(() => db.ArchiveFiles
                        .Where(a => a.ArchiveDept == DepName )
                        .OrderBy(a => a.Id)
                        .Skip(skipRows)
                        .Take(pageSize)
                        .ToList());
                }

                // 4. عرض البيانات في الـ DataGridView
                dgvFiles.AutoGenerateColumns = false;
                dgvFiles.DataSource = listArchive;

                // 5. التحكم في تفعيل وتعطيل الأزرار تلقائياً
                btnPrivious.Enabled = (pageNumber > 1);
                btnNext.Enabled = (pageNumber < totalPages);
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل البيانات: " + ex.Message, "تحميل البيانات", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                waiting.Close();
            }
        }

        private void btnAddFile_Click(object sender, EventArgs e)
        {
            
            FrmAddFile frmaddfile = new FrmAddFile();
            frmaddfile.Filepage = this;
            frmaddfile.deptId = IdDept;
            frmaddfile.deptName = DepName;
            frmaddfile.ShowDialog();
        }

        private void easyArchiveDataSet1BindingSource_CurrentChanged(object sender, EventArgs e)
        {

        }

        private async void btnNext_Click(object sender, EventArgs e)
        {
            if (pageNumber < totalPages)
            {
                pageNumber++; // زيادة رقم الصفحة
                await LoadArchiveData(DepName); // إعادة تحميل البيانات للصفحة الجديدة
            }
        }

        private async void btnPrivious_Click(object sender, EventArgs e)
        {
            if (pageNumber > 1)
            {
                pageNumber--; // تقليل رقم الصفحة
                await LoadArchiveData(DepName); // إعادة تحميل البيانات للصفحة الجديدة
            }
        }
    }
}
