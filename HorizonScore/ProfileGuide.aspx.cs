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
using System.Globalization;
using System.Drawing;
namespace HorizonScore
{
    public partial class Profile : System.Web.UI.Page
    {
        #region Helper
        private static string con = ConfigurationManager.ConnectionStrings["sqlcon"].ConnectionString;
        ListBox listmid = new ListBox();
        ListBox listmidnot = new ListBox();
        ListBox listmidnotcon = new ListBox();
        Label lblmonth = new Label();
        SqlCommand cmd;
        SqlDataReader dr;
        SqlConnection sqlconn = new SqlConnection(con);
        private Color green = Color.Green;
        private Color brown = Color.Orange;
        private Color red = Color.FromArgb(255, 51, 0);
        public void Open_sql()
        {
            try
            {
                sqlconn.Open();
            }
            catch
            {
                sqlconn.Close();
                sqlconn.Open();
            }
        }
        public void Close_sql()
        {
            try
            {
                sqlconn.Close();
            }
            catch { }
        }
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
        public string datefull()
        {
            cmd = new SqlCommand("declare @day nvarchar(2),@HH nvarchar(2),@MN nvarchar(2),@month nvarchar(2),@year nvarchar(4),@date nvarchar(20) set @day= DATEPART(DD,GETDATE()) set @month= DATEPART(MM,GETDATE()) set @year= DATEPART(YYYY,GETDATE()) set @HH= DATEPART(HH,GETDATE()) set @MN= DATEPART(MI,GETDATE()) set @date=@day+'/'+@month+'/'+@year+'  '+@HH+':'+@MN select @date", sqlconn);
            Open_sql();
            string x = cmd.ExecuteScalar().ToString();
            Close_sql();
            return x;
        }
        public string datefulle()
        {
            cmd = new SqlCommand("declare @day nvarchar(2),@month nvarchar(2),@year nvarchar(4),@date nvarchar(20) set @day= DATEPART(DD,GETDATE()) set @month= DATEPART(MM,GETDATE()) set @year= DATEPART(YYYY,GETDATE()) set @date=@day+'/'+@month+'/'+@year select @date", sqlconn);
            Open_sql();
            string x = cmd.ExecuteScalar().ToString();
            Close_sql();
            return x;
        }
        public string dateweek(int inc)
        {
            string day = "";
            cmd = new SqlCommand("select DATEPART(WEEKDAY,GETDATE())", sqlconn);
            Open_sql();
            string x = cmd.ExecuteScalar().ToString();
            Close_sql();
            int dy = int.Parse(x) + inc;
            switch (dy)
            {
                case 1:
                    day = "sunday";
                    break;
                case 2:
                    day = "monday";
                    break;
                case 3:
                    day = "tuesday";
                    break;
                case 4:
                    day = "wednesday";
                    break;
                case 5:
                    day = "thursday";
                    break;
                case 6:
                    day = "friday";
                    break;
                case 7:
                case 0:
                    day = "saturday";
                    break;
            }
            return day;
        }
        public string datemon()
        {
            cmd = new SqlCommand("select DATEPART(MM,GETDATE())", sqlconn);
            Open_sql();
            string x = cmd.ExecuteScalar().ToString();
            Close_sql();
            return x;
        }
        public string getmonth(int increment)
        {
            int mn = int.Parse(datemon()) + increment;
            if (mn > 12)
                mn -= 12;
            string month = "";
            switch (mn)
            {
                case 1:
                    month = "jan";
                    break;
                case 2:
                    month = "feb";
                    break;
                case 3:
                    month = "march";
                    break;
                case 4:
                    month = "apr";
                    break;
                case 5:
                    month = "may";
                    break;
                case 6:
                    month = "jun";
                    break;
                case 7:
                    month = "jul";
                    break;
                case 8:
                    month = "aug";
                    break;
                case 9:
                    month = "sep";
                    break;
                case 10:
                    month = "oct";
                    break;
                case 11:
                    month = "nov";
                    break;
                case 12:
                    month = "dec";
                    break;
            }
            return month;
        }
        public string dateyear()
        {
            cmd = new SqlCommand("select DATEPART(YY,GETDATE())", sqlconn);
            Open_sql();
            string x = cmd.ExecuteScalar().ToString();
            Close_sql();
            return x;
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                try
                {
                  // Session["idval"] = "GD1";
                    string s = Session["idval"].ToString();
                    lblmonth.Text = getmonth(0);
                    Label6.Text = dateweek(0);
                    string spc = "N";
                    Session["mth"] = getmonth(0);
                    Open_sql();
                    cmd = new SqlCommand("SELECT [ID],[Name],[type],[spicial_GD] FROM [dbo].[Admins] WHERE ID=@st", sqlconn);
                    cmd.Parameters.AddWithValue("@st", s);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        lblid.Text = dr.GetValue(0).ToString();
                        lblname.Text = dr.GetValue(1).ToString();
                        lbltybe.Text = dr.GetValue(2).ToString();
                        spc = dr.GetValue(3).ToString();
                    }
                    Close_sql();
                    if (spc == "Y")
                        Button8.Visible = true;
                    rept.Text = "n";

                }
                catch
                {
                    Response.Redirect("Log_in.aspx");
                }
                Open_sql();
                cmd = new SqlCommand("select distinct [GroupName] from [Groups_table_dates] where Guidid='" + lblid.Text + "' and [GroupName] like N'%h%'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    ListBox1.Items.Add(dr.GetValue(0).ToString());
                }
                Close_sql();
            }
            ListBox lis = new ListBox(); ListBox lig = new ListBox();
            ListBox lits = new ListBox(); ListBox litg = new ListBox();
            DataTable tr = new DataTable();
            tr.Columns.Add("gr");
            tr.Columns.Add("ID");
            tr.Columns.Add("name");
            tr.Columns.Add("rev");
            if (dateweek(-1).ToLower() == "friday")
                cmd = new SqlCommand("SELECT distinct [GroupName] FROM [dbo].[Groups_table_dates] WHERE  DayData='" + dateweek(-2).ToLower() + "' and Guidid='" + lblid .Text+ "'", sqlconn);
            else
                cmd = new SqlCommand("SELECT distinct [GroupName] FROM [dbo].[Groups_table_dates] WHERE  DayData='" + dateweek(-1).ToLower() + "'and Guidid='" + lblid .Text+ "'", sqlconn);
            Open_sql();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                DataRow row = tr.NewRow();
                row["gr"]=dr.GetValue(0).ToString();
                lis.Items.Add(dr.GetValue(0).ToString());
                tr.Rows.Add(row);
            }
            Close_sql();
            GridView6.DataSource = tr;
            GridView6.DataBind();
            string dayy = dateday();
            string monthy = datemon();
            string monthyy = datemon();
            string yeary = dateyear();
            double qs = double.Parse(dayy) + 1; string nday = Convert.ToString(qs);
            double sp = double.Parse(dayy) + 2; string nnday = Convert.ToString(sp);
            string datenow = dayy + "/" + monthy + "/" + yeary;
            string dtenow = nday + "/" + monthy + "/" + yeary;
            string datnex = nnday + "/" + monthyy + "/" + yeary;
            string det = dayy + monthy;
            for (int i = 0; i < lis.Items.Count; i++)
            {
                cmd = new SqlCommand("SELECT [HGD],[CGD],[CD] FROM [dbo].[cheakCL] WHERE [ID]='"+lis.Items[i].Text+"'  ", sqlconn);
                cmd.Parameters.AddWithValue("@dt", datenow);
                Open_sql();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    if (dr.GetValue(0).ToString() == datenow && dr.GetValue(1).ToString() == datenow && dr.GetValue(2).ToString() == det)
                    {
                        GridView6.Rows[i].Cells[1].Text = "FINISHED";
                        GridView6.Rows[i].Cells[2].Text = "FINISHED";
                        GridView6.Rows[i].Cells[3].Text = "FINISHED";
                        GridView6.Rows[i].ForeColor = green;
                    }
                    if (dr.GetValue(0).ToString() == datenow && dr.GetValue(1).ToString() == datenow && dr.GetValue(2).ToString() != det)
                    {
                        GridView6.Rows[i].Cells[3].Text = "NOT RECOVERD";
                        GridView6.Rows[i].Cells[2].Text = "FINISHED";
                        GridView6.Rows[i].Cells[1].Text = "FINISHED";
                        GridView6.Rows[i].ForeColor = brown;
                    }
                    if (dr.GetValue(0).ToString() == datenow && dr.GetValue(1).ToString() != datenow && dr.GetValue(2).ToString() != det)
                    {
                        GridView6.Rows[i].Cells[3].Text = "NOT RECOVERD";
                        GridView6.Rows[i].Cells[2].Text = "FINISHED";
                        GridView6.Rows[i].Cells[1].Text = "NOT FINISHED";
                        GridView6.Rows[i].ForeColor = red;
                    }
                    if (dr.GetValue(0).ToString() != datenow && dr.GetValue(1).ToString() == datenow && dr.GetValue(2).ToString() != det)
                    {
                        GridView6.Rows[i].Cells[3].Text = "NOT RECOVERD";
                        GridView6.Rows[i].Cells[2].Text = "NOT FINISHED";
                        GridView6.Rows[i].Cells[1].Text = "FINISHED";
                        GridView6.Rows[i].ForeColor = red;
                    }
                    if (dr.GetValue(0).ToString() != datenow && dr.GetValue(1).ToString() != datenow && dr.GetValue(2).ToString() != det)
                    {
                        GridView6.Rows[i].Cells[3].Text = "NOT RECOVERD";
                        GridView6.Rows[i].Cells[2].Text = "NOT FINISHED";
                        GridView6.Rows[i].Cells[1].Text = "NOT FINISHED";
                        GridView6.Rows[i].ForeColor = red;
                    }
                }
                Close_sql();
            }
            
            GridView6.Visible = true;
            //cmd = new SqlCommand("SELECT [CGD],[HGD],[HD],[CD] FROM [dbo].[cheakCL] WHERE CGD=@dt  ", sqlconn);
            //cmd.Parameters.AddWithValue("@dt", datenow);
            //Open_sql();
            //dr = cmd.ExecuteReader();
            //while (dr.Read())
            //{
            //    lis.Items.Remove(dr.GetValue(0).ToString());
            //}
            //Close_sql();
            //cmd = new SqlCommand("SELECT [ID] FROM [dbo].[cheakCL] WHERE HGD=@dt", sqlconn);
            //cmd.Parameters.AddWithValue("@dt", datenow);
            //Open_sql();
            //dr = cmd.ExecuteReader();
            //while (dr.Read())
            //{
            //    lits.Items.Remove(dr.GetValue(0).ToString());
            //}
            //Close_sql();
            //cmd = new SqlCommand("SELECT [ID] FROM [dbo].[cheakCL] WHERE HD=@dt", sqlconn);
            //cmd.Parameters.AddWithValue("@dt", det);
            //Open_sql();
            //dr = cmd.ExecuteReader();
            //while (dr.Read())
            //{
            //    lig.Items.Remove(dr.GetValue(0).ToString());
            //}
            //Close_sql();
            //cmd = new SqlCommand("SELECT [ID] FROM [dbo].[cheakCL] WHERE CD=@dt", sqlconn);
            //cmd.Parameters.AddWithValue("@dt", det);
            //Open_sql();
            //dr = cmd.ExecuteReader();
            //while (dr.Read())
            //{
            //    litg.Items.Remove(dr.GetValue(0).ToString());
            //}
            //Close_sql();
            //int wq = lis.Items.Count; int qw = lits.Items.Count; int fw = lig.Items.Count; int qf = litg.Items.Count;

            //if (qw != 0 || wq != 0 || fw != 0 || qf != 0)
            //{
            //    int[] arr = { wq, qw, fw, qf };
            //    int arry = arr.Max();

            //    DataTable tabl = new DataTable();
            //    tabl.Columns.Add("ID");
            //    tabl.Columns.Add("name");

            //    for (int i = 0; i < arry; i++)
            //    {
            //        DataRow row = tabl.NewRow();
            //        if (i < lits.Items.Count)
            //            row["ID"] = lits.Items[i].Text;
            //        else
            //            row["ID"] = "";
            //        if (i < lis.Items.Count)
            //            row["name"] = lis.Items[i].Text;
            //        else
            //            row["name"] = "";

            //        tabl.Rows.Add(row);
            //        GridView6.DataSource = tabl;
            //        GridView6.DataBind();
            //        GridView6.Visible = true;
            //    }
            //}
            string ewq = DateTime.Now.DayOfWeek.ToString();
            string tmnw = DateTime.Now.TimeOfDay.ToString();
            DataTable table = new DataTable();
            table.Columns.Add("ID");
            table.Columns.Add("name");
            table.Columns.Add("date");
            table.Columns.Add("Gnote");
            Open_sql();
            cmd = new SqlCommand("select GroupName,enter ,out  from Groups_table_dates where DayData='" + ewq + "'and Guidid='" + lblid.Text + "'", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                DataRow row = table.NewRow();
                row["ID"] = dr.GetValue(0).ToString();
                row["name"] = dr.GetValue(1).ToString();
                row["date"] = dr.GetValue(2).ToString();
                row["Gnote"] = "";
                table.Rows.Add(row);
            }
            Close_sql();
            GridView11.DataSource = table;
            GridView11.DataBind();
            GridView11.Visible = true;
            for (int i = 0; i < GridView11.Rows.Count; i++)
            {
                if (DateTime.Compare(DateTime.Parse(DateTime.Parse(tmnw, new CultureInfo("en-GB")).ToShortTimeString()), DateTime.Parse(GridView11.Rows[i].Cells[1].Text, new CultureInfo("en-GB"))) < 0)
                {
                    GridView11.Rows[i].Cells[3].Text = "Coming soon";
                    GridView11.Rows[i].ForeColor = red;
                }
                else if (DateTime.Compare(DateTime.Parse(DateTime.Parse(tmnw, new CultureInfo("en-GB")).ToShortTimeString()), DateTime.Parse(GridView11.Rows[i].Cells[1].Text, new CultureInfo("en-GB"))) > 0 && DateTime.Compare(DateTime.Parse(DateTime.Parse(tmnw, new CultureInfo("en-GB")).ToShortTimeString()), DateTime.Parse(GridView11.Rows[i].Cells[2].Text, new CultureInfo("en-GB"))) < 0)
                {
                    GridView11.Rows[i].Cells[3].Text = "Active";
                    GridView11.Rows[i].ForeColor = green;
                }
                if (DateTime.Compare(DateTime.Parse(DateTime.Parse(tmnw, new CultureInfo("en-GB")).ToShortTimeString()), DateTime.Parse(GridView11.Rows[i].Cells[2].Text, new CultureInfo("en-GB"))) > 0)
                {
                    GridView11.Rows[i].Cells[3].Text = "Finished";
                    GridView11.Rows[i].ForeColor = brown;
                }
            }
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
#endregion

        #region Student data entry
        protected void RadioButton1_CheckedChanged(object sender, EventArgs e)
        {
            GridViewhw.Visible = false;
            Label19.Visible = false;
            lblidst.Visible = false;
            lblnamest.Visible = false;
            Label5.Visible = false;
            DroplisthwST.Visible = false;
            lblGRID.Visible = false;
            tbew.Visible = false;
             string full = datefulle();
            DroplisthwGR.Items.Clear();
            ListBox lis = new ListBox();
            cmd = new SqlCommand("SELECT [GroupName] FROM [dbo].[Groups_table_dates] WHERE evalid=@id AND DayData='" + dateweek(0).ToLower() + "'", sqlconn);
            cmd.Parameters.AddWithValue("@id", lblid.Text);
            Open_sql();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lis.Items.Add(dr.GetValue(0).ToString());
            }
            Close_sql();
            if (dateweek(-1).ToLower() == "friday")
                cmd = new SqlCommand("SELECT [GroupName] FROM [dbo].[Groups_table_dates] WHERE evalid=@id AND DayData='" + dateweek(-2).ToLower() + "'", sqlconn);
            else
                cmd = new SqlCommand("SELECT [GroupName] FROM [dbo].[Groups_table_dates] WHERE evalid=@id AND DayData='" + dateweek(-1).ToLower() + "'", sqlconn);
            cmd.Parameters.AddWithValue("@id", lblid.Text);
            Open_sql();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lis.Items.Add(dr.GetValue(0).ToString());
            }
            Close_sql();

            cmd = new SqlCommand("SELECT [ID] FROM [dbo].[cheakCL] WHERE HGD=@dt", sqlconn);
            cmd.Parameters.AddWithValue("@dt", full);
            Open_sql();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lis.Items.Remove(dr.GetValue(0).ToString());
            }
            Close_sql();

            DroplisthwGR.Items.Add("Choose group");
            /////////////////////////////
            if (dateweek(0) == "saturday")
                cmd = new SqlCommand("SELECT [GroupName] FROM [dbo].[Groups_table_dates] WHERE evalid=@id AND DayData='" + dateweek(-2).ToLower() + "'", sqlconn);
            else
                cmd = new SqlCommand("SELECT [GroupName] FROM [dbo].[Groups_table_dates] WHERE evalid=@id AND DayData='" + dateweek(-1).ToLower() + "'", sqlconn);
            cmd.Parameters.AddWithValue("@id", lblid.Text);
            Open_sql();
            dr = cmd.ExecuteReader();
            while (dr.Read())//
            {
                DroplisthwGR.Items.Add(dr.GetValue(0).ToString());
            }
            Close_sql();
            cmd = new SqlCommand("SELECT [ID] FROM [dbo].[cheakCL] WHERE HGD=@dt", sqlconn);
            cmd.Parameters.AddWithValue("@dt", full);
            Open_sql();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                DroplisthwGR.Items.Remove(dr.GetValue(0).ToString());
            }
            Close_sql();
            lblhworcl.Text = "hw";
            lblautoman.Text = "m";
            tblv.Visible = true;
            DroplisthwGR.Visible = true;
        }
        protected void RadioButton2_CheckedChanged(object sender, EventArgs e)
        {
            GridViewhw.Visible = false;
            Label19.Visible = false;
            lblidst.Visible = false;
            lblnamest.Visible = false;
            Label5.Visible = false;
            DroplisthwST.Visible = false;
            lblGRID.Visible = false;
            tbew.Visible = false;
            string full = datefulle();
            DroplisthwGR.Items.Clear();
            DroplisthwGR.Items.Add("Choose group");
            cmd = new SqlCommand("SELECT [GroupName] FROM [dbo].[Groups_table_dates] WHERE  guidid=@id AND DayData='" + dateweek(0).ToLower() + "'", sqlconn);
            cmd.Parameters.AddWithValue("@id", lblid.Text);
            Open_sql();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                DroplisthwGR.Items.Add(dr.GetValue(0).ToString());
            }
            Close_sql();
            if (dateweek(-1).ToLower() == "friday")
                cmd = new SqlCommand("SELECT [GroupName] FROM [dbo].[Groups_table_dates] WHERE guidid=@id AND DayData='" + dateweek(-2).ToLower() + "'", sqlconn);
            else
                cmd = new SqlCommand("SELECT [GroupName] FROM [dbo].[Groups_table_dates] WHERE guidid=@id AND DayData='" + dateweek(-1).ToLower() + "'", sqlconn);
            cmd.Parameters.AddWithValue("@id", lblid.Text);
            Open_sql();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                DroplisthwGR.Items.Add(dr.GetValue(0).ToString());
            }
            Close_sql();
            cmd = new SqlCommand("SELECT [ID] FROM [dbo].[cheakCL] WHERE CGD=@dt", sqlconn);
            cmd.Parameters.AddWithValue("@dt", full);
            Open_sql();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                DroplisthwGR.Items.Remove(dr.GetValue(0).ToString());
            }
            Close_sql();
            lblhworcl.Text = "cl";
            lblautoman.Text = "m";
            tblv.Visible = true;
            DroplisthwGR.Visible = true;
        }
        protected void RadioButton3_CheckedChanged(object sender, EventArgs e)
        {
            GridViewhw.Visible = false;
            Label19.Visible = false;
            lblidst.Visible = false;
            lblnamest.Visible = false;
            Label5.Visible = false;
            DroplisthwST.Visible = false;
            lblGRID.Visible = false;
            tbew.Visible = false;
            string full = datefulle();
            DroplisthwGR.Items.Clear();
            DroplisthwGR.Items.Add("Choose group");
            cmd = new SqlCommand("SELECT distinct[GroupName] FROM [dbo].[Groups_table_dates] WHERE Guidid=@id ", sqlconn);
            cmd.Parameters.AddWithValue("@id", lblid.Text);
            Open_sql();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                DroplisthwGR.Items.Add(dr.GetValue(0).ToString());
            }
            Close_sql();
            lblhworcl.Text = "ex";
            lblautoman.Text = "m";
            tblv.Visible = true;
            DroplisthwGR.Visible = true;
            
        }
        protected void DroplisthwGR_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblmonth.Text = getmonth(0);
            string monf = datemon();
            if (DroplisthwGR.SelectedItem.ToString() == "Choose group") { }
            else
            {
                string comnd;
                int month = 1, guidecheak = 1, adminycheak = 1;
                char[] idgroup = Split(DroplisthwGR.SelectedItem.ToString());
                string goupname = idgroup[0].ToString() + idgroup[1].ToString() + idgroup[2].ToString();
                string classnum = idgroup[3].ToString();
            /////////////////////
            ///HW number
            ////////////////////
            A:
                if (lblhworcl.Text == "hw")
                    comnd = "SELECT [monthHW],[guidecheakHW],[admincheakHW] FROM [dbo].[HW_CLASS_cheak_increment] where groupid=@id";
                else 
                    comnd = "SELECT [monthCL],[guidecheakCL],[admincheakCL] FROM [dbo].[HW_CLASS_cheak_increment] where groupid=@id";
 
                    Open_sql();
                cmd = new SqlCommand(comnd, sqlconn);
                cmd.Parameters.AddWithValue("@id", DroplisthwGR.SelectedItem.ToString());
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    month = int.Parse(dr.GetValue(0).ToString());
                    guidecheak = int.Parse(dr.GetValue(1).ToString());
                    adminycheak = int.Parse(dr.GetValue(2).ToString());
                }
                Close_sql(); mnth.Text=Convert.ToString(month);
                if (month == int.Parse(monf))
                    if (adminycheak >= guidecheak)
                        lblQNn.Text = adminycheak.ToString();
                    else
                        lblQNn.Text = guidecheak.ToString();
                else
                {
                    if (lblhworcl.Text == "hw")
                        comnd = "UPDATE [dbo].[HW_CLASS_cheak_increment] SET [monthHW] = @mc ,[guidecheakHW] = @cc , [admincheakHW] = @cc WHERE groupid=@id";
                    else
                        comnd = "UPDATE [dbo].[HW_CLASS_cheak_increment] SET [monthCL] = @mc ,[guidecheakCL] = @cc , [admincheakCL] = @cc WHERE groupid=@id";
                    cmd = new SqlCommand(comnd, sqlconn);
                    cmd.Parameters.AddWithValue("@id", DroplisthwGR.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@mc", int.Parse(monf));
                    cmd.Parameters.AddWithValue("@cc", 1);
                    Open_sql();
                    cmd.ExecuteNonQuery();
                    Close_sql();
                    goto A;
                }
                ///////////////////////////
                if (lblhworcl.Text == "hw")
                    Label5.Text = "H.W. number" + lblQNn.Text;
                else if (lblhworcl.Text == "cl")
                    Label5.Text = "Class number " + lblQNn.Text;
                else if (lblhworcl.Text == "ex")
                    Label5.Text="Exam"+ month ;
                Label5.Visible = true;
                listmid.Items.Clear();
                if (lblhworcl.Text == "hw")
                    comnd = "SELECT " + lblmonth.Text + "_Data.HW" + lblQNn.Text + " , " + lblmonth.Text + "_Data.NH" + lblQNn.Text + " FROM dbo.ST_Data INNER JOIN dbo." + lblmonth.Text + "_Data ON dbo.ST_Data.ID = dbo." + lblmonth.Text + "_Data.ID WHERE " + lblmonth.Text + "_Data.ID LIKE '" + goupname + "%' AND ST_Data.Class = '" + classnum + "'";
                else if(lblhworcl.Text == "cl")
                    comnd = "SELECT " + lblmonth.Text + "_Data.CL" + lblQNn.Text + " , " + lblmonth.Text + "_Data.NC" + lblQNn.Text + " FROM dbo.ST_Data INNER JOIN dbo." + lblmonth.Text + "_Data ON dbo.ST_Data.ID = dbo." + lblmonth.Text + "_Data.ID WHERE " + lblmonth.Text + "_Data.ID LIKE '" + goupname + "%' AND ST_Data.Class = '" + classnum + "'";
                else if (lblhworcl.Text == "ex")
                    comnd = "SELECT " + lblmonth.Text + "_Data.Exam  , " + lblmonth.Text + "_Data.NC" + lblQNn.Text + " FROM dbo.ST_Data INNER JOIN dbo." + lblmonth.Text + "_Data ON dbo.ST_Data.ID = dbo." + lblmonth.Text + "_Data.ID WHERE " + lblmonth.Text + "_Data.ID LIKE '" + goupname + "%'";
                if (lblhworcl.Text != "hw")
                {
                    Label12.Visible = false;
                    TextBox6.Visible = false;
                    GridViewhw.Columns[3].Visible = false;
                    GridViewhw.Columns[4].Visible = false;
                    GridViewhw.Columns[5].Visible = false;
                    GridViewhw.Columns[6].Visible = false;
                    GridViewhw.Columns[7].Visible = false;
                }
                else
                {
                    Label12.Visible = true;
                    TextBox6.Visible = true;
                    GridViewhw.Columns[3].Visible = true;
                    GridViewhw.Columns[4].Visible = true;
                    GridViewhw.Columns[5].Visible = true;
                    GridViewhw.Columns[6].Visible = true;
                    GridViewhw.Columns[7].Visible = true;
                }
                cmd = new SqlCommand(comnd, sqlconn);
                Open_sql();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    listmid.Items.Add(dr.GetValue(0).ToString());
                    listmidnot.Items.Add(dr.GetValue(1).ToString());
                }
                Close_sql();
                DroplisthwST.Items.Clear();
                DroplisthwST.Items.Add("Choose student");
                if (listmid.Items.Count > 0)
                {
                    int back = 1;
                    if (int.Parse(lblQNn.Text) > 1)
                        back = int.Parse(lblQNn.Text) - 1;
                    if (lblhworcl.Text == "hw")
                        comnd = "SELECT " + lblmonth.Text + "_Data.NHH" + back + " FROM dbo.ST_Data INNER JOIN dbo." + lblmonth.Text + "_Data ON dbo.ST_Data.ID = dbo." + lblmonth.Text + "_Data.ID WHERE " + lblmonth.Text + "_Data.ID LIKE '" + goupname + "%' AND ST_Data.Class = '" + classnum + "'";
                    else if (lblhworcl.Text == "cl")
                        comnd = "SELECT " + lblmonth.Text + "_Data.NCC" + back + " FROM dbo.ST_Data INNER JOIN dbo." + lblmonth.Text + "_Data ON dbo.ST_Data.ID = dbo." + lblmonth.Text + "_Data.ID WHERE " + lblmonth.Text + "_Data.ID LIKE '" + goupname + "%' AND ST_Data.Class = '" + classnum + "'";
                    cmd = new SqlCommand(comnd, sqlconn);
                    Open_sql();
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        listmidnotcon.Items.Add(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                    DataTable table = new DataTable();
                    table.Columns.Add("ID", typeof(string));
                    table.Columns.Add("name", typeof(string));
                    table.Columns.Add("results", typeof(string));
                    table.Columns.Add("Note", typeof(string));
                    table.Columns.Add("const", typeof(string));
                    if (lblhworcl.Text == "hw")
                    comnd = "SELECT " + lblmonth.Text + "_Data.ID , ST_Data.Name , " + lblmonth.Text + "_Data.HW" + lblQNn.Text + " FROM dbo.ST_Data INNER JOIN dbo." + lblmonth.Text + "_Data ON dbo.ST_Data.ID = dbo." + lblmonth.Text + "_Data.ID WHERE " + lblmonth.Text + "_Data.ID LIKE '" + goupname + "%' AND ST_Data.Class = '" + classnum + "'";
                    else if (lblhworcl.Text == "cl")
                    comnd = "SELECT " + lblmonth.Text + "_Data.ID , ST_Data.Name , " + lblmonth.Text + "_Data.CL" + lblQNn.Text + " FROM dbo.ST_Data INNER JOIN dbo." + lblmonth.Text + "_Data ON dbo.ST_Data.ID = dbo." + lblmonth.Text + "_Data.ID WHERE " + lblmonth.Text + "_Data.ID LIKE '" + goupname + "%' AND ST_Data.Class = '" + classnum + "'";
                    else if (lblhworcl.Text == "ex")
                    comnd = "SELECT " + lblmonth.Text + "_Data.ID , ST_Data.Name , " + lblmonth.Text + "_Data.Exam FROM dbo.ST_Data INNER JOIN dbo." + lblmonth.Text + "_Data ON dbo.ST_Data.ID = dbo." + lblmonth.Text + "_Data.ID WHERE " + lblmonth.Text + "_Data.ID LIKE '" + goupname + "%' AND ST_Data.Class = '" + classnum + "'";
                        Open_sql();
                    cmd = new SqlCommand(comnd, sqlconn);
                    dr = cmd.ExecuteReader();
                    int ii = 0;
                    while (dr.Read())
                    {
                        DroplisthwST.Items.Add(dr.GetValue(0).ToString());
                        DataRow row = table.NewRow();
                        row["ID"] = dr.GetValue(0).ToString();
                        row["name"] = dr.GetValue(1).ToString();
                        row["results"] = dr.GetValue(2).ToString();
                        row["Note"] = " ";
                        row["const"] = listmidnotcon.Items[ii].ToString();
                        ii++;
                        table.Rows.Add(row);
                        GridViewhw.Visible = true;
                    }
                    Close_sql();
                    lblGRID.Text = DroplisthwGR.SelectedItem.ToString();
                    DroplisthwGR.Visible = false;
                    if (lblautoman.Text == "m")
                    {
                        GridViewhw.DataSource = table;
                        GridViewhw.DataBind();
                        lblidst.Text = GridViewhw.Rows[0].Cells[0].Text;
                        lblnamest.Text = GridViewhw.Rows[0].Cells[1].Text;
                        if (DroplisthwGR.SelectedItem.ToString()[1].ToString() == "h")
                        {
                            sthwindex.Text = (DroplisthwST.Items.Count - 1).ToString();
                            Button3.Text = "Add";
                            DroplisthwST.Visible = true;
                            btnsavehw.Visible = true;
                        }
                    }
                    else if (lblautoman.Text == "a")
                    {
                        Session["hwnum"] = lblQNn.Text;
                        Session["groupid"] = lblGRID.Text;
                        string stids = "";
                        for (int i = 0; i < DroplisthwST.Items.Count; i++)
                        {
                            stids += DroplisthwST.Items[i].ToString();
                        }
                        Session["stids"] = stids;
                        Response.Redirect("notefication.aspx");
                    }
                }
                else
                {
                    GridViewhw.Visible = false;
                    btnsavehw.Visible = false;
                    DroplisthwST.Visible = false;
                }
            }
            lblidst.Visible = true;
            lblnamest.Visible = true;
            if (lblhworcl.Text == "hw" && ListBox1.Items.Count != 0)
            {
                Table1.Visible = true;
                Open_sql();
                cmd = new SqlCommand("select [classtype] from [class_index_inc] where [groupid]='"+lblGRID.Text+"' and indx=1", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    htyp.Text = dr.GetValue(0).ToString();
                }
                Close_sql();
                Open_sql(); double yu = 0;
                cmd = new SqlCommand("select [main_Rec],[inc_cheak] from [st_increment] where [groupid]='"+lblGRID.Text+"' and [classtype]='"+htyp.Text+"'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    rec.Text = dr.GetValue(0).ToString();
                    yu= double.Parse(dr.GetValue(1).ToString());
                }
                Close_sql();

                string qw = Convert.ToString(yu) , nm="";
                if (rec.Text == "R")
                {
                    Open_sql();
                    cmd = new SqlCommand("select [hwanswer] from [revison_hw_data] where groupid='" + lblGRID.Text + "' and type='" + htyp.Text + "' and [hwnum]='" + qw + "'  and [month]='" + mnth.Text + "'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        nm = "Answers : " + dr.GetValue(0).ToString();
                    }

                    Close_sql();
                }
                else if (rec.Text == "N")
                {
                    Open_sql();
                    cmd = new SqlCommand("select [hwanswer] from [hw_data] where groupid='" + lblGRID.Text + "' and type='" + htyp.Text + "' and [hwnum]='" + qw + "' and [month]='" + mnth.Text + "'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        nm = "Answers : " + dr.GetValue(0).ToString();
                    }

                    Close_sql();
                }
                Label14.Text = nm;
            }
            if (lblhworcl.Text == "ex")
            {
                string[] spd = Splits(DroplisthwGR.SelectedItem.Text);
                string sid = spd[1];
                if (sid == "h")
                {
                    CheckBox5.Visible = true;    
                }
            }

        }
        protected void DroplisthwST_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (DroplisthwST.SelectedItem.ToString() == "Choose student") { }
            else
            {
                sthwindex.Text = (DroplisthwST.SelectedIndex - 1).ToString();
                lblidst.Text = GridViewhw.Rows[int.Parse(sthwindex.Text)].Cells[0].Text;
                lblnamest.Text = GridViewhw.Rows[int.Parse(sthwindex.Text)].Cells[1].Text;
                TextBox5.Text = GridViewhw.Rows[int.Parse(sthwindex.Text)].Cells[2].Text;
            }
            if (lblhworcl.Text == "ex")
            {
                CheckBox5.Visible = true;
                string[] spd = Splits(lblidst.Text);
                string sid = spd[1];
                string sd = spd[0] + spd[1];
                if (sid == "h")
                {
                    if (CheckBox5.Checked == false)
                    {
                        double res = 0, nrq = 1, nrc = 0, esy = 0, kl = 0;
                        Open_sql();
                        cmd = new SqlCommand("select [result] ,[NQ] from [New_Exams_Data] where [ID]='" + lblidst.Text + "' and [department]='AL'", sqlconn);
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            res = double.Parse(dr.GetValue(0).ToString());
                            nrq = double.Parse(dr.GetValue(1).ToString());
                        }
                        Close_sql();
                        Open_sql();
                        cmd = new SqlCommand("select [essay]  from [New_Exam_setting] where [groupid]='" + sd + "' and [department]='AL'", sqlconn);
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            esy = double.Parse(dr.GetValue(0).ToString());
                        }
                        Close_sql();
                        kl = nrq - esy;
                        nrc = (res * nrq) / 100;
                        Label2.Text = "  number of  all question is : " + nrq + " numer of essay=" + esy + " , number of  correct question is : " + nrc;
                        Label3.Text = " Result for mothely Exam is : " + res + "%";
                        Label11.Text = "Result for 1st sec periodic exam is : " + (nrc / kl) * 72 + " from   72";
                        Label16.Text = "Result for pure periodic exam is : " + (nrc / kl) * 42 + " from   42";
                        Label17.Text = "Result for Applied periodic exam is : " + (nrc / kl) * 30 + " from  30";
                        tbew.Visible = true;
                    }
                    if (CheckBox5.Checked == true)
                    {
                        double res = 0, nrq = 1, nrc = 0, esy = 0, kl = 0;
                        Open_sql();
                        cmd = new SqlCommand("select [result] ,[NQ] from [New_Exams_Data] where [ID]='" + lblidst.Text + "' and [department]='APP'", sqlconn);
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            res = double.Parse(dr.GetValue(0).ToString());
                            nrq = double.Parse(dr.GetValue(1).ToString());
                        }
                        Close_sql();
                        Open_sql();
                        cmd = new SqlCommand("select [essay]  from [New_Exam_Setting] where [groupid]='" + sd + "' and [department]='APP'", sqlconn);
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            esy = double.Parse(dr.GetValue(0).ToString());
                        }
                        Close_sql();
                        kl = nrq - esy;
                        nrc = (res * nrq) / 100;
                        Label2.Text = "  number of  all question is : " + nrq + " numer of essay=" + esy + " , number of  correct question is : " + nrc;
                        Label3.Text = " Result for mothely Exam is : " + res + "%";
                        Label11.Text = "Result for 1st sec periodic exam is : " + (nrc / kl) * 72 + " from   72";
                        Label16.Text = "Result for pure periodic exam is : " + (nrc / kl) * 42 + " from   42";
                        Label17.Text = "Result for Applied periodic exam is : " + (nrc / kl) * 30 + " from  30";
                        tbew.Visible = true;
                    }
                }
                if (sid != "h") { }
            }
        }
        protected void Button3_Click(object sender, EventArgs e)
        {
            Label1.Text = "";
            if (TextBox5.Text == "")
            {
                Label1.Text = "missing Score";
                Label1.Visible = true;
            }
            else if (  TextBox5.Text != "")
            {
                Button3.Visible = true;

                if (lblhworcl.Text != "ex" && double.Parse(TextBox5.Text) > 10)
                    Label19.Visible = true;
                else
                {
                T:
                    if (int.Parse(sthwindex.Text) < GridViewhw.Rows.Count)
                    {
                        GridViewhw.Rows[int.Parse(sthwindex.Text)].Cells[2].Text = TextBox5.Text;
                        GridViewhw.Rows[int.Parse(sthwindex.Text)].Cells[3].Text = TextBox6.Text;
                        TextBox5.Text = "";
                        TextBox6.Text = "";
                        Label1.Visible = false;
                        if (Button3.Text == "Add")
                        {
                            lblidst.Text = GridViewhw.Rows[int.Parse(sthwindex.Text)].Cells[0].Text;
                            lblnamest.Text = GridViewhw.Rows[int.Parse(sthwindex.Text)].Cells[1].Text;
                            if (int.Parse(sthwindex.Text) < DroplisthwST.Items.Count - 1)
                            {
                                sthwindex.Text = (int.Parse(sthwindex.Text) + 1).ToString();
                                if (int.Parse(sthwindex.Text) == DroplisthwST.Items.Count - 1)
                                {
                                    Button3.Text = "Change";
                                    DroplisthwST.Visible = true;
                                    DroplisthwST.Visible = true;
                                    btnsavehw.Visible = true;
                                }
                                else
                                {
                                    lblidst.Text = GridViewhw.Rows[int.Parse(sthwindex.Text)].Cells[0].Text;
                                    lblnamest.Text = GridViewhw.Rows[int.Parse(sthwindex.Text)].Cells[1].Text;
                                }
                            }
                        }
                    }
                    else
                    {
                        sthwindex.Text = (int.Parse(sthwindex.Text) - 1).ToString();
                        goto T;
                    }
                }
            }
             else if (lblhworcl.Text == "ex")
            {
                string[] spd = Splits(lblidst.Text);
                string sid = spd[1];
                string sd = spd[0] + spd[1];
                if (sid == "h")
                {
                    if (CheckBox5.Checked == false)
                    {
                        double res = 0, nrq = 1, nrc = 0, esy = 0, kl = 0;
                        Open_sql();
                        cmd = new SqlCommand("select [result] ,[NQ] from [New_Exams_Data] where [ID]='" + lblidst.Text + "' and [department]='AL'", sqlconn);
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            res = double.Parse(dr.GetValue(0).ToString());
                            nrq = double.Parse(dr.GetValue(1).ToString());
                        }
                        Close_sql();
                        Open_sql();
                        cmd = new SqlCommand("select [essay]  from [New_Exam_setting] where [groupid]='" + sd + "' and [department]='AL'", sqlconn);
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            esy = double.Parse(dr.GetValue(0).ToString());
                        }
                        Close_sql();
                        kl = nrq - esy;
                        nrc = (res * nrq) / 100;
                        Label2.Text = "  number of  all question is : " + nrq + " numer of essay=" + esy + " , number of  correct question is : " + nrc;
                        Label3.Text = " Result for mothely Exam is : " + res + "%";
                        Label11.Text = "Result for 1st sec periodic exam is : " + (nrc / kl) * 72 + " from   72";
                        Label16.Text = "Result for pure periodic exam is : " + (nrc / kl) * 42 + " from   42";
                        Label17.Text = "Result for Applied periodic exam is : " + (nrc / kl) * 30 + " from  30";
                        tbew.Visible = true;
                    }
                    if (CheckBox5.Checked == true)
                    {
                        double res = 0, nrq = 1, nrc = 0, esy = 0, kl = 0;
                        Open_sql();
                        cmd = new SqlCommand("select [result] ,[NQ] from [New_Exams_Data] where [ID]='" + lblidst.Text + "' and [department]='APP'", sqlconn);
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            res = double.Parse(dr.GetValue(0).ToString());
                            nrq = double.Parse(dr.GetValue(1).ToString());
                        }
                        Close_sql();
                        Open_sql();
                        cmd = new SqlCommand("select [essay]  from [New_Exam_setting] where [groupid]='" + sd + "' and [department]='APP'", sqlconn);
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            esy = double.Parse(dr.GetValue(0).ToString());
                        }
                        Close_sql();
                        kl = nrq - esy;
                        nrc = (res * nrq) / 100;
                        Label2.Text = "  number of  all question is : " + nrq + " numer of essay=" + esy + " , number of  correct question is : " + nrc;
                        Label3.Text = " Result for mothely Exam is : " + res + "%";
                        Label11.Text = "Result for 1st sec periodic exam is : " + (nrc / kl) * 72 + " from   72";
                        Label16.Text = "Result for pure periodic exam is : " + (nrc / kl) * 42 + " from   42";
                        Label17.Text = "Result for Applied periodic exam is : " + (nrc / kl) * 30 + " from  30";
                        tbew.Visible = true;
                    }
                }
                if (sid != "h") { }


            }
        }
        protected void CheckBox6_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox6.Checked == false)
            {
                Table1.Visible = false;
            }
            if (CheckBox6.Checked == true)
            {
                Table1.Visible = true;
            }
        }
        protected void Button14_Click(object sender, EventArgs e)
          {
            string df = ""; string ans = ""; Label18.Text = ""; txtanswers.Text = ""; string output = "";
            if (RadioButton6.Checked == true)
            {              
                Open_sql();
                cmd = new SqlCommand("select [hwanswer] from [revison_hw_data] where groupid='" + lblGRID.Text + "' and [hwnum]='" + TextBox7.Text + "' and [month]='" + TextBox8.Text + "'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    df = "Answers : " + dr.GetValue(0).ToString();
                    ans = dr.GetValue(0).ToString();
                }
                Close_sql();
                string[] answ = Splits(ans);
                if (ans == "")
                {
                    txtanswers.Text = "No Homework has edited";
                }
               else if (ans != "")
                {
                    for (int i = 0; i < answ.Length; i++)
                    {
                        output += (i + 1) + " - " + answ[i] + "\n";
                    }
                }
                txtanswers.Text = output;
            }
            if (RadioButton6.Checked != true)
            {
                Open_sql();
                cmd = new SqlCommand("select [hwanswer] from [hw_data] where groupid='" + lblGRID.Text + "' and [hwnum]='" + TextBox7.Text + "' and [month]='" + TextBox8.Text + "'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    df = "Answers are : " + dr.GetValue(0).ToString();
                    ans = dr.GetValue(0).ToString();
                }
                Close_sql();
                string[] answ = Splits(ans);
                if (ans == "")
                {
                    txtanswers.Text = "No Homework has edited";
                }
                else if (ans != "")
                {
                    for (int i = 0; i < answ.Length; i++)
                    {
                        output += (i + 1) + " - " + answ[i] + "\n";
                    }
                }
                txtanswers.Text = output;          
            }
            Label18.Visible = true;
            Label18.Text = df;
        }
        protected void btnsavehw_Click(object sender, EventArgs e)
        {
            lblmonth.Text = getmonth(0);
            string month = datemon();
            string full = datefull();
            string fulle = datefulle();
            if (lblhworcl.Text == "hw")
            {
                for (int i = 0; i < GridViewhw.Rows.Count; i++)
                {
                    cmd = new SqlCommand("UPDATE[dbo].[" + lblmonth.Text + "_Data] SET[HW" + lblQNn.Text + "] = @rs,[DH" + lblQNn.Text + "] = @dt,[NH" + lblQNn.Text + "] = @nt WHERE ID = @id", sqlconn);
                    cmd.Parameters.AddWithValue("@rs", double.Parse(GridViewhw.Rows[i].Cells[2].Text));
                    cmd.Parameters.AddWithValue("@nt", GridViewhw.Rows[i].Cells[3].Text);
                    cmd.Parameters.AddWithValue("@id", GridViewhw.Rows[i].Cells[0].Text);
                    cmd.Parameters.AddWithValue("@dt", full);
                    Open_sql();
                    cmd.ExecuteNonQuery();
                    Close_sql();
                    double clas = 6;
                    cmd = new SqlCommand("SELECT [CL" + lblQNn.Text + "] FROM [dbo].[" + lblmonth.Text + "_Data] where [ID]=@id", sqlconn);
                    cmd.Parameters.AddWithValue("@id", GridViewhw.Rows[i].Cells[0].Text);
                    Open_sql();
                    clas = double.Parse(cmd.ExecuteScalar().ToString());
                    sqlconn.Close();
                    double g5_1, g5_2, g5_3, g5_s, g9_1, g9_2, g9_s;
                    cmd = new SqlCommand("UPDATE [dbo].[inspection_st] SET [G4_" + lblQNn.Text + "] = @g4,[G5_" + lblQNn.Text + "] = @g5,[G9_" + lblQNn.Text + "] = @g9 WHERE [ID]=@id and [month]=@mn", sqlconn);
                    cmd.Parameters.AddWithValue("@id", GridViewhw.Rows[i].Cells[0].Text);
                    cmd.Parameters.AddWithValue("@mn", month);
                    if (((CheckBox)GridViewhw.Rows[i].FindControl("CheckBox1")).Checked == true)
                        cmd.Parameters.AddWithValue("@g4", 0);
                    else
                        cmd.Parameters.AddWithValue("@g4", 1);
                    if (((CheckBox)GridViewhw.Rows[i].FindControl("CheckBox2")).Checked == true)
                        g5_1 = 0;
                    else
                        g5_1 = 0.25;
                    if (((CheckBox)GridViewhw.Rows[i].FindControl("CheckBox3")).Checked == true)
                        g9_1 = 0;
                    else
                        g9_1 = 0.75;
                    g5_2 = Math.Round(double.Parse(GridViewhw.Rows[i].Cells[2].Text) / 40, 2);
                    g9_2 = Math.Round(double.Parse(GridViewhw.Rows[i].Cells[2].Text) / 40, 2);
                    g5_3 = Math.Round(clas / 20, 2);
                    g5_s = g5_1 + g5_2 + g5_3;
                    g9_s = g9_1 + g9_2;
                    cmd.Parameters.AddWithValue("@g5", g5_s);
                    cmd.Parameters.AddWithValue("@g9", g9_s);
                    Open_sql();
                    cmd.ExecuteNonQuery();
                    Close_sql();
                }
                cmd = new SqlCommand("update [cheakCL] set [HGD]=@dt where [ID]=@id", sqlconn);
                Open_sql();
                cmd.Parameters.AddWithValue("@id", lblGRID.Text);
                cmd.Parameters.AddWithValue("@dt", fulle);
                cmd.ExecuteNonQuery();
                Close_sql();
                cmd = new SqlCommand("UPDATE [dbo].[HW_CLASS_cheak_increment] SET [guidecheakHW] = @cc WHERE groupid=@id", sqlconn);
                cmd.Parameters.AddWithValue("@id", DroplisthwGR.SelectedItem.ToString());
                if (int.Parse(lblQNn.Text) == 10)
                    cmd.Parameters.AddWithValue("@cc", int.Parse(lblQNn.Text));
                else
                    cmd.Parameters.AddWithValue("@cc", int.Parse(lblQNn.Text) + 1);
                Open_sql();
                cmd.ExecuteNonQuery();
                Close_sql();
                //lblmonth.Text = "";
                lblhworcl.Text = "";
                lblQNn.Text = "";
                sthwindex.Text = "0";
                Session["hwclsave"] = "done";
                Response.Redirect("Log_in.aspx");
            }
            else if (lblhworcl.Text == "cl")
            {
                for (int i = 0; i < GridViewhw.Rows.Count; i++)
                {
                    cmd = new SqlCommand("UPDATE[dbo].[" + lblmonth.Text + "_Data] SET[CL" + lblQNn.Text + "] = @rs,[DC" + lblQNn.Text + "] = @dt,[NC" + lblQNn.Text + "] = @nt WHERE ID = @id", sqlconn);
                    cmd.Parameters.AddWithValue("@rs", double.Parse(GridViewhw.Rows[i].Cells[2].Text));
                    cmd.Parameters.AddWithValue("@nt", GridViewhw.Rows[i].Cells[3].Text);
                    cmd.Parameters.AddWithValue("@id", GridViewhw.Rows[i].Cells[0].Text);
                    cmd.Parameters.AddWithValue("@dt", full);
                    Open_sql();
                    cmd.ExecuteNonQuery();
                    Close_sql();
                }
                Open_sql();
                cmd = new SqlCommand("update [cheakCL] set [CGD]=@dt where [ID]=@id", sqlconn);
                cmd.Parameters.AddWithValue("@id", lblGRID.Text);
                cmd.Parameters.AddWithValue("@dt", fulle);
                cmd.ExecuteNonQuery();
                Close_sql();
                Open_sql();
                cmd = new SqlCommand("UPDATE [dbo].[HW_CLASS_cheak_increment] SET [guidecheakCL] = @cc WHERE groupid=@id", sqlconn);
                cmd.Parameters.AddWithValue("@id", DroplisthwGR.SelectedItem.ToString());
                if (int.Parse(lblQNn.Text) == 10)
                    cmd.Parameters.AddWithValue("@cc", int.Parse(lblQNn.Text));
                else
                    cmd.Parameters.AddWithValue("@cc", int.Parse(lblQNn.Text) + 1);
                cmd.ExecuteNonQuery();
                Close_sql();
                //lblmonth.Text = "";
                lblhworcl.Text = "";
                lblQNn.Text = "";
                sthwindex.Text = "0";
                Session["hwclsave"] = "done";
                Response.Redirect("Log_in.aspx");
            }
            if (lblhworcl.Text == "ex")
            {
                for (int i = 0; i < GridViewhw.Rows.Count; i++)
                {
                    cmd = new SqlCommand("UPDATE[dbo].[" + lblmonth.Text + "_Data] SET [Exam] = @rs  WHERE ID = @id", sqlconn);
                    cmd.Parameters.AddWithValue("@rs", double.Parse(GridViewhw.Rows[i].Cells[2].Text));
                    cmd.Parameters.AddWithValue("@id", GridViewhw.Rows[i].Cells[0].Text);
                    Open_sql();
                    cmd.ExecuteNonQuery();
                    Close_sql();
                }
            }
            Button3.Visible = true;
            GridViewhw.Visible = false;
            btnsavehw.Visible = false;
        }
        protected void GridViewhw_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "shoow")
            {
                string zx = "";
                Open_sql();
                cmd = new SqlCommand("select [main_Rec] from [st_increment] where [groupid]='"+DroplisthwGR.SelectedItem.Text+"'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    zx = dr.GetValue(0).ToString();
                }
                if (zx == "N")
                {
                    txtanswers.Text = ""; Label30.Text = "";
                    string id = e.CommandArgument.ToString();
                    string res = "", cor = "", wro = "", type = "";
                    Open_sql();
                    cmd = new SqlCommand("SELECT [result],[correct],[wrong],[type] FROM [dbo].[st_HW_data] where [ID]=@id and [hwnum]=@nm and [month]=@mn", sqlconn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@nm", int.Parse(lblQNn.Text));
                    cmd.Parameters.AddWithValue("@mn", DateTime.Now.AddDays(-1).Month);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        res = dr.GetValue(0).ToString();
                        cor = dr.GetValue(1).ToString();
                        wro = dr.GetValue(2).ToString();
                        type = dr.GetValue(3).ToString();
                    }
                    Close_sql();
                    if (res == "10")
                    {
                        txtanswers.Text = " All questions are correct";
                    }
                    else if (res == "")
                    {
                        txtanswers.Text = " No homework has uploaded";
                    }
                    else
                    {
                        cor = cor.Remove(cor.Length - 1);
                        wro = wro.Remove(wro.Length - 1);
                        string output = "";
                        for (int i = 0; i < cor.Split('*').Length; i++)
                        {
                            output += wro.Split('*')[i].Split('-')[0].ToString() + "" + cor.Split('*')[i].ToString() + "\n";
                        }
                        txtanswers.Text = output;

                    }
                    Label30.Text = "    Student score :  " + res;
                }
                else if (zx == "R")
                {
                    txtanswers.Text = ""; Label30.Text = "";
                    string id = e.CommandArgument.ToString();
                    string res = "", cor = "", wro = "", type = "";
                    Open_sql();
                    cmd = new SqlCommand("SELECT [result],[correct],[wrong],[type] FROM [dbo].[revison_hw_answers] where [ID]=@id and [hwnum]=@nm and [month]=@mn", sqlconn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@nm", int.Parse(lblQNn.Text));
                    cmd.Parameters.AddWithValue("@mn", DateTime.Now.AddDays(-1).Month);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        res = dr.GetValue(0).ToString();
                        cor = dr.GetValue(1).ToString();
                        wro = dr.GetValue(2).ToString();
                        type = dr.GetValue(3).ToString();
                    }
                    Close_sql();
                    if (res == "10")
                    {
                        txtanswers.Text = " All questions are correct";
                    }
                    else if (res == "")
                    {
                        txtanswers.Text = " No homework has uploaded";
                    }
                    else
                    {
                        cor = cor.Remove(cor.Length - 1);
                        wro = wro.Remove(wro.Length - 1);
                        string output = "";
                        for (int i = 0; i < cor.Split('*').Length; i++)
                        {
                            output += wro.Split('*')[i].Split('-')[0].ToString() + "" + cor.Split('*')[i].ToString() + "\n";
                        }
                        txtanswers.Text = output;

                    }
                    Label30.Text = "    Student score :  " + res;
                }
            }
        }
        protected void CheckBox5_CheckedChanged(object sender, EventArgs e)
        {

        }
        #endregion

        #region Student advice
        protected void btnrepshow_Click(object sender, EventArgs e)
        {
            if (Drepshow.SelectedItem.ToString() == "اختر المجموعة") { }
            else
            {
                string monthy = getmonth(0);
                string monf = datemon();
                int guidecheak = 0, adminycheak = 0;
                Open_sql();
                cmd = new SqlCommand("SELECT [guidecheakHW],[admincheakHW] FROM [dbo].[HW_CLASS_cheak_increment] where groupid=@id", sqlconn);
                cmd.Parameters.AddWithValue("@id", Drepshow.SelectedItem.ToString());
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    guidecheak = int.Parse(dr.GetValue(0).ToString());
                    adminycheak = int.Parse(dr.GetValue(1).ToString());
                }
                Close_sql();
                guidecheak--;
                adminycheak--;
                if (guidecheak == 0 && adminycheak == 0)
                {
                    guidecheak = 10;
                    adminycheak = 10;
                    monthy = getmonth(-1);
                }
                if (adminycheak >= guidecheak)
                    lblQNn.Text = adminycheak.ToString();
                else
                    lblQNn.Text = guidecheak.ToString();
                //////////////////////
                char[] idgroup = Split(Drepshow.SelectedItem.ToString());
                string goupname = idgroup[0].ToString() + idgroup[1].ToString() + idgroup[2].ToString();
                string classnum = idgroup[3].ToString();
                DataTable table = new DataTable();
                table.Columns.Add("ID", typeof(string));
                table.Columns.Add("name", typeof(string));
                table.Columns.Add("hwn", typeof(string));
                table.Columns.Add("cln", typeof(string));
                Open_sql();
                cmd = new SqlCommand("SELECT dbo.ST_Data.Name, dbo." + monthy + "_Data.ID, dbo." + monthy + "_Data.NHH" + lblQNn.Text + ", dbo." + monthy + "_Data.NCC" + lblQNn.Text + " FROM dbo." + monthy + "_Data INNER JOIN dbo.ST_Data ON dbo." + monthy + "_Data.ID = dbo.ST_Data.ID WHERE  (dbo.ST_Data.Class = N'" + classnum + "') AND (dbo." + monthy + "_Data.ID LIKE N'" + goupname + "%')", sqlconn);
                dr = cmd.ExecuteReader();
                {
                    while (dr.Read())
                    {
                        DataRow row = table.NewRow();
                        row["ID"] = dr.GetValue(1).ToString();
                        row["name"] = dr.GetValue(0).ToString();
                        row["hwn"] = dr.GetValue(2).ToString();
                        row["cln"] = dr.GetValue(3).ToString();
                        table.Rows.Add(row);
                    }
                }
                Close_sql();
                GridView1.DataSource = table;
                GridView1.DataBind();
                GridView1.Visible = true;
            }
        }
