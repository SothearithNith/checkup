using Bunifu.UI.WinForms;
using CheckUp.Page.Message;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace CheckUp.Page.Classes
{
    public class General
    {
        public int DisplayId(string user, string pass)
        {
            string query = "SELECT ta.id_staff FROM tbl_account ta WHERE ta.[user] = @user AND ta.pass = @pass";

            using (var conn = new SqlConnection(Program.Connect))
            {
                conn.Open();
                var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@user", user);
                cmd.Parameters.AddWithValue("@pass", pass);

                object result = cmd.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int idStaff))
                    return idStaff;
                else
                    throw new Exception("Invalid credentials or user not found.");
            }
        }

        public int CoutStaff() {
            int count = 0;
            string query = "SELECT COUNT(*) FROM tbl_staffs";
            using(var conn = new SqlConnection(Program.Connect)) {
                try {
                    conn.Open();
                    var cmd = new SqlCommand(query, conn);
                    count = (int)cmd.ExecuteScalar();
                }catch (Exception e) { Invalid("Error : " +  e.Message); }
            }
            return count;
        }

        public int CountShiftInMor() {
            int count = 0;
            string query = "SELECT COUNT(*) FROM tbl_mornigShiftIn";
            using(var conn = new SqlConnection(Program.Connect)) {
                try {
                    conn.Open();
                    var cmd = new SqlCommand(query, conn);
                    count = (int)cmd.ExecuteScalar();
                }catch (Exception e) { Invalid("Error : " +  e.Message); }
            }
            return count;
        }

        public int CountShiftInAft() {
            int count = 0;
            string query = "SELECT COUNT(*) FROM tbl_aftShiftIn";
            using(var conn = new SqlConnection(Program.Connect)) {
                try {
                    conn.Open();
                    var cmd = new SqlCommand(query, conn);
                    count = (int)cmd.ExecuteScalar();
                }catch (Exception e) { Invalid("Error : " +  e.Message); }
            }
            return count;
        }

        public int CountShiftOutMor() {
            int count = 0;
            string query = "SELECT COUNT(*) FROM tbl_morningShiftOut";
            using(var conn = new SqlConnection(Program.Connect)) {
                try {
                    conn.Open();
                    var cmd = new SqlCommand(query, conn);
                    count = (int)cmd.ExecuteScalar();
                }catch (Exception e) { Invalid("Error : " +  e.Message); }
            }
            return count;
        }

        public int CountShiftOutAft() {
            int count = 0;
            string query = "SELECT COUNT(*) FROM tbl_aftShiftOut";
            using(var conn = new SqlConnection(Program.Connect)) {
                try {
                    conn.Open();
                    var cmd = new SqlCommand(query, conn);
                    count = (int)cmd.ExecuteScalar();
                }catch (Exception e) { Invalid("Error : " +  e.Message); }
            }
            return count;
        }

        public void ClearSetting() {
            
            Properties.Settings.Default.Username = "";
            Properties.Settings.Default.Password = "";
            Properties.Settings.Default.Display = false;
            Properties.Settings.Default.Save();
        }

        public void Invalid(string message)
        {
            var invalid = new Invalid();
            invalid.ShowInTaskbar = false;
            invalid.La_message.Text = message;
            invalid.ShowDialog();
        }

        public void Success(string message) { 
            var success = new Success();
            success.ShowInTaskbar = false;
            success.La_message.Text = message;
            success.ShowDialog();
        }

        

    }
}
