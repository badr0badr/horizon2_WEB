using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;

namespace HorizonScore
{
    public partial class sitting : System.Web.UI.Page
    {
        private static string con = ConfigurationManager.ConnectionStrings["sqlcont"].ConnectionString;
        SqlConnection sqlconn = new SqlConnection(con);
        private static string conn = ConfigurationManager.ConnectionStrings["sqlcon"].ConnectionString;
        SqlConnection sqlcon = new SqlConnection(conn);
        SqlCommand cmd;
        SqlDataReader dr;
        public void Open_sql()
        {
            try
            {
                sqlconn.Open();
            }
            catch { }
        }
        public void Close_sql()
        {
            try
            {
                sqlconn.Close();
            }
            catch { }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            DataTable table = new DataTable();
            table.Columns.Add("gid", typeof(string));
            table.Columns.Add("etype", typeof(string));
            table.Columns.Add("qu", typeof(string));
            table.Columns.Add("tmi", typeof(string));
            table.Columns.Add("tmo", typeof(string));
            table.Columns.Add("diff", typeof(string));
            table.Columns.Add("extype", typeof(string));
            Open_sql();
            cmd = new SqlCommand("SELECT [groupid],[timein],[timeout],[HQN],[diff],[type],[examtype] FROM [dbo].[groupsetting]", sqlconn);
            dr = cmd.ExecuteReader();
            {
                while (dr.Read())
                {
                    DataRow row = table.NewRow();
                    row["gid"] = dr.GetValue(0).ToString();
                    row["etype"] = dr.GetValue(5).ToString();
                    row["qu"] = dr.GetValue(3).ToString();
                    row["tmi"] = dr.GetValue(1).ToString();
                    row["tmo"] = dr.GetValue(2).ToString();
                    row["diff"] = dr.GetValue(4).ToString();
                    row["extype"] = dr.GetValue(6).ToString();
                    table.Rows.Add(row);
                }
            }
            Close_sql();
            GridView1.DataSource = table;
            GridView1.DataBind();
            GridView1.Visible = true;
        }

        protected void dpgid_SelectedIndexChanged(object sender, EventArgs e)
        {
            dpqtype.Items.Clear();
            if (dpgid.SelectedItem.Text == "3ha" || dpgid.SelectedItem.Text == "3he" || dpgid.SelectedItem.Text == "2ha" || dpgid.SelectedItem.Text == "2he")
            {
                dpqtype.Items.Add("pure");
                dpqtype.Items.Add("application");
            }
            else
            {
                dpqtype.Items.Add("All");
                dpqtype.Items.Add("AL");
                dpqtype.Items.Add("GEO");
            }
            Label1.Visible = false;
        }

        protected void btnsave_Click(object sender, EventArgs e)
        {
            string cheak = "null";
            Open_sql();
            cmd = new SqlCommand("SELECT [ID] FROM [dbo].[exam_result] where ID like '" + dpgid.SelectedItem.Text + "%'", sqlconn);
            dr = cmd.ExecuteReader();
            {
                while (dr.Read())
                {
                    cheak = dr.GetValue(0).ToString();
                }
            }
            Close_sql();
            if (cheak == "null")
            {
                cmd = new SqlCommand("UPDATE [dbo].[groupsetting] SET [timeout] = @tmo,[timein] = @tmi,[HQN] = @qn,[diff] = @df,[type] = @ty,[examtype] = @typ WHERE [groupid] =@gid", sqlconn);
                cmd.Parameters.AddWithValue("@gid", dpgid.SelectedItem.Text);
                cmd.Parameters.AddWithValue("@tmi", txttimein.Text);
                cmd.Parameters.AddWithValue("@tmo", txttimeout.Text);
                cmd.Parameters.AddWithValue("@qn", dpqnum.SelectedItem.Text);
                cmd.Parameters.AddWithValue("@df", dpdiff.SelectedItem.Text);
                cmd.Parameters.AddWithValue("@ty", dpqtype.SelectedItem.Text);
                cmd.Parameters.AddWithValue("@typ", dpexamtype.SelectedItem.Text);
                Open_sql();
                cmd.ExecuteNonQuery();
                Close_sql();
                //////////////////////////////
                //////////////////////////////
                DataTable table = new DataTable();
                table.Columns.Add("gid", typeof(string));
                table.Columns.Add("etype", typeof(string));
                table.Columns.Add("qu", typeof(string));
                table.Columns.Add("tmi", typeof(string));
                table.Columns.Add("tmo", typeof(string));
                table.Columns.Add("diff", typeof(string));
                table.Columns.Add("extype", typeof(string));
                Open_sql();
                cmd = new SqlCommand("SELECT [groupid],[timein],[timeout],[HQN],[diff],[type],[examtype] FROM [dbo].[groupsetting]", sqlconn);
                dr = cmd.ExecuteReader();
                {
                    while (dr.Read())
                    {
                        DataRow row = table.NewRow();
                        row["gid"] = dr.GetValue(0).ToString();
                        row["etype"] = dr.GetValue(5).ToString();
                        row["qu"] = dr.GetValue(3).ToString();
                        row["tmi"] = dr.GetValue(1).ToString();
                        row["tmo"] = dr.GetValue(2).ToString();
                        row["diff"] = dr.GetValue(4).ToString();
                        row["extype"] = dr.GetValue(6).ToString();
                        table.Rows.Add(row);
                    }
                }
                Close_sql();
                GridView1.DataSource = table;
                GridView1.DataBind();
                GridView1.Visible = true;
                cmd = new SqlCommand("UPDATE [dbo].[ST_IDs] SET [reguster] ='N' WHERE ID like '" + dpgid.SelectedItem.Text + "%'", sqlconn);
                cmd.Parameters.AddWithValue("@gid", dpgid.SelectedItem.Text);
                Open_sql();
                cmd.ExecuteNonQuery();
                Close_sql();
            }
            else
            {
                Label1.Visible = true;
            }
        }