#endregion

        #region Add new scope
        protected void Button12_Click(object sender, EventArgs e)
        {
            
        }
        protected void btnsavetask_Click(object sender, EventArgs e)
        {
            double nd = 0, nnd = 0, ld = 0, lld = 0;
            string dayy = dateday(); nd = double.Parse(dayy) + 1; nnd = double.Parse(dayy) + 2; ld = double.Parse(dayy) - 1; lld = double.Parse(dayy) - 2;
            string monthy = datemon();
            string monthyy = datemon();
            string yeary = dateyear();
            string nday = Convert.ToString(nd);
            string nnday = Convert.ToString(nnd);
            string ldayy = Convert.ToString(ld);
            string lldayy = Convert.ToString(lld);
            if (DateTime.Now.AddDays(+1).Date.Day.ToString() == "1" && DateTime.Now.AddDays(+2).Date.Day.ToString() == "2")
            {
                nday = "1"; nnday = "2"; monthy = Convert.ToString(int.Parse(datemon()) + 1); monthyy = Convert.ToString(int.Parse(datemon()) + 1);
            }
            else if (DateTime.Now.AddDays(+1).Date.Day.ToString() == "31" && DateTime.Now.AddDays(+2).Date.Day.ToString() == "1")
            {
                nday = "31"; nnday = "1"; monthyy = Convert.ToString(int.Parse(datemon()) + 1);
            }
            else if (DateTime.Now.AddDays(+1).Date.Day.ToString() == "28" && DateTime.Now.AddDays(+2).Date.Day.ToString() == "1")
            {
                nday = "28"; nnday = "1"; monthyy = Convert.ToString(int.Parse(datemon()) + 1);
            }
            else if (DateTime.Now.AddDays(+1).Date.Day.ToString() == "29" && DateTime.Now.AddDays(+2).Date.Day.ToString() == "1")
            {
                nday = "29"; nnday = "1"; monthyy = Convert.ToString(int.Parse(datemon()) + 1);
            }
            string datenow = dayy + "/" + monthy + "/" + yeary;
            string nxtday = nday + "/" + monthy + "/" + yeary;
            string nnxtday = nnday + "/" + monthyy + "/" + yeary;
            string lday = ldayy + "/" + monthy + "/" + yeary;
            string llday = lldayy + "/" + monthy + "/" + yeary;
            string t1 = "", t2 = "", t3 = "", t4 = "";
            for (int i = 0; i < GridView3.Rows.Count; i++)
            {
                t1 += (i + 1) + ((TextBox)GridView3.Rows[i].FindControl("t1")).Text + "\n";
                t2 += (i + 1) + ((TextBox)GridView3.Rows[i].FindControl("t2")).Text + "\n";
                t3 += (i + 1) + ((TextBox)GridView3.Rows[i].FindControl("t3")).Text + "\n";
            }

            string date = "";
            if (DateTime.Now.AddDays(-1).DayOfWeek.ToString().ToLower() == "friday")
                date = llday;
            else
                date = lday;
            Open_sql();
            cmd = new SqlCommand("SELECT [Task4] FROM [dbo].[Guidtasks] where [Date]=@dt and [Guidid]=@id", sqlconn);
            cmd.Parameters.AddWithValue("@id", lblid.Text);
            cmd.Parameters.AddWithValue("@dt", date);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                t4 = dr.GetValue(0).ToString();
            }
            Close_sql();
            Open_sql(); string sw = "";
            cmd = new SqlCommand(" select [Guidid] from [Guidtasks] where [Date]=@dt and [Guidid]=@id ", sqlconn);
            cmd.Parameters.AddWithValue("@id", lblid.Text);
            if (DateTime.Now.AddDays(1).DayOfWeek.ToString().ToLower() == "friday")
                cmd.Parameters.AddWithValue("@dt", nnxtday);
            else
                cmd.Parameters.AddWithValue("@dt", nxtday);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                sw = dr.GetValue(0).ToString();
            }
            Close_sql();
            if (sw == "")
            {
                Open_sql();
                cmd = new SqlCommand("INSERT INTO [dbo].[Guidtasks]([Guidid],[Task1],[Task2],[Task3],[Task4],[Date]) VALUES (@id,@t1,@t2,@t3,@t4,@dt)", sqlconn);
                cmd.Parameters.AddWithValue("@id", lblid.Text);
                if (DateTime.Now.AddDays(1).DayOfWeek.ToString().ToLower() == "friday")
                    cmd.Parameters.AddWithValue("@dt", nnxtday);
                else
                    cmd.Parameters.AddWithValue("@dt", nxtday);
                cmd.Parameters.AddWithValue("@t1", t4);
                cmd.Parameters.AddWithValue("@t2", t1);
                cmd.Parameters.AddWithValue("@t3", t2);
                cmd.Parameters.AddWithValue("@t4", t3);
                cmd.ExecuteNonQuery();
                Close_sql();
            } 
            else
            {
               Label28.Text="Task has been entrered";
            }

            for (int i = 0; i < GridView3.Rows.Count; i++)
            {
                ((TextBox)GridView3.Rows[i].FindControl("t1")).Text = "";
                ((TextBox)GridView3.Rows[i].FindControl("t2")).Text = "";
                ((TextBox)GridView3.Rows[i].FindControl("t3")).Text = "";
            }
        }
        private void new_tb(int tnum, GridView gd)
        {
            string dat = datefulle();
            DataTable dt1 = new DataTable();
            dt1.Columns.Add("Task1", typeof(string));
            dt1.Columns.Add("date", typeof(string));
            cmd = new SqlCommand("SELECT [Task" + tnum + "],[taskdone" + tnum + "],[Date] FROM [dbo].[Guidtasks] WHERE Guidid=@st", sqlconn);
            cmd.Parameters.AddWithValue("@st", lblid.Text);
            Open_sql();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                string asd = dr.GetValue(2).ToString();
                DataRow row1 = dt1.NewRow();
                if (dr.GetValue(1).ToString() == "N" && DateTime.Compare(DateTime.Parse(asd, new CultureInfo("en-GB")), DateTime.Parse(dat, new CultureInfo("en-GB"))) <= 0)
                {
                    row1["Task1"] = dr.GetValue(0).ToString();
                    row1["date"] = dr.GetValue(2).ToString();
                    dt1.Rows.Add(row1);
                }
            }
            Close_sql();
            gd.DataSource = dt1;
            gd.DataBind();
        }
