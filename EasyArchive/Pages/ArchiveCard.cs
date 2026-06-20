using EasyArchive.AddPage;
using EasyArchive.DB;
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

namespace EasyArchive.Pages
{
    public partial class ArchiveCard : UserControl
    {
        EasyArchiveEntities db = new EasyArchiveEntities();
        Archive archive ;
        public ArchiveCard()
        {
            InitializeComponent();
        }

        public void SetData(int id ,string name, string number, string department)
        {
            lbID.Text = id.ToString(); ;
            lbTitle.Text = name;
            lbNum.Text = number;
            lbBelow.Text = department;
        }

        private void ArchiveCard_DoubleClick(object sender, EventArgs e)
        {
 
        }

        private void pictureBox1_DoubleClick(object sender, EventArgs e)
        {
            FrmMain frm = Application.OpenForms["FrmMain"] as FrmMain;
            UCManagmentFiles ucFileMang = new UCManagmentFiles();
            ucFileMang.lbArchive.Text = lbTitle.Text;
            ucFileMang.IdDept = int.Parse(lbID.Text);
            ucFileMang.DepName = lbBelow.Text;
            ucFileMang.LoadArchiveData(lbBelow.Text);
            ucFileMang.txtSearchFile.PlaceholderText = $"ابحث في أرشيف {lbTitle.Text}";
            frm.LoadPages(ucFileMang);
        }

        public void Edit()
        {
          
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
           
        }

        private void guna2ContextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void تعديلToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmAddArchive frmedit = new FrmAddArchive();
            frmedit.btnAdd.Text = "تـعـديـل الـمـلـف";
            frmedit.id = int.Parse(lbID.Text);
            frmedit.op = 1;
           // frmedit.archivePage = this;
            frmedit.txtArchiveName.Text = this.lbTitle.Text;
            frmedit.txtDetails.Text = this.lbNum.Text;
            frmedit.ShowDialog();
        }

        private async void حذفToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int id = int.Parse(lbID.Text);
            var current = db.Archives.SingleOrDefault(a => a.Id == id);
            if (current != null)
            {
                FrmSuccess frmWait = new FrmSuccess();
                frmWait.Show();

               await Task.Run (()=> db.Archives.Remove(current));
                db.SaveChanges();
                frmWait.Close();
                FrmSuccessful frm = new FrmSuccessful();
                frm.lbMessage.Text = "تم حذف الملف بنجاح";
                frm.ShowDialog();
            }
 

        }


    }
}
