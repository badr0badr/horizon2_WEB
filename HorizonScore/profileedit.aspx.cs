using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Drawing;
using System.IO;

namespace HorizonScore
{
    public partial class profileedit : System.Web.UI.Page
    {
        private static string id;
        public char[] Split(string idcode)
        {
            char[] result = new char[idcode.Length];
            int i = 0;
            foreach (char c in idcode)
            {
                result[i] = c;
                i++;
            }
            return result;
        }
        string pass = "", name = "", type = "", salary = "";
        SqlCommand cmd;
        SqlDataReader dr;
        private static string con = ConfigurationManager.ConnectionStrings["sqlcon"].ConnectionString;
        SqlConnection sqlconn = new SqlConnection(con);
        public void Open()
        {
            try
            {
                sqlconn.Open();
            }
            catch { }
        }
        public void Close()
        {
            try
            {
                sqlconn.Close();
            }
            catch { }
        }
        public string datefull()
        {
            cmd = new SqlCommand("declare @HH nvarchar(2),@MN nvarchar(2),@date nvarchar(20)  set @HH= DATEPART(HH,GETDATE()) set @MN= DATEPART(MI,GETDATE()) set @date=@HH+':'+@MN select @date", sqlconn);
            Open();
            string x = cmd.ExecuteScalar().ToString();
            Close();
            return x;
        }
        public string datefulle()
        {
            cmd = new SqlCommand("declare @day nvarchar(2),@month nvarchar(2),@year nvarchar(4),@date nvarchar(20) set @day= DATEPART(DD,GETDATE()) set @month= DATEPART(MM,GETDATE()) set @year= DATEPART(YYYY,GETDATE()) set @date=@day+'/'+@month+'/'+@year select @date", sqlconn);
            sqlconn.Open();
            string x = cmd.ExecuteScalar().ToString();
            sqlconn.Close();
            return x;
        }
        public string datemon()
        {
            cmd = new SqlCommand("select DATEPART(MM,GETDATE())", sqlconn);
            Open();
            string x = cmd.ExecuteScalar().ToString();
            Close();
            return x;
        }
        public string dateday()
        {
            cmd = new SqlCommand("select DATEPART(DD,GETDATE())", sqlconn);
            Open();
            string x = cmd.ExecuteScalar().ToString();
            Close();
            return x;
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                id = Session["idval"].ToString();
                Open();
                cmd = new SqlCommand("SELECT [pass],[Name],[type],[salary] FROM [dbo].[Admins] WHERE ID=@st", sqlconn);
                cmd.Parameters.AddWithValue("@st", id);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    pass = dr.GetValue(0).ToString();
                    name = dr.GetValue(1).ToString();
                    type = dr.GetValue(2).ToString();
                    salary = dr.GetValue(3).ToString();
                }
                Close();
                Label1.Text = id;
                Label3.Text = name;
                Label2.Text = type;
                //Label4.Text = salary;
                new_tb(1, GridView1);
                new_tb(2, GridView2);
                new_tb(3, GridView3);
                new_tb(4, GridView4);
                string cheakent = "null";
                string cheakout = "null";
                string dy = dateday();
                string mont = datemon();
                Open();
                cmd = new SqlCommand("SELECT [enter],[outt] FROM [dbo].[Admins_register] where Guidid=@id and [day]=@dy and [month]=@mn", sqlconn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@dy", dy);
                cmd.Parameters.AddWithValue("@mn", mont);
                Open();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    cheakent = dr.GetValue(0).ToString();
                    cheakout = dr.GetValue(1).ToString();
                }
                Close();
                if (cheakent == "null")
                    Button3.Visible = true;
                else
                    Button4.Visible = true;
                if (cheakout != "N")
                    Button4.Visible = false;
            }
            catch
            {
                Response.Redirect("Log_in.aspx");
            }
        }
        protected void Button3_Click(object sender, EventArgs e)
        {
            string dy = dateday();
            string mont = datemon();
            string full = datefull();
            cmd = new SqlCommand("INSERT INTO [dbo].[Admins_register] ([Guidid],[enter],[day],[month]) VALUES (@id,@en,@dy,@mn)", sqlconn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@en", full);
            cmd.Parameters.AddWithValue("@dy", dy);
            cmd.Parameters.AddWithValue("@mn", mont);
            Open();
            if (cmd.ExecuteNonQuery() > 0)
            {
                Button3.Visible = false;
                Button4.Visible = true;
            }
            Close();
        }
        protected void Button4_Click(object sender, EventArgs e)
        {
            string dy = dateday();
            string mont = datemon();
            string full = datefull();
            string enter = "";
            cmd = new SqlCommand("SELECT [enter] FROM [dbo].[Admins_register] where Guidid=@id and [day]=@dy and [month]=@mn", sqlconn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@dy", dy);
            cmd.Parameters.AddWithValue("@mn", mont);
            Open();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                enter = dr.GetValue(0).ToString();
            }
            Close();
            char[] tm = Split(DateTime.Parse(full).Subtract(DateTime.Parse(enter)).ToString());
            int haur;
            if (tm[0].ToString()=="-")
            haur = int.Parse(tm[1].ToString() + tm[2].ToString()) * 60 + int.Parse(tm[4].ToString() + tm[5].ToString());
            else
                haur = int.Parse(tm[0].ToString() + tm[1].ToString()) * 60 + int.Parse(tm[3].ToString() + tm[4].ToString());
            double hhur = double.Parse(haur.ToString()) / 60;
            Open();
            cmd = new SqlCommand("UPDATE [dbo].[Admins_register] SET [outt] = @ot ,[houres] = @hr,[actual_hourss] = @hhr WHERE Guidid=@id and [day]=@dy and [month]=@mn", sqlconn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@hr", haur);
            cmd.Parameters.AddWithValue("@dy", dy);
            cmd.Parameters.AddWithValue("@mn", mont);
            cmd.Parameters.AddWithValue("@hhr", Math.Round(hhur,2));
            cmd.Parameters.AddWithValue("@ot", full);
            cmd.ExecuteNonQuery();
            Close();
            Button4.Visible = false;
            Response.Redirect("Log_in.aspx");
        }
        private void new_tb(int tnum, GridView gd)
        {
            string dat = datefulle();
            DataTable dt1 = new DataTable();
            dt1.Columns.Add("Task1", typeof(string));
            dt1.Columns.Add("date", typeof(string));
            cmd = new SqlCommand("SELECT [Task" + tnum + "],[taskdone" + tnum + "],[Date] FROM [dbo].[Guidtasks] WHERE Guidid=@st", sqlconn);
            cmd.Parameters.AddWithValue("@st", id);
            Open();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                DataRow row1 = dt1.NewRow();
                if (dr.GetValue(1).ToString() == "N"&&DateTime.Compare(DateTime.Parse(dr.GetValue(2).ToString()), DateTime.Parse(dat))<=0)
                {
                    row1["Task1"] = dr.GetValue(0).ToString();
                    row1["date"] = dr.GetValue(2).ToString();
                    dt1.Rows.Add(row1);
                }
            }
            Close();
            gd.DataSource = dt1;
            gd.DataBind();
        }
        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "done1")
            {
                int crow = int.Parse(e.CommandArgument.ToString());
                string date = GridView1.Rows[crow].Cells[2].Text;
                cmd = new SqlCommand("UPDATE [dbo].[Guidtasks] SET [taskdone1] = 'Y' WHERE Guidid=@st and [Date] =@dt", sqlconn);
                cmd.Parameters.AddWithValue("@st", id);
                cmd.Parameters.AddWithValue("@dt", date);
                Open();
                cmd.ExecuteNonQuery();
                Close();
                new_tb(1, GridView1);
            }
        }
        protected void GridView2_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "done1")
            {
                int crow = int.Parse(e.CommandArgument.ToString());
                string date = GridView2.Rows[crow].Cells[2].Text;
                cmd = new SqlCommand("UPDATE [dbo].[Guidtasks] SET [taskdone2] = 'Y' WHERE Guidid=@st and [Date] =@dt", sqlconn);
                cmd.Parameters.AddWithValue("@st", id);
                cmd.Parameters.AddWithValue("@dt", date);
                Open();
                cmd.ExecuteNonQuery();
                Close();
                new_tb(2, GridView2);
            }
        }
        protected void GridView3_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "done1")
            {
                int crow = int.Parse(e.CommandArgument.ToString());
                string date = GridView3.Rows[crow].Cells[2].Text;
                cmd = new SqlCommand("UPDATE [dbo].[Guidtasks] SET [taskdone3] = 'Y' WHERE Guidid=@st and [Date] =@dt", sqlconn);
                cmd.Parameters.AddWithValue("@st", id);
                cmd.Parameters.AddWithValue("@dt", date);
                Open();
                cmd.ExecuteNonQuery();
                Close();
                new_tb(3, GridView3);
            }
        }
        protected void GridView4_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "done1")
            {
                int crow = int.Parse(e.CommandArgument.ToString());
                string date = GridView4.Rows[crow].Cells[2].Text;
                cmd = new SqlCommand("UPDATE [dbo].[Guidtasks] SET [taskdone4] = 'Y' WHERE Guidid=@st and [Date] =@dt", sqlconn);
                cmd.Parameters.AddWithValue("@st", id);
                cmd.Parameters.AddWithValue("@dt", date);
                Open();
                cmd.ExecuteNonQuery();
                Close();
                new_tb(4, GridView4);
            }
        }
        protected void Button5_Click(object sender, EventArgs e)
        {
            Button8.Visible = true;
            lblupload.Visible = true;
            FileUpload1.Visible = true;
            Button5.Visible = false;
        }
        protected void Button7_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("File", typeof(string));
            dt.Columns.Add("Size", typeof(string));
            dt.Columns.Add("Type", typeof(string));
            foreach (string sf in Directory.GetFiles(Server.MapPath("~\\taskes\\" + Label1.Text+ "\\")))
            {
                FileInfo fin = new FileInfo(sf);
                dt.Rows.Add(fin.Name, fin.Length, extn(fin.Extension));
            }
            GridView5.DataSource = dt;
            GridView5.DataBind();
            GridView5.Visible = true;
        }
        private string extn(string x)
        {
            string y;
            switch (x)
            {
                case ".jpg":
                case ".png":
                    y = "Image";
                    break;
                case ".doc":
                case ".docx":
                    y = "Microsoft Word Document";
                    break;
                case ".xls":
                case ".xlsx":
                    y = "Microsoft Excel Document";
                    break;
                case ".txt":
                    y = "Text Document";
                    break;
                case ".pdf":
                    y = "PDF Document";
                    break;
                default:
                    y = "Unknown";
                    break;
            }
            return y;
        }
        /*protected void Button6_Click(object sender, EventArgs e)
        {
            lblupload.Visible = false;
            if (FileUpload1.HasFile)
            {
                string fe = Path.GetExtension(FileUpload1.PostedFile.FileName);
                if (fe.ToLower() == ".xlsx" || fe.ToLower() == ".xls")
                {
                    FileUpload1.PostedFile.SaveAs(Server.MapPath("~\\taskes\\") + Label1.Text + datemon() + "_" + dateday() + fe);
                    Button6.Visible = false;
                    FileUpload1.Visible = false;
                    lblupload.Visible = false;
                    Button5.Visible = true;
                }
                else
                    lblupload.Visible = true;
            }
        }*/
        protected void Button1_Click(object sender, EventArgs e)
        {
            Label5.Text = "Old password";
            Button1.Visible = false;
            tdtxt.Visible = true;
            TextBox2.Visible = true;
            TextBox1.Visible = false;
            Label4.Visible = false;
        }

        protected void Button8_Click(object sender, EventArgs e)
        {
            lblupload.Visible = false;
            if (FileUpload1.HasFile)
            {
                string[] name = FileUpload1.PostedFile.FileName.Split('.');
                string fe = Path.GetExtension(FileUpload1.PostedFile.FileName);
                if (fe.ToLower() == ".xlsx" || fe.ToLower() == ".xls" || fe.ToLower() == ".pdf" || fe.ToLower() == ".docx" || fe.ToLower() == ".doc" || fe.ToLower() == ".txt" || fe.ToLower() == ".png" || fe.ToLower() == ".jpg")
                {
                    if (!Directory.Exists(Server.MapPath("~\\taskes\\" + Label1.Text.ToUpper())))
                        Directory.CreateDirectory(Server.MapPath("~\\taskes\\" + Label1.Text.ToUpper()));
                    FileUpload1.PostedFile.SaveAs(Server.MapPath("~\\taskes\\" + Label1.Text.ToUpper() + "\\") + name[0] + "_" + Label1.Text + "_" + datemon() + "_" + dateday() + fe);
                    Button5.Visible = true;
                    Button8.Visible = false;
                    lblupload.Visible = false;
                    FileUpload1.Visible = false;
                }
                else
                    lblupload.Visible = true;
            }
        }

        protected void TextBox2_TextChanged(object sender, EventArgs e)
        {
            if (Label5.Text == "Old password")
                if (pass == TextBox2.Text)
                {
                    tdbtn.Visible = true;
                    Label5.Text = "Enter new password";
                    TextBox2.Text = "";
                }
        }
        protected void Button2_Click(object sender, EventArgs e)
        {
            if (TextBox2.Text != "")
            {
                cmd = new SqlCommand("UPDATE [dbo].[Admins] SET [pass] = @ps WHERE ID=@id", sqlconn);
                cmd.Parameters.AddWithValue("@ps", TextBox2.Text);
                cmd.Parameters.AddWithValue("@id", id);
                Open();
                if (cmd.ExecuteNonQuery() > 0)
                {
                    TextBox2.Visible = false;
                    tdbtn.Visible = false;
                    Label5.Text = "Your password changed";
                    TextBox1.Text = TextBox2.Text;
                    pass = TextBox2.Text;
                }
                Close();
                TextBox1.Visible = true;
                Label4.Visible = true;
            }
        }
        protected void GridView5_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Download")
            {
                Response.Clear();
                Response.ContentType = "application/octect-stream";
                Response.AppendHeader("content-Disposition", "filename=" + e.CommandArgument);
                Response.TransmitFile(Server.MapPath("~\\taskes\\"+Label1.Text+"\\") + e.CommandArgument);
                Response.End();
            }
        }
    }
}