#endregion

        #region Technical constraction
        protected void GridViewT1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "done1")
            {
                int crow = int.Parse(e.CommandArgument.ToString());
                string date = GridViewT1.Rows[crow].Cells[2].Text;
                cmd = new SqlCommand("UPDATE [dbo].[Guidtasks] SET [taskdone1] = 'Y' WHERE Guidid=@st and [Date] =@dt", sqlconn);
                cmd.Parameters.AddWithValue("@st", lblid.Text);
                cmd.Parameters.AddWithValue("@dt", date);
                Open_sql();
                cmd.ExecuteNonQuery();
                Close_sql();
                new_tb(1, GridViewT1);
            }
        }
        protected void GridViewT2_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "done1")
            {
                int crow = int.Parse(e.CommandArgument.ToString());
                string date = GridViewT2.Rows[crow].Cells[2].Text;
                cmd = new SqlCommand("UPDATE [dbo].[Guidtasks] SET [taskdone2] = 'Y' WHERE Guidid=@st and [Date] =@dt", sqlconn);
                cmd.Parameters.AddWithValue("@st", lblid.Text);
                cmd.Parameters.AddWithValue("@dt", date);
                Open_sql();
                cmd.ExecuteNonQuery();
                Close_sql();
                new_tb(2, GridViewT2);
            }
        }
        protected void GridViewT3_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "done1")
            {
                int crow = int.Parse(e.CommandArgument.ToString());
                string date = GridViewT3.Rows[crow].Cells[2].Text;
                cmd = new SqlCommand("UPDATE [dbo].[Guidtasks] SET [taskdone3] = 'Y' WHERE Guidid=@st and [Date] =@dt", sqlconn);
                cmd.Parameters.AddWithValue("@st", lblid.Text);
                cmd.Parameters.AddWithValue("@dt", date);
                Open_sql();
                cmd.ExecuteNonQuery();
                Close_sql();
                new_tb(3, GridViewT3);
            }
        }
        protected void GridViewT4_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "done1")
            {
                int crow = int.Parse(e.CommandArgument.ToString());
                string date = GridViewT4.Rows[crow].Cells[2].Text;
                cmd = new SqlCommand("UPDATE [dbo].[Guidtasks] SET [taskdone4] = 'Y' WHERE Guidid=@st and [Date] =@dt", sqlconn);
                cmd.Parameters.AddWithValue("@st", lblid.Text);
                cmd.Parameters.AddWithValue("@dt", date);
                Open_sql();
                cmd.ExecuteNonQuery();
                Close_sql();
                new_tb(4, GridViewT4);
            }
        }
        #endregion

        #region Technical report
        protected void CheckBox4_CheckedChanged(object sender, EventArgs e)
            {
            string monthy = datemon();
            if (CheckBox4.Checked == true)
            {
                DataTable table = new DataTable();
                table.Columns.Add("te");
                table.Columns.Add("cf");
                for (int i = 1; i < 11; i++)
                {
                    cmd = new SqlCommand("select [note" + i + "] from [inspection] where [ID]='" + lblid.Text + "' and [month]='" + monthy + "'", sqlconn);
                    Open_sql();
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        DataRow row = table.NewRow();
                        row["te"] = i ;
                        row["cf"] = (dr.GetValue(0).ToString());

                        table.Rows.Add(row);
                    }
                    Close_sql();
                    GridView2.DataSource = table;
                    GridView2.DataBind();
                    GridView2.Visible = true;
                }
            }
            if (CheckBox4.Checked == false)
            {
                GridView2.Visible = false;
                /* Open_sql(); double fc = 0; ListBox cv = new ListBox(); string fg = "";
                cmd = new SqlCommand("select top 1 (admincheakHW) from [HW_CLASS_cheak_increment] order by [admincheakHW] desc", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    fg = (dr.GetValue(0).ToString());
                }
                Close_sql();
                if (double.Parse(fg) == 10)
                {
                    fc = double.Parse(fg) * 5;
                }
                else
                { fc = (double.Parse(fg) - 1) * 5; }*/
            }
        }
        #endregion

        #region monthely report
        protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string dayy = dateday();
            string monthy = datemon();
            string yeary = dateyear();
            string datenow = dayy + "/" + monthy + "/" + yeary;
            Open_sql(); ListBox cv = new ListBox(); int fg = 1;
            cmd = new SqlCommand("select distinct(day) from [Admins_register] where [month]='" + DropDownList1.SelectedItem.Text + "'", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                cv.Items.Add(dr.GetValue(0).ToString());
            }
            Close_sql();
            fg = cv.Items.Count;
            DataTable table = new DataTable();
            table.Columns.Add("te");
            table.Columns.Add("cf");
            table.Columns.Add("ow");
            table.Columns.Add("ob");
            table.Columns.Add("sm");
            Open_sql();
            cmd = new SqlCommand("select  [technician_total] ,[Class_management_total],[hard_total],[Time_Management_total] from [inspection] where [month]='" + DropDownList1.SelectedItem.Text + "'and [ID]='" + lblid.Text + "'", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                DataRow row = table.NewRow();
                row["te"] = Math.Round(((double.Parse(dr.GetValue(0).ToString()) / 50) * 100), 2) + "%";
                row["cf"] =Math.Round( ((double.Parse(dr.GetValue(1).ToString()) / 50) * 100),2) + "%";
                row["ow"] = Math.Round(((double.Parse(dr.GetValue(2).ToString()) / 50) * 100),2) + "%";
                row["ob"] = Math.Round(((double.Parse(dr.GetValue(3).ToString()) / 50) * 100),2) + "%";
                row["sm"] =Math.Round((((((double.Parse(dr.GetValue(0).ToString()))) + ((double.Parse(dr.GetValue(1).ToString()))) + ((double.Parse(dr.GetValue(2).ToString()))) + ((double.Parse(dr.GetValue(3).ToString()) ))) / 200) * 100),2) + "%";
                table.Rows.Add(row);
            }
            Close_sql();
            GridView4.DataSource = table;
            GridView4.DataBind();
            GridView4.Visible = true;
        }
        #endregion  

        #region Upload &download
        protected void Button9_Click(object sender, EventArgs e)
        {
            lblupload.Visible = false;
            if (FileUpload1.HasFile)
            {
                string[] name = FileUpload1.PostedFile.FileName.Split('.');
                string fe = Path.GetExtension(FileUpload1.PostedFile.FileName);
               
                {
                    if (!Directory.Exists(Server.MapPath("~\\taskes\\" + lblid.Text.ToUpper())))
                        Directory.CreateDirectory(Server.MapPath("~\\taskes\\" + lblid.Text.ToUpper()));
                    FileUpload1.PostedFile.SaveAs(Server.MapPath("~\\taskes\\" + lblid.Text.ToUpper() + "\\") + name[0] + "_" + lblid.Text + "_" + datemon() + "_" + dateday() + fe);
                    DroplisthwGR.Visible = true;
                    Button8.Visible = false;
                    lblupload.Visible = false;
                    FileUpload1.Visible = false;
                }
               
            }
        }

        #endregion

        #region Profile
        protected void Button10_Click1(object sender, EventArgs e)
        {
            string pass = "Nl";
            Open_sql();
            cmd = new SqlCommand("SELECT [pass] FROM [dbo].[Admins] WHERE ID=@st", sqlconn);
            cmd.Parameters.AddWithValue("@st", lblid.Text);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                pass = dr.GetValue(0).ToString();
            }
            Close_sql();
            if (TextBox3.Text == pass)
            {
                cmd = new SqlCommand("UPDATE [dbo].[Admins] SET [pass] = @ps WHERE ID=@id", sqlconn);
                cmd.Parameters.AddWithValue("@ps", TextBox4.Text);
                cmd.Parameters.AddWithValue("@id", lblid.Text);
                Open_sql();
                if (cmd.ExecuteNonQuery() > 0)
                {
                    Label9.Text = "Your password changed";
                    TextBox3.Text = "";
                    TextBox4.Text = "";
                }
                Close_sql();
            }
        }
        protected void Button13_Click(object sender, EventArgs e)
        {
            string dy = dateday();
            string mont = datemon();
            string full = datefull();
            string enter = "";
            cmd = new SqlCommand("SELECT [enter] FROM [dbo].[Admins_register] where Guidid=@id and [day]=@dy and [month]=@mn", sqlconn);
            cmd.Parameters.AddWithValue("@id", lblid.Text);
            cmd.Parameters.AddWithValue("@dy", dy);
            cmd.Parameters.AddWithValue("@mn", mont);
            Open_sql();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                enter = dr.GetValue(0).ToString();
            }
            Close_sql();
            char[] tm = Split(DateTime.Parse(full, new CultureInfo("en-GB")).Subtract(DateTime.Parse(enter, new CultureInfo("en-GB"))).ToString());
            int haur;
            if (tm[0].ToString() == "-")
                haur = int.Parse(tm[1].ToString() + tm[2].ToString()) * 60 + int.Parse(tm[4].ToString() + tm[5].ToString());
            else
                haur = int.Parse(tm[0].ToString() + tm[1].ToString()) * 60 + int.Parse(tm[3].ToString() + tm[4].ToString());
            double hhur = double.Parse(haur.ToString()) / 60;
            Open_sql();
            cmd = new SqlCommand("UPDATE [dbo].[Admins_register] SET [outt] = @ot ,[houres] = @hr,[actual_hourss] = @hhr WHERE Guidid=@id and [day]=@dy and [month]=@mn", sqlconn);
            cmd.Parameters.AddWithValue("@id", lblid.Text);
            cmd.Parameters.AddWithValue("@hr", haur);
            cmd.Parameters.AddWithValue("@dy", dy);
            cmd.Parameters.AddWithValue("@mn", mont);
            cmd.Parameters.AddWithValue("@hhr", Math.Round(hhur, 2));
            cmd.Parameters.AddWithValue("@ot", full);
            cmd.ExecuteNonQuery();
            Close_sql();
            Button13.Visible = false;
            Open_sql(); double oiu = 0; double poy = 0;
            cmd = new SqlCommand("select  count (distinct day) from Admins_register where month='" + mont + "'", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                oiu = double.Parse(dr.GetValue(0).ToString());
            }
            Close_sql();
            Open_sql();
            cmd = new SqlCommand("select sum (actual_hourss) from Admins_register where month='" + mont + "' and guidid='" + lblid.Text + "' ", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                poy = double.Parse(dr.GetValue(0).ToString());
            }
            Close_sql();
            double zx = (poy / (oiu * 6)) * 50;
            Open_sql();
            cmd = new SqlCommand("update [inspection] set [Time_Management_total]='" + zx + "' where [ID]='" + lblid.Text + "' and [month]='" + mont + "'", sqlconn);
            cmd.ExecuteNonQuery();
            Close_sql();
            Response.Redirect("Log_in.aspx");
        }
        protected void TextBox3_TextChanged(object sender, EventArgs e)
        {
            Label9.Text = "";
        }
        #endregion
        protected void btnreturnlogin_Click(object sender, EventArgs e)
        {
            Response.Redirect("Log_in.aspx");
        }
        protected void Button6_Click(object sender, EventArgs e)
        {
            Response.Redirect("profileedit.aspx");
        }
        protected void Button17_Click1(object sender, EventArgs e)
        {
            Label7.Text = "yes";
        }
        protected void btnentergroup_Click(object sender, EventArgs e)
        {

        }
        protected void Button8_Click(object sender, EventArgs e)
        {
            Response.Redirect("adminprofile.aspx");

        }
        protected void ASPxPageControl1_ActiveTabChanged(object source, DevExpress.Web.TabControlEventArgs e)
        {
            if (ASPxPageControl1.ActiveTabPage.Name == "T1")
            {

            }
            else if (ASPxPageControl1.ActiveTabPage.Name == "T2")
            {

            }
            else if (ASPxPageControl1.ActiveTabPage.Name == "T3")
            {
                string full = datefulle();
                Drepshow.Items.Clear();
                Drepshow.Items.Add("اختر المجموعة");
                cmd = new SqlCommand("SELECT [GroupName] FROM [dbo].[Groups_table_dates] WHERE Guidid=@id AND DayData='" + dateweek(0).ToLower() + "'", sqlconn);
                cmd.Parameters.AddWithValue("@id", lblid.Text);
                Open_sql();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Drepshow.Items.Add(dr.GetValue(0).ToString());
                }
                Close_sql();
            }
            else if (ASPxPageControl1.ActiveTabPage.Name == "T4")
            {
                DataTable table = new DataTable();
                table.Columns.Add("t1");
                table.Columns.Add("t2");
                table.Columns.Add("t3");
                for (int i = 0; i < 4; i++)
                {
                    DataRow row = table.NewRow();
                    row["t1"] = "";
                    row["t2"] = "";
                    row["t3"] = "";
                    table.Rows.Add(row);
                }
                GridView3.DataSource = table;
                GridView3.DataBind();
            }
            else if (ASPxPageControl1.ActiveTabPage.Name == "T5")
            {
                new_tb(1, GridViewT1);
                new_tb(2, GridViewT2);
                new_tb(3, GridViewT3);
                new_tb(4, GridViewT4);
            }
            else if (ASPxPageControl1.ActiveTabPage.Name == "T6")
            {
                Response.Redirect("uploadpage.aspx");
            }
            else if (ASPxPageControl1.ActiveTabPage.Name == "T7")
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
                GridViewdwonfile.DataSource = dt;
                GridViewdwonfile.DataBind();
                GridViewdwonfile.Visible = true;

            }
            else if (ASPxPageControl1.ActiveTabPage.Name == "T9")
            {

                string dayy = dateday();
                string monthy = datemon();
                string yeary = dateyear();
                string datenow = dayy + "/" + monthy + "/" + yeary;
                Open_sql(); double fc = 0; ListBox cv = new ListBox(); string fg = "";
                cmd = new SqlCommand("select top 1 (admincheakHW) from [HW_CLASS_cheak_increment] order by [admincheakHW] desc", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    fg = (dr.GetValue(0).ToString());
                }
                Close_sql();
                if (double.Parse(fg) == 10)
                {
                    fc = double.Parse(fg) * 5;
                }
                else
                {

                    fc = (double.Parse(fg) - 1) * 5;
                }
                DataTable table = new DataTable();
                table.Columns.Add("te");
                table.Columns.Add("cf");
                table.Columns.Add("ow");
                Open_sql();
                cmd = new SqlCommand("select  [technician_total] ,[Class_management_total],[hard_total] from [inspection] where [month]='" + monthy + "'and [ID]='" + lblid.Text + "'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DataRow row = table.NewRow();
                    row["te"] = Math.Round(((double.Parse(dr.GetValue(0).ToString()) / fc) * 100), 2) + "%";
                    row["cf"] = Math.Round(((double.Parse(dr.GetValue(1).ToString()) / fc) * 100), 2) + "%";
                    row["ow"] = Math.Round(((double.Parse(dr.GetValue(2).ToString()) / fc) * 100), 2) + "%";
                    table.Rows.Add(row);
                }
                Close_sql();
                GridView10.DataSource = table;
                GridView10.DataBind();
                GridView10.Visible = true;
                double cff = double.Parse(fg) - 1;
                string aqw = Convert.ToString(cff);
                DataTable tble = new DataTable();
                tble.Columns.Add("te");
                tble.Columns.Add("cf");

                cmd = new SqlCommand("SELECT  note" + aqw + " from [inspection] where [month]='" + monthy + "'and [ID]='" + lblid.Text + "'", sqlconn);
                Open_sql();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DataRow row = tble.NewRow();
                    row["te"] = "";
                    row["cf"] = (dr.GetValue(0).ToString());

                    tble.Rows.Add(row);
                }
                Close_sql();
                GridView2.DataSource = tble;
                GridView2.DataBind();
                GridView2.Visible = true;
                CheckBox4.Checked = false;
            }
            else if (ASPxPageControl1.ActiveTabPage.Name == "T10")
            {
                string dayy = dateday();
                string monthy = datemon();
                string yeary = dateyear();
                string datenow = dayy + "/" + monthy + "/" + yeary;
                Open_sql(); double fc = 0; ListBox cv = new ListBox(); int fg = 1;
                cmd = new SqlCommand("select distinct(day) from [Admins_register] where [month]='" + monthy + "'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    cv.Items.Add(dr.GetValue(0).ToString());
                }
                Close_sql();
                fg = cv.Items.Count;
                DataTable table = new DataTable();
                table.Columns.Add("te");
                table.Columns.Add("cf");
                table.Columns.Add("ow");
                table.Columns.Add("ob");
                table.Columns.Add("sm");
                Open_sql();
                cmd = new SqlCommand("select  [technician_total] ,[Class_management_total],[hard_total],[Time_Management_total] from [inspection] where [month]='" + monthy + "'and [ID]='" + lblid.Text + "'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DataRow row = table.NewRow();
                    row["te"] = Math.Round(((double.Parse(dr.GetValue(0).ToString()) / 50) * 100), 2) + "%";
                    row["cf"] = Math.Round(((double.Parse(dr.GetValue(1).ToString()) / 50) * 100), 2) + "%";
                    row["ow"] = Math.Round(((double.Parse(dr.GetValue(2).ToString()) / 50) * 100), 2) + "%";
                    row["ob"] = Math.Round(((double.Parse(dr.GetValue(3).ToString()) / 50) * 100), 2) + "%";
                    row["sm"] = Math.Round((((((double.Parse(dr.GetValue(0).ToString()))) + ((double.Parse(dr.GetValue(1).ToString()))) + ((double.Parse(dr.GetValue(2).ToString()))) + ((double.Parse(dr.GetValue(3).ToString())))) / 200) * 100), 2) + "%";
                    table.Rows.Add(row);
                }
                Close_sql();
                GridView4.DataSource = table;
                GridView4.DataBind();
                GridView4.Visible = true;
                DropDownList1.SelectedItem.Text = "Select month";
            }
            else if (ASPxPageControl1.ActiveTabPage.Name == "T11")
            {
                Open_sql();
                cmd = new SqlCommand("select distinct [GroupName] from [Groups_table_dates] where Guidid='" + lblid.Text + "' and [GroupName] like N'%h%'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {

                    ListBox1.Items.Add(dr.GetValue(0).ToString());
                }
                if (ListBox1.Items.Count != 0)
                {
                    Response.Redirect("Guideclasses.aspx");

                }
                else
                {
                    Label13.Visible = true;
                    Label13.Text = "you have no permision";
                }

            }
            else if (ASPxPageControl1.ActiveTabPage.Name == "T12")
            {
                Open_sql();
                cmd = new SqlCommand("select distinct [GroupName] from [Groups_table_dates] where Guidid='" + lblid.Text + "' and [GroupName] like N'%h%'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {

                    ListBox1.Items.Add(dr.GetValue(0).ToString());
                }
                Close_sql();
                if (ListBox1.Items.Count != 0)
                {
                    Response.Redirect("Recovery_guide.aspx");
                }
                else
                {
                    Label13.Visible = true;
                    Label13.Text = "you have no permision";
                }
            }
            else if (ASPxPageControl1.ActiveTabPage.Name == "T13")
            {
                DropDownList5.Items.Clear();
                DropDownList5.Items.Add("Select group");
                Open_sql();
                cmd = new SqlCommand("select distinct [GroupName] from [Groups_table_dates] where [Guidid]='" + lblid.Text + "'", sqlconn);

                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DropDownList5.Items.Add(dr.GetValue(0).ToString());
                }
                Close_sql();
                GridView24.Visible = false;
            }
        }
        protected void GridViewdownfile_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Download")
            {
                int indx = int.Parse(e.CommandArgument.ToString());
                string st = GridViewdwonfile.Rows[indx].Cells[0].Text;
                Response.Clear();
                Response.ContentType = "application/octect-stream";
                Response.AppendHeader("content-Disposition", "filename=" + st);
                Response.TransmitFile(Server.MapPath("~\\taskes\\" + lblid.Text + "\\") + st);
                Response.End();
                
            }
        }
        SQLSheet sql = new SQLSheet();
        protected void DropDownList5_SelectedIndexChanged(object sender, EventArgs e)
        {
            string group = DropDownList5.Text[0].ToString() + DropDownList5.Text[1].ToString() + DropDownList5.Text[2].ToString();
            string clasS = DropDownList5.Text[3].ToString();
            var students = sql.GetAll_ST_Data().Where(p => p.ID.Contains(group) && p.Class == clasS);
            DataTable table = new DataTable();
            table.Columns.Add("ID");
            table.Columns.Add("name");
            table.Columns.Add("Note");
            foreach (var item in students)
            {
                DataRow row = table.NewRow();
                row["ID"] = item.ID;
                row["name"] = item.Name;
                row["Note"] = "";
                table.Rows.Add(row);
            }
            GridView24.DataSource = table;
            GridView24.DataBind();
            GridView24.Visible = true;
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < GridView24.Rows.Count; i++)
            {
                sql.Update_ST_Data(new ST_Data()
                {
                    ID = GridView24.Rows[i].Cells[0].Text,
                    end_guid_note = ((TextBox)GridView24.Rows[i].FindControl("txtnote")).Text
                });
            }
            GridView24.Visible = false;
        }













      









        }
    }
