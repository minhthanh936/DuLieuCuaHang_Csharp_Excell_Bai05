using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Collections;
using System.Diagnostics;
using System.IO;
using OfficeOpenXml.Style;
using OfficeOpenXml;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
using System;
using System.Security.Policy;

namespace Bai05
{
    public partial class Form1 : Form
    {
        /*public string a1;
        public string a2;
        public string a3;
        public string a4;
        public bool a5 = false;*/
        public List<TUOP> a = new List<TUOP>();
        //public TUOP[] a = new TUOP[100000];
        public TUOP Tong = new TUOP();
        //public int num = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void thêmMớiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ListViewItem item = new ListViewItem();
            Form2 form2 = new Form2(this);
            form2.ShowDialog();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void tToolStripMenuItem1_TextChanged(object sender, EventArgs e)
        {
            /*for (int i = 0; i <= listView2.Items.Count - 1; i++)
            {
                listView2.Items.Remove(listView2.Items[i]);
                listView1.Items.Add(listView2.Items[i]);
            }
            if (string.IsNullOrWhiteSpace(tToolStripMenuItem1.Text))
            {
                for (int i = 0; i <= listView1.Items.Count - 1; i++)
                {
                    listView2.Items.Add(listView1.Items[i]);
                }
            }
            for (int i = 0; i <= listView2.Items.Count - 1; i++)
            {
                foreach (ListViewItem.ListViewSubItem subitem1 in listView2.Items[i].SubItems)
                {
                    if (!subitem1.Text.Equals(tToolStripMenuItem1.Text))
                    {
                        listView1.Items.Add(listView2.Items[i]);
                    }
                }
            }*/
            int num = a.Count;
            if (toolStripComboBox1.Text == "Tên hàng")
            {
                listView2.Items.Clear();
                for (int i = 0; i < num; i++)
                {
                    if (num == 0 || string.IsNullOrEmpty(a[i].T2)) break;
                    else if (a[i].T2.ToLower().Contains(tToolStripMenuItem1.Text.ToLower())
                        || string.IsNullOrEmpty(tToolStripMenuItem1.Text))
                    {
                        listView2.Items.Add(new ListViewItem(new[]
                        { a[i].T1, a[i].T2, a[i].T3.ToString(), a[i].T4.ToString(), a[i].Tong.ToString(), a[i].T5 }));
                    }
                }
            }
            else if (toolStripComboBox1.Text == "Mã hàng")
            {
                listView2.Items.Clear();
                for (int i = 0; i < num; i++)
                {
                    if (num == 0 || string.IsNullOrEmpty(a[i].T1)) break;
                    else if (a[i].T1.ToUpper().Contains(tToolStripMenuItem1.Text.ToUpper())
                        || string.IsNullOrEmpty(tToolStripMenuItem1.Text))
                    {
                        listView2.Items.Add(new ListViewItem(new[]
                        { a[i].T1, a[i].T2, a[i].T3.ToString(), a[i].T4.ToString(), a[i].Tong.ToString(), a[i].T5 }));
                    }
                }
            }
            else { }
        }

        private void tToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void listView2_ItemActivate(object sender, EventArgs e)
        {
            Form3 form3 = new Form3(this);
            form3.ShowDialog();
        }

        private void menuStrip2_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void tToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ListViewItem item = new ListViewItem();
            Form2 form2 = new Form2(this);
            form2.ShowDialog();
        }