        protected void btnreent_Click(object sender, EventArgs e)
        {
            if (txtreent.Text.Length == 3)
            {
                cmd = new SqlCommand("UPDATE [dbo].[ST_IDs] SET [reguster] ='N' WHERE ID like '" + txtreent.Text + "%'", sqlconn);
                cmd.Parameters.AddWithValue("@gid", dpgid.SelectedItem.Text);
                Open_sql();
                cmd.ExecuteNonQuery();
                Close_sql();
            }
            else if (txtreent.Text.Length == 5)
            {
                cmd = new SqlCommand("UPDATE [dbo].[ST_IDs] SET [reguster] ='N' WHERE ID ='" + txtreent.Text + "'", sqlconn);
                cmd.Parameters.AddWithValue("@gid", dpgid.SelectedItem.Text);
                Open_sql();
                cmd.ExecuteNonQuery();
                Close_sql();
            }
            else
            {
                lbliderror.Visible = true;
            }
        }

        protected void txtreent_TextChanged(object sender, EventArgs e)
        {
            lbliderror.Visible = false;
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            upnew.Visible = true;
            upresults.Visible = false;
            Button2.Enabled = false;
            Button1.Enabled = true;
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            upnew.Visible = false;
            upresults.Visible = true;
            Button2.Enabled = true;
            Button1.Enabled = false;
        }

        protected void dpdidrs_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable table = new DataTable();
            table.Columns.Add("id", typeof(string));
            table.Columns.Add("res", typeof(string));
            table.Columns.Add("tm", typeof(string));
            Open_sql();
            cmd = new SqlCommand("SELECT [ID],[totalresult],[note] FROM [dbo].[exam_result] WHERE ID like '" + dpdidrs.SelectedItem.Text + "%'", sqlconn);
            dr = cmd.ExecuteReader();
            {
                while (dr.Read())
                {
                    DataRow row = table.NewRow();
                    row["id"] = dr.GetValue(0).ToString();
                    row["res"] = dr.GetValue(1).ToString();
                    row["tm"] = dr.GetValue(2).ToString();
                    table.Rows.Add(row);
                }
            }
            Close_sql();
            GridView2.DataSource = table;
            GridView2.DataBind();
            GridView2.Visible = true;
            btnsaveex.Visible = true;
            Button3.Visible = false;
            Button4.Visible = false;
            Button5.Visible = false;
        }

        protected void btnsaveex_Click(object sender, EventArgs e)
        {
            btnsaveex.Visible = false;
            Button3.Visible = true;
            Button4.Visible = true;
            Button5.Visible = true;
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            btnsaveex.Visible = true;
            Button3.Visible = false;
            Button4.Visible = false;
            Button5.Visible = false;
        }

        protected void Button5_Click(object sender, EventArgs e)
        {
            cmd = new SqlCommand("UPDATE [dbo].[ST_IDs] SET [reguster] ='N' WHERE ID like '" + dpdidrs.SelectedItem.Text + "%'", sqlconn);
            cmd.Parameters.AddWithValue("@gid", dpdidrs.SelectedItem.Text);
            Open_sql();
            cmd.ExecuteNonQuery();
            Close_sql();
            cmd = new SqlCommand("DELETE FROM [dbo].[exam_result] WHERE ID like '" + dpdidrs.SelectedItem.Text + "%'", sqlconn);
            cmd.Parameters.AddWithValue("@gid", dpdidrs.SelectedItem.Text);
            Open_sql();
            cmd.ExecuteNonQuery();
            Close_sql();
            upnew.Visible = false;
            upresults.Visible = false;
            Button2.Enabled = true;
            Button1.Enabled = true;
            GridView2.Visible = false;
            btnsaveex.Visible = false;
            Button3.Visible = false;
            Button4.Visible = false;
            Button5.Visible = false;
        }

