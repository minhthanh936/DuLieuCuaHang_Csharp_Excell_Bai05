namespace Bai05
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            menuStrip1 = new MenuStrip();
            thêmMớiToolStripMenuItem = new ToolStripMenuItem();
            tToolStripMenuItem1 = new ToolStripTextBox();
            toolStripComboBox1 = new ToolStripComboBox();
            tìmKiếmTheoToolStripMenuItem = new ToolStripMenuItem();
            menuStrip2 = new MenuStrip();
            toolStripMenuItem1 = new ToolStripMenuItem();
            tToolStripMenuItem = new ToolStripMenuItem();
            tToolStripMenuItem2 = new ToolStripMenuItem();
            fileToolStripMenuItem = new ToolStripMenuItem();
            nhậpToolStripMenuItem = new ToolStripMenuItem();
            nhậpThêmToolStripMenuItem = new ToolStripMenuItem();
            xuấtToolStripMenuItem = new ToolStripMenuItem();
            báoCáoToolStripMenuItem = new ToolStripMenuItem();
            listView2 = new ListView();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            columnHeader1 = new ColumnHeader();
            columnHeader11 = new ColumnHeader();
            columnHeader6 = new ColumnHeader();
            listView1 = new ListView();
            columnHeader5 = new ColumnHeader();
            columnHeader7 = new ColumnHeader();
            columnHeader8 = new ColumnHeader();
            columnHeader9 = new ColumnHeader();
            columnHeader10 = new ColumnHeader();
            openFileDialog1 = new OpenFileDialog();
            saveFileDialog1 = new SaveFileDialog();
            menuStrip1.SuspendLayout();
            menuStrip2.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { thêmMớiToolStripMenuItem, tToolStripMenuItem1, toolStripComboBox1, tìmKiếmTheoToolStripMenuItem });
            menuStrip1.Location = new Point(0, 28);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1149, 36);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            menuStrip1.ItemClicked += menuStrip1_ItemClicked;
            // 
            // thêmMớiToolStripMenuItem
            // 
            thêmMớiToolStripMenuItem.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            thêmMớiToolStripMenuItem.Image = (Image)resources.GetObject("thêmMớiToolStripMenuItem.Image");
            thêmMớiToolStripMenuItem.Name = "thêmMớiToolStripMenuItem";
            thêmMớiToolStripMenuItem.Size = new Size(134, 32);
            thêmMớiToolStripMenuItem.Text = "Thêm Mới";
            thêmMớiToolStripMenuItem.Click += thêmMớiToolStripMenuItem_Click;
            // 
            // tToolStripMenuItem1
            // 
            tToolStripMenuItem1.Alignment = ToolStripItemAlignment.Right;
            tToolStripMenuItem1.Name = "tToolStripMenuItem1";
            tToolStripMenuItem1.Size = new Size(380, 32);
            tToolStripMenuItem1.Click += tToolStripMenuItem1_Click;
            tToolStripMenuItem1.TextChanged += tToolStripMenuItem1_TextChanged;
            // 
            // toolStripComboBox1
            // 
            toolStripComboBox1.Alignment = ToolStripItemAlignment.Right;
            toolStripComboBox1.Items.AddRange(new object[] { "Tên hàng", "Mã hàng" });
            toolStripComboBox1.Name = "toolStripComboBox1";
            toolStripComboBox1.Size = new Size(200, 32);
            // 
            // tìmKiếmTheoToolStripMenuItem
            // 
            tìmKiếmTheoToolStripMenuItem.Alignment = ToolStripItemAlignment.Right;
            tìmKiếmTheoToolStripMenuItem.Name = "tìmKiếmTheoToolStripMenuItem";
            tìmKiếmTheoToolStripMenuItem.Size = new Size(121, 32);
            tìmKiếmTheoToolStripMenuItem.Text = "Tìm kiếm theo:";
            // 
            // menuStrip2
            // 
            menuStrip2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            menuStrip2.ImageScalingSize = new Size(20, 20);
            menuStrip2.Items.AddRange(new ToolStripItem[] { toolStripMenuItem1, fileToolStripMenuItem, báoCáoToolStripMenuItem });
            menuStrip2.Location = new Point(0, 0);
            menuStrip2.Name = "menuStrip2";
            menuStrip2.Size = new Size(1149, 28);
            menuStrip2.TabIndex = 1;
            menuStrip2.Text = "menuStrip2";
            menuStrip2.ItemClicked += menuStrip2_ItemClicked;
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { tToolStripMenuItem, tToolStripMenuItem2 });
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(91, 24);
            toolStripMenuItem1.Text = "Danh sách";
            // 
            // tToolStripMenuItem
            // 
            tToolStripMenuItem.Name = "tToolStripMenuItem";
            tToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.N;
            tToolStripMenuItem.Size = new Size(212, 26);
            tToolStripMenuItem.Text = "Thêm mới";
            tToolStripMenuItem.Click += tToolStripMenuItem_Click;
            // 
            // tToolStripMenuItem2
            // 
            tToolStripMenuItem2.Name = "tToolStripMenuItem2";
            tToolStripMenuItem2.ShortcutKeys = Keys.Delete;
            tToolStripMenuItem2.Size = new Size(212, 26);
            tToolStripMenuItem2.Text = "Xóa hàng";
            tToolStripMenuItem2.Click += tToolStripMenuItem2_Click;
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { nhậpToolStripMenuItem, nhậpThêmToolStripMenuItem, xuấtToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(46, 24);
            fileToolStripMenuItem.Text = "File";
            // 
            // nhậpToolStripMenuItem
            // 
            nhậpToolStripMenuItem.Name = "nhậpToolStripMenuItem";
            nhậpToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.O;
            nhậpToolStripMenuItem.Size = new Size(218, 26);
            nhậpToolStripMenuItem.Text = "Nhập";
            nhậpToolStripMenuItem.Click += nhậpToolStripMenuItem_Click;
            // 
            // nhậpThêmToolStripMenuItem
            // 
            nhậpThêmToolStripMenuItem.Name = "nhậpThêmToolStripMenuItem";
            nhậpThêmToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.A;
            nhậpThêmToolStripMenuItem.Size = new Size(218, 26);
            nhậpThêmToolStripMenuItem.Text = "Nhập thêm";
            nhậpThêmToolStripMenuItem.Click += nhậpThêmToolStripMenuItem_Click;
            // 
            // xuấtToolStripMenuItem
            // 
            xuấtToolStripMenuItem.Name = "xuấtToolStripMenuItem";
            xuấtToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.S;
            xuấtToolStripMenuItem.Size = new Size(218, 26);
            xuấtToolStripMenuItem.Text = "Xuất";
            xuấtToolStripMenuItem.Click += xuấtToolStripMenuItem_Click;
            // 
            // báoCáoToolStripMenuItem
            // 
            báoCáoToolStripMenuItem.Name = "báoCáoToolStripMenuItem";
            báoCáoToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.S;
            báoCáoToolStripMenuItem.Size = new Size(77, 24);
            báoCáoToolStripMenuItem.Text = "Báo cáo";
            báoCáoToolStripMenuItem.Click += báoCáoToolStripMenuItem_Click;
            // 
            // listView2
            // 
            listView2.Columns.AddRange(new ColumnHeader[] { columnHeader2, columnHeader3, columnHeader4, columnHeader1, columnHeader11, columnHeader6 });
            listView2.Dock = DockStyle.Fill;
            listView2.FullRowSelect = true;
            listView2.GridLines = true;
            listView2.Location = new Point(0, 64);
            listView2.Name = "listView2";
            listView2.Size = new Size(1149, 389);
            listView2.TabIndex = 9;
            listView2.UseCompatibleStateImageBehavior = false;
            listView2.View = View.Details;
            listView2.ItemActivate += listView2_ItemActivate;
            listView2.SelectedIndexChanged += listView2_SelectedIndexChanged;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Mã hàng";
            columnHeader2.Width = 120;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Tên hàng";
            columnHeader3.Width = 380;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "Số lượng";
            columnHeader4.Width = 80;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Giá tiền";
            columnHeader1.Width = 160;
            // 
            // columnHeader11
            // 
            columnHeader11.Text = "Tổng tiền";
            columnHeader11.Width = 180;
            // 
            // columnHeader6
            // 
            columnHeader6.Text = "Ghi chú";
            columnHeader6.Width = 220;
            // 
            // listView1
            // 
            listView1.Columns.AddRange(new ColumnHeader[] { columnHeader5, columnHeader7, columnHeader8, columnHeader9, columnHeader10 });
            listView1.FullRowSelect = true;
            listView1.GridLines = true;
            listView1.Location = new Point(283, 139);
            listView1.Name = "listView1";
            listView1.Size = new Size(341, 224);
            listView1.TabIndex = 10;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "Số TT";
            // 
            // columnHeader7
            // 
            columnHeader7.Text = "MSSV";
            columnHeader7.Width = 120;
            // 
            // columnHeader8
            // 
            columnHeader8.Text = "Họ tên";
            columnHeader8.Width = 280;
            // 
            // columnHeader9
            // 
            columnHeader9.Text = "Chuyên ngành";
            columnHeader9.Width = 260;
            // 
            // columnHeader10
            // 
            columnHeader10.Text = "ĐTB";
            columnHeader10.Width = 120;
            // 
            // openFileDialog1
            // 
            openFileDialog1.DefaultExt = "xlsx";
            openFileDialog1.Filter = "Excel (*.xlsx)|*.xlsx|Excel 2003 (*.xls)|*.xls|All files|*.*";
            openFileDialog1.RestoreDirectory = true;
            // 
            // saveFileDialog1
            // 
            saveFileDialog1.DefaultExt = "xlsx";
            saveFileDialog1.Filter = "Excel (*.xlsx)|*.xlsx|Excel 2003 (*.xls)|*.xls|All files|*.*";
            saveFileDialog1.RestoreDirectory = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1149, 453);
            Controls.Add(listView2);
            Controls.Add(menuStrip1);
            Controls.Add(menuStrip2);
            Controls.Add(listView1);
            MainMenuStrip = menuStrip2;
            Name = "Form1";
            Text = "Quản Lý Hàng Hóa (cửa hàng)";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            menuStrip2.ResumeLayout(false);
            menuStrip2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem thêmMớiToolStripMenuItem;
        private MenuStrip menuStrip2;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader6;
        private ToolStripTextBox tToolStripMenuItem1;
        protected internal ListView listView2;
        protected internal ListView listView1;
        private ColumnHeader columnHeader5;
        private ColumnHeader columnHeader7;
        private ColumnHeader columnHeader8;
        private ColumnHeader columnHeader9;
        private ColumnHeader columnHeader10;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem tToolStripMenuItem;
        private ToolStripMenuItem tToolStripMenuItem2;
        private ColumnHeader columnHeader1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem nhậpToolStripMenuItem;
        private ToolStripMenuItem xuấtToolStripMenuItem;
        private ColumnHeader columnHeader11;
        private OpenFileDialog openFileDialog1;
        private SaveFileDialog saveFileDialog1;
        private ToolStripComboBox toolStripComboBox1;
        private ToolStripMenuItem báoCáoToolStripMenuItem;
        private ToolStripMenuItem nhậpThêmToolStripMenuItem;
        private ToolStripMenuItem tìmKiếmTheoToolStripMenuItem;
    }
}
