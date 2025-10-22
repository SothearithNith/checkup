using Bunifu.UI.WinForms;
using CheckUp.Page.Classes;
using CheckUp.Page.Message;
using Dapper;
using OfficeOpenXml;
using OfficeOpenXml.Table;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Bunifu.UI.WinForms.BunifuSnackbar;
using static Guna.UI2.Native.WinApi;

namespace CheckUp.Page.ShiftIn
{
    public partial class frShiftIn : Form
    {
        public frShiftIn()
        {
            InitializeComponent();
        }

        General general = new General();

        private void frShiftIn_Load(object sender, EventArgs e)
        {
            SwitchIn_Click(null, null);
        }

        void ViewIn(){
            using (var conn = new SqlConnection(Program.Connect)){
                try{
                    conn.Open();
                    var file = conn.Query("SELECT tsi.id_staff, ts.name, ts.gender, tsi.date, tsi.arrived FROM tbl_mornigShiftIn tsi JOIN tbl_staffs ts ON tsi.id_staff = ts.id ORDER BY tsi.id_staff");
                    dataShiftIn.DataSource = file.ToList();
                    conn.Close();
                }
                catch (Exception ex) { general.Invalid("Error : " + ex.Message); }
            }
        }

        void ViewOut(){
            using (var conn = new SqlConnection(Program.Connect)){
                try{
                    conn.Open();
                    var file = conn.Query("SELECT tso.id_staff, ts.name, ts.gender, tso.date, tso.leave FROM tbl_morningShiftOut tso JOIN tbl_staffs ts ON tso.id_staff = ts.id ORDER BY tso.id_staff;");
                    DataGridOut.DataSource = file.ToList();
                    conn.Close();
                }
                catch (Exception ex) { general.Invalid("Error : " + ex.Message); }
            }
        }

