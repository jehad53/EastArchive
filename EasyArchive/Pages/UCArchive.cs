using EasyArchive.AddPage;
using EasyArchive.DB;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.Core;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using EasyArchive.Messages;
namespace EasyArchive.Pages
{
    public partial class UCArchive : UserControl
    {
        EasyArchiveEntities db = new EasyArchiveEntities();

        public UCArchive()
        {
            InitializeComponent();
       
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnAddArchive_Click(object sender, EventArgs e)
        {
            FrmAddArchive frmadddept = new FrmAddArchive();
            frmadddept.btnAdd.Text = "إضافة الملف";
            frmadddept.op = 0;
            frmadddept.archivePage = this;
            frmadddept.ShowDialog();
        }


        // Method for Refresh Data
        public async Task LoadData()
        {
            FrmSuccess waiting = new FrmSuccess();
            waiting.lbMessage.Text = "جاري تحميل الملفات ..";
            waiting.Show();
            waiting.Refresh(); // لضمان ظهوره فوراً



            try
            {
                List<Archive> listArchive = new List<Archive>();
                if (Properties.Settings.Default.UserRole.Trim() == "مدير")
                {
                     listArchive = await Task.Run(() =>
                {
                    return db.Archives.ToList();
                });
                }
                else
                {
                    listArchive = await Task.Run(() =>
                    {
                        return db.Archives.Where(a => a.UserDept == Properties.Settings.Default.UserDept).ToList();
                    });
                }

                flowLayoutPanel1.Controls.Clear();
                flowLayoutPanel1.SuspendLayout();

                foreach (var archive in listArchive)
                {
                    ArchiveCard card = new ArchiveCard();

                    card.SetData(
                        archive.Id,
                        archive.ArchiveName,
                        archive.ArchiveDescription,
                        archive.UserDept
                    );


                    flowLayoutPanel1.Controls.Add(card);
                }

                flowLayoutPanel1.ResumeLayout();
            }
            catch (EntitySqlException)
            {
                MessageBox.Show("خطأ في تحميل البيانات من الخادم", "تحميل البيانات",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception)
            {
                MessageBox.Show("خطأ في تحميل البيانات", "تحميل البيانات",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                waiting.Close();
            }
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadData();
        }

        private async void UCArchive_Load(object sender, EventArgs e)
        {
            await LoadData();
        }
    }
}
