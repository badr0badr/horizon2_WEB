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
    public partial class uploadpage : System.Web.UI.Page
    {
        private static string con = ConfigurationManager.ConnectionStrings["sqlcon"].ConnectionString;
        SqlConnection sqlconn = new SqlConnection(con);
        SqlCommand cmd;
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
        public string datemon()
        {
            cmd = new SqlCommand("select DATEPART(MM,GETDATE())", sqlconn);
            Open_sql();
            string x = cmd.ExecuteScalar().ToString();
            Close_sql();
            return x;
        }
        public string dateday()
        {
            cmd = new SqlCommand("select DATEPART(DD,GETDATE())", sqlconn);
            Open_sql();
            string x = cmd.ExecuteScalar().ToString();
            Close_sql();
            return x;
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
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                lblid.Text = Session["idval"].ToString();
                if(lblid.Text[0].ToString()=="G")
                {
                    DataTable dt = new DataTable();
                    dt.Columns.Add("File", typeof(string));
                    dt.Columns.Add("Size", typeof(string));
                    dt.Columns.Add("Type", typeof(string));
                    foreach (string sf in Directory.GetFiles(Server.MapPath("~\\taskes\\" + lblid.Text + "\\")))
                    {
                        FileInfo fin = new FileInfo(sf);
                        dt.Rows.Add(fin.Name, fin.Length, extn(fin.Extension));
                    }
                    GridView5.DataSource = dt;
                    GridView5.DataBind();
                    GridView5.Visible = true;
                }
                else
                {
                    Button1.Visible = true;
                    TextBox1.Visible = true;
                    Label1.Visible = true;
                }
            }
            catch
            { Response.Redirect("Log_in.aspx"); }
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
                    lblupload.Visible = false;
                    DataTable dt = new DataTable();
                    dt.Columns.Add("File", typeof(string));
                    dt.Columns.Add("Size", typeof(string));
                    dt.Columns.Add("Type", typeof(string));
                    if (lblid.Text[0].ToString() == "G")
                    {
                        if (!Directory.Exists(Server.MapPath("~\\taskes\\" + lblid.Text.ToUpper())))
                            Directory.CreateDirectory(Server.MapPath("~\\taskes\\" + lblid.Text.ToUpper()));
                        FileUpload1.PostedFile.SaveAs(Server.MapPath("~\\taskes\\" + lblid.Text.ToUpper() + "\\") + name[0] + "_" + lblid.Text + "_" + datemon() + "_" + dateday() + fe);
                        foreach (string sf in Directory.GetFiles(Server.MapPath("~\\taskes\\" + lblid.Text + "\\")))
                        {
                            FileInfo fin = new FileInfo(sf);
                            dt.Rows.Add(fin.Name, fin.Length, extn(fin.Extension));
                        }
                    }
                    else
                    {
                        if (!Directory.Exists(Server.MapPath("~\\taskes\\" + TextBox1.Text.ToUpper())))
                            Directory.CreateDirectory(Server.MapPath("~\\taskes\\" + TextBox1.Text.ToUpper()));
                        FileUpload1.PostedFile.SaveAs(Server.MapPath("~\\taskes\\" + TextBox1.Text.ToUpper() + "\\") + name[0] + "_" + TextBox1.Text + "_" + datemon() + "_" + dateday() + fe);
                        foreach (string sf in Directory.GetFiles(Server.MapPath("~\\taskes\\" + TextBox1.Text + "\\")))
                        {
                            FileInfo fin = new FileInfo(sf);
                            dt.Rows.Add(fin.Name, fin.Length, extn(fin.Extension));
                        }
                    }
                    GridView5.DataSource = dt;
                    GridView5.DataBind();
                    GridView5.Visible = true;
                }
                else
                    lblupload.Visible = true;
            }
        }
        protected void GridView5_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Download")
            {
                if (lblid.Text[0].ToString() == "G")
                {
                    Response.Clear();
                    Response.ContentType = "application/octect-stream";
                    Response.AppendHeader("content-Disposition", "filename=" + e.CommandArgument);
                    Response.TransmitFile(Server.MapPath("~\\taskes\\" + lblid.Text + "\\") + e.CommandArgument);
                    Response.End();
                }
                else
                {
                    Response.Clear();
                    Response.ContentType = "application/octect-stream";
                    Response.AppendHeader("content-Disposition", "filename=" + e.CommandArgument);
                    Response.TransmitFile(Server.MapPath("~\\taskes\\" + TextBox1.Text + "\\") + e.CommandArgument);
                    Response.End();
                }
            }
        }

        protected void Button9_Click(object sender, EventArgs e)
        {
            if (lblid.Text[0].ToString() == "G")
                Response.Redirect("ProfileGuide.aspx");
            else
                Response.Redirect("adminprofile.aspx");
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("File", typeof(string));
            dt.Columns.Add("Size", typeof(string));
            dt.Columns.Add("Type", typeof(string));
            foreach (string sf in Directory.GetFiles(Server.MapPath("~\\taskes\\" + TextBox1.Text + "\\")))
            {
                FileInfo fin = new FileInfo(sf);
                dt.Rows.Add(fin.Name, fin.Length, extn(fin.Extension));
            }
            GridView5.DataSource = dt;
            GridView5.DataBind();
            GridView5.Visible = true;
        }
    }
}