        private void tToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            if (listView2.SelectedItems != null)
            {
                int so9 = listView2.SelectedItems.Count;
                int num = a.Count;
                /*for (int i = 0; i < so9; i++)
                {
                    int ma = listView2.SelectedItems[i].Index;
                    for (int g = ma; g <= num; g++) a[g] = a[g + 1];
                    num--;
                    listView2.SelectedItems[i].Remove();
                }*/
                int ma = listView2.SelectedItems[0].Index;
                listView2.SelectedItems[0].Remove();
                for (int g = ma; g < num; g++)
                {
                    if (g != num - 1) a[g] = a[g + 1];
                }
            }
        }

        private void nhậpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            if (openFileDialog1.FileName == "") { }
            else if (MessageBox.Show("Nhập từ tập tin sẽ làm mất đi thông tin cũ!", "Are you sure about that?",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                NHAP(true);
            }
        }
        private void xuấtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //saveFileDialog1.ShowDialog();
            string filePath = "";
            var SS = saveFileDialog1.ShowDialog();
            if (SS == DialogResult.OK)
            {
                filePath = saveFileDialog1.FileName;
                if (string.IsNullOrEmpty(filePath))
                {
                    MessageBox.Show("Đường dẫn không hợp lệ");
                    return;
                }
                try
                {
                    using (ExcelPackage p = new ExcelPackage())
                    {
                        p.Workbook.Properties.Author = null;
                        p.Workbook.Properties.Title = "Báo cáo thống kê";
                        p.Workbook.Worksheets.Add("sheet1");
                        ExcelWorksheet ws = p.Workbook.Worksheets[0];
                        ws.Name = "All";
                        ws.Cells.Style.Font.Size = 11;
                        ws.Cells.Style.Font.Name = "Calibri";
                        string[] arrColumnHeader = { "Mã hàng", "Tên hàng", "Số lượng", "Giá tiền", "Tổng tiền", "Ghi chú" };
                        int colIndex = 1;
                        int rowIndex = 1;
                        ws.Column(1).Width = 15;
                        ws.Column(2).Width = 30;
                        ws.Column(3).Width = 10;
                        ws.Column(4).Width = 15;
                        ws.Column(5).Width = 15;
                        ws.Column(6).Width = 25;
                        foreach (var item in arrColumnHeader)
                        {
                            var cell = ws.Cells[rowIndex, colIndex];
                            var fill = cell.Style.Fill;
                            fill.PatternType = ExcelFillStyle.Solid;
                            fill.BackgroundColor.SetColor(System.Drawing.Color.LightSeaGreen);
                            var border = cell.Style.Border;
                            border.Bottom.Style =
                                border.Top.Style =
                                border.Left.Style =
                                border.Right.Style = ExcelBorderStyle.Thin;
                            cell.Value = item;
                            colIndex++;
                        }
                        List<TUOP> L = a.ToList();
                        foreach (var item in L)
                        {
                            colIndex = 1;
                            rowIndex++;
                            ws.Cells[rowIndex, colIndex++].Value = item.T1;
                            ws.Cells[rowIndex, colIndex++].Value = item.T2;
                            ws.Cells[rowIndex, colIndex++].Value = item.T3;
                            ws.Cells[rowIndex, colIndex++].Value = item.T4;
                            ws.Cells[rowIndex, colIndex++].Value = item.Tong;
                            ws.Cells[rowIndex, colIndex++].Value = item.T5;
                        }
                        Byte[] bin = p.GetAsByteArray();
                        File.WriteAllBytes(filePath, bin);
                    }
                    MessageBox.Show("Xuất ra file thành công!", "Xuất ra file");
                }
                catch (Exception)
                {
                    MessageBox.Show("Có lỗi khi lưu ra file!", "Xuất ra file");
                }
            }
            else { }
        }

        private void báoCáoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //saveFileDialog1.ShowDialog();
            string filePath = "";
            var SS = saveFileDialog1.ShowDialog();
            if (SS == DialogResult.OK)
            {
                filePath = saveFileDialog1.FileName;
                if (string.IsNullOrEmpty(filePath))
                {
                    MessageBox.Show("Đường dẫn báo cáo không hợp lệ");
                    return;
                }
                try
                {
                    using (ExcelPackage p = new ExcelPackage())
                    {
                        p.Workbook.Properties.Author = null;
                        p.Workbook.Properties.Title = "Báo cáo thống kê";
                        p.Workbook.Worksheets.Add("sheet1");
                        ExcelWorksheet ws = p.Workbook.Worksheets[0];
                        ws.Name = "All";
                        ws.Cells.Style.Font.Size = 11;
                        ws.Cells.Style.Font.Name = "Calibri";
                        string[] arrColumnHeader = { "Mã hàng", "Tên hàng", "Số lượng", "Giá tiền", "Tổng tiền", "Ghi chú" };
                        var countColHeader = arrColumnHeader.Count();
                        ws.Cells[1, 1].Value = "Báo cáo thống kê";
                        ws.Cells[1, 1, 1, countColHeader].Merge = true;
                        ws.Cells[1, 1, 1, countColHeader].Style.Font.Bold = true;
                        ws.Cells[1, 1, 1, countColHeader].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        int colIndex = 1;
                        int rowIndex = 2;
                        ws.Column(1).Width = 15;
                        ws.Column(2).Width = 30;
                        ws.Column(3).Width = 10;
                        ws.Column(4).Width = 15;
                        ws.Column(5).Width = 15;
                        ws.Column(6).Width = 25;
                        foreach (var item in arrColumnHeader)
                        {
                            var cell = ws.Cells[rowIndex, colIndex];
                            var fill = cell.Style.Fill;
                            fill.PatternType = ExcelFillStyle.Solid;
                            fill.BackgroundColor.SetColor(System.Drawing.Color.LightSeaGreen);
                            var border = cell.Style.Border;
                            border.Bottom.Style =
                                border.Top.Style =
                                border.Left.Style =
                                border.Right.Style = ExcelBorderStyle.Thin;
                            cell.Value = item;
                            colIndex++;
                        }
                        List<TUOP> L = a.ToList();
                        foreach (var item in L)
                        {
                            colIndex = 1;
                            rowIndex++;
                            ws.Cells[rowIndex, colIndex++].Value = item.T1;
                            ws.Cells[rowIndex, colIndex++].Value = item.T2;
                            ws.Cells[rowIndex, colIndex++].Value = item.T3;
                            ws.Cells[rowIndex, colIndex++].Value = item.T4;
                            ws.Cells[rowIndex, colIndex++].Value = item.Tong;
                            ws.Cells[rowIndex, colIndex++].Value = item.T5;
                        }
                        rowIndex++;
                        var cell1 = ws.Cells[rowIndex, 1];
                        var fill1 = cell1.Style.Fill;
                        fill1.PatternType = ExcelFillStyle.Solid;
                        fill1.BackgroundColor.SetColor(System.Drawing.Color.LightSeaGreen);
                        ws.Cells[rowIndex, 1].Value = "Tổng số loại hàng";
                        ws.Cells[rowIndex, 1, rowIndex, countColHeader - 2].Merge = true;
                        ws.Cells[rowIndex, 1, rowIndex, countColHeader - 2].Style.Font.Bold = true;
                        ws.Cells[rowIndex, 1, rowIndex, countColHeader - 2].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[rowIndex, countColHeader - 1].Value = a.Count;
                        ws.Cells[rowIndex, countColHeader - 1, rowIndex, countColHeader].Merge = true;
                        rowIndex++;
                        cell1 = ws.Cells[rowIndex, 1];
                        fill1 = cell1.Style.Fill;
                        fill1.PatternType = ExcelFillStyle.Solid;
                        fill1.BackgroundColor.SetColor(System.Drawing.Color.LightSeaGreen);
                        ws.Cells[rowIndex, 1].Value = "Tổng số hàng";
                        ws.Cells[rowIndex, 1, rowIndex, countColHeader - 2].Merge = true;
                        ws.Cells[rowIndex, 1, rowIndex, countColHeader - 2].Style.Font.Bold = true;
                        ws.Cells[rowIndex, 1, rowIndex, countColHeader - 2].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        long noi = 0;
                        for (int i = 0; i < a.Count; i++)
                        {
                            noi = noi + a[i].T3;
                        }
                        ws.Cells[rowIndex, countColHeader - 1].Value = noi;
                        ws.Cells[rowIndex, countColHeader - 1, rowIndex, countColHeader].Merge = true;
                        rowIndex++;
                        cell1 = ws.Cells[rowIndex, 1];
                        fill1 = cell1.Style.Fill;
                        fill1.PatternType = ExcelFillStyle.Solid;
                        fill1.BackgroundColor.SetColor(System.Drawing.Color.LightSeaGreen);
                        ws.Cells[rowIndex, 1].Value = "Tổng giá tiền";
                        ws.Cells[rowIndex, 1, rowIndex, countColHeader - 2].Merge = true;
                        ws.Cells[rowIndex, 1, rowIndex, countColHeader - 2].Style.Font.Bold = true;
                        ws.Cells[rowIndex, 1, rowIndex, countColHeader - 2].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        /*string noi1 = (rowIndex-1).ToString(), noi2 = "=SUM(E3;E";
                        noi1 = string.Concat(noi1, ")");
                        noi2 = string.Concat(noi2, noi1);*/
                        noi = 0;
                        for (int i = 0; i < a.Count; i++)
                        {
                            noi = noi + a[i].Tong;
                        }
                        ws.Cells[rowIndex, countColHeader - 1].Value = noi;
                        ws.Cells[rowIndex, countColHeader - 1, rowIndex, countColHeader].Merge = true;
                        rowIndex++;
                        for (int i = 1; i < rowIndex; i++)
                        {
                            for (int j = 1; j < colIndex; j++)
                            {
                                cell1 = ws.Cells[i, j];
                                var border1 = cell1.Style.Border;
                                border1.Bottom.Style =
                                    border1.Top.Style =
                                    border1.Left.Style =
                                    border1.Right.Style = ExcelBorderStyle.Thin;
                            }
                        }
                        Byte[] bin = p.GetAsByteArray();
                        File.WriteAllBytes(filePath, bin);
                    }
                    MessageBox.Show("Xuất ra file thành công!", "Xuất ra file");
                }
                catch (Exception)
                {
                    MessageBox.Show("Có lỗi khi lưu ra file!", "Xuất ra file");
                }
            }
            else { }
        }

        private void nhậpThêmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            if (openFileDialog1.FileName == "") { }
            else
            {
                NHAP(false);
            }
        }
        public void NHAP(bool lnhap)
        {
            try
            {
                var package = new ExcelPackage(new FileInfo(openFileDialog1.FileName));
                if (lnhap)
                {
                    listView2.Items.Clear();
                    a.Clear();
                }
                ExcelWorksheet workSheet = package.Workbook.Worksheets[0];
                string A1 = "";
                string A2 = "";
                int A3 = new int();
                long A4 = new long();
                string A5 = "";
                int trung = 0;
                for (int i = workSheet.Dimension.Start.Row + 1; i <= workSheet.Dimension.End.Row; i++)
                {
                    try
                    {
                        int j = 1;
                        var Temp = workSheet.Cells[i, j++].Value;
                        if (Temp != null)
                        {
                            A1 = Temp.ToString().ToUpper();
                        }
                        Temp = workSheet.Cells[i, j++].Value;
                        if (Temp != null)
                        {
                            A2 = Temp.ToString();
                        }
                        Temp = workSheet.Cells[i, j++].Value;
                        if (Temp != null)
                        {
                            A3 = int.Parse(Temp.ToString());
                        }
                        Temp = workSheet.Cells[i, j++].Value;
                        if (Temp != null)
                        {
                            A4 = long.Parse(Temp.ToString());
                        }
                        j++;
                        Temp = workSheet.Cells[i, j++].Value;
                        if (Temp != null)
                        {
                            A5 = Temp.ToString();
                        }
                        bool chan = false;
                        for (int w = 0; w < a.Count; w++)
                        {
                            if (A1 == a[w].T1.ToUpper()) chan = true;
                        }
                        if (!chan)
                        {
                            long AT = A3 * A4;
                            a.Add(new TUOP { T1 = A1, T2 = A2, T3 = A3, T4 = A4, Tong = AT, T5 = A5 });
                            listView2.Items.Add(new ListViewItem(new[] { A1, A2, A3.ToString(), A4.ToString(), AT.ToString(), A5 }));
                        }
                        else
                        {
                            trung = trung + 1;
                        }
                    }
                    catch (Exception) { }
                }
                string trung1 = "Nhập từ file thành công! ";
                if (trung > 0)
                {
                    trung1 = string.Concat(trung1, trung.ToString());
                    trung1 = string.Concat(trung1, " phần tử bị trùng đã không nhập.");
                }
                MessageBox.Show(trung1, "Nhập từ file");
            }
            catch (Exception tr)
            {
                MessageBox.Show("Có lỗi khi nhập từ file!", "Nhập từ file");
            }
        }

        private void listView2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
    public class TUOP()
    {
        public string T1 { get; set; }
        public string T2 { get; set; }
        public int T3 { get; set; }
        public long T4 { get; set; }
        public long Tong { get; set; }
        public string T5 { get; set; }
    }
}
