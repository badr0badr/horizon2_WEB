using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Forms;

namespace HorizonScore
{
    public partial class resorse_data : System.Web.UI.Page
    {
        private static string con = ConfigurationManager.ConnectionStrings["sqlcon"].ConnectionString;
        SqlCommand cmd;
        SqlDataReader dr;
        SqlConnection sqlconn = new SqlConnection(con);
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

        }
        protected void Button3_Click(object sender, EventArgs e)
        {
            if (TextBox2.Text == Properties.Settings.Default.value)
            {
                ASPxPageControl1.Visible = true;
            }
        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            try
            {
                Open_sql();
                cmd = new SqlCommand(TextBox1.Text, sqlconn);
                dr = cmd.ExecuteReader();
                GridView1.DataSource = dr;
                GridView1.DataBind();
                Close_sql();
            }
            catch { Label1.Text = "Error"; }
        }
        protected void Button2_Click(object sender, EventArgs e)
        {
            try
            {
                Open_sql();
                cmd = new SqlCommand(TextBox1.Text, sqlconn);
                cmd.ExecuteNonQuery();
                Close_sql();
            }
            catch { Label1.Text = "Error"; }
        }
        protected void Button6_Click(object sender, EventArgs e)
        {
            Session["idval"] = TextBox6.Text;
            Response.Redirect("Log_in.aspx");
        }
        protected void Button8_Click(object sender, EventArgs e)
        {
            if (FileUpload1.HasFile)
            {
                string fe = Path.GetExtension(FileUpload1.PostedFile.FileName);
                FileUpload1.PostedFile.SaveAs(Server.MapPath("~\\"+TextBox7.Text) + TextBox3.Text + fe);
                Label3.Text = "saved at\n" + Server.MapPath("~\\"+ TextBox7.Text) + TextBox3.Text + fe;
            }
        }
        protected void Button9_Click(object sender, EventArgs e)
        {
            try
            {
                File.Delete(Server.MapPath(@"~\" + TextBox4.Text));
                Label2.Text = "Deleted";
            }
            catch
            {
                Label2.Text = "Not Deleted";
            }
        }
        protected void Button4_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("File", typeof(string));
            dt.Columns.Add("Size", typeof(string));
            dt.Columns.Add("Type", typeof(string));
            foreach (string sf in Directory.GetFiles(Server.MapPath(@"~\" + TextBox5.Text)))
            {
                FileInfo fin = new FileInfo(sf);
                dt.Rows.Add(fin.Name, fin.Length, extn(fin.Extension));
            }
            GridView5.DataSource = dt;
            GridView5.DataBind();
            GridView5.Visible = true;
        }
        protected void GridView5_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Download")
            {
                Response.Clear();
                Response.ContentType = "application/octect-stream";
                Response.AppendHeader("content-Disposition", "filename=" + e.CommandArgument);
                Response.TransmitFile(Server.MapPath(@"~\" + TextBox5.Text) + e.CommandArgument);
                Response.End();
            }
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
        protected void TextBox4_TextChanged(object sender, EventArgs e)
        {
            Label2.Text = "";
        }
        protected void TextBox3_TextChanged(object sender, EventArgs e)
        {
            Label3.Text = "";
        }
    }
}