        void ExportShiftMorIn()
        {
            ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
            using (var excel = new ExcelPackage()){
                ExcelWorksheet sheet = excel.Workbook.Worksheets.Add("Shift-In Morning");
                string title = "Attendance Shift-In on the morning";
                sheet.Cells["A1:G1"].Merge = true;
                sheet.Cells["A1"].Value = title;
                sheet.Cells["A1"].Style.Font.SetFromFont("Dosis", 22, bold: true);
                sheet.Row(1).Height = 40;
                sheet.Cells["A1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Left;
                sheet.Cells["A1"].Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
                sheet.Cells["A1"].Style.Font.Color.SetColor(System.Drawing.Color.FromArgb(241, 29, 106));

                sheet.Cells[2, 1].Value = "No";
                sheet.Column(1).Width = 10;
                sheet.Cells[2, 1].Style.Font.SetFromFont("Dosis", 14);
                sheet.Cells[2, 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                sheet.Cells[2, 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(39, 174, 96));
                sheet.Cells[2, 1].Style.Font.Color.SetColor(System.Drawing.Color.White);

                for (int i = 0; i < dataShiftIn.Columns.Count; i++){
                    sheet.Cells[2, i + 2].Value = dataShiftIn.Columns[i].HeaderText;
                    sheet.Column(i + 2).Width = 25;
                    sheet.Cells[2, i + 2].Style.Font.SetFromFont("Dosis", 14);
                    sheet.Cells[2, i + 2].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    sheet.Cells[2, i + 2].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(39, 174, 96));
                    sheet.Cells[2, i + 2].Style.Font.Color.SetColor(System.Drawing.Color.White);

                    if (i == 3){
                        string dateFormat = "ddd, dd MMM yyyy";
                        sheet.Column(i + 2).Style.Numberformat.Format = dateFormat;
                        for (int j = 0; j < dataShiftIn.Rows.Count; j++){
                            sheet.Cells[j + 3, i + 2].Style.Font.SetFromFont("Dosis", 12);
                            sheet.Cells[j + 3, i + 2].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Left;
                            sheet.Cells[j + 3, i + 2].Value = (DateTime)dataShiftIn.Rows[j].Cells[i].Value;
                        }
                    }
                    else{
                        for (int j = 0; j < dataShiftIn.Rows.Count; j++){
                            sheet.Cells[j + 3, i + 2].Style.Font.SetFromFont("Dosis", 12);
                            sheet.Cells[j + 3, i + 2].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Left;
                            sheet.Cells[j + 3, i + 2].Value = dataShiftIn.Rows[j].Cells[i].Value.ToString();
                        }
                    }
                }

                for (int j = 0; j < dataShiftIn.Rows.Count; j++){
                    sheet.Cells[j + 3, 1].Style.Font.SetFromFont("Dosis", 12);
                    sheet.Cells[j + 3, 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Left;
                    sheet.Cells[j + 3, 1].Value = (j + 1).ToString();
                }

                int[] columnsToHide = { 7, 8, 9, 10, 11 }; 

                foreach (int columnIndex in columnsToHide){
                    sheet.Column(columnIndex).Hidden = true;
                }

                string path = Path.GetTempFileName() + ".xlsx";
                FileInfo file = new FileInfo(path);
                excel.SaveAs(file);
                Process.Start(file.FullName);
            }
            general.Success("Download data successfully!!!");
        }

        void ExportShiftMorOut()
        {
            ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
            using (var excel = new ExcelPackage())
            {
                ExcelWorksheet sheet = excel.Workbook.Worksheets.Add("Shift-Out Morning");
                string title = "Attendance Shift-Out on the morning";
                sheet.Cells["A1:G1"].Merge = true;
                sheet.Cells["A1"].Value = title;
                sheet.Cells["A1"].Style.Font.SetFromFont("Dosis", 22, bold: true);
                sheet.Row(1).Height = 40;
                sheet.Cells["A1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Left;
                sheet.Cells["A1"].Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
                sheet.Cells["A1"].Style.Font.Color.SetColor(System.Drawing.Color.FromArgb(241, 29, 106));

                sheet.Cells[2, 1].Value = "No";
                sheet.Column(1).Width = 10;
                sheet.Cells[2, 1].Style.Font.SetFromFont("Dosis", 14);
                sheet.Cells[2, 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                sheet.Cells[2, 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(39, 174, 96));
                sheet.Cells[2, 1].Style.Font.Color.SetColor(System.Drawing.Color.White);

                for (int i = 0; i < DataGridOut.Columns.Count; i++)
                {
                    sheet.Cells[2, i + 2].Value = DataGridOut.Columns[i].HeaderText;
                    sheet.Column(i + 2).Width = 25;
                    sheet.Cells[2, i + 2].Style.Font.SetFromFont("Dosis", 14);
                    sheet.Cells[2, i + 2].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    sheet.Cells[2, i + 2].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(39, 174, 96));
                    sheet.Cells[2, i + 2].Style.Font.Color.SetColor(System.Drawing.Color.White);

                    if (i == 3)
                    {
                        string dateFormat = "ddd, dd MMM yyyy";
                        sheet.Column(i + 2).Style.Numberformat.Format = dateFormat;
                        for (int j = 0; j < DataGridOut.Rows.Count; j++)
                        {
                            sheet.Cells[j + 3, i + 2].Style.Font.SetFromFont("Dosis", 12);
                            sheet.Cells[j + 3, i + 2].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Left;
                            sheet.Cells[j + 3, i + 2].Value = (DateTime)DataGridOut.Rows[j].Cells[i].Value;
                        }
                    }
                    else
                    {
                        for (int j = 0; j < DataGridOut.Rows.Count; j++)
                        {
                            sheet.Cells[j + 3, i + 2].Style.Font.SetFromFont("Dosis", 12);
                            sheet.Cells[j + 3, i + 2].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Left;
                            sheet.Cells[j + 3, i + 2].Value = DataGridOut.Rows[j].Cells[i].Value.ToString();
                        }
                    }
                }

                for (int j = 0; j < DataGridOut.Rows.Count; j++)
                {
                    sheet.Cells[j + 3, 1].Style.Font.SetFromFont("Dosis", 12);
                    sheet.Cells[j + 3, 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Left;
                    sheet.Cells[j + 3, 1].Value = (j + 1).ToString();
                }

                int[] columnsToHide = { 7, 8, 9, 10, 11 };

                foreach (int columnIndex in columnsToHide)
                {
                    sheet.Column(columnIndex).Hidden = true;
                }

                string path = Path.GetTempFileName() + ".xlsx";
                FileInfo file = new FileInfo(path);
                excel.SaveAs(file);
                Process.Start(file.FullName);
            }
            general.Success("Download data successfully!!!");
        }

        void SortByDateIn() {
            string query = "SELECT tsi.id_staff, ts.name, ts.gender, tsi.date, tsi.arrived FROM tbl_mornigShiftIn tsi JOIN tbl_staffs ts ON tsi.id_staff = ts.id WHERE tsi.date BETWEEN @DateStart AND @DateEnd;";
            DateTime dbStaff = dateTimeStart.Value;
            DateTime dbEnd = dateTimeEnd.Value;
            string dbS = dbStaff.ToString("dd MMM yyyy");
            string dbE = dbEnd.ToString("dd MMM yyyy");

            using (var conn = new SqlConnection(Program.Connect)) {
                try { 
                    conn.Open();
                    var cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@DateStart", dbStaff);
                    cmd.Parameters.AddWithValue("@DateEnd", dbEnd);
                    using (var reader = cmd.ExecuteReader()){
                            var dt = new DataTable();
                            dt.Load(reader);
                            if (dt.Rows.Count > 0)
                                dataShiftIn.DataSource = dt;
                            else
                                general.Invalid("Data not found with " + dbS + ", and " + dbE + ", try again.");
                        reader.Close();
                    }
                    conn.Close();
                }catch (Exception ex) { general.Invalid("Error : " + ex.Message); }
            }
        }

        void SortByDateOut() {
            string query = "SELECT tsi.id_staff, ts.name, ts.gender, tsi.date, tsi.leave FROM tbl_morningShiftOut tsi JOIN tbl_staffs ts ON tsi.id_staff = ts.id WHERE tsi.date BETWEEN @DateStart AND @DateEnd;";
            DateTime dbStaff = dateStartOut.Value;
            DateTime dbEnd = dateOutEnd.Value;
            string dbS = dbStaff.ToString("dd MMM yyyy");
            string dbE = dbEnd.ToString("dd MMM yyyy");

            using(var conn = new SqlConnection(Program.Connect)) {
                try { 
                    conn.Open();
                    var cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@DateStart", dbStaff);
                    cmd.Parameters.AddWithValue("@DateEnd", dbEnd);
                    using (var reader = cmd.ExecuteReader()){
                            var dt = new DataTable();
                            dt.Load(reader);

                            if (dt.Rows.Count > 0)
                                DataGridOut.DataSource = dt;
                            else
                                general.Invalid("Data not found with " + dbS + ", and " + dbE + ", try again.");

                        reader.Close();
                    }
                    conn.Close();
                }catch (Exception ex) { general.Invalid("Error : " + ex.Message); }
            }
        }

        private void SwitchIn_Click(object sender, EventArgs e)
        {
            if (SwitchIn.Checked){
                dataShiftIn.Visible = true;
                SwitchOut.Checked = false;
                DataGridOut.Visible = false;
                pa_out.Visible = false;
            }
        }

        private void bunifuToggleSwitch1_Click(object sender, EventArgs e)
        {
            if (SwitchIn.Checked){
                DataGridOut.Visible = true;
                SwitchIn.Checked = false;
                dataShiftIn.Visible = false;
                pa_date.Visible = false;
            }           
        }

        private void bttSearch_Click(object sender, EventArgs e)
        {
            string search = txtSearch.Text;

            if(SwitchIn.Checked) {
                if (!string.IsNullOrEmpty(search)) {
                    using(var conn = new SqlConnection(Program.Connect)) {
                        try {
                            conn.Open();
                            string query;
                            var dynamix = new DynamicParameters();

                            if(int.TryParse(search, out _)) {
                                query = "SELECT tsi.id_staff, ts.name, ts.gender, tsi.date, tsi.arrived FROM tbl_mornigShiftIn tsi JOIN tbl_staffs ts ON tsi.id_staff = ts.id WHERE tsi.id_staff = @input";
                                dynamix.Add("@input", search);
                            }
                            else {
                                query = "SELECT tsi.id_staff, ts.name, ts.gender, tsi.date, tsi.arrived FROM tbl_mornigShiftIn tsi JOIN tbl_staffs ts ON tsi.id_staff = ts.id WHERE ts.name LIKE @Name";
                                search = "%" + search + "%";
                                dynamix.Add("@Name", search);
                            }

                            var file = conn.Query(query, dynamix);
                            if (file.Count() > 0) 
                                dataShiftIn.DataSource = file.ToList();
                            else {
                                general.Invalid("Search is not found with " + search + ", try again!!");
                                ViewIn();
                            }
                        }catch(Exception ex) { general.Invalid("Error : " + ex.Message); }
                    }
                }
                else
                    ViewIn();
            }
            else if (SwitchOut.Checked) { 
                if(!string.IsNullOrEmpty(search)) { 
                    using (var conn = new SqlConnection(Program.Connect)){
                        try
                        {
                            conn.Open();
                            string query;
                            var dynamix = new DynamicParameters();

                            if (int.TryParse(search, out _)){
                                query = "SELECT tsi.id_staff, ts.name, ts.gender, tsi.date, tsi.leave FROM tbl_morningShiftOut tsi JOIN tbl_staffs ts ON tsi.id_staff = ts.id WHERE tsi.id_staff = @input";
                                dynamix.Add("@input", search);
                            }
                            else{
                                query = "SELECT tsi.id_staff, ts.name, ts.gender, tsi.date, tsi.leave FROM tbl_morningShiftOut tsi JOIN tbl_staffs ts ON tsi.id_staff = ts.id WHERE ts.name LIKE @Name";
                                search = "%" + search + "%";
                                dynamix.Add("@Name", search);
                            }

                            var file = conn.Query(query, dynamix);
                            if (file.Count() > 0)
                                DataGridOut.DataSource = file.ToList();
                            else{
                                general.Invalid("Search is not found with " + search + ", try again!!");
                                ViewIn();
                            }
                        }
                        catch (Exception ex) { general.Invalid("Error : " + ex.Message); }
                    }
                }
                else
                    ViewOut();
            }
        }

        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
                bttSearch_Click(null, null);
        }

        private void bttSearch_MouseHover(object sender, EventArgs e)
        {
            ToolTipMessage.SetToolTip(bttSearch, "Click button search for refresh data!!");
        }

        private void bttDown_MouseHover(object sender, EventArgs e)
        {
            ToolTipMessage.SetToolTip(bttDown, "Click button download for downlaod data to excel.");
        }

        private void bttDown_Click(object sender, EventArgs e)
        {
            if (SwitchIn.Checked) {
                WinProgressIndicator.Visible = true;
                timer1.Start();
            }
            else if (SwitchOut.Checked) {
                WinProgressIndicator.Visible = true;
                timerOut.Start();
            }
            else
                general.Invalid("Don't have data for downlaod!!");
        }

        private void timer1_Tick(object sender, EventArgs e)
        {            
            timer1.Stop();
            timer1.Dispose();
            WinProgressIndicator.Visible = false;
            ExportShiftMorIn();
        }

        private void timerOut_Tick(object sender, EventArgs e)
        {
            timerOut.Stop();
            timerOut.Dispose();
            WinProgressIndicator.Visible = false;
            ExportShiftMorOut();
        }

        private void bttSort_Click(object sender, EventArgs e)
        {
            if(SwitchIn.Checked)
                pa_date.Visible = true;
            else if(SwitchOut.Checked)
                pa_out.Visible = true;
        }

        private void bttOk_Click(object sender, EventArgs e)
        {
            pa_date.Visible = false;
            SortByDateIn();
        }

        private void bttOutOkay_Click(object sender, EventArgs e)
        {
            pa_out.Visible =false;
            SortByDateOut();
        }
    }
}