        protected void Button3_Click1(object sender, EventArgs e)
        {
            try
            {
                Microsoft.Office.Interop.Excel._Application app = new Microsoft.Office.Interop.Excel.Application();
                Microsoft.Office.Interop.Excel._Workbook workbook = app.Workbooks.Add(Type.Missing);
                Microsoft.Office.Interop.Excel._Worksheet worksheet = null;
                worksheet = workbook.Sheets["Sheet1"];
                worksheet = workbook.ActiveSheet;
                worksheet.Name = dpdidrs.SelectedItem.Text;
                worksheet.Columns.ColumnWidth = 20;
                for (int i = 1; i < GridView2.Columns.Count + 1; i++)
                {
                    worksheet.Cells[1, i] = GridView2.Columns[i - 1].HeaderText;
                }
                for (int i = 0; i < GridView2.Rows.Count; i++)
                {
                    for (int j = 0; j < GridView2.Columns.Count; j++)
                    {
                        worksheet.Cells[i + 2, j + 1] = GridView2.Rows[i].Cells[j].Text.ToString();
                    }
                }
                string savedil = Server.MapPath("~\\Excel\\") + dpdidrs.SelectedItem.Text + DateTime.Now.ToShortDateString();
                workbook.SaveAs(savedil, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlExclusive, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing);
                app.Quit();
                ///////////////////////////////////

                cmd = new SqlCommand("UPDATE [dbo].[ST_IDs] SET [reguster] ='N' WHERE ID like '" + dpdidrs.SelectedItem.Text + "%'", sqlconn);
                cmd.Parameters.AddWithValue("@gid", dpdidrs.SelectedItem.Text);
                Open_sql();
                cmd.ExecuteNonQuery();
                Close_sql();
                cmd = new SqlCommand("DELETE FROM [dbo].[exam_result] WHERE ID like '" + dpdidrs.SelectedItem.Text + "%'", sqlconn);
                cmd.Parameters.AddWithValue("@gid", dpdidrs.SelectedItem.Text);
                Open_sql();
                cmd.ExecuteNonQuery();
                Close_sql();
                upnew.Visible = false;
                upresults.Visible = false;
                Button2.Enabled = true;
                Button1.Enabled = true;
                GridView2.Visible = false;
                btnsaveex.Visible = false;
                Button3.Visible = false;
                Button4.Visible = false;
                Button5.Visible = false;
            }
            catch
            {
                btnsaveex.Visible = true;
                Button3.Visible = false;
                Button4.Visible = false;
                Button5.Visible = false;
            }
        }

        protected void btnlogin_Click(object sender, EventArgs e)
        {
            string id = "null", pass = "null", type = "null";
            sqlcon.Open();
            cmd = new SqlCommand("SELECT [ID],[pass],[type] FROM [dbo].[Admins] WHERE ID=@st", sqlcon);
            cmd.Parameters.AddWithValue("@st", txtid.Value);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                id = dr.GetValue(0).ToString();
                pass = dr.GetValue(1).ToString();
                type = dr.GetValue(2).ToString();
            }
            sqlcon.Close();
            if (id != "null")
            {
                if (txtpass.Value == pass)
                {
                    if (type!= "GD")
                    {
                        UpdatePanel1.Visible = true;
                        UpdatePanel2.Visible = false;
                    }
                    else
                        lblerror.Text = "Enter you corret Password";
                }
                else
                    lblerror.Text = "Enter you corret ID or Password";
            }
        }

        protected void btnban_Click(object sender, EventArgs e)
        {
            if (txtban.Text.Length == 5)
            {
                cmd = new SqlCommand("UPDATE [dbo].[ST_IDs] SET [reguster] ='F' WHERE ID ='" + txtban.Text + "'", sqlconn);
                cmd.Parameters.AddWithValue("@gid", dpgid.SelectedItem.Text);
                Open_sql();
                cmd.ExecuteNonQuery();
                Close_sql();
            }
            else
                lblidbanerror.Visible = true;
        }

        protected void txtban_TextChanged(object sender, EventArgs e)
        {
            lblidbanerror.Visible = false;
        }
    }
}