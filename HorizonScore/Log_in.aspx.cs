 using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HorizonScore
{
    public partial class Log_in : System.Web.UI.Page
    {
        SqlCommand cmd;
        SqlDataReader dr;
        private static string con = ConfigurationManager.ConnectionStrings["sqlcon"].ConnectionString;
        private static SqlConnection sqlconn = new SqlConnection(con);
        //SqlConnection sqlconn = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=HorizoN;Integrated Security=True");
        private static string Id, naame, type, pass;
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
        public string[] Splits(string idcode)
        {
            string[] result = new string[idcode.Length];
            int i = 0;
            foreach (char c in idcode)
            {
                result[i] = c.ToString();
                i++;
            }
            return result;
        }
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
        public string datemon()
        {
            cmd = new SqlCommand("select DATEPART(MM,GETDATE())", sqlconn);
            Open();
            string x = cmd.ExecuteScalar().ToString();
            Close();
            return x;
        }
        protected void btnsignup_Click(object sender, EventArgs e)
        {
            Response.Redirect("ST_W_Home.aspx");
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
                if (Session["hwclsave"].ToString() == "done")
                {
                    Response.Redirect("ProfileGuide.aspx");
                }
            }
            catch { }
            try
            {
                if (Session["gobackst"].ToString() == "Y")
                {
                    Response.Redirect("studprofile.aspx");
                }
            }
            catch { }
        }
        protected void btnlogin_Click(object sender, EventArgs e)
        {
            char[] spl = Split(txtid.Value);
            string stno = "y";
            try
            {
                int xx = int.Parse(spl[0].ToString());
                stno = "n";
            }
            catch { stno = "y"; }
            if (stno == "y")
            {
                string cheak = "null";
                Open();
                cmd = new SqlCommand("SELECT [ID],[pass],[Name],[type] FROM [dbo].[Admins] WHERE ID=@st", sqlconn);
                cmd.Parameters.AddWithValue("@st", txtid.Value);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Id = dr.GetValue(0).ToString();
                    cheak = dr.GetValue(0).ToString();
                    pass = dr.GetValue(1).ToString();
                    naame = dr.GetValue(2).ToString();
                    type = dr.GetValue(3).ToString();
                }
                Close();
                if (cheak != "null")
                {
                    if (txtpass.Value == pass)
                    {
                        Session["idval"] = txtid.Value.ToUpper();
                        string dy = dateday();
                        string mont = datemon();
                        string full = datefull();
                        string cheakent = "null";
                        string cheakoutt = "N";
                        cmd = new SqlCommand("SELECT [enter],[outt] FROM [dbo].[Admins_register] where Guidid=@id and [day]=@dy and [month]=@mn", sqlconn);
                        cmd.Parameters.AddWithValue("@id", txtid.Value.ToUpper());
                        cmd.Parameters.AddWithValue("@dy", dy);
                        cmd.Parameters.AddWithValue("@mn", mont);
                        Open();
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            cheakent = dr.GetValue(0).ToString();
                            cheakoutt = dr.GetValue(1).ToString();
                        }
                        Close();
                        if (cheakent != "null" && cheakoutt != "N")
                            lblerror.Text = "لقد تم تسجيل الخروج مسبقا لا يمكن الدخول";
                        else
                        {
                            if (cheakent == "null")
                            {
                                cmd = new SqlCommand("INSERT INTO [dbo].[Admins_register] ([Guidid],[enter],[day],[month]) VALUES (@id,@en,@dy,@mn)", sqlconn);
                                cmd.Parameters.AddWithValue("@id", txtid.Value.ToUpper());
                                cmd.Parameters.AddWithValue("@en", full);
                                cmd.Parameters.AddWithValue("@dy", dy);
                                cmd.Parameters.AddWithValue("@mn", mont);
                                Open();
                                if (cmd.ExecuteNonQuery() > 0) { }
                                Close();
                            }
                            int ddy = 0, mmn = 0, incry = -1;
                        A:
                            cmd = new SqlCommand("select DATEPART(DD,DATEADD(DAY,@dy,GETDATE()))", sqlconn);
                            cmd.Parameters.AddWithValue("@dy", incry);
                            Open();
                            ddy = int.Parse(cmd.ExecuteScalar().ToString());
                            Close();
                            cmd = new SqlCommand("select DATEPART(MM,DATEADD(DAY,@dy,GETDATE()))", sqlconn);
                            cmd.Parameters.AddWithValue("@dy", incry);
                            Open();
                            mmn = int.Parse(cmd.ExecuteScalar().ToString());
                            Close();
                            cheakent = "null";
                            string cheakout = "null";
                            cmd = new SqlCommand("SELECT [enter],[outt] FROM [dbo].[Admins_register] where Guidid=@id and [month]=@mn and [day]=@dy", sqlconn);
                            cmd.Parameters.AddWithValue("@id", txtid.Value.ToUpper());
                            cmd.Parameters.AddWithValue("@dy", ddy.ToString());
                            cmd.Parameters.AddWithValue("@mn", mmn.ToString());
                            Open();
                            dr = cmd.ExecuteReader();
                            while (dr.Read())
                            {
                                cheakent = dr.GetValue(0).ToString();
                                cheakout = dr.GetValue(1).ToString();
                            }
                            Close();
                            if (cheakent == "null")
                            {
                                incry--;
                                goto A;
                            }
                            else
                            {
                                /////////////////////////////////////////////////////////////////////////////////////////////////////////{}/////////////
                            }
                            if (type == "GD")
                                Response.Redirect("ProfileGuide.aspx");
                            else if (type == "AD" )
                                Response.Redirect("adminprofile.aspx");
                            else if ( type == "SP" || type == "GM" || type=="TM")
                                Response.Redirect("TM_page.aspx");
                        }
                    }
                    else
                        lblerror.Text = "Enter you corret Password";
                }
                else
                    lblerror.Text = "Enter you corret ID or Password";
            }
            else
            {
                string cheak = "null";
                Open();
                cmd = new SqlCommand("SELECT [ID],[password],[Name] FROM [dbo].[student_data] WHERE ID=@st", sqlconn);
                cmd.Parameters.AddWithValue("@st", txtid.Value);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Id = dr.GetValue(0).ToString();
                    cheak = dr.GetValue(0).ToString();
                    pass = dr.GetValue(1).ToString();
                    naame = dr.GetValue(2).ToString();
                }
                Close();
                if (cheak != "null")
                {
                    if (txtpass.Value == pass)
                    {
                        string[] spid = Splits(txtid.Value);
                        string fid = spid[0] + spid[1] + spid[2];
                        if (int.Parse(spid[3] + spid[4]) <= 20)
                            fid += "A";
                        else if (int.Parse(spid[3] + spid[4]) <= 60)
                            fid += "B";
                        else if (int.Parse(spid[3] + spid[4]) <= 100)
                            fid += "C";
                        //////////////////code//////////
                        string ent = "", ou = "";
                        Open();
                        cmd = new SqlCommand("SELECT [Enter],[Out] FROM [dbo].[Groups_table_dates] where [GroupName] =@id and [DayData]=@dy", sqlconn);
                        cmd.Parameters.AddWithValue("@id", fid);
                        cmd.Parameters.AddWithValue("@dy", DateTime.Now.DayOfWeek.ToString().ToLower());
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            ent = dr.GetValue(0).ToString();
                            ou = dr.GetValue(1).ToString();
                        }
                        if (ent == "" || ou == "")
                        {
                            ent = "1:00 AM";
                            ou = "2:00 AM";
                        }
                        Close();
                        Session["idstud"] = txtid.Value;
                        if (DateTime.Compare(DateTime.Parse(DateTime.Now.ToLongTimeString()), DateTime.Parse(ent)) > 0 && DateTime.Compare(DateTime.Parse(DateTime.Now.ToShortTimeString()), DateTime.Parse(ou)) < 0)
                        {
                            Response.Redirect("studprofile.aspx");
                        }
                        else
                        {
                            Response.Redirect("studentprofile.aspx");
                        }

                    }
                    else
                        lblerror.Text = "Enter you corret Password";
                }
                else
                    lblerror.Text = "Enter you corret ID or Password";
            }
        }

        protected void btnexam_Click(object sender, EventArgs e)
        {
            Response.Redirect("exam.aspx");
        }
    }
}