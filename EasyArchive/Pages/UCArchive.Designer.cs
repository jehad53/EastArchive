namespace EasyArchive.Pages
{
    partial class UCArchive
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.flowLayoutPanel2 = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAddArchive = new Guna.UI2.WinForms.Guna2Button();
            this.btnEditArchive = new Guna.UI2.WinForms.Guna2Button();
            this.btnDeleteArchive = new Guna.UI2.WinForms.Guna2Button();
            this.btnPrint = new Guna.UI2.WinForms.Guna2Button();
            this.btnRefresh = new Guna.UI2.WinForms.Guna2Button();
            this.flowLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flowLayoutPanel1.AutoScroll = true;
            this.flowLayoutPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 80);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(855, 559);
            this.flowLayoutPanel1.TabIndex = 0;
            this.flowLayoutPanel1.Paint += new System.Windows.Forms.PaintEventHandler(this.flowLayoutPanel1_Paint);
            // 
            // flowLayoutPanel2
            // 
            this.flowLayoutPanel2.Controls.Add(this.btnAddArchive);
            this.flowLayoutPanel2.Controls.Add(this.btnEditArchive);
            this.flowLayoutPanel2.Controls.Add(this.btnDeleteArchive);
            this.flowLayoutPanel2.Controls.Add(this.btnPrint);
            this.flowLayoutPanel2.Controls.Add(this.btnRefresh);
            this.flowLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowLayoutPanel2.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutPanel2.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.flowLayoutPanel2.Name = "flowLayoutPanel2";
            this.flowLayoutPanel2.Size = new System.Drawing.Size(855, 71);
            this.flowLayoutPanel2.TabIndex = 1;
            // 
            // btnAddArchive
            // 
            this.btnAddArchive.Animated = true;
            this.btnAddArchive.AnimatedGIF = true;
            this.btnAddArchive.AutoRoundedCorners = true;
            this.btnAddArchive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(90)))), ((int)(((byte)(149)))));
            this.btnAddArchive.BorderRadius = 26;
            this.btnAddArchive.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAddArchive.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnAddArchive.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAddArchive.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnAddArchive.FillColor = System.Drawing.Color.Transparent;
            this.btnAddArchive.Font = new System.Drawing.Font("Cairo SemiBold", 10.2F, System.Drawing.FontStyle.Bold);
            this.btnAddArchive.ForeColor = System.Drawing.Color.White;
            this.btnAddArchive.Image = global::EasyArchive.Properties.Resources.folder;
            this.btnAddArchive.ImageAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.btnAddArchive.Location = new System.Drawing.Point(727, 6);
            this.btnAddArchive.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnAddArchive.Name = "btnAddArchive";
            this.btnAddArchive.Size = new System.Drawing.Size(124, 55);
            this.btnAddArchive.TabIndex = 2;
            this.btnAddArchive.Text = "إضافة";
            this.btnAddArchive.Click += new System.EventHandler(this.btnAddArchive_Click);
            // 
            // btnEditArchive
            // 
            this.btnEditArchive.Animated = true;
            this.btnEditArchive.AnimatedGIF = true;
            this.btnEditArchive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(90)))), ((int)(((byte)(149)))));
            this.btnEditArchive.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnEditArchive.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnEditArchive.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnEditArchive.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnEditArchive.Enabled = false;
            this.btnEditArchive.FillColor = System.Drawing.Color.Transparent;
            this.btnEditArchive.Font = new System.Drawing.Font("Cairo SemiBold", 10.2F, System.Drawing.FontStyle.Bold);
            this.btnEditArchive.ForeColor = System.Drawing.Color.White;
            this.btnEditArchive.HoverState.Font = new System.Drawing.Font("Cairo", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditArchive.Image = global::EasyArchive.Properties.Resources.folder;
            this.btnEditArchive.ImageAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.btnEditArchive.Location = new System.Drawing.Point(595, 6);
            this.btnEditArchive.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnEditArchive.Name = "btnEditArchive";
            this.btnEditArchive.PressedColor = System.Drawing.Color.IndianRed;
            this.btnEditArchive.Size = new System.Drawing.Size(124, 55);
            this.btnEditArchive.TabIndex = 3;
            this.btnEditArchive.Text = "تعديل";
            this.btnEditArchive.Visible = false;
            // 
            // btnDeleteArchive
            // 
            this.btnDeleteArchive.Animated = true;
            this.btnDeleteArchive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(90)))), ((int)(((byte)(149)))));
            this.btnDeleteArchive.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnDeleteArchive.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnDeleteArchive.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnDeleteArchive.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnDeleteArchive.Enabled = false;
            this.btnDeleteArchive.FillColor = System.Drawing.Color.Transparent;
            this.btnDeleteArchive.Font = new System.Drawing.Font("Cairo SemiBold", 10.2F, System.Drawing.FontStyle.Bold);
            this.btnDeleteArchive.ForeColor = System.Drawing.Color.White;
            this.btnDeleteArchive.Image = global::EasyArchive.Properties.Resources.folder;
            this.btnDeleteArchive.ImageAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.btnDeleteArchive.Location = new System.Drawing.Point(463, 6);
            this.btnDeleteArchive.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnDeleteArchive.Name = "btnDeleteArchive";
            this.btnDeleteArchive.Size = new System.Drawing.Size(124, 55);
            this.btnDeleteArchive.TabIndex = 4;
            this.btnDeleteArchive.Text = "حذف";
            this.btnDeleteArchive.Visible = false;
            // 
            // btnPrint
            // 
            this.btnPrint.Animated = true;
            this.btnPrint.AutoRoundedCorners = true;
            this.btnPrint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(90)))), ((int)(((byte)(149)))));
            this.btnPrint.BorderRadius = 26;
            this.btnPrint.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnPrint.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnPrint.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnPrint.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnPrint.FillColor = System.Drawing.Color.Transparent;
            this.btnPrint.Font = new System.Drawing.Font("Cairo SemiBold", 10.2F, System.Drawing.FontStyle.Bold);
            this.btnPrint.ForeColor = System.Drawing.Color.White;
            this.btnPrint.Image = global::EasyArchive.Properties.Resources.folder;
            this.btnPrint.ImageAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.btnPrint.Location = new System.Drawing.Point(276, 6);
            this.btnPrint.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(179, 55);
            this.btnPrint.TabIndex = 5;
            this.btnPrint.Text = "طباعة القائمة";
            // 
            // btnRefresh
            // 
            this.btnRefresh.Animated = true;
            this.btnRefresh.AutoRoundedCorners = true;
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(90)))), ((int)(((byte)(149)))));
            this.btnRefresh.BorderRadius = 26;
            this.btnRefresh.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnRefresh.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnRefresh.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnRefresh.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnRefresh.FillColor = System.Drawing.Color.Transparent;
            this.btnRefresh.Font = new System.Drawing.Font("Cairo SemiBold", 10.2F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Image = global::EasyArchive.Properties.Resources.folder;
            this.btnRefresh.ImageAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.btnRefresh.Location = new System.Drawing.Point(88, 6);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(180, 55);
            this.btnRefresh.TabIndex = 6;
            this.btnRefresh.Text = "تحديث القائمة";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // UCArchive
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 32F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.flowLayoutPanel2);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Font = new System.Drawing.Font("Cairo", 10.2F);
            this.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.Name = "UCArchive";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Size = new System.Drawing.Size(855, 639);
            this.Load += new System.EventHandler(this.UCArchive_Load);
            this.flowLayoutPanel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel2;
        private Guna.UI2.WinForms.Guna2Button btnAddArchive;
        private Guna.UI2.WinForms.Guna2Button btnEditArchive;
        private Guna.UI2.WinForms.Guna2Button btnDeleteArchive;
        private Guna.UI2.WinForms.Guna2Button btnPrint;
        private Guna.UI2.WinForms.Guna2Button btnRefresh;
    }
}
