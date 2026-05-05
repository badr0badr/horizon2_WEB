using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using iTextSharp;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Web.UI.Adapters;
using System.Web.UI.HtmlControls;
using operation;
using System.Drawing;
using System.Threading.Tasks;
using HorizonScore.InterFaces;


namespace HorizonScore
{
    public partial class adminprofile : System.Web.UI.Page
    {
        #region helper
        private static string con = ConfigurationManager.ConnectionStrings["sqlcon"].ConnectionString;
        private static SqlConnection sqlconn = new SqlConnection(con);
        private static SqlCommand cmd;
        private static SqlDataReader dr;
        private Color green = Color.Green;
        private Color brown = Color.Orange;
        HelperFn Helper = new HelperFn();
        private Color red = Color.FromArgb(255, 51, 0);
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
        public string mont(string mn)
        {
            string month;
            switch (mn)
            {
                case "1":
                    month = "jan";
                    break;
                case "2":
                    month = "feb";
                    break;
                case "3":
                    month = "march";
                    break;
                case "4":
                    month = "apr";
                    break;
                case "5":
                    month = "may";
                    break;
                case "6":
                    month = "jun";
                    break;
                case "7":
                    month = "jul";
                    break;
                case "8":
                    month = "aug";
                    break;
                case "9":
                    month = "sep";
                    break;
                case "10":
                    month = "oct";
                    break;
                case "11":
                    month = "nov";
                    break;
                case "12":
                    month = "dec";
                    break;
                default:
                    month = "null";
                    break;
            }
            return month;
        }
        private string monthy(int i)
        {
            string month = "null";
            switch (i)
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
        public string datefull()
        {
            cmd = new SqlCommand("declare @day nvarchar(2),@HH nvarchar(2),@MN nvarchar(2),@month nvarchar(2),@year nvarchar(4),@date nvarchar(20) set @day= DATEPART(DD,GETDATE()) set @month= DATEPART(MM,GETDATE()) set @year= DATEPART(YYYY,GETDATE()) set @HH= DATEPART(HH,GETDATE()) set @MN= DATEPART(MI,GETDATE()) set @date=@day+'/'+@month+'/'+@year+'  '+@HH+':'+@MN select @date", sqlconn);
            Open_sql();
            string x = cmd.ExecuteScalar().ToString();
            Close_sql();
            return x;
        }
        public string datemon()
        {
            cmd = new SqlCommand("select DATEPART(MM,GETDATE())", sqlconn);
            Open_sql();
            string x = cmd.ExecuteScalar().ToString();
            Close_sql();
            return x;
        }
        public string dateyear()
        {
            cmd = new SqlCommand("select DATEPART(YY,GETDATE())", sqlconn);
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
        public string dateweek(int inc)
        {
            string day = "";
            cmd = new SqlCommand("select DATEPART(WEEKDAY,GETDATE())", sqlconn);
            Open_sql();
            string x = cmd.ExecuteScalar().ToString();
            int dy = int.Parse(x) + inc;
            Close_sql();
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
        public double res()
        {
            double sum = 0;
            int lessthan = 0;
            double maxmid = 0, final;
            if (listmid.Items.Count > 0)
            {
                for (int i = 0; i < listmid.Items.Count; i++)
                {
                    sum += double.Parse(listmid.Items[i].ToString());
                }
                maxmid = sum / listmid.Items.Count;
                for (int i = 0; i < listmid.Items.Count; i++)
                {
                    if (maxmid > double.Parse(listmid.Items[i].ToString()))
                        lessthan += 1;
                }
            }
            final = Math.Round(maxmid, 2);
            return final;
        }
        public int ress()
        {
            double sum = 0;
            int lessthan = 0;
            double maxmid = 0, final;
            if (listmid.Items.Count > 0)
            {
                for (int i = 0; i < listmid.Items.Count; i++)
                {
                    sum += double.Parse(listmid.Items[i].ToString());
                }
                maxmid = sum / listmid.Items.Count;
                for (int i = 0; i < listmid.Items.Count; i++)
                {
                    if (maxmid > double.Parse(listmid.Items[i].ToString()))
                        lessthan += 1;
                }
            }
            final = Math.Round(maxmid, 2);
            return lessthan;
        }
        public string[] Split_s(string idcode)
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
        private string monthyrv(int i)
        {
            string month = "null";
            switch (i)
            {
                case 6:
                    month = "jan";
                    break;
                case 7:
                    month = "feb";
                    break;
                case 8:
                    month = "march";
                    break;
                case 9:
                    month = "apr";
                    break;
                case 10:
                    month = "may";
                    break;
                case 11:
                    month = "jun";
                    break;
                case 12:
                    month = "jul";
                    break;
                case 1:
                    month = "aug";
                    break;
                case 2:
                    month = "sep";
                    break;
                case 3:
                    month = "oct";
                    break;
                case 4:
                    month = "nov";
                    break;
                case 5:
                    month = "dec";
                    break;
            }
            return month;
        }
        private int Monthy(int i)
        {
            int x = 0;
            switch (i)
            {
                case 1:
                    x = 6;
                    break;
                case 2:
                    x = 7;
                    break;
                case 3:
                    x = 8;
                    break;
                case 4:
                    x = 9;
                    break;
                case 5:
                    x = 10;
                    break;
                case 6:
                    x = 11;
                    break;
                case 7:
                    x = 12;
                    break;
                case 8:
                    x = 1;
                    break;
                case 9:
                    x = 2;
                    break;
                case 10:
                    x = 3;
                    break;
                case 11:
                    x = 4;
                    break;
                case 12:
                    x = 5;
                    break;
            }
            return x;
        }
        private int Monthyret(int i)
        {
            int x = 0;
            switch (i)
            {
                case 8:
                    x = 3;
                    break;
                case 9:
                    x = 4;
                    break;
                case 10:
                    x = 5;
                    break;
                case 11:
                    x = 6;
                    break;
                case 12:
                    x = 7;
                    break;
                case 1:
                    x = 8;
                    break;
                case 2:
                    x = 9;
                    break;
                case 3:
                    x = 10;
                    break;
                case 4:
                    x = 11;
                    break;
                case 5:
                    x = 12;
                    break;
                case 6:
                    x = 1;
                    break;
                case 7:
                    x = 2;
                    break;
            }
            return x;
        }
        private string month_fee(int i)
        {
            string month = "";
            switch (i)
            {
                case 1:
                    month = "شهر";
                    break;
                case 2:
                    month = "شهرين";
                    break;
                case 3:
                    month = "ثلاث اشهر";
                    break;
                case 4:
                    month = "اربعة اشهر";
                    break;
                case 5:
                    month = "خمسة اشهر";
                    break;
                case 6:
                    month = "ستة اشهر";
                    break;
                case 7:
                    month = "سبعة اشهر";
                    break;
                case 8:
                    month = "ثمانية اشهر";
                    break;
                case 9:
                    month = "تسعة اشهر";
                    break;
                case 10:
                    month = "عشرة اشهر";
                    break;
                case 11:
                    month = "احدي عشر شهر";
                    break;
                case 12:
                    month = "اثني عشر شهر";
                    break;
            }
            return month;
        }
        private int MonthyY(int i)
        {
            int x = 0;
            switch (i)
            {
                case 1:
                    x = 7;
                    break;
                case 2:
                    x = 6;
                    break;
                case 3:
                    x = 5;
                    break;
                case 4:
                    x = 4;
                    break;
                case 5:
                    x = 3;
                    break;
                case 6:
                    x = 2;
                    break;
                case 7:
                    x = 1;
                    break;
                case 8:
                    x = 12;
                    break;
                case 9:
                    x = 11;
                    break;
                case 10:
                    x = 10;
                    break;
                case 11:
                    x = 9;
                    break;
                case 12:
                    x = 8;
                    break;
            }
            return x;
        }
        public string guiden(string daay, string groname)
        {
            string x = "";
            Open_sql();
            cmd = new SqlCommand("SELECT Guidid FROM Groups_table_dates WHERE DayData=@dy AND GroupName=@gn ", sqlconn);
            cmd.Parameters.AddWithValue("@dy", daay);
            cmd.Parameters.AddWithValue("@gn", groname);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                x = dr.GetValue(0).ToString();
            }
            Close_sql();
            return x;
        }
        private void finance()
        {
            double z = 0, a = 0, s = 0, d = 0, f = 0, g = 0, h = 0, l = 0, m = 0;
            string q = "";
            string dayy = dateday();
            string monthy = datemon();
            string yeary = dateyear();
            string datenow = dayy + "/" + monthy + "/" + yeary;
            Open_sql();
            cmd = new SqlCommand("select sum (value)from daylyfees where date like N'%/" + monthy + "/%' or date like N'%/0" + monthy + "/%'", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                if (dr.GetValue(0).ToString() == "") { z += 0; }
                else
                {
                    l = double.Parse(dr.GetValue(0).ToString());
                }
            }
            Close_sql();
            Open_sql();
            cmd = new SqlCommand("select sum (value) from Special_fee where   date   like N'%/" + monthy + "/%' or date like N'%/0" + monthy + "/%' ", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                if (dr.GetValue(0).ToString() == "") { z += 0; }
                else
                {
                    m += double.Parse(dr.GetValue(0).ToString());
                }
            }
            Close_sql();
            z = l + m;
            Open_sql();
            cmd = new SqlCommand("select sum(vale) from AdminfeeRule where form='debt' and ( date like N'%/" + monthy + "/%' or date like N'%/0" + monthy + "/%')", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                if (dr.GetValue(0).ToString() == "") { a = 0; }
                else { a = double.Parse(dr.GetValue(0).ToString()); }
            }
            Close_sql();
            Open_sql();
            cmd = new SqlCommand("select sum(vale) from AdminfeeRule where  form='Fees' and (date like N'%/" + monthy + "/%' or date like N'%/0" + monthy + "/%')", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                if (dr.GetValue(0).ToString() == "") { s = 0; }
                else { s = double.Parse(dr.GetValue(0).ToString()); }
            }
            Close_sql();
            Open_sql();
            cmd = new SqlCommand("select sum(vale) from AdminfeeRule where form='Salary' and (date like N'%/" + monthy + "/%' or date like N'%/0" + monthy + "/%')", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                if (dr.GetValue(0).ToString() == "") { d = 0; }
                else { d = double.Parse(dr.GetValue(0).ToString()); }
            }
            Close_sql();
            Open_sql();
            cmd = new SqlCommand("select sum(vale) from AdminfeeRule where form='Expenditure' and (date like N'%/" + monthy + "/%' or date like N'%/0" + monthy + "/%')", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                if (dr.GetValue(0).ToString() == "") { f = 0; }
                else { f = double.Parse(dr.GetValue(0).ToString()); }
            }
            Close_sql();

            Open_sql();
            cmd = new SqlCommand("select sum(vale) from AdminfeeRule where form='Service price' and (date like N'%/" + monthy + "/%' or date like N'%/0" + monthy + "/%')", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                if (dr.GetValue(0).ToString() == "") { g = 0; }
                else { g = double.Parse(dr.GetValue(0).ToString()); }
            }
            Close_sql();
            Open_sql();
            cmd = new SqlCommand("update finance set credit='" + z + "' where month='" + monthy + "'", sqlconn);
            cmd.ExecuteNonQuery();
            Close_sql();
            Open_sql();
            cmd = new SqlCommand("update finance set debt='" + a + "' where month='" + monthy + "'", sqlconn);
            cmd.ExecuteNonQuery();
            Close_sql();
            Open_sql();
            cmd = new SqlCommand("update finance set Fees='" + s + "' where month='" + monthy + "'", sqlconn);
            cmd.ExecuteNonQuery();
            Close_sql();
            Open_sql();
            cmd = new SqlCommand("update finance set Salary='" + d + "' where month='" + monthy + "'", sqlconn);
            cmd.ExecuteNonQuery();
            Close_sql();
            Open_sql();
            cmd = new SqlCommand("update finance set Expenditure='" + f + "' where month='" + monthy + "'", sqlconn);
            cmd.ExecuteNonQuery();
            Close_sql();
            Open_sql();
            cmd = new SqlCommand("update finance set Service ='" + g + "' where month='" + monthy + "'", sqlconn);
            cmd.ExecuteNonQuery();
            Close_sql();
            h = z - a - s - d - f - g;
            Open_sql();
            cmd = new SqlCommand("update finance set total='" + h + "' where month='" + monthy + "'", sqlconn);
            cmd.ExecuteNonQuery();
            Close_sql();
            if (h > 0) { q = "profit"; }
            if (h == 0) { q = "delay"; }
            if (h < 0) { q = "loss"; }
            Open_sql();
            cmd = new SqlCommand("update finance set [casee]='" + q + "' where month='" + monthy + "'", sqlconn);
            cmd.ExecuteNonQuery();
            Close_sql();

        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                try
                {
                    string s = Session["idval"].ToString();
                    Open_sql();
                    cmd = new SqlCommand("SELECT [ID],[type] FROM [dbo].[Admins] WHERE ID=@st", sqlconn);
                    cmd.Parameters.AddWithValue("@st", s);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        lblid.Text = dr.GetValue(0).ToString();
                        lbltit.Text = dr.GetValue(1).ToString();

                    }
                    Close_sql();
                    if (lbltit.Text == "GD")
                    {
                        Response.Redirect("Log_in.aspx");
                    }
                    else { }
                }
                catch
                {
                    Response.Redirect("Log_in.aspx");
                }

                ListBox lis = new ListBox(); ListBox lig = new ListBox();
                ListBox lits = new ListBox(); ListBox litg = new ListBox();
                DataTable tabl = new DataTable();
                tabl.Columns.Add("ID");
                tabl.Columns.Add("name");
                tabl.Columns.Add("hwre");
                tabl.Columns.Add("clrev");
                if (dateweek(-1).ToLower() == "friday")
                   
                    cmd = new SqlCommand("SELECT distinct [GroupName] FROM [dbo].[Groups_table_dates] WHERE  DayData='" + dateweek(-2).ToLower() + "'", sqlconn);
                else
                    cmd = new SqlCommand("SELECT distinct [GroupName] FROM [dbo].[Groups_table_dates] WHERE  DayData='" + dateweek(-1).ToLower() + "'", sqlconn);
                Open_sql();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DataRow row = tabl.NewRow();
                    row["ID"] = dr.GetValue(0).ToString();
                lis.Items.Add(dr.GetValue(0).ToString());
                    tabl.Rows.Add(row);
                }
                Close_sql();
                GridView21.DataSource = tabl;
                       GridView21.DataBind();
                       GridView21.Visible = true;
                for (int i =0; i < lis.Items.Count; i++)
                {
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
                    Open_sql();
                    cmd = new SqlCommand("SELECT [CGD],[HGD],[CD] FROM [dbo].[cheakCL] WHERE ID='" +lis.Items[i].Text + "'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        string a = dr.GetValue(0).ToString();
                        string s = dr.GetValue(1).ToString();
                        string d = dr.GetValue(2).ToString();
                        if (dr.GetValue(0).ToString() == datenow && dr.GetValue(1).ToString() == datenow && dr.GetValue(2).ToString() == det)
                        {
                            GridView21.Rows[i].Cells[1].Text = "FINISHED";
                            GridView21.Rows[i].Cells[2].Text = "FINISHED";
                            GridView21.Rows[i].Cells[3].Text = "FINISHED";
                            GridView21.Rows[i].ForeColor = green;
                        }
                        if (dr.GetValue(0).ToString() == datenow && dr.GetValue(1).ToString() == datenow && dr.GetValue(2).ToString() != det)
                        {
                            GridView21.Rows[i].Cells[3].Text = "NOT RECOVERD";
                            GridView21.Rows[i].Cells[2].Text = "FINISHED";
                            GridView21.Rows[i].Cells[1].Text = "FINISHED";
                            GridView21.Rows[i].ForeColor = brown;
                        }
                        if (dr.GetValue(0).ToString() == datenow && dr.GetValue(1).ToString() != datenow && dr.GetValue(2).ToString() != det)
                        {
                            GridView21.Rows[i].Cells[3].Text = "NOT RECOVERD";
                            GridView21.Rows[i].Cells[2].Text = "FINISHED";
                            GridView21.Rows[i].Cells[1].Text = "NOT FINISHED";
                            GridView21.Rows[i].ForeColor = red;
                        }
                        if (dr.GetValue(0).ToString() != datenow && dr.GetValue(1).ToString() == datenow && dr.GetValue(2).ToString() != det)
                        {
                            GridView21.Rows[i].Cells[3].Text = "NOT RECOVERD";
                            GridView21.Rows[i].Cells[2].Text = "NOT FINISHED";
                            GridView21.Rows[i].Cells[1].Text = "FINISHED";
                            GridView21.Rows[i].ForeColor = red;
                        }
                        if (dr.GetValue(0).ToString() != datenow && dr.GetValue(1).ToString() != datenow && dr.GetValue(2).ToString() != det)
                        {
                            GridView21.Rows[i].Cells[3].Text = "NOT RECOVERD";
                            GridView21.Rows[i].Cells[2].Text = "NOT FINISHED";
                            GridView21.Rows[i].Cells[1].Text = "NOT FINISHED";
                            GridView21.Rows[i].ForeColor = red;
                        }
                    }
                    Close_sql();
                }
                string ewq = DateTime.Now.DayOfWeek.ToString();
                string tmnw = DateTime.Now.TimeOfDay.ToString();
                DataTable table = new DataTable();
                table.Columns.Add("ID");
                table.Columns.Add("name");
                table.Columns.Add("date");
                table.Columns.Add("Gnote");
                Open_sql();
                cmd = new SqlCommand("select GroupName,enter ,out  from Groups_table_dates where DayData='" + ewq + "'", sqlconn);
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
                GridView20.DataSource = table;
                GridView20.DataBind();
                GridView20.Visible = true;
                for (int i = 0; i < GridView20.Rows.Count; i++)
                {
                    if (DateTime.Compare(DateTime.Parse(DateTime.Parse(tmnw, new CultureInfo("en-GB")).ToShortTimeString()), DateTime.Parse(GridView20.Rows[i].Cells[1].Text, new CultureInfo("en-GB"))) < 0)
                    {
                        GridView20.Rows[i].Cells[3].Text = "Coming soon";
                        GridView20.Rows[i].ForeColor = red;
                    }
                    else if (DateTime.Compare(DateTime.Parse(DateTime.Parse(tmnw, new CultureInfo("en-GB")).ToShortTimeString()), DateTime.Parse(GridView20.Rows[i].Cells[1].Text, new CultureInfo("en-GB"))) > 0 && DateTime.Compare(DateTime.Parse(DateTime.Parse(tmnw, new CultureInfo("en-GB")).ToShortTimeString()), DateTime.Parse(GridView20.Rows[i].Cells[2].Text, new CultureInfo("en-GB"))) < 0)
                    {
                        GridView20.Rows[i].Cells[3].Text = "Active";
                        GridView20.Rows[i].ForeColor = green;
                    }
                    if (DateTime.Compare(DateTime.Parse(DateTime.Parse(tmnw, new CultureInfo("en-GB")).ToShortTimeString()), DateTime.Parse(GridView20.Rows[i].Cells[2].Text, new CultureInfo("en-GB"))) > 0)
                    {
                        GridView20.Rows[i].Cells[3].Text = "Finished";
                        GridView20.Rows[i].ForeColor = brown;
                    }
                }
            }
        }
        #endregion
        #region Groups revision
        protected void RadioButton13_CheckedChanged(object sender, EventArgs e)
        {
            Label21.Text = "";
            DropDownList1.Items.Clear();
            DropDownList1.Items.Add("اختر المجموعه");
            string dday = dateday();
            string dmonth = datemon();
            ListBox lid = new ListBox();
            if (dateweek(-1).ToLower() == "friday")
                lblday.Text = dateweek(-2).ToLower();
            else
                lblday.Text = dateweek(-1).ToLower();
            cmd = new SqlCommand("SELECT [GroupName] FROM Groups_table_dates WHERE DayData=@dy", sqlconn);
            cmd.Parameters.AddWithValue("@dy", lblday.Text);
            Open_sql();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                DropDownList1.Items.Add(dr.GetValue(0).ToString());
                lid.Items.Add(dr.GetValue(0).ToString());
            }
            Close_sql();
            cmd = new SqlCommand("SELECT [ID] FROM [dbo].[cheakCL] WHERE CD=@dt", sqlconn);
            cmd.Parameters.AddWithValue("@dt", dday + dmonth);
            Open_sql();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                DropDownList1.Items.Remove(dr.GetValue(0).ToString());
                lid.Items.Remove(dr.GetValue(0).ToString());
            }
            Close_sql();
            for (int i = 0; i < lid.Items.Count; i++)
            {
                int chids = 1;
                char[] spid = Split(lid.Items[i].ToString());
                string fid = spid[0].ToString() + spid[1].ToString() + spid[2].ToString();
                cmd = new SqlCommand("SELECT count([ID]) FROM [dbo].[ST_Data] where ID like '" + fid + "%' and Class= '" + spid[3].ToString() + "'", sqlconn);
                Open_sql();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    chids = int.Parse(dr.GetValue(0).ToString());
                }
                Close_sql();
                if (chids == 0)
                    DropDownList1.Items.Remove(lid.Items[i].ToString());
            }
            lblmonth.Text = mont(dmonth);
            lblcheakhwcl.Text = "hw";
            lblnumber.Text = ": رقم الواجب";
            DropDownList1.Visible = true;
            DropDownList1.Enabled = true;
            //btnfind.Visible = true;
            tableedit.Visible = true;
            Label21.Text = "HW";
        }
        protected void RadioButton14_CheckedChanged(object sender, EventArgs e)
        {
            Label21.Text = "";
            DropDownList1.Items.Clear();
            DropDownList1.Items.Add("اختر المجموعه");
            string dday = dateday();
            string dmonth = datemon();
            ListBox lid = new ListBox();
            if (dateweek(-1).ToLower() == "friday")
                lblday.Text = dateweek(-2).ToLower();
            else
                lblday.Text = dateweek(-1).ToLower();
            cmd = new SqlCommand("SELECT [GroupName] FROM Groups_table_dates WHERE DayData=@dy", sqlconn);
            cmd.Parameters.AddWithValue("@dy", lblday.Text);
            Open_sql();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                DropDownList1.Items.Add(dr.GetValue(0).ToString());
                lid.Items.Add(dr.GetValue(0).ToString());
            }
            Close_sql();
            cmd = new SqlCommand("SELECT [ID] FROM [dbo].[cheakCL] WHERE CD=@dt", sqlconn);
            cmd.Parameters.AddWithValue("@dt", dday + dmonth);
            Open_sql();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                DropDownList1.Items.Remove(dr.GetValue(0).ToString());
                lid.Items.Remove(dr.GetValue(0).ToString());
            }
            Close_sql();
            for (int i = 0; i < lid.Items.Count; i++)
            {
                int chids = 1;
                char[] spid = Split(lid.Items[i].ToString());
                string fid = spid[0].ToString() + spid[1].ToString() + spid[2].ToString();
                cmd = new SqlCommand("SELECT count([ID]) FROM [dbo].[ST_Data] where ID like '" + fid + "%' and Class= '" + spid[3].ToString() + "'", sqlconn);
                Open_sql();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    chids = int.Parse(dr.GetValue(0).ToString());
                }
                Close_sql();
                if (chids == 0)
                    DropDownList1.Items.Remove(lid.Items[i].ToString());
            }
            lblmonth.Text = mont(dmonth);
            lblcheakhwcl.Text = "cl";
            lblnumber.Text = ": رقم الحصه";
            DropDownList1.Visible = true;
            DropDownList1.Enabled = true;
            //btnfind.Visible = true;
            tableedit.Visible = true;
            Label21.Text = "CL";
        }
        protected void btnsave_Click(object sender, EventArgs e)
        {
            string month = datemon();
            string dayy = dateday();
            string monthy = datemon();
            string yeary = dateyear();
            string datenow = dayy + "/" + monthy + "/" + yeary;
            try
            {
                if (lblcheakhwcl.Text == "hw")
                {
                    if (listmid.Items.Count == 0)
                    {
                        cmd = new SqlCommand("update [cheakCL] set [HD]=@dt,[CD]=@dt where [ID]=@id", sqlconn);
                        cmd.Parameters.AddWithValue("@id", DropDownList1.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@dt", dayy + monthy);
                        Open_sql();
                        cmd.ExecuteNonQuery();
                        Close_sql();
                        DropDownList1.Items.Remove(DropDownList1.SelectedItem.ToString());
                        GridView1.DataSource = null;
                        Label6.Visible = false;
                        button3.Visible = false;
                        TextBox5.Visible = false;
                        btnsave.Visible = false;
                    }
                    else
                    {
                        for (int i = 0; i < listmid.Items.Count; i++)
                        {
                            if (((TextBox)GridView1.Rows[i].FindControl("txtnote")).Text == "")
                            {
                                ((TextBox)GridView1.Rows[i].FindControl("txtnote")).Text = "تم المراجعة";
                            }
                        }
                        for (int i = 0; i < listmid.Items.Count; i++)
                        {
                            string comd = "UPDATE [dbo].[" + lblmonth.Text + "_Data] SET [HW" + TextBox1.Text + "] = @cll, [CL" + TextBox1.Text + "] = @clll  ,[NHH" + TextBox1.Text + "] = @not,[rate]=@rt, [NCC" + TextBox1.Text + "] = @not WHERE ID=@idd";
                            cmd = new SqlCommand(comd, sqlconn);
                            cmd.Parameters.AddWithValue("@cll", double.Parse(((TextBox)GridView1.Rows[i].FindControl("txtres")).Text));
                            cmd.Parameters.AddWithValue("@clll", double.Parse(((TextBox)GridView1.Rows[i].FindControl("txres")).Text));
                            cmd.Parameters.AddWithValue("@not", ((TextBox)GridView1.Rows[i].FindControl("txtnote")).Text);
                            cmd.Parameters.AddWithValue("@rt", ((TextBox)GridView1.Rows[i].FindControl("txtletter")).Text);
                            cmd.Parameters.AddWithValue("@idd", GridView1.Rows[i].Cells[0].Text);
                            Open_sql();
                            cmd.ExecuteNonQuery();
                            Close_sql();
                            //////////////////////////
                            double hw = double.Parse(((TextBox)GridView1.Rows[i].FindControl("txtres")).Text);
                            cmd = new SqlCommand("SELECT [CL" + TextBox1.Text + "] FROM [dbo].[" + lblmonth.Text + "_Data] where [ID]=@id", sqlconn);
                            cmd.Parameters.AddWithValue("@id", GridView1.Rows[i].Cells[0].Text);
                            Open_sql();
                            double clas = double.Parse(cmd.ExecuteScalar().ToString());
                            Close_sql();
                            cmd = new SqlCommand("UPDATE [dbo].[inspection_st] SET [G1_" + TextBox1.Text + "] = @g1,[G2_" + TextBox1.Text + "] = @g2,[G3_" + TextBox1.Text + "] = @g3,[G7_" + TextBox1.Text + "] = @g7,[G8_" + TextBox1.Text + "] = @g8,[G6_" + TextBox1.Text + "] = @g6,[G10_" + TextBox1.Text + "] = @g10 WHERE [ID]=@id and [month]=@mn", sqlconn);
                            cmd.Parameters.AddWithValue("@id", GridView1.Rows[i].Cells[0].Text);
                            cmd.Parameters.AddWithValue("@mn", month);
                            if (((CheckBox)GridView1.Rows[i].FindControl("CheckBox1")).Checked == true)
                                cmd.Parameters.AddWithValue("@g1", 0);
                            else
                                cmd.Parameters.AddWithValue("@g1", 1);
                            if (((CheckBox)GridView1.Rows[i].FindControl("CheckBox2")).Checked == true)
                                cmd.Parameters.AddWithValue("@g2", 0);
                            else
                                cmd.Parameters.AddWithValue("@g2", 1);
                            if (((CheckBox)GridView1.Rows[i].FindControl("CheckBox3")).Checked == true)
                                cmd.Parameters.AddWithValue("@g3", 0);
                            else
                                cmd.Parameters.AddWithValue("@g3", 1);
                            if (((CheckBox)GridView1.Rows[i].FindControl("CheckBox4")).Checked == true)
                                cmd.Parameters.AddWithValue("@g6", 0);
                            else
                                cmd.Parameters.AddWithValue("@g6", 1);
                            cmd.Parameters.AddWithValue("@g7", Math.Round((hw + clas) / 20, 2));
                            cmd.Parameters.AddWithValue("@g8", Math.Round(hw / 10, 2));
                            if (hw >= 9)
                                cmd.Parameters.AddWithValue("@g10", 1);
                            else
                                cmd.Parameters.AddWithValue("@g10", 0);
                            Open_sql();
                            cmd.ExecuteNonQuery();
                            Close_sql();
                        }
                        Open_sql();
                        cmd = new SqlCommand("sum_inspiction_st", sqlconn);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.ExecuteNonQuery();
                        Close_sql();
                        for (int i = 0; i < listmid.Items.Count; i++)
                        {
                            string comd = "UPDATE [dbo].[" + lblmonth.Text + "_Data] set HWSum=HW1+HW2+HW3+HW4+HW5+HW6+HW7+HW8+HW9+HW10 WHERE ID=@idd";
                            cmd = new SqlCommand(comd, sqlconn);
                            cmd.Parameters.AddWithValue("@idd", GridView1.Rows[i].Cells[0].Text);
                            Open_sql();
                            cmd.ExecuteNonQuery();
                            Close_sql();
                            string cod = "UPDATE [dbo].[" + lblmonth.Text + "_Data] set CLSum=CL1+CL2+CL3+CL4+CL5+CL6+CL7+CL8+CL9+CL10 WHERE ID=@idd";
                            cmd = new SqlCommand(comd, sqlconn);
                            cmd.Parameters.AddWithValue("@idd", GridView1.Rows[i].Cells[0].Text);
                            Open_sql();
                            cmd.ExecuteNonQuery();
                            Close_sql();
                        }

                        cmd = new SqlCommand("update [cheakCL] set [CD] =@dt,[HD]=@dt where [ID]=@id ", sqlconn);
                        cmd.Parameters.AddWithValue("@id", DropDownList1.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@dt", dayy + monthy);
                        Open_sql();
                        cmd.ExecuteNonQuery();
                        Close_sql();
                        if (lblback.Text != "back")
                        {
                            Open_sql();
                            cmd = new SqlCommand("UPDATE [dbo].[HW_CLASS_cheak_increment] SET [admincheakHW] = @cc WHERE groupid=@id", sqlconn);
                            cmd.Parameters.AddWithValue("@id", DropDownList1.SelectedItem.ToString());
                            if (int.Parse(TextBox1.Text) == 10)
                                cmd.Parameters.AddWithValue("@cc", int.Parse(TextBox1.Text));
                            else
                                cmd.Parameters.AddWithValue("@cc", int.Parse(TextBox1.Text) + 1);
                            cmd.ExecuteNonQuery();
                        }
                        Close_sql();
                        Open_sql();
                        cmd = new SqlCommand("update  [groups_avg] set [h" + TextBox1.Text + "]='" + TextBox2.Text + "' where [gid]='" + DropDownList1.SelectedItem.Text + "' and [month]= '" + month + "'", sqlconn);
                        cmd.ExecuteNonQuery();
                        Close_sql();
                        double qw = 0;
                        Open_sql();
                        cmd = new SqlCommand("select [h1],[h2],[h3],[h4],[h5],[h6],[h7],[h8],[h9],[h10] from groups_avg where [gid]='" + DropDownList1.SelectedItem.Text + "' and [month]='" + month + "'", sqlconn);
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            qw = ((double.Parse(dr.GetValue(0).ToString())) + (double.Parse(dr.GetValue(1).ToString())) + (double.Parse(dr.GetValue(2).ToString())) + (double.Parse(dr.GetValue(3).ToString())) + (double.Parse(dr.GetValue(4).ToString())) + (double.Parse(dr.GetValue(5).ToString())) + (double.Parse(dr.GetValue(6).ToString())) + (double.Parse(dr.GetValue(7).ToString())) + (double.Parse(dr.GetValue(8).ToString())) + (double.Parse(dr.GetValue(9).ToString()))) / (double.Parse(TextBox1.Text));
                        }
                        Close_sql();
                        Open_sql();
                        cmd = new SqlCommand("update  [groups_avg] set [hav]='" + qw + "' where [gid]='" + DropDownList1.SelectedItem.Text + "' and [month]= '" + month + "'", sqlconn);
                        cmd.ExecuteNonQuery();
                        Close_sql();
                        try
                        {
                            DropDownList1.Items.Remove(DropDownList1.SelectedItem.ToString());
                            GridView1.DataSource = null;
                            GridView1.DataBind();
                        }
                        catch { }
                        cmd = new SqlCommand("UPDATE [dbo].[Guidtasks] SET [taskcheacked4] = @t4 ,[taskcheacked1] = @t1 ,[taskcheacked3] = @t3 WHERE Guidid=@st and [Date]=@dt", sqlconn);
                        cmd.Parameters.AddWithValue("@st", TextBox4.Text);
                        cmd.Parameters.AddWithValue("@t1", "Y");
                        cmd.Parameters.AddWithValue("@t3", "Y");
                        cmd.Parameters.AddWithValue("@t4", "Y");
                        cmd.Parameters.AddWithValue("@dt", DateTime.Parse(datenow, new CultureInfo("en-eg")).AddDays(-1).ToShortDateString());
                        Open_sql();
                        cmd.ExecuteNonQuery();
                        Close_sql();
                        Label6.Visible = false;
                        button3.Visible = false;
                        TextBox5.Visible = false;
                        btnsave.Visible = false;
                        DropDownList1.Enabled = true;
                    }
                    if (lblback.Text != "back")
                    {
                        cmd = new SqlCommand("UPDATE [dbo].[HW_CLASS_cheak_increment] SET [admincheakCL] = @cc WHERE groupid=@id", sqlconn);
                        cmd.Parameters.AddWithValue("@id", DropDownList1.SelectedItem.ToString());
                        if (int.Parse(TextBox1.Text) == 10)
                            cmd.Parameters.AddWithValue("@cc", int.Parse(TextBox1.Text));
                        else
                            cmd.Parameters.AddWithValue("@cc", int.Parse(TextBox1.Text) + 1);
                    }
                    cmd.ExecuteNonQuery();
                    Close_sql();
                    Open_sql();
                    cmd = new SqlCommand("update  [groups_avg] set [c" + TextBox1.Text + "]='" + TextBox2.Text + "' where [gid]='" + DropDownList1.SelectedItem.Text + "' and [month]= '" + month + "'", sqlconn);
                    cmd.ExecuteNonQuery();
                    Close_sql();
                    double sw = 0;
                    Open_sql();
                    cmd = new SqlCommand("select [c1],[c2],[c3],[c4],[c5],[c6],[c7],[c8],[c9],[c10] from groups_avg where [gid]='" + DropDownList1.SelectedItem.Text + "' and [month]='" + month + "'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        sw = ((double.Parse(dr.GetValue(0).ToString())) + (double.Parse(dr.GetValue(1).ToString())) + (double.Parse(dr.GetValue(2).ToString())) + (double.Parse(dr.GetValue(3).ToString())) + (double.Parse(dr.GetValue(4).ToString())) + (double.Parse(dr.GetValue(5).ToString())) + (double.Parse(dr.GetValue(6).ToString())) + (double.Parse(dr.GetValue(7).ToString())) + (double.Parse(dr.GetValue(8).ToString())) + (double.Parse(dr.GetValue(9).ToString()))) / (double.Parse(TextBox1.Text));
                    }
                    Close_sql();
                    Open_sql();
                    cmd = new SqlCommand("update  [groups_avg] set [cav]='" + sw + "' where [gid]='" + DropDownList1.SelectedItem.Text + "' and [month]= '" + month + "'", sqlconn);
                    cmd.ExecuteNonQuery();
                    Close_sql();

                }
                else
                {
                    if (listmid.Items.Count == 0)
                    {
                        cmd = new SqlCommand("update [cheakCL] set [CD] =@dt where [ID]=@id ", sqlconn);
                        cmd.Parameters.AddWithValue("@id", DropDownList1.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@dt", dayy + monthy);
                        Open_sql();
                        cmd.ExecuteNonQuery();
                        Close_sql();
                        DropDownList1.Items.Remove(DropDownList1.SelectedItem.ToString());
                        GridView1.DataSource = null;
                        GridView1.DataBind();
                        Label6.Visible = false;
                        button3.Visible = false;
                        TextBox5.Visible = false;
                        btnsave.Visible = false;
                    }
                    else
                    {
                        for (int i = 0; i < listmid.Items.Count; i++)
                        {
                            if (((TextBox)GridView1.Rows[i].FindControl("txtnote")).Text == "")
                            {
                                ((TextBox)GridView1.Rows[i].FindControl("txtnote")).Text = "تم المراجعة";
                            }
                        }
                        for (int i = 0; i < listmid.Items.Count; i++)
                        {
                            string comd = "UPDATE [dbo].[" + lblmonth.Text + "_Data] SET [CL" + TextBox1.Text + "] = @cll ,[NCC" + TextBox1.Text + "] = @not,[rate]=@rt WHERE ID=@idd";
                            cmd = new SqlCommand(comd, sqlconn);
                            cmd.Parameters.AddWithValue("@cll", double.Parse(((TextBox)GridView1.Rows[i].FindControl("txtres")).Text));
                            cmd.Parameters.AddWithValue("@not", ((TextBox)GridView1.Rows[i].FindControl("txtnote")).Text);
                            cmd.Parameters.AddWithValue("@rt", ((TextBox)GridView1.Rows[i].FindControl("txtletter")).Text);
                            cmd.Parameters.AddWithValue("@idd", GridView1.Rows[i].Cells[0].Text);
                            Open_sql();
                            cmd.ExecuteNonQuery();
                            Close_sql();
                        }

                        for (int i = 0; i < listmid.Items.Count; i++)
                        {
                            string comd = "UPDATE [dbo].[" + lblmonth.Text + "_Data] set CLSum=CL1+CL2+CL3+CL4+CL5+CL6+CL7+CL8+CL9+CL10 WHERE ID=@idd";
                            cmd = new SqlCommand(comd, sqlconn);
                            cmd.Parameters.AddWithValue("@idd", GridView1.Rows[i].Cells[0].Text);
                            Open_sql();
                            cmd.ExecuteNonQuery();
                            Close_sql();
                        }

                        cmd = new SqlCommand("update [cheakCL] set [CD] =@dt where [ID]=@id ", sqlconn);
                        cmd.Parameters.AddWithValue("@id", DropDownList1.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@dt", dayy + monthy);
                        Open_sql();
                        cmd.ExecuteNonQuery();
                        Close_sql();
                        Open_sql();
                        if (lblback.Text != "back")
                        {
                            cmd = new SqlCommand("UPDATE [dbo].[HW_CLASS_cheak_increment] SET [admincheakCL] = @cc WHERE groupid=@id", sqlconn);
                            cmd.Parameters.AddWithValue("@id", DropDownList1.SelectedItem.ToString());
                            if (int.Parse(TextBox1.Text) == 10)
                                cmd.Parameters.AddWithValue("@cc", int.Parse(TextBox1.Text));
                            else
                                cmd.Parameters.AddWithValue("@cc", int.Parse(TextBox1.Text) + 1);
                        }
                        cmd.ExecuteNonQuery();
                        Close_sql();
                        Open_sql();
                        cmd = new SqlCommand("update  [groups_avg] set [c" + TextBox1.Text + "]='" + TextBox2.Text + "' where [gid]='" + DropDownList1.SelectedItem.Text + "' and [month]= '" + month + "'", sqlconn);
                        cmd.ExecuteNonQuery();
                        Close_sql();
                        double sw = 0;
                        Open_sql();
                        cmd = new SqlCommand("select [c1],[c2],[c3],[c4],[c5],[c6],[c7],[c8],[c9],[c10] from groups_avg where [gid]='" + DropDownList1.SelectedItem.Text + "' and [month]='" + month + "'", sqlconn);
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            sw = ((double.Parse(dr.GetValue(0).ToString())) + (double.Parse(dr.GetValue(1).ToString())) + (double.Parse(dr.GetValue(2).ToString())) + (double.Parse(dr.GetValue(3).ToString())) + (double.Parse(dr.GetValue(4).ToString())) + (double.Parse(dr.GetValue(5).ToString())) + (double.Parse(dr.GetValue(6).ToString())) + (double.Parse(dr.GetValue(7).ToString())) + (double.Parse(dr.GetValue(8).ToString())) + (double.Parse(dr.GetValue(9).ToString()))) / (double.Parse(TextBox1.Text));
                        }
                        Close_sql();
                        Open_sql();
                        cmd = new SqlCommand("update  [groups_avg] set [cav]='" + sw + "' where [gid]='" + DropDownList1.SelectedItem.Text + "' and [month]= '" + month + "'", sqlconn);
                        cmd.ExecuteNonQuery();
                        Close_sql();
                    }
                    try
                    {
                        DropDownList1.Items.Remove(DropDownList1.SelectedItem.ToString());
                        GridView1.DataSource = null;
                        GridView1.DataBind();
                    }
                    catch { }
                    cmd = new SqlCommand("UPDATE [dbo].[Guidtasks] SET [taskcheacked2] = @t2  WHERE Guidid=@st and [Date]=@dt", sqlconn);
                    cmd.Parameters.AddWithValue("@st", TextBox4.Text);
                    cmd.Parameters.AddWithValue("@t2", "Y");
                    cmd.Parameters.AddWithValue("@dt", DateTime.Parse(datenow, new CultureInfo("en-GB")).AddDays(-1).ToShortDateString());
                    Open_sql();
                    cmd.ExecuteNonQuery();
                    Close_sql();
                    Label6.Visible = false;
                    button3.Visible = false;
                    TextBox5.Visible = false;
                    btnsave.Visible = false;
                }

                tableedit.Visible = false;
            }
            catch { }
            if (lblcheakhwcl.Text == "HW")
            {
                Label21.Text = "";
                DropDownList1.Items.Clear();
                DropDownList1.Items.Add("اختر المجموعه");
                string dday = dateday();
                string dmonth = datemon();
                ListBox lid = new ListBox();
                if (dateweek(-1).ToLower() == "friday")
                    lblday.Text = dateweek(-2).ToLower();
                else
                    lblday.Text = dateweek(-1).ToLower();
                cmd = new SqlCommand("SELECT [GroupName] FROM Groups_table_dates WHERE DayData=@dy", sqlconn);
                cmd.Parameters.AddWithValue("@dy", lblday.Text);
                Open_sql();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DropDownList1.Items.Add(dr.GetValue(0).ToString());
                    lid.Items.Add(dr.GetValue(0).ToString());
                }
                Close_sql();
                cmd = new SqlCommand("SELECT [ID] FROM [dbo].[cheakHW] WHERE CD=@dt", sqlconn);
                cmd.Parameters.AddWithValue("@dt", dday + dmonth);
                Open_sql();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DropDownList1.Items.Remove(dr.GetValue(0).ToString());
                    lid.Items.Remove(dr.GetValue(0).ToString());
                }
                Close_sql();
                for (int i = 0; i < lid.Items.Count; i++)
                {
                    int chids = 1;
                    char[] spid = Split(lid.Items[i].ToString());
                    string fid = spid[0].ToString() + spid[1].ToString() + spid[2].ToString();
                    cmd = new SqlCommand("SELECT count([ID]) FROM [dbo].[ST_Data] where ID like '" + fid + "%' and Class= '" + spid[3].ToString() + "'", sqlconn);
                    Open_sql();
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        chids = int.Parse(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                    if (chids == 0)
                        DropDownList1.Items.Remove(lid.Items[i].ToString());
                }
                lblmonth.Text = mont(dmonth);
                lblcheakhwcl.Text = "hw";
                lblnumber.Text = ": رقم الواجب";
                DropDownList1.Visible = true;
                DropDownList1.Enabled = true;
                //btnfind.Visible = true;
                tableedit.Visible = true;
                Label21.Text = "HW";
                DropDownList1.Enabled = true;
            }
            else if (lblcheakhwcl.Text == "cl")
            {
                Label21.Text = "";
                DropDownList1.Items.Clear();
                DropDownList1.Items.Add("اختر المجموعه");
                string dday = dateday();
                string dmonth = datemon();
                ListBox lid = new ListBox();
                if (dateweek(-1).ToLower() == "friday")
                    lblday.Text = dateweek(-2).ToLower();
                else
                    lblday.Text = dateweek(-1).ToLower();
                cmd = new SqlCommand("SELECT [GroupName] FROM Groups_table_dates WHERE DayData=@dy", sqlconn);
                cmd.Parameters.AddWithValue("@dy", lblday.Text);
                Open_sql();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DropDownList1.Items.Add(dr.GetValue(0).ToString());
                    lid.Items.Add(dr.GetValue(0).ToString());
                }
                Close_sql();
                cmd = new SqlCommand("SELECT [ID] FROM [dbo].[cheakCL] WHERE CD=@dt", sqlconn);
                cmd.Parameters.AddWithValue("@dt", dday + dmonth);
                Open_sql();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DropDownList1.Items.Remove(dr.GetValue(0).ToString());
                    lid.Items.Remove(dr.GetValue(0).ToString());
                }
                Close_sql();
                for (int i = 0; i < lid.Items.Count; i++)
                {
                    int chids = 1;
                    char[] spid = Split(lid.Items[i].ToString());
                    string fid = spid[0].ToString() + spid[1].ToString() + spid[2].ToString();
                    cmd = new SqlCommand("SELECT count([ID]) FROM [dbo].[ST_Data] where ID like '" + fid + "%' and Class= '" + spid[3].ToString() + "'", sqlconn);
                    Open_sql();
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        chids = int.Parse(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                    if (chids == 0)
                        DropDownList1.Items.Remove(lid.Items[i].ToString());
                }
                lblmonth.Text = mont(dmonth);
                DropDownList1.Enabled = true;
            }
        }
        protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string dte = DateTime.Now.DayOfWeek.ToString();
            string dayy = dateday();
            double qw = double.Parse(dayy) - 1; string ldayy = Convert.ToString(qw);
            double qww = double.Parse(dayy) - 2; string lldayy = Convert.ToString(qww);
            string monthy = datemon();
            string yeary = dateyear();
            string datenow = dayy + "/" + monthy + "/" + yeary;
            string ldatenow = ldayy + "/" + monthy + "/" + yeary;
            string lldatenow = lldayy + "/" + monthy + "/" + yeary;
            string cheakcontan = "n";
            lblmessage.Visible = false;
            if (DropDownList1.SelectedItem.ToString() != "اختر المجموعه")
            {
                string comnd;
                if (DropDownList1.Items.Count == 1)
                    btnsave.Enabled = false;
                TextBox1.Text = "";
                TextBox2.Text = "";
                TextBox3.Text = "";
                TextBox4.Text = "";
                richTextBox1.Text = "";
                listmid.Items.Clear();
                int month = 1, guidecheak = 1;
                char[] idgroup = Split(DropDownList1.SelectedItem.ToString());
                string goupname = idgroup[0].ToString() + idgroup[1].ToString() + idgroup[2].ToString();
                string classnum = idgroup[3].ToString();
                if (lblcheakhwcl.Text == "hw")
                {

                    int QN = 1;
                A:
                    comnd = "SELECT [monthHW],[admincheakHW] FROM [dbo].[HW_CLASS_cheak_increment] where groupid=@id";
                    Open_sql();
                    cmd = new SqlCommand(comnd, sqlconn);
                    cmd.Parameters.AddWithValue("@id", DropDownList1.SelectedItem.ToString());
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        month = int.Parse(dr.GetValue(0).ToString());
                        guidecheak = int.Parse(dr.GetValue(1).ToString());
                    }
                    Close_sql();
                    if (month == int.Parse(monthy))
                        QN = guidecheak;
                    else
                    {
                        comnd = "UPDATE [dbo].[HW_CLASS_cheak_increment] SET [monthHW] = @mc ,[admincheakHW] = @cc WHERE groupid=@id";
                        cmd = new SqlCommand(comnd, sqlconn);
                        cmd.Parameters.AddWithValue("@id", DropDownList1.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@mc", int.Parse(monthy));
                        cmd.Parameters.AddWithValue("@cc", 1);
                        Open_sql();
                        cmd.ExecuteNonQuery();
                        Close_sql();
                        goto A;
                    }
                    if (QN == 10)
                    {
                        string cheakful = "n";
                        Open_sql();
                        cmd = new SqlCommand("SELECT dbo." + lblmonth.Text + "_Data.NHH10 FROM dbo." + lblmonth.Text + "_Data INNER JOIN dbo.ST_Data ON dbo." + lblmonth.Text + "_Data.ID = dbo.ST_Data.ID WHERE (dbo.ST_Data.Class = N'" + classnum + "') AND (dbo." + lblmonth.Text + "_Data.ID like '" + goupname + "%')", sqlconn);
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            if (dr.GetValue(0).ToString() != "")
                            {
                                cheakful = "y";
                                break;
                            }
                        }
                        Close_sql();
                        if (cheakful == "y")
                        {
                            lblback.Text = "back";
                            for (int i = 1; i <= 10; i++)
                            {
                                Open_sql();
                                cmd = new SqlCommand("SELECT dbo." + lblmonth.Text + "_Data.NHH" + i + " FROM dbo." + lblmonth.Text + "_Data INNER JOIN dbo.ST_Data ON dbo." + lblmonth.Text + "_Data.ID = dbo.ST_Data.ID WHERE (dbo.ST_Data.Class = N'" + classnum + "') AND (dbo." + lblmonth.Text + "_Data.ID like '" + goupname + "%')", sqlconn);
                                dr = cmd.ExecuteReader();
                                while (dr.Read())
                                {
                                    if (dr.GetValue(0).ToString() == "تم التأجيل")
                                    {
                                        QN = i;
                                        cheakcontan = "y";
                                        break;
                                    }
                                    else if (dr.GetValue(0).ToString() == "لم يتم المراجعه")
                                    {
                                        QN = i;
                                        cheakcontan = "y";
                                        break;
                                    }
                                }
                                Close_sql();
                            }
                        }
                        else
                            cheakcontan = "y";
                    }
                    else
                        cheakcontan = "y";
                    if (cheakcontan == "y")
                    {
                        TextBox1.Text = QN.ToString();
                        TextBox4.Text = guiden(lblday.Text, DropDownList1.SelectedItem.ToString());
                        if (dte != "Saturday")
                        {
                            Open_sql();
                            cmd = new SqlCommand("select [task1] from [Guidtasks] where Guidid='" + TextBox4.Text + "' and Date='" + ldatenow + "'", sqlconn);
                            dr = cmd.ExecuteReader();
                            while (dr.Read())
                            {
                                richTextBox1.Text = dr.GetValue(0).ToString();
                            }
                            Close_sql();
                        }
                        if (dte == "Saturday")
                        {
                            Open_sql();
                            cmd = new SqlCommand("select [task1] from [Guidtasks] where Guidid='" + TextBox4.Text + "' and Date='" + lldatenow + "'", sqlconn);
                            dr = cmd.ExecuteReader();
                            while (dr.Read())
                            {
                                richTextBox1.Text = dr.GetValue(0).ToString();
                            }
                            Close_sql();
                        }
                        comnd = "SELECT " + lblmonth.Text + "_Data.HW" + QN + " FROM dbo.ST_Data INNER JOIN dbo." + lblmonth.Text + "_Data ON dbo.ST_Data.ID = dbo." + lblmonth.Text + "_Data.ID WHERE " + lblmonth.Text + "_Data.ID LIKE '" + goupname + "%' AND ST_Data.Class = '" + classnum + "'";
                        Open_sql();
                        cmd = new SqlCommand(comnd, sqlconn);
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            listmid.Items.Add(dr.GetValue(0).ToString());
                        }
                        Close_sql();

                        if (listmid.Items.Count > 0)
                        {
                            Label6.Text = ": رقم الواجب";
                            TextBox3.Text = ress().ToString();
                            TextBox2.Text = res().ToString();
                            comnd = "SELECT " + lblmonth.Text + "_Data.ID , ST_Data.Name , " + lblmonth.Text + "_Data.HW" + QN + " , " + lblmonth.Text + "_Data.CL" + QN + " ," + lblmonth.Text + "_Data.DH" + QN + " , " + lblmonth.Text + "_Data.NH" + QN + " , " + lblmonth.Text + "_Data.NHH" + QN + ",[rate] FROM dbo.ST_Data INNER JOIN dbo." + lblmonth.Text + "_Data ON dbo.ST_Data.ID = dbo." + lblmonth.Text + "_Data.ID WHERE " + lblmonth.Text + "_Data.ID LIKE '" + goupname + "%' AND ST_Data.Class = '" + classnum + "'";
                            Open_sql();
                            cmd = new SqlCommand(comnd, sqlconn);
                            dr = cmd.ExecuteReader();
                            DataTable table = new DataTable();
                            table.Columns.Add("ID");
                            table.Columns.Add("name");
                            table.Columns.Add("class");
                            table.Columns.Add("classs");
                            table.Columns.Add("date");
                            table.Columns.Add("Gnote");
                            table.Columns.Add("Note");
                            table.Columns.Add("rate");
                            while (dr.Read())
                            {
                                DataRow row = table.NewRow();
                                row["ID"] = dr[0];
                                row["name"] = dr[1];
                                row["class"] = dr[2];
                                row["classs"] = dr[3];
                                row["date"] = dr[4];
                                row["Gnote"] = dr[5];
                                row["Note"] = dr[6];
                                row["rate"] = dr[7];
                                table.Rows.Add(row);
                            }
                            Close_sql();
                            GridView1.DataSource = table;
                            GridView1.DataBind();

                            //Label6.Visible = true;
                            //TextBox5.Visible = true;
                            //button3.Visible = true;
                        }
                        else
                        {
                            GridView1.DataSource = null;
                            GridView1.DataBind();
                        }

                        tableedit.Visible = true;
                        btnsave.Visible = true;
                        tdshownote.Visible = false;
                    }
                    else
                    {
                        lblmessage.Visible = true;
                    }
                }
                else
                {
                    int QN = 1;
                A:
                    comnd = "SELECT [monthCL],[admincheakCL] FROM [dbo].[HW_CLASS_cheak_increment] where groupid=@id";
                    Open_sql();
                    cmd = new SqlCommand(comnd, sqlconn);
                    cmd.Parameters.AddWithValue("@id", DropDownList1.SelectedItem.ToString());
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        month = int.Parse(dr.GetValue(0).ToString());
                        guidecheak = int.Parse(dr.GetValue(1).ToString());
                    }
                    Close_sql();
                    if (month == int.Parse(monthy))
                        QN = guidecheak;
                    else
                    {
                        comnd = "UPDATE [dbo].[HW_CLASS_cheak_increment] SET [monthCL] = @mc ,[admincheakCL] = @cc WHERE groupid=@id";
                        cmd = new SqlCommand(comnd, sqlconn);
                        cmd.Parameters.AddWithValue("@id", DropDownList1.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@mc", int.Parse(monthy));
                        cmd.Parameters.AddWithValue("@cc", 1);
                        Open_sql();
                        cmd.ExecuteNonQuery();
                        Close_sql();
                        goto A;
                    }

                    if (QN == 10)
                    {
                        string cheakful = "n";
                        Open_sql();
                        cmd = new SqlCommand("SELECT dbo." + lblmonth.Text + "_Data.NCC10 FROM dbo." + lblmonth.Text + "_Data INNER JOIN dbo.ST_Data ON dbo." + lblmonth.Text + "_Data.ID = dbo.ST_Data.ID WHERE (dbo.ST_Data.Class = N'" + classnum + "') AND (dbo." + lblmonth.Text + "_Data.ID like '" + goupname + "%')", sqlconn);
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            if (dr.GetValue(0).ToString() != "")
                            {
                                cheakful = "y";
                                break;
                            }
                        }
                        Close_sql();
                        if (cheakful == "y")
                        {
                            lblback.Text = "back";
                            for (int i = 1; i <= 10; i++)
                            {
                                Open_sql();
                                cmd = new SqlCommand("SELECT dbo." + lblmonth.Text + "_Data.NCC" + i + " FROM dbo." + lblmonth.Text + "_Data INNER JOIN dbo.ST_Data ON dbo." + lblmonth.Text + "_Data.ID = dbo.ST_Data.ID WHERE (dbo.ST_Data.Class = N'" + classnum + "') AND (dbo." + lblmonth.Text + "_Data.ID like '" + goupname + "%')", sqlconn);
                                dr = cmd.ExecuteReader();
                                while (dr.Read())
                                {
                                    if (dr.GetValue(0).ToString() == "تم التأجيل")
                                    {
                                        QN = i;
                                        cheakcontan = "y";
                                        break;
                                    }
                                    else if (dr.GetValue(0).ToString() == "لم يتم المراجعه")
                                    {
                                        QN = i;
                                        cheakcontan = "y";
                                        break;
                                    }
                                }
                                Close_sql();
                            }
                        }
                        else
                            cheakcontan = "y";
                    }
                    else
                        cheakcontan = "y";
                    if (cheakcontan == "y")
                    {
                        listmid.Items.Clear();
                        TextBox1.Text = QN.ToString();
                        TextBox4.Text = guiden(lblday.Text, DropDownList1.SelectedItem.ToString());
                        if (dte != "Saturday")
                        {
                            Open_sql();
                            cmd = new SqlCommand("select [task2] from [Guidtasks] where Guidid='" + TextBox4.Text + "' and Date='" + ldatenow + "'", sqlconn);
                            dr = cmd.ExecuteReader();
                            while (dr.Read())
                            {
                                richTextBox1.Text = dr.GetValue(0).ToString();
                            }
                            Close_sql();
                        }
                        if (dte == "Saturday")
                        {
                            Open_sql();
                            cmd = new SqlCommand("select [task2] from [Guidtasks] where Guidid='" + TextBox4.Text + "' and Date='" + lldatenow + "'", sqlconn);
                            dr = cmd.ExecuteReader();
                            while (dr.Read())
                            {
                                richTextBox1.Text = dr.GetValue(0).ToString();
                            }
                            Close_sql();
                        }
                        comnd = "SELECT " + lblmonth.Text + "_Data.CL" + QN + " FROM dbo.ST_Data INNER JOIN dbo." + lblmonth.Text + "_Data ON dbo.ST_Data.ID = dbo." + lblmonth.Text + "_Data.ID WHERE " + lblmonth.Text + "_Data.ID LIKE '" + goupname + "%' AND ST_Data.Class = '" + classnum + "'";
                        {
                            Open_sql();
                            cmd = new SqlCommand(comnd, sqlconn);
                            dr = cmd.ExecuteReader();
                            while (dr.Read())
                            {
                                listmid.Items.Add(dr.GetValue(0).ToString());
                            }
                            Close_sql();
                        }
                        if (listmid.Items.Count > 0)
                        {
                            //Label6.Visible = true;
                            //TextBox5.Visible = true;
                            TextBox3.Text = ress().ToString();
                            TextBox2.Text = res().ToString();
                            comnd = "SELECT " + lblmonth.Text + "_Data.ID , ST_Data.Name , " + lblmonth.Text + "_Data.CL" + QN + " , " + lblmonth.Text + "_Data.DC" + QN + " , " + lblmonth.Text + "_Data.NC" + QN + " , " + lblmonth.Text + "_Data.NCC" + QN + ",[rate] FROM dbo.ST_Data INNER JOIN dbo." + lblmonth.Text + "_Data ON dbo.ST_Data.ID = dbo." + lblmonth.Text + "_Data.ID WHERE " + lblmonth.Text + "_Data.ID LIKE '" + goupname + "%' AND ST_Data.Class = '" + classnum + "'";
                            Open_sql();
                            cmd = new SqlCommand(comnd, sqlconn);
                            dr = cmd.ExecuteReader();
                            DataTable table = new DataTable();
                            table.Columns.Add("ID");
                            table.Columns.Add("name");
                            table.Columns.Add("class");
                            table.Columns.Add("date");
                            table.Columns.Add("Gnote");
                            table.Columns.Add("Note");
                            table.Columns.Add("rate");
                            while (dr.Read())
                            {
                                DataRow row = table.NewRow();
                                row["ID"] = dr[0];
                                row["name"] = dr[1];
                                row["class"] = dr[2];
                                row["date"] = dr[3];
                                row["Gnote"] = dr[4];
                                row["Note"] = dr[5];
                                row["rate"] = dr[6];
                                table.Rows.Add(row);
                            }
                            Close_sql();
                            GridView1.DataSource = table;
                            GridView1.DataBind();
                            //Label6.Visible = true;
                            //TextBox5.Visible = true;
                            //button3.Visible = true;
                        }
                        else
                        {
                            GridView1.DataSource = null;
                            GridView1.DataBind();
                        }
                        tableedit.Visible = true;
                        btnsave.Visible = true;
                        tdshownote.Visible = false;
                    }
                    else
                        lblmessage.Visible = true;
                }
                string er = "";
                Open_sql();
                cmd = new SqlCommand("select gid from groups_avg where gid ='" + DropDownList1.SelectedItem.Text + "'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    er = dr.GetValue(0).ToString();
                }
                Close_sql();
                if (er == "" && DropDownList1.SelectedItem.Text != "اختر المجموعه")
                {
                    Open_sql();
                    cmd = new SqlCommand("[dbo].[Adding_New_avg]", sqlconn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id", DropDownList1.SelectedItem.Text);
                    cmd.Parameters.AddWithValue("@gf", TextBox4.Text);
                    cmd.ExecuteNonQuery();
                    Close_sql();
                }
                if (lblcheakhwcl.Text != "hw")
                {
                    GridView1.Columns[4].Visible = false;
                    GridView1.Columns[5].Visible = false;
                    GridView1.Columns[7].Visible = false;
                    GridView1.Columns[8].Visible = false;
                    GridView1.Columns[9].Visible = false;
                    GridView1.Columns[10].Visible = false;
                    DropDownList3.Items.Clear();

                }
                else
                {
                    GridView1.Columns[4].Visible = true;
                    GridView1.Columns[5].Visible = true;
                    GridView1.Columns[7].Visible = true;
                    GridView1.Columns[8].Visible = true;
                    GridView1.Columns[9].Visible = true;
                    GridView1.Columns[10].Visible = true;
                }
                DropDownList1.Enabled = false;
                if (lblmessage.Visible == true)
                    DropDownList1.Enabled = true;
                GridView1.Visible = true;
            }
            else
            {
                tableedit.Visible = false;
            }
            Button14.Visible = true;
        }
        protected void Button14_Click(object sender, EventArgs e)
        {
            DropDownList3.Visible = true;
            string dayy = dateday();
            string monthy = datemon();
            string yeary = dateyear();
            string datenow = dayy + "/" + monthy + "/" + yeary;
            {
                DropDownList3.Items.Clear();
                DropDownList3.Items.Add("Select day");
                string datee = monthy;
                richTextBox1.Text = string.Empty;
                string dateeb = DateTime.Parse(datenow, new CultureInfo("en-GB")).AddMonths(-1).Month.ToString();
                string wak = dateweek(-1).ToLower();
                cmd = new SqlCommand("select  (Date)  from Guidtasks where DAte like N'%/" + datee + "/%' and Guidid=@st order by Date Desc ", sqlconn);
                Open_sql();
                cmd.Parameters.AddWithValue("@st", TextBox4.Text);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DropDownList3.Items.Add(dr.GetValue(0).ToString());
                }
                Close_sql();

                if (DropDownList3.Items.Count == 0)
                {
                    cmd = new SqlCommand("select top 3 (Date)  from Guidtasks where DAte like N'%/" + dateeb + "/%' and Guidid=@st order by Date Desc ", sqlconn);
                    Open_sql();
                    cmd.Parameters.AddWithValue("@st", TextBox4.Text);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        DropDownList3.Items.Add(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                }
            }

        }
        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "shoow")
            {
                string dmonth = datemon();
                lblmonth.Text = mont(dmonth);
                lblidshow.Text = "ID : " + e.CommandArgument.ToString();
                DataTable table = new DataTable();
                table.Columns.Add("num");
                table.Columns.Add("GN");
                table.Columns.Add("AN");
                string comnd;

                for (int i = 1; i <= 10; i++)
                {

                    comnd = "SELECT [NH" + i + "],[NHH" + i + "] FROM [dbo].[" + lblmonth.Text + "_Data] where ID=@id";
                    Open_sql();
                    cmd = new SqlCommand(comnd, sqlconn);
                    cmd.Parameters.AddWithValue("@id", e.CommandArgument.ToString());
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        DataRow row = table.NewRow();
                        row["GN"] = dr[0];
                        row["AN"] = dr[1];
                        row["num"] = i;
                        table.Rows.Add(row);
                    }
                    Close_sql();
                }
                GridView3.DataSource = table;
                GridView3.DataBind();
                tdshownote.Visible = true;
            }
        }
        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        protected void btnlastsave_Click(object sender, EventArgs e)
        {
            string dayy = dateday();
            string monthy = datemon();
            string yeary = dateyear();
            string datenow = dayy + "/" + monthy + "/" + yeary;
            if (lblcheakhwcl.Text == "hw")
            {
                for (int i = 0; i < listmid.Items.Count; i++)
                {
                    if (((TextBox)GridView1.Rows[i].FindControl("txtnote")).Text == "")
                    {
                        ((TextBox)GridView1.Rows[i].FindControl("txtnote")).Text = "تم التأجيل";
                    }
                }
                for (int i = 0; i < listmid.Items.Count; i++)
                {
                    string comd = "UPDATE [dbo].[" + lblmonth.Text + "_Data] SET [HW" + TextBox1.Text + "] = @cll ,[NHH" + TextBox1.Text + "] = @not,[rate]=@rt WHERE ID=@idd";
                    cmd = new SqlCommand(comd, sqlconn);
                    cmd.Parameters.AddWithValue("@cll", double.Parse(((TextBox)GridView1.Rows[i].FindControl("txtres")).Text));
                    cmd.Parameters.AddWithValue("@not", ((TextBox)GridView1.Rows[i].FindControl("txtnote")).Text);
                    cmd.Parameters.AddWithValue("@rt", ((TextBox)GridView1.Rows[i].FindControl("txtletter")).Text);
                    cmd.Parameters.AddWithValue("@idd", GridView1.Rows[i].Cells[0].Text);
                    Open_sql();
                    cmd.ExecuteNonQuery();
                    Close_sql();
                }
                cmd = new SqlCommand("update [cheakHW] set [CD]=@dt where [ID]=@id", sqlconn);
                cmd.Parameters.AddWithValue("@id", DropDownList1.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@dt", dayy + monthy);
                Open_sql();
                cmd.ExecuteNonQuery();
                Close_sql();
                Open_sql();
                cmd = new SqlCommand("UPDATE [dbo].[HW_CLASS_cheak_increment] SET [admincheakHW] = @cc WHERE groupid=@id", sqlconn);
                cmd.Parameters.AddWithValue("@id", DropDownList1.SelectedItem.ToString());
                if (int.Parse(TextBox1.Text) == 10)
                    cmd.Parameters.AddWithValue("@cc", int.Parse(TextBox1.Text));
                else
                    cmd.Parameters.AddWithValue("@cc", int.Parse(TextBox1.Text) + 1);
                cmd.ExecuteNonQuery();
                Close_sql();
                Open_sql();
                cmd = new SqlCommand("update  [groups_avg] set [h" + TextBox1.Text + "]='" + TextBox2.Text + "' where [gid]='" + DropDownList1.SelectedItem.Text + "' and [month]= '" + month + "'", sqlconn);
                cmd.ExecuteNonQuery();
                Close_sql();
                double qw = 0;
                Open_sql();
                cmd = new SqlCommand("select [h1],[h2],[h3],[h4],[h5],[h6],[h7],[h8],[h9],[h10] from groups_avg where [gid]='" + DropDownList1.SelectedItem.Text + "' and [month]='" + month + "'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    qw = ((double.Parse(dr.GetValue(0).ToString())) + (double.Parse(dr.GetValue(1).ToString())) + (double.Parse(dr.GetValue(2).ToString())) + (double.Parse(dr.GetValue(3).ToString())) + (double.Parse(dr.GetValue(4).ToString())) + (double.Parse(dr.GetValue(5).ToString())) + (double.Parse(dr.GetValue(6).ToString())) + (double.Parse(dr.GetValue(7).ToString())) + (double.Parse(dr.GetValue(8).ToString())) + (double.Parse(dr.GetValue(9).ToString()))) / (double.Parse(TextBox1.Text));
                }
                Close_sql();
                Open_sql();
                cmd = new SqlCommand("update  [groups_avg] set [hav]='" + qw + "' where [gid]='" + DropDownList1.SelectedItem.Text + "' and [month]= '" + month + "'", sqlconn);
                cmd.ExecuteNonQuery();
                Close_sql();
                try
                {
                    DropDownList1.Items.Remove(DropDownList1.SelectedItem.ToString());
                    GridView1.DataSource = null;
                    GridView1.DataBind();
                }
                catch { }
                Label6.Visible = false;
                button3.Visible = false;
                TextBox5.Visible = false;
                btnsave.Visible = false;
            }
            else
            {
                for (int i = 0; i < listmid.Items.Count; i++)
                {
                    if (((TextBox)GridView1.Rows[i].FindControl("txtnote")).Text == "")
                    {
                        ((TextBox)GridView1.Rows[i].FindControl("txtnote")).Text = "تم التأجيل";
                    }
                }
                for (int i = 0; i < listmid.Items.Count; i++)
                {
                    string comd = "UPDATE [dbo].[" + lblmonth.Text + "_Data] SET [CL" + TextBox1.Text + "] = @cll ,[NCC" + TextBox1.Text + "] = @not,[rate]=@rt WHERE ID=@idd";
                    cmd = new SqlCommand(comd, sqlconn);
                    cmd.Parameters.AddWithValue("@cll", double.Parse(((TextBox)GridView1.Rows[i].FindControl("txtres")).Text));
                    cmd.Parameters.AddWithValue("@not", ((TextBox)GridView1.Rows[i].FindControl("txtnote")).Text);
                    cmd.Parameters.AddWithValue("@rt", ((TextBox)GridView1.Rows[i].FindControl("txtletter")).Text);
                    cmd.Parameters.AddWithValue("@idd", GridView1.Rows[i].Cells[0].Text);
                    Open_sql();
                    cmd.ExecuteNonQuery();
                    Close_sql();
                }
                cmd = new SqlCommand("update [cheakCL] set [CD] =@dt where [ID]=@id ", sqlconn);
                cmd.Parameters.AddWithValue("@id", DropDownList1.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@dt", dayy + monthy);
                Open_sql();
                cmd.ExecuteNonQuery();
                Close_sql();
                Open_sql();
                cmd = new SqlCommand("UPDATE [dbo].[HW_CLASS_cheak_increment] SET [admincheakCL] = @cc WHERE groupid=@id", sqlconn);
                cmd.Parameters.AddWithValue("@id", DropDownList1.SelectedItem.ToString());
                if (int.Parse(TextBox1.Text) == 10)
                    cmd.Parameters.AddWithValue("@cc", int.Parse(TextBox1.Text));
                else
                    cmd.Parameters.AddWithValue("@cc", int.Parse(TextBox1.Text) + 1);
                cmd.ExecuteNonQuery();
                Close_sql();
                Open_sql();
                cmd = new SqlCommand("update  [groups_avg] set [c" + TextBox1.Text + "]='" + TextBox2.Text + "' where [gid]='" + DropDownList1.SelectedItem.Text + "' and [month]= '" + month + "'", sqlconn);
                cmd.ExecuteNonQuery();
                Close_sql();
                double sw = 0;
                Open_sql();
                cmd = new SqlCommand("select [c1],[c2],[c3],[c4],[c5],[c6],[c7],[c8],[c9],[c10] from groups_avg where [gid]='" + DropDownList1.SelectedItem.Text + "' and [month]='" + month + "'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    sw = ((double.Parse(dr.GetValue(0).ToString())) + (double.Parse(dr.GetValue(1).ToString())) + (double.Parse(dr.GetValue(2).ToString())) + (double.Parse(dr.GetValue(3).ToString())) + (double.Parse(dr.GetValue(4).ToString())) + (double.Parse(dr.GetValue(5).ToString())) + (double.Parse(dr.GetValue(6).ToString())) + (double.Parse(dr.GetValue(7).ToString())) + (double.Parse(dr.GetValue(8).ToString())) + (double.Parse(dr.GetValue(9).ToString()))) / (double.Parse(TextBox1.Text));
                }
                Close_sql();
                Open_sql();
                cmd = new SqlCommand("update  [groups_avg] set [cav]='" + sw + "' where [gid]='" + DropDownList1.SelectedItem.Text + "' and [month]= '" + month + "'", sqlconn);
                cmd.ExecuteNonQuery();
                Close_sql();
                try
                {
                    DropDownList1.Items.Remove(DropDownList1.SelectedItem.ToString());
                    GridView1.DataSource = null;
                    GridView1.DataBind();
                }
                catch { }
                Label6.Visible = false;
                button3.Visible = false;
                TextBox5.Visible = false;
                btnsave.Visible = false;
            }
            tableedit.Visible = false;
            DropDownList1.Enabled = true;


        }
        protected void DropDownList3_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lblcheakhwcl.Text == "hw")
            {
                richTextBox1.Text = string.Empty;
                cmd = new SqlCommand("SELECT [Task1] FROM [dbo].[Guidtasks] where Guidid=@st and [Date]= @dt", sqlconn);
                cmd.Parameters.AddWithValue("@st", TextBox4.Text);
                cmd.Parameters.AddWithValue("@dt", DropDownList3.SelectedItem.Text);
                Open_sql();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    richTextBox1.Text = dr.GetValue(0).ToString();
                }
                Close_sql();
            }
            if (lblcheakhwcl.Text != "hw")
            {
                richTextBox1.Text = string.Empty;
                cmd = new SqlCommand("SELECT [Task2] FROM [dbo].[Guidtasks] where Guidid=@st and [Date]= @dt", sqlconn);
                cmd.Parameters.AddWithValue("@st", TextBox4.Text);
                cmd.Parameters.AddWithValue("@dt", DropDownList3.SelectedItem.Text);
                Open_sql();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    richTextBox1.Text = dr.GetValue(0).ToString();
                }
                Close_sql();
            }
        }
        protected void btnfind_Click(object sender, EventArgs e)
        {
            string dayy = dateday();
            string monthy = datemon();
            string yeary = dateyear();
            string datenow = dayy + "/" + monthy + "/" + yeary;
            if (lblcheakhwcl.Text == "hw")
            {
                if (DropDownList1.Items.Count == 0)
                    btnsave.Enabled = false;
                TextBox1.Text = "";
                TextBox2.Text = "";
                TextBox3.Text = "";
                TextBox4.Text = "";
                listmid.Items.Clear();
                listmid2.Items.Clear();
                string comnd;
                int month = 1, guidecheak = 1;
                char[] idgroup = new char[4];
                idgroup = Split(DropDownList1.SelectedItem.ToString());
                string goupname = idgroup[0].ToString() + idgroup[1] + idgroup[2] + "";
                string classnum = idgroup[3] + "";
                int QN = 1;
            A:
                comnd = "SELECT [monthHW],[admincheakHW] FROM [dbo].[HW_CLASS_cheak_increment] where groupid=@id";
                Open_sql();
                cmd = new SqlCommand(comnd, sqlconn);
                cmd.Parameters.AddWithValue("@id", DropDownList1.SelectedItem.ToString());
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    month = int.Parse(dr.GetValue(0).ToString());
                    guidecheak = int.Parse(dr.GetValue(1).ToString());
                }
                Close_sql();
                if (month == int.Parse(monthy))
                    QN = guidecheak;
                else
                {
                    comnd = "UPDATE [dbo].[HW_CLASS_cheak_increment] SET [monthHW] = @mc ,[admincheakHW] = @cc WHERE groupid=@id";
                    cmd = new SqlCommand(comnd, sqlconn);
                    cmd.Parameters.AddWithValue("@id", DropDownList1.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@mc", int.Parse(monthy));
                    cmd.Parameters.AddWithValue("@cc", 1);
                    Open_sql();
                    cmd.ExecuteNonQuery();
                    Close_sql();
                    goto A;
                }
                listmid.Items.Clear();
                listmid2.Items.Clear();
                TextBox1.Text = QN.ToString();
                TextBox4.Text = guiden(lblday.Text, DropDownList1.SelectedItem.ToString());
                comnd = "SELECT " + lblmonth.Text + "_Data.HW" + QN + ", "+ lblmonth.Text + "_Data.CL" + QN + "  FROM dbo.ST_Data INNER JOIN dbo." + lblmonth.Text + "_Data ON dbo.ST_Data.ID = dbo." + lblmonth.Text + "_Data.ID WHERE " + lblmonth.Text + "_Data.ID LIKE '" + goupname + "%' AND ST_Data.Class = '" + classnum + "'";
                Open_sql();
                cmd = new SqlCommand(comnd, sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    listmid.Items.Add(dr.GetValue(0).ToString());
                    listmid2.Items.Add(dr.GetValue(1).ToString());
                }
                Close_sql();
                if (listmid.Items.Count > 0)
                {
                    Label6.Text = ": رقم الواجب";
                    TextBox3.Text = ress().ToString();
                    TextBox2.Text = res().ToString();
                    comnd = "SELECT " + lblmonth.Text + "_Data.ID , ST_Data.Name , " + lblmonth.Text + "_Data.HW" + QN + " , " + lblmonth.Text + "_Data.DH" + QN + " , " + lblmonth.Text + "_Data.NH" + QN + " , " + lblmonth.Text + "_Data.NHH" + QN + ",[rate] FROM dbo.ST_Data INNER JOIN dbo." + lblmonth.Text + "_Data ON dbo.ST_Data.ID = dbo." + lblmonth.Text + "_Data.ID WHERE " + lblmonth.Text + "_Data.ID LIKE '" + goupname + "%' AND ST_Data.Class = '" + classnum + "'";
                    Open_sql();
                    cmd = new SqlCommand(comnd, sqlconn);
                    dr = cmd.ExecuteReader();
                    DataTable table = new DataTable();
                    table.Columns.Add("ID");
                    table.Columns.Add("name");
                    table.Columns.Add("class");
                    table.Columns.Add("class2");
                    table.Columns.Add("date");
                    table.Columns.Add("Gnote");
                    table.Columns.Add("Note");
                    table.Columns.Add("rate");
                    while (dr.Read())
                    {
                        DataRow row = table.NewRow();
                        row["ID"] = dr[0];
                        row["name"] = dr[1];
                        row["class"] = dr[2];
                        row["class"] = dr[3];
                        row["date"] = dr[4];
                        row["Gnote"] = dr[5];
                        row["Note"] = dr[6];
                        row["rate"] = dr[7];
                        table.Rows.Add(row);
                    }
                    Close_sql();
                    GridView1.DataSource = table;
                    GridView1.DataBind();
                    Label6.Visible = true;
                    TextBox5.Visible = true;
                    //button3.Visible = true;
                }
                else
                {
                    GridView1.DataSource = null;
                    GridView1.DataBind();
                }
                Open_sql();
                richTextBox1.Text = string.Empty;
                cmd = new SqlCommand("SELECT [Task1],[Date] FROM [dbo].[Guidtasks] where Guidid=@st", sqlconn);
                cmd.Parameters.AddWithValue("@st", TextBox4.Text);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    if (DateTime.Compare(DateTime.Parse(dr.GetValue(1).ToString()), DateTime.Parse(DateTime.Parse(datenow).AddDays(0).ToShortDateString())) == 0)
                        richTextBox1.Text = dr.GetValue(0).ToString();
                }
                Close_sql();
            }
            else
            {
                if (DropDownList1.Items.Count == 0)
                    btnsave.Enabled = false;
                TextBox1.Text = "";
                TextBox2.Text = "";
                TextBox3.Text = "";
                TextBox4.Text = "";
                listmid.Items.Clear();
                listmid2.Items.Clear();
                string comnd;
                int month = 1, guidecheak = 1;
                char[] idgroup = new char[4];
                idgroup = Split(DropDownList1.SelectedItem.ToString());
                string goupname = idgroup[0].ToString() + idgroup[1] + idgroup[2] + "";
                string classnum = idgroup[3] + "";
                int QN = 1;
            A:
                comnd = "SELECT [monthCL],[admincheakCL] FROM [dbo].[HW_CLASS_cheak_increment] where groupid=@id";
                Open_sql();
                cmd = new SqlCommand(comnd, sqlconn);
                cmd.Parameters.AddWithValue("@id", DropDownList1.SelectedItem.ToString());
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    month = int.Parse(dr.GetValue(0).ToString());
                    guidecheak = int.Parse(dr.GetValue(1).ToString());
                }
                Close_sql();
                if (month == int.Parse(monthy))
                    QN = guidecheak;
                else
                {
                    comnd = "UPDATE [dbo].[HW_CLASS_cheak_increment] SET [monthCL] = @mc ,[admincheakCL] = @cc WHERE groupid=@id";
                    cmd = new SqlCommand(comnd, sqlconn);
                    cmd.Parameters.AddWithValue("@id", DropDownList1.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@mc", int.Parse(monthy));
                    cmd.Parameters.AddWithValue("@cc", 1);
                    Open_sql();
                    cmd.ExecuteNonQuery();
                    Close_sql();
                    goto A;
                }
                listmid.Items.Clear();
                TextBox1.Text = QN.ToString();
                TextBox4.Text = guiden(lblday.Text, DropDownList1.SelectedItem.ToString());
                comnd = "SELECT " + lblmonth.Text + "_Data.CL" + QN + " FROM dbo.ST_Data INNER JOIN dbo." + lblmonth.Text + "_Data ON dbo.ST_Data.ID = dbo." + lblmonth.Text + "_Data.ID WHERE " + lblmonth.Text + "_Data.ID LIKE '" + goupname + "%' AND ST_Data.Class = '" + classnum + "'";
                {
                    Open_sql();
                    cmd = new SqlCommand(comnd, sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        listmid.Items.Add(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                }
                if (listmid.Items.Count > 0)
                {
                    Label6.Visible = true;
                    TextBox5.Visible = true;
                    TextBox3.Text = ress().ToString();
                    TextBox2.Text = res().ToString();
                    comnd = "SELECT " + lblmonth.Text + "_Data.ID , ST_Data.Name , " + lblmonth.Text + "_Data.CL" + QN + " , " + lblmonth.Text + "_Data.DC" + QN + " , " + lblmonth.Text + "_Data.NC" + QN + " , " + lblmonth.Text + "_Data.NCC" + QN + ",[rate] FROM dbo.ST_Data INNER JOIN dbo." + lblmonth.Text + "_Data ON dbo.ST_Data.ID = dbo." + lblmonth.Text + "_Data.ID WHERE " + lblmonth.Text + "_Data.ID LIKE '" + goupname + "%' AND ST_Data.Class = '" + classnum + "'";
                    Open_sql();
                    cmd = new SqlCommand(comnd, sqlconn);
                    dr = cmd.ExecuteReader();
                    DataTable table = new DataTable();
                    table.Columns.Add("ID");
                    table.Columns.Add("name");
                    table.Columns.Add("class");
                    table.Columns.Add("date");
                    table.Columns.Add("Gnote");
                    table.Columns.Add("Note");
                    table.Columns.Add("rate");
                    while (dr.Read())
                    {
                        DataRow row = table.NewRow();
                        row["ID"] = dr[0];
                        row["name"] = dr[1];
                        row["class"] = dr[2];
                        row["date"] = dr[3];
                        row["Gnote"] = dr[4];
                        row["Note"] = dr[5];
                        row["rate"] = dr[5];
                        table.Rows.Add(row);
                    }
                    Close_sql();
                    GridView1.DataSource = table;
                    GridView1.DataBind();
                    Label6.Visible = true;
                    TextBox5.Visible = true;
                    //button3.Visible = true;
                    richTextBox1.Text = string.Empty;
                    string wak = dateweek(-1).ToLower();
                    cmd = new SqlCommand("SELECT [Task2],[Date] FROM [dbo].[Guidtasks] where Guidid=@st", sqlconn);
                    cmd.Parameters.AddWithValue("@st", TextBox4.Text);
                    Open_sql();
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        if (wak == "friday")
                        {
                            if (DateTime.Compare(DateTime.Parse(dr.GetValue(1).ToString()), DateTime.Parse(DateTime.Parse(datenow).AddDays(-2).ToShortDateString())) == 0)
                                richTextBox1.Text = dr.GetValue(0).ToString();
                        }
                        else
                        {
                            if (DateTime.Compare(DateTime.Parse(dr.GetValue(1).ToString()), DateTime.Parse(DateTime.Parse(datenow).AddDays(-1).ToShortDateString())) == 0)
                                richTextBox1.Text = dr.GetValue(0).ToString();
                        }
                    }
                    Close_sql();
                }
                else
                {
                    GridView1.DataSource = null;
                    GridView1.DataBind();
                }
            }
            tableedit.Visible = true;
            btnsave.Visible = true;
            DropDownList1.Enabled = false;
            btnfind.Enabled = false;
        }
        protected void button3_Click(object sender, EventArgs e)
        {
            if (lblcheakhwcl.Text == "hw")
            {

            }
            else
            {

            }
            /*
             if (int.Parse(textBox5.Text) <= 10)
            {
                if (int.Parse(textBox5.Text) < int.Parse(textBox1.Text))
                {
                    string comnd;
                    char[] idgroup = new char[4];
                    idgroup = Split(lsfeevalues.SelectedItem.ToString());
                    string goupname = idgroup[0].ToString() + idgroup[1] + idgroup[2] + "";
                    string classnum = idgroup[3] + "";
                    int QN = int.Parse(textBox5.Text);
                    if (QN > 10 || QN < 1)
                        MessageBox.Show("مراجعة الواجبات السابقه فقط", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    else
                    {
                        textBox1.Text = textBox5.Text;
                        listmid.Items.Clear();
                        comnd = "SELECT " + lblmonth.Text + "_Data.HW" + QN + " FROM dbo.ST_Data INNER JOIN dbo." + lblmonth.Text + "_Data ON dbo.ST_Data.ID = dbo." + lblmonth.Text + "_Data.ID WHERE " + lblmonth.Text + "_Data.ID LIKE '" + goupname + "%' AND ST_Data.Class = '" + classnum + "'";
                        {
                            sqlconn.Open();
                            cmd = new SqlCommand(comnd, sqlconn);
                            dr = cmd.ExecuteReader();
                            while (dr.Read())
                            {
                                listmid.Items.Add(dr.GetValue(0).ToString());
                            }
                            sqlconn.Close();
                        }
                        if (listmid.Items.Count > 0)
                        {
                            textBox3.Text = ress().ToString();
                            textBox2.Text = res().ToString();
                            comnd = "SELECT " + lblmonth.Text + "_Data.ID , ST_Data.Name , " + lblmonth.Text + "_Data.HW" + QN + " , " + lblmonth.Text + "_Data.DH" + QN + " , " + lblmonth.Text + "_Data.NH" + QN + " , " + lblmonth.Text + "_Data.NHH" + QN + " FROM dbo.ST_Data INNER JOIN dbo." + lblmonth.Text + "_Data ON dbo.ST_Data.ID = dbo." + lblmonth.Text + "_Data.ID WHERE " + lblmonth.Text + "_Data.ID LIKE '" + goupname + "%' AND ST_Data.Class = '" + classnum + "'";
                            sqlconn.Open();
                            cmd = new SqlCommand(comnd, sqlconn);
                            dr = cmd.ExecuteReader();
                            DataTable table = new DataTable();
                            table.Columns.Add("ID");
                            table.Columns.Add("الاسم");
                            table.Columns.Add("ناتج الواجب");
                            table.Columns.Add("تاريخ الادخال");
                            table.Columns.Add("Guide Note");
                            table.Columns.Add("Note");
                            table.Columns["ID"].ReadOnly = true;
                            table.Columns["الاسم"].ReadOnly = true;
                            table.Columns["تاريخ الادخال"].ReadOnly = true;
                            table.Columns["Guide Note"].ReadOnly = true;
                            table.Columns["Note"].ReadOnly = true;
                            table.Columns["ناتج الواجب"].ReadOnly = true;

                            while (dr.Read())
                            {
                                DataRow row = table.NewRow();
                                row["ID"] = dr[0];
                                row["الاسم"] = dr[1];
                                row["ناتج الواجب"] = dr[2];
                                row["تاريخ الادخال"] = dr[3];
                                row["Guide Note"] = dr[4];
                                row["Note"] = dr[5];
                                table.Rows.Add(row);
                            }
                            sqlconn.Close();
                            source3.DataSource = table;
                            dataGridView1.DataSource = source3;
                            button2.Enabled = false;
                        }
                        else
                            dataGridView1.DataSource = null;
                    }
                }
                else
                    MessageBox.Show("مراجعة الواجبات السابقه فقط", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
                MessageBox.Show("بالرجاء ادخال رقم الواجب من 1 الي 10", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
             */
        }
        # endregion
        # region Student adminstration
        protected void CheckBox111_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox111.Checked == true)
            {
                CheckBox112.Checked = false;
                dpexam.Visible = true;
            }
        }
        protected void CheckBox112_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox112.Checked == true)
            {
                CheckBox111.Checked = false;
                dpexam.Visible = true;
            }
        }
        protected void dpexam_SelectedIndexChanged(object sender, EventArgs e)
        {
            dpmonthexam.Visible = true;
            GridView2.Visible = false;
            GridView4.Visible = false;

        }
        protected void dpmonthexam_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnadd.Visible = true;
        }
        protected void btnadd_Click(object sender, EventArgs e)
        {
            if (CheckBox111.Checked == true)
            {
                Open_sql();
                cmd = new SqlCommand("update inspection_st set total =(G1_sum+G2_sum+G3_sum+G4_sum+G5_sum+G6_sum+G7_sum+G8_sum+G9_sum+G10_sum) where month='" + dpmonthexam.Text + "' and id like N'" + dpexam.SelectedItem.Text + "%'", sqlconn);
                cmd.ExecuteNonQuery();
                Close_sql();
            }
            lblmonth.Text = mont(dpmonthexam.SelectedItem.Text);
            string sid = dpexam.SelectedItem.Text;
            DataTable table = new DataTable();
            table.Columns.Add("ID");
            table.Columns.Add("name");
            table.Columns.Add("hw");
            table.Columns.Add("cl");
            table.Columns.Add("hrscr");
            table.Columns.Add("class");
            lblcountgrid.Text = "0";
            Open_sql();
            if (CheckBox111.Checked == true)
                cmd = new SqlCommand("SELECT  dbo.ST_Data.ID, dbo.ST_Data.Name, dbo." + lblmonth.Text + "_Data.HWSum, dbo." + lblmonth.Text + "_Data.CLSum, dbo.inspection_st.total , dbo." + lblmonth.Text + "_Data.Exam FROM    dbo.ST_Data INNER JOIN  dbo." + lblmonth.Text + "_Data ON dbo.ST_Data.ID = dbo." + lblmonth.Text + "_Data.ID INNER JOIN dbo.inspection_st ON dbo.ST_Data.ID = dbo.inspection_st.ID where ST_Data.ID like N'" + sid + "%' and dbo.inspection_st.[month]=@as ", sqlconn);
            if (CheckBox112.Checked == true)
                cmd = new SqlCommand("SELECT  dbo.ST_Data.ID, dbo.ST_Data.Name, dbo." + lblmonth.Text + "_Data.HWSum, dbo." + lblmonth.Text + "_Data.CLSum,  dbo." + lblmonth.Text + "_Data.[horizon score] , dbo." + lblmonth.Text + "_Data.Exam FROM    dbo.ST_Data INNER JOIN  dbo." + lblmonth.Text + "_Data ON dbo.ST_Data.ID = dbo." + lblmonth.Text + "_Data.ID  where ST_Data.ID like N'" + sid + "%' ", sqlconn);
            cmd.Parameters.AddWithValue("@as", dpmonthexam.SelectedItem.Text);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                DataRow row = table.NewRow();
                row["ID"] = dr.GetValue(0).ToString();
                row["name"] = dr.GetValue(1).ToString();
                row["hw"] = dr.GetValue(2).ToString();
                row["cl"] = dr.GetValue(3).ToString();
                row["hrscr"] = dr.GetValue(4).ToString();
                row["class"] = dr.GetValue(5).ToString();
                table.Rows.Add(row);
                lblcountgrid.Text = (int.Parse(lblcountgrid.Text) + 1).ToString();
            }
            Close_sql();
            GridView2.Visible = true;
            GridView2.DataSource = table;
            GridView2.DataBind();
            btnsaveexam.Visible = true;
        }
        protected void btnsaveexam_Click(object sender, EventArgs e)
        {
            GridView2.Visible = false;
            lblmonth.Text = mont(dpmonthexam.SelectedItem.Text);
            var StudentData = sql.GetAll_ST_Data();
            for (int i = 0; i < int.Parse(lblcountgrid.Text); i++)
            {
                if (CheckBox111.Checked == true)
                {
                    cmd = new SqlCommand("UPDATE [dbo].[" + lblmonth.Text + "_Data] SET [Exam] = @cll ,[horizon score] = @sc  WHERE ID=@idd", sqlconn);
                    cmd.Parameters.AddWithValue("@cll", double.Parse(((TextBox)GridView2.Rows[i].FindControl("txtres0")).Text));
                    cmd.Parameters.AddWithValue("@sc", double.Parse(GridView2.Rows[i].Cells[4].Text));
                    cmd.Parameters.AddWithValue("@idd", GridView2.Rows[i].Cells[0].Text);
                    Open_sql();
                    cmd.ExecuteNonQuery();
                    Close_sql();
                }
                if (CheckBox112.Checked == true)
                {
                    var student = StudentData.FirstOrDefault(p => p.ID == GridView2.Rows[i].Cells[0].Text);
                    cmd = new SqlCommand("UPDATE [dbo].[" + lblmonth.Text + "_Data] SET [Exam] = @cll WHERE ID=@idd", sqlconn);
                    cmd.Parameters.AddWithValue("@cll", double.Parse(((TextBox)GridView2.Rows[i].FindControl("txtres0")).Text));
                    cmd.Parameters.AddWithValue("@idd", GridView2.Rows[i].Cells[0].Text);
                    Open_sql();
                    cmd.ExecuteNonQuery();
                    Close_sql();
                    cmd = new SqlCommand("update clasify set exam =@cll where name like N'%" + GridView2.Rows[i].Cells[1].Text + "%'", sqlconn);
                    cmd.Parameters.AddWithValue("@cll", double.Parse(((TextBox)GridView2.Rows[i].FindControl("txtres0")).Text));
                    Open_sql();
                    cmd.ExecuteNonQuery();
                    Close_sql();
                    sql.Update_ST_Data(new ST_Data()
                    {
                        ID = GridView2.Rows[i].Cells[0].Text,
                        start_periodic_exam = student.end_periodic_exam,
                        end_periodic_exam = double.Parse(((TextBox)GridView2.Rows[i].FindControl("txtres0")).Text)
                    });
                }
            }

            for (int i = 0; i < int.Parse(lblcountgrid.Text); i++)
            {
                cmd = new SqlCommand("UPDATE [dbo].[" + lblmonth.Text + "_Data] set TotalSum=HWSum+CLSum+Exam+[horizon score] WHERE ID=@idd", sqlconn);
                cmd.Parameters.AddWithValue("@idd", GridView2.Rows[i].Cells[0].Text);
                Open_sql();
                cmd.ExecuteNonQuery();
                Close_sql();
                if (CheckBox112.Checked == true)
                {
                    cmd = new SqlCommand("update clasify set total =eval+exam where name like N'%" + GridView2.Rows[i].Cells[1].Text + "%'", sqlconn);
                    Open_sql();
                    cmd.ExecuteNonQuery();
                    Close_sql();
                }
            }
            btnsaveexam.Visible = false;
            /////////////////////////////////////////////////////

            lblmonth.Text = mont(dpmonthexam.SelectedItem.Text);
            string sid = dpexam.SelectedItem.Text;
            DataTable table = new DataTable();
            table.Columns.Add("ID");
            table.Columns.Add("name");
            table.Columns.Add("hw");
            table.Columns.Add("cl");
            table.Columns.Add("Score");
            table.Columns.Add("class");
            table.Columns.Add("totalclass");
            lblcountgrid.Text = "0";
            Open_sql();
            if (CheckBox111.Checked == true)
                cmd = new SqlCommand("SELECT  dbo.ST_Data.ID, dbo.ST_Data.Name, dbo." + lblmonth.Text + "_Data.HWSum, dbo." + lblmonth.Text + "_Data.CLSum, dbo.inspection_st.total , dbo." + lblmonth.Text + "_Data.Exam , dbo." + lblmonth.Text + "_Data.TotalSum FROM    dbo.ST_Data INNER JOIN  dbo." + lblmonth.Text + "_Data ON dbo.ST_Data.ID = dbo." + lblmonth.Text + "_Data.ID INNER JOIN dbo.inspection_st ON dbo.ST_Data.ID = dbo.inspection_st.ID where ST_Data.ID like N'" + sid + "%' and dbo.inspection_st.[month]=@as ", sqlconn);
            if (CheckBox112.Checked == true)
                cmd = new SqlCommand("SELECT  dbo.ST_Data.ID, dbo.ST_Data.Name, dbo." + lblmonth.Text + "_Data.HWSum, dbo." + lblmonth.Text + "_Data.CLSum, dbo." + lblmonth.Text + "_Data.[horizon score] , dbo." + lblmonth.Text + "_Data.Exam , dbo." + lblmonth.Text + "_Data.TotalSum FROM    dbo.ST_Data INNER JOIN  dbo." + lblmonth.Text + "_Data ON dbo.ST_Data.ID = dbo." + lblmonth.Text + "_Data.ID  where ST_Data.ID like N'" + sid + "%'", sqlconn);
            cmd.Parameters.AddWithValue("@as", dpmonthexam.SelectedItem.Text);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                DataRow row = table.NewRow();
                row["ID"] = dr.GetValue(0).ToString();
                row["name"] = dr.GetValue(1).ToString();
                row["hw"] = dr.GetValue(2).ToString();
                row["cl"] = dr.GetValue(3).ToString();
                row["Score"] = dr.GetValue(4).ToString();
                row["class"] = dr.GetValue(5).ToString();
                row["totalclass"] = dr.GetValue(6).ToString();
                table.Rows.Add(row);
                lblcountgrid.Text = (int.Parse(lblcountgrid.Text) + 1).ToString();
            }
            Close_sql();
            GridView4.DataSource = table;
            GridView4.DataBind();
            btnadd.Visible = false;
            GridView4.Visible = true;
        }
        #endregion
        #region group Notes
        protected void btnrepshow_Click(object sender, EventArgs e)
        {
            if (Drepshow.SelectedItem.ToString() == "Select group") { }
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
                // guidecheak--;
                //adminycheak--;
                if (guidecheak == 0 && adminycheak == 0)
                {
                    guidecheak = 10;
                    adminycheak = 10;
                    monthy = getmonth(-1);
                }
                if (adminycheak >= guidecheak)
                    lblQNn.Text = (adminycheak - 1).ToString();
                else
                    lblQNn.Text = (guidecheak - 1).ToString();
                //////////////////////
                char[] idgroup = Split(Drepshow.SelectedItem.ToString());
                string goupname = idgroup[0].ToString() + idgroup[1].ToString() + idgroup[2].ToString();
                string classnum = idgroup[3].ToString();
                DataTable table = new DataTable();
                table.Columns.Add("ID", typeof(string));
                table.Columns.Add("name", typeof(string));
                table.Columns.Add("hwscore", typeof(string));
                table.Columns.Add("clscore", typeof(string));
                table.Columns.Add("hwn", typeof(string));
                table.Columns.Add("cln", typeof(string));
                Open_sql();
                cmd = new SqlCommand("SELECT dbo.ST_Data.Name, dbo." + monthy + "_Data.ID, dbo." + monthy + "_Data.HW" + lblQNn.Text + ", dbo." + monthy + "_Data.CL" + lblQNn.Text + " ,dbo." + monthy + "_Data.NH" + lblQNn.Text + ", dbo." + monthy + "_Data.NHH" + lblQNn.Text + " FROM dbo." + monthy + "_Data INNER JOIN dbo.ST_Data ON dbo." + monthy + "_Data.ID = dbo.ST_Data.ID WHERE  (dbo.ST_Data.Class = N'" + classnum + "') AND (dbo." + monthy + "_Data.ID LIKE N'" + goupname + "%')", sqlconn);
                dr = cmd.ExecuteReader();
                {
                    while (dr.Read())
                    {
                        DataRow row = table.NewRow();
                        row["ID"] = dr.GetValue(1).ToString();
                        row["name"] = dr.GetValue(0).ToString();
                        row["hwscore"] = dr.GetValue(2).ToString();
                        row["clscore"] = dr.GetValue(3).ToString();
                        row["hwn"] = dr.GetValue(4).ToString();
                        row["cln"] = dr.GetValue(5).ToString();
                        table.Rows.Add(row);
                    }
                }
                Close_sql();
                GridViewnt.DataSource = table;
                GridViewnt.DataBind();
                GridViewnt.Visible = true;
            }
        }
        #endregion
        #region Student history
        protected void Button15_Click(object sender, EventArgs e)
        {
            TextBox14.Text = "";
            string stid = "";
            string stname = DropDownList6.SelectedItem.Text;
            string mont = DropDownList4.SelectedItem.Text;
            Open_sql();
            cmd = new SqlCommand("select [ID] from [ST_data] where [name] like N'" + stname + "'", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                stid = dr.GetValue(0).ToString();
            }
            Close_sql();
            DataTable table = new DataTable();
            table.Columns.Add("num");
            table.Columns.Add("hw");
            table.Columns.Add("cl");
            table.Columns.Add("ng");
            table.Columns.Add("na");

            for (int i = 1; i < 11; i++)
            {
                Open_sql();
                cmd = new SqlCommand("select [HW" + i + "],[CL" + i + "],[NH" + i + "],[NHH" + i + "],[HWSum] ,[CLSum],[horizon score],[Exam] ,[notes] from " + mont + "_Data where id='" + stid + "'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DataRow row = table.NewRow();
                    row["hw"] = dr.GetValue(0).ToString();
                    row["cl"] = dr.GetValue(1).ToString();
                    row["ng"] = dr.GetValue(2).ToString();
                    row["na"] = dr.GetValue(3).ToString();
                    row["num"] = i;
                    table.Rows.Add(row);
                    Label26.Text = dr.GetValue(4).ToString();
                    Label28.Text = dr.GetValue(5).ToString();
                    Label30.Text = dr.GetValue(6).ToString();
                    Label32.Text = dr.GetValue(7).ToString();
                    TextBox14.Text = dr.GetValue(8).ToString();

                }
                Close_sql();
                GridView5.DataSource = table;
                GridView5.DataBind();
                GridView5.Visible = true;
                avg.Visible = true;
                nte.Visible = true;

            }
        }
        protected void DropDownList4_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList5.Items.Clear();
            DropDownList5.Items.Add("Select group");
            Open_sql();
            cmd = new SqlCommand("select distinct [GroupName] from [Groups_table_dates]", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                DropDownList5.Items.Add(dr.GetValue(0).ToString());
            }
            Close_sql();
        }
        protected void DropDownList5_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CheckBox113.Checked)
            {
                string group = DropDownList5.Text[0].ToString() + DropDownList5.Text[1].ToString() + DropDownList5.Text[2].ToString();
                string clasS = DropDownList5.Text[3].ToString();
                var students = sql.GetAll_ST_Data().Where(p => p.ID.Contains(group) && p.Class == clasS);
                DataTable table = new DataTable();
                table.Columns.Add("ID");
                table.Columns.Add("name");
                table.Columns.Add("gnote");
                table.Columns.Add("Note");
                foreach (var item in students)
                {
                    DataRow row = table.NewRow();
                    row["ID"] = item.ID;
                    row["name"] = item.Name;
                    row["gnote"] = item.end_guid_note;
                    row["Note"] = "";
                    table.Rows.Add(row);
                }
                GridView24.DataSource = table;
                GridView24.DataBind();
                GridView24.Visible = true;
                TBAdminNote.Visible = true;
            }
            else
            {
                avg.Visible = false;
                nte.Visible = false;
                GridView5.Visible = false;
                Button15.Visible = false;
                DropDownList6.Items.Clear();
                DropDownList6.Items.Add("Select student");
                string gid = DropDownList5.SelectedItem.Text;
                string[] sid = Split_s(gid);
                string frd = sid[3];
                string id = sid[0] + sid[1] + sid[2];
                if (frd == "A")
                {
                    for (int i = 01; i < 10; i++)
                    {
                        string sd = id + "0" + Convert.ToString(i);
                        Open_sql();
                        cmd = new SqlCommand("select [name] from [ST_data] where [id] ='" + sd + "'", sqlconn);
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            DropDownList6.Items.Add(dr.GetValue(0).ToString());
                        }
                        Close_sql();
                    }
                    for (int i = 10; i < 21; i++)
                    {
                        string sd = id + Convert.ToString(i);
                        Open_sql();
                        cmd = new SqlCommand("select [name] from [ST_data] where [id] ='" + sd + "'", sqlconn);
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            DropDownList6.Items.Add(dr.GetValue(0).ToString());
                        }
                        Close_sql();
                    }

                }
                else if (frd == "B")
                {
                    for (int i = 21; i < 61; i++)
                    {
                        string sd = id + Convert.ToString(i);
                        Open_sql();
                        cmd = new SqlCommand("select [name] from [ST_data] where [id] ='" + sd + "'", sqlconn);
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            DropDownList6.Items.Add(dr.GetValue(0).ToString());
                        }
                        Close_sql();
                    }
                }
                else if (frd == "C")
                {
                    for (int i = 61; i < 100; i++)
                    {
                        string sd = id + Convert.ToString(i);
                        Open_sql();
                        cmd = new SqlCommand("select [name] from [ST_data] where [id] ='" + sd + "'", sqlconn);
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            DropDownList6.Items.Add(dr.GetValue(0).ToString());
                        }
                        Close_sql();
                    }
                }
            }
        }
        protected void DropDownList6_SelectedIndexChanged(object sender, EventArgs e)
        {
            Button15.Visible = true;
        }
        protected void Button16_Click(object sender, EventArgs e)
        {
            string stid = "";
            string stname = DropDownList6.SelectedItem.Text;
            string mont = DropDownList4.SelectedItem.Text;
            Open_sql();
            cmd = new SqlCommand("select [ID] from [ST_data] where [name] like N'" + stname + "'", sqlconn);
            cmd.Parameters.AddWithValue("", stname);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                stid = dr.GetValue(0).ToString();
            }
            Close_sql();
            Open_sql();
            cmd = new SqlCommand("update " + mont + "_data set [notes] = N'" + TextBox14.Text + "' where id ='" + stid + "'", sqlconn);
            cmd.ExecuteNonQuery();
            Close_sql();
            avg.Visible = false;
            GridView5.Visible = false;
            nte.Visible = false;
            Button15.Visible = false;
        }
        #endregion
        #region add new student
        private void Add_student(string id, string name, string grade, string level, string Class, string type, string phone,
        string phoneP, string date, int? num, string group, string password)
        {
            Open_sql();
            cmd = new SqlCommand("Adding_student", sqlconn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@grade", grade);
            cmd.Parameters.AddWithValue("@level", level);
            cmd.Parameters.AddWithValue("@class", Class);
            cmd.Parameters.AddWithValue("@phone", phone);
            cmd.Parameters.AddWithValue("@type", type);
            cmd.Parameters.AddWithValue("@phoneP", phoneP);
            if (date != null)
                cmd.Parameters.AddWithValue("@date", date);
            else
                cmd.Parameters.AddWithValue("@date", "N");
            if (num != null)
                cmd.Parameters.AddWithValue("@num", num);
            else
                cmd.Parameters.AddWithValue("@num", 0);
            if (password != null)
                cmd.Parameters.AddWithValue("@pass", password);
            else
                cmd.Parameters.AddWithValue("@pass", "N");
            if (group != null)
                cmd.Parameters.AddWithValue("@group", group);
            else
                cmd.Parameters.AddWithValue("@group", "N");
            cmd.ExecuteNonQuery();
            Close_sql();
        }
        protected void RadioButton3_CheckedChanged(object sender, EventArgs e)
        {
            DropDownList2.Items.Clear();
            DropDownList2.Items.Add("");
            DropDownList2.Items.Add("6Th");
            DropDownList2.Items.Add("7Th");
            DropDownList2.Items.Add("8Th");
            DropDownList2.Items.Add("9Th");
            DropDownList2.Items.Add("10Th");
        }
        protected void RadioButton2_CheckedChanged(object sender, EventArgs e)
        {
            DropDownList2.Items.Clear();
            DropDownList2.Items.Add("");
            DropDownList2.Items.Add("3rd");
            DropDownList2.Items.Add("4Th");
            DropDownList2.Items.Add("5Th");
        }
        protected void RadioButton1_CheckedChanged(object sender, EventArgs e)
        {
            DropDownList2.Items.Clear();
            DropDownList2.Items.Add("");
            DropDownList2.Items.Add("Ready");
            DropDownList2.Items.Add("1st");
            DropDownList2.Items.Add("2nd");
        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            string id = "", name = "", stpho = "", ppho = "", level = "",type="", grade = "", Class = "", gradet = "", typet = "";
            name = TextBox8.Text;
            if (TextBox10.Text.Length != 11)
                Label16.Text = "بالرجاء ادخال رقم هاتف صحيح";
            else
            {
                stpho = TextBox10.Text;
                if (TextBox9.Text.Length != 11)
                    Label16.Text = "بالرجاء ادخال رقم هاتف صحيح";
                else
                {
                    ppho = TextBox9.Text;
                    if (DropDownList2.SelectedItem == null)
                        Label16.Text = "بالرجاء ادخال المستوي";
                    else
                    {
                        string x = DropDownList2.SelectedItem.ToString();
                        switch (x)
                        {
                            case "Ready":
                                level = "3";
                                break;
                            case "1st":
                                level = "2";
                                break;
                            case "2nd":
                                level = "1";
                                break;
                            case "3rd":
                                level = "3";
                                break;
                            case "4Th":
                                level = "2";
                                break;
                            case "5Th":
                                level = "1";
                                break;
                            case "6Th":
                                level = "6";
                                break;
                            case "7Th":
                                level = "5";
                                break;
                            case "8Th":
                                level = "4";
                                break;
                            case "9Th":
                                level = "3";
                                break;
                            case "10Th":
                                level = "2";
                                break;
                            default:
                                level = "null";
                                break;
                        }
                        if (level == "null")
                        { }
                        else
                        {

                            if (RadioButton1.Checked == true || RadioButton2.Checked == true || RadioButton3.Checked == true)
                            {

                                if (RadioButton1.Checked == true)
                                { grade = "ثانوي"; gradee.Text = "h"; gradet = RadioButton1.Text; }
                                else if (RadioButton2.Checked == true)
                                { grade = "اعدادي"; gradee.Text = "g"; gradet = RadioButton2.Text; }
                                else if (RadioButton3.Checked == true)
                                { grade = "ابتدائي"; gradee.Text = "f"; gradet = RadioButton3.Text; }
                                if (RadioButton4.Checked == true || RadioButton5.Checked == true || RadioButton6.Checked == true)
                                {
                                    if (RadioButton4.Checked == true)
                                        Class = RadioButton4.Text;
                                    else if (RadioButton5.Checked == true)
                                        Class = RadioButton5.Text;
                                    else if (RadioButton6.Checked == true)
                                        Class = RadioButton6.Text;
                                    int vl;
                                    string num;
                                    if (Class == "A")
                                        vl = 1;
                                    else if (Class == "B")
                                        vl = 21;
                                    else
                                        vl = 61;

                                    if (RadioButton7.Checked == true || RadioButton8.Checked == true)
                                    {
                                        if (RadioButton7.Checked == true)
                                        { type = "لغات"; typee.Text = "e"; typet = RadioButton7.Text; }
                                        else if (RadioButton8.Checked == true)
                                        { type = "عربي"; typee.Text = "a"; typet = RadioButton8.Text; }
                                    ///////////////////////////////////////////////
                                    h:
                                        string cheak = "", cheakl = "", cheakp1 = "", cheakp2 = "";
                                        if (vl < 10)
                                            num = "0" + vl;
                                        else
                                            num = vl.ToString();
                                        id = level + gradee.Text + typee.Text + num;
                                        vl++;
                                        Open_sql();
                                        cmd = new SqlCommand("SELECT [ID],[Leval],[ST_Phone],[parent_Phone] FROM [dbo].[ST_Data] WHERE ID=@st", sqlconn);
                                        cmd.Parameters.AddWithValue("@st", id);
                                        dr = cmd.ExecuteReader();
                                        while (dr.Read())
                                        {
                                            cheak = dr.GetValue(0).ToString();
                                            cheakl = dr.GetValue(1).ToString();
                                            cheakp1 = dr.GetValue(2).ToString();
                                            cheakp2 = dr.GetValue(3).ToString();
                                        }
                                        Close_sql();
                                        if (cheakl == DropDownList2.SelectedItem.ToString() && cheakp1 == TextBox10.Text && cheakp2 == TextBox9.Text)
                                        {
                                            Label16.Text = "الطالب موجود";
                                        }
                                        else
                                        {
                                            if (cheak != "")
                                            {
                                                goto h;
                                            }
                                            else
                                            {
                                                if (Class == "A" && vl > 20)
                                                    Label16.Text = "لقد اكتملت المجموعه";
                                                else if (Class == "B" && vl > 60)
                                                    Label16.Text = "لقد اكتملت المجموعه";
                                                else if (Class == "C" && vl > 100)
                                                    Label16.Text = "لقد اكتملت المجموعه";
                                                else
                                                {
                                                    Label16.Text = "ID is : ' " + id + " '";
                                                    lblnewstudentid.Text = id;
                                                    lblnewstudenttype.Text = typet;
                                                    lblnewstudentgride.Text = grade;
                                                    lblnewstudentclass.Text = Class;
                                                    Button2.Visible = true;
                                                    Button4.Visible = true;
                                                    Button1.Visible = false;
                                                }
                                            }
                                        }
                                    }
                                    else
                                        Label16.Text = "بالرجاء ادخال النوع";
                                }
                                else
                                    Label16.Text = "بالرجاء ادخال الفصل";
                            }
                            else
                                Label16.Text = "بالرجاء ادخال المرحله";
                        }
                    }
                }
            }
        }
        protected void Button2_Click(object sender, EventArgs e)
        {
            string dayy = dateday();
            string monthyn = datemon();
            string yeary = dateyear();
            string datenow = dayy + "/" + monthyn + "/" + yeary;
            string startprog = "";
            Open_sql();
            cmd = new SqlCommand("SELECT [comand_value] FROM [dbo].[Setting] where [comand_name]='start_date'", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                startprog = dr.GetValue(0).ToString();
            }
            Close_sql();
            if (DateTime.Compare(DateTime.Parse(datenow, new CultureInfo("en-GB")), DateTime.Parse(startprog, new CultureInfo("en-GB"))) >= 0)
            {
                Add_student(lblnewstudentid.Text, TextBox8.Text, lblnewstudentgride.Text, DropDownList2.SelectedItem.ToString(),
                    lblnewstudentclass.Text, lblnewstudenttype.Text, TextBox10.Text, TextBox9.Text, datenow,
                    MonthyY(int.Parse(datemon())), null, null);
                if (DateTime.Compare(DateTime.Parse(datenow, new CultureInfo("en-GB")), DateTime.Parse("8/" + monthyn + "/" + yeary, new CultureInfo("en-GB"))) >= 0)
                {
                    string subdateday = DateTime.Parse(DateTime.Parse(datenow, new CultureInfo("en-GB")).AddDays(1).ToShortDateString()).Subtract(DateTime.Parse("1/" + monthyn + "/" + yeary, new CultureInfo("en-GB"))).Days.ToString();
                    Open_sql();
                    cmd = new SqlCommand("UPDATE [dbo].[" + monthy(int.Parse(monthyn)) + "_Data] SET [dayleft] = @dy WHERE ID=@st", sqlconn);
                    cmd.Parameters.AddWithValue("@st", lblnewstudentid.Text);
                    cmd.Parameters.AddWithValue("@dy", 30 - int.Parse(subdateday));
                    Open_sql();
                    if (cmd.ExecuteNonQuery() > 0)
                    {
                        Label16.Text = "لقد تم الاضافه";
                    }
                    Close_sql();
                    TextBox8.Text = "";
                    TextBox10.Text = "";
                    TextBox9.Text = "";
                }
            }
            else
            {
                Add_student(lblnewstudentid.Text, TextBox8.Text, lblnewstudentgride.Text, DropDownList2.SelectedItem.ToString(),
                    lblnewstudentclass.Text, lblnewstudenttype.Text, TextBox10.Text, TextBox9.Text, startprog,
                    MonthyY(int.Parse(datemon())), null, null);
                Label16.Text = "لقد تم الاضافه";
                TextBox8.Text = "";
                TextBox10.Text = "";
                TextBox9.Text = "";

            }
            TextBox8.Text = "";
            TextBox10.Text = "";
            TextBox9.Text = "";
            Button2.Visible = false;
            Button4.Visible = false;
            Button1.Visible = true;
        }
        protected void Button4_Click(object sender, EventArgs e)
        {
            Label16.Text = "لقد تم الغاء التسجيل";
            TextBox8.Text = "";
            TextBox9.Text = "";
            TextBox10.Text = "";
            Button2.Visible = false;
            Button4.Visible = false;
            Button1.Visible = true;
        }
        #endregion
        #region student data confirm
        private void loadaddstudent()
        {
            DataTable table = new DataTable();
            table.Columns.Add("num");
            table.Columns.Add("id");
            table.Columns.Add("nm");
            table.Columns.Add("gr");
            table.Columns.Add("lvl");
            table.Columns.Add("cl");
            table.Columns.Add("sp");
            table.Columns.Add("pp");
            table.Columns.Add("ty");
            table.Columns.Add("ps");
            ////////////////////////////////////////////////
            Open_sql();
            int i = 1;
            cmd = new SqlCommand("SELECT [ID],[Name],[Grade],[Leval],[Class],[ST_Phone],[Type],[parent_Phone],[pass] FROM [dbo].[pre_st_register]", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                DataRow row = table.NewRow();
                row["num"] = i.ToString();
                row["id"] = dr.GetValue(0).ToString();
                row["nm"] = dr.GetValue(1).ToString();
                row["gr"] = dr.GetValue(2).ToString();
                row["lvl"] = dr.GetValue(3).ToString();
                row["cl"] = dr.GetValue(4).ToString();
                row["sp"] = dr.GetValue(5).ToString();
                row["ty"] = dr.GetValue(6).ToString();
                row["pp"] = dr.GetValue(7).ToString();
                row["ps"] = dr.GetValue(8).ToString();
                table.Rows.Add(row);
                i++;
            }
            Close_sql();
            gridaddstudent.DataSource = table;
            gridaddstudent.DataBind();
        }
        protected void gridaddstudent_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "add")
            {
                ////////////////////////
                int indx = int.Parse(e.CommandArgument.ToString());
                string date = sql.GetDate(), z = "", x = "", c = "";
                int month = sql.GetMonth();
                int year = sql.GetYear();
                string org = "08/" + month + "/" + year;
                int? subdateday = null;
                if (DateTime.Compare(DateTime.Parse(org, new CultureInfo("en-GB")), DateTime.Parse(date, new CultureInfo("en-GB"))) >= 0)
                    subdateday = DateTime.Parse(date, new CultureInfo("en-GB")).Subtract(DateTime.Parse("1/" + month + "/" + year, new CultureInfo("en-GB"))).Days;
                var StartDate = sql.GetAll_Setting().FirstOrDefault(p => p.comand_name == "start_date").comand_value;
                if (DateTime.Compare(DateTime.Parse(StartDate, new CultureInfo("en-GB")), DateTime.Parse(date, new CultureInfo("en-GB"))) >= 0)
                    date = StartDate;
                string[] q = Split_s(gridaddstudent.Rows[indx - 1].Cells[1].Text);
                string w = q[0] + q[1] + q[2];
                string[] r = Split_s(gridaddstudent.Rows[indx - 1].Cells[2].Text);
                string mn = r[0] + r[1] + r[2] + r[3];

                if (sql.Stored_Procedure_add_student(new Add_Student()
                {
                    ID = gridaddstudent.Rows[indx - 1].Cells[1].Text,
                    Name = gridaddstudent.Rows[indx - 1].Cells[2].Text,
                    Grade = gridaddstudent.Rows[indx - 1].Cells[3].Text,
                    Leval = gridaddstudent.Rows[indx - 1].Cells[4].Text,
                    Class = gridaddstudent.Rows[indx - 1].Cells[5].Text,
                    Type = gridaddstudent.Rows[indx - 1].Cells[8].Text,
                    parent_Phone = gridaddstudent.Rows[indx - 1].Cells[7].Text,
                    ST_Phone = gridaddstudent.Rows[indx - 1].Cells[6].Text,
                    password = gridaddstudent.Rows[indx - 1].Cells[9].Text,
                    Date = date,
                    group = w + gridaddstudent.Rows[indx - 1].Cells[5].Text,
                    num = MonthyY(month),
                    dayleft = subdateday
                }) > 0) goto h;
            h:
                {
                    var ttst = sql.GetAll_wstdataa().Where(p => p.pphone == gridaddstudent.Rows[indx - 1].Cells[7].Text && p.sphone == gridaddstudent.Rows[indx - 1].Cells[6].Text && p.level == gridaddstudent.Rows[indx - 1].Cells[4].Text).Select(p => new { qw = p.periodic_exam, wq = p.guid_note, er = p.admin_note }).ToList();
                    foreach (var ass in ttst)
                    {
                        z = Convert.ToString( ass.qw);
                        x = ass.wq;
                        c = ass.er;
                    }
                }
                if (sql.Update_ST_Data(new ST_Data()
                {
                    ID = gridaddstudent.Rows[indx - 1].Cells[1].Text,
                    start_admin_note = c,
                    start_guid_note = x,
                    start_periodic_exam = double.Parse(z)
                }) <= 0) goto u;
            u: if (sql.Update_st_report(new st_report()
            {
                id = gridaddstudent.Rows[indx - 1].Cells[1].Text,
                reff = double.Parse(z),
                factorh = (100 - double.Parse(z)) / 2
            }) <= 0) goto k;
            k:
                {
                    sql.Delete_pre_st_register(new pre_st_register()
                    {
                        ID = gridaddstudent.Rows[indx - 1].Cells[1].Text
                    });
                }
                loadaddstudent();

                //////////////////////
            }
            if (e.CommandName == "del")
            {
                int indx = int.Parse(e.CommandArgument.ToString());
                Open_sql();
                cmd = new SqlCommand("DELETE FROM [dbo].[pre_st_register] WHERE [ID]=@id", sqlconn);
                cmd.Parameters.AddWithValue("@id", gridaddstudent.Rows[indx - 1].Cells[1].Text);
                cmd.ExecuteNonQuery();
                Close_sql();
                loadaddstudent();
            }
        }
        #endregion
        #region Bookimg student confirm
        SQLSheet sql = new SQLSheet();
        protected void DropDownList20_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (DropDownList20.SelectedItem.Text == "Select stage")
            {
                GridView23.Visible = false;
                DropDownList21.Visible = false;
                DropDownList22.Visible = false;
                DropDownList23.Visible = false;
            }
            else
            {
                GridView23.Visible = false;
                DropDownList21.Visible = false;
                DropDownList22.Visible = false;
                DropDownList23.Items.Clear();
                DropDownList23.Items.Add("Select grade");
                if (DropDownList20.SelectedItem.Text == "ابتدائي")
                {
                    DropDownList23.Items.Add("10Th");
                    DropDownList23.Items.Add("10Th");
                    DropDownList23.Items.Add("9Th");
                    DropDownList23.Items.Add("8Th");
                    DropDownList23.Items.Add("7Th");
                    DropDownList23.Items.Add("6Th");
                }
                if (DropDownList20.SelectedItem.Text == "اعدادي")
                {
                    DropDownList23.Items.Add("5Th");
                    DropDownList23.Items.Add("4Th");
                    DropDownList23.Items.Add("3rd");
                }
                if (DropDownList20.SelectedItem.Text == "ثانوي")
                {
                    DropDownList23.Items.Add("2nd");
                    DropDownList23.Items.Add("1st");
                    DropDownList23.Items.Add("Ready");
                }
                DropDownList23.Visible = true;
            }
        }
        protected void DropDownList23_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (DropDownList23.SelectedItem.Text == "Select Grade")
            {
                GridView23.Visible = false;
                DropDownList21.Visible = false;
                DropDownList22.Visible = false;
            }
            else
            {
                GridView23.Visible = false;
                DropDownList21.Visible = true;
                DropDownList22.Visible = false;
            }
        }
        protected void DropDownList21_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (DropDownList23.SelectedItem.Text == "Select type")
            {
                GridView23.Visible = false;
                DropDownList22.Visible = false;
            }
            else
            {
                GridView23.Visible = false;
                DropDownList22.Visible = true;
            }
        }
        protected void DropDownList22_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (DropDownList23.SelectedItem.Text == "Select class")
            {
                GridView23.Visible = false;
            }
            else
            {
                loadadstudents();
                GridView23.Visible = true;
            }
        }
        private void loadadstudents()
        {
            DataTable table = new DataTable();
            table.Columns.Add("num");
            table.Columns.Add("id");
            table.Columns.Add("nm");
            table.Columns.Add("gr");
            table.Columns.Add("lvl");
            table.Columns.Add("cl");
            table.Columns.Add("sp");
            table.Columns.Add("pp");
            table.Columns.Add("ty");
            table.Columns.Add("ps");

            var wstdataa = sql.GetAll_wstdataa().Where(p => p.level == DropDownList23.SelectedItem.Text
                                                         && p.type == DropDownList21.SelectedItem.Text
                                                         && p.clasS == DropDownList22.SelectedItem.Text
                                                         );
            int i = 1;
            foreach (var item in wstdataa)
            {
                DataRow row = table.NewRow();
                row["num"] = i;
                row["id"] = "";
                row["nm"] = item.name;
                row["gr"] = item.grade;
                row["lvl"] = item.level;
                row["cl"] = item.clasS;
                row["sp"] = item.sphone;
                row["ty"] = item.type;
                row["pp"] = item.pphone;
                row["ps"] = "";
                table.Rows.Add(row);
                i++;
            }
            GridView23.DataSource = table;
            GridView23.DataBind();
            GridView23.Visible = true;
        }
        protected void GridView23_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int indx = int.Parse(e.CommandArgument.ToString());
            string nam = "";
            nam = GridView23.Rows[indx - 1].Cells[2].Text;
            if (e.CommandName == "add")
            {
                string date = sql.GetDate(), x = "", z = "", c = "";
                int month = sql.GetMonth();
                int year = sql.GetYear();
                int? subdateday = null;
                if (Convert.ToDouble(DateTime.Compare(DateTime.Parse(date, new CultureInfo("en-GB")), DateTime.Parse("8/" + month + "/" + year, new CultureInfo("en-GB")))) >= 0)
                    subdateday = DateTime.Parse(date, new CultureInfo("en-GB")).Subtract(DateTime.Parse("1/" + month + "/" + year, new CultureInfo("en-GB"))).Days;
                var StartDate = sql.GetAll_Setting().FirstOrDefault(p => p.comand_name == "start_date").comand_value;
                if (DateTime.Compare(DateTime.Parse(StartDate, new CultureInfo("en-GB")), DateTime.Parse(date, new CultureInfo("en-GB"))) >= 0)
                    date = StartDate;
                var IdGroupResult = sql.GetIdToAddStudent(new Add_Student()
                {
                    Grade = GridView23.Rows[indx - 1].Cells[3].Text,
                    Leval = GridView23.Rows[indx - 1].Cells[4].Text,
                    Class = GridView23.Rows[indx - 1].Cells[5].Text,
                    Type = GridView23.Rows[indx - 1].Cells[8].Text,
                });
                if (sql.Stored_Procedure_add_student(new Add_Student()
                {
                    ID = IdGroupResult[0],
                    Name = GridView23.Rows[indx - 1].Cells[2].Text,
                    Grade = GridView23.Rows[indx - 1].Cells[3].Text,
                    Leval = GridView23.Rows[indx - 1].Cells[4].Text,
                    Class = GridView23.Rows[indx - 1].Cells[5].Text,
                    Type = GridView23.Rows[indx - 1].Cells[8].Text,
                    parent_Phone = GridView23.Rows[indx - 1].Cells[7].Text,
                    ST_Phone = GridView23.Rows[indx - 1].Cells[6].Text,
                    password = null,
                    Date = date,
                    group = IdGroupResult[1],
                    num = MonthyY(month),
                    dayleft = subdateday
                }) > 0)
                {

                    var a = sql.GetAll_wstdataa().Where(p => p.name == (GridView23.Rows[indx - 1].Cells[2].Text) && p.level == GridView23.Rows[indx - 1].Cells[4].Text).Select(p => new { mn = p.periodic_exam, jk = p.guid_note, iop = p.admin_note }).ToList();
                    foreach (var poq in a)
                    {
                        z = Convert.ToString(poq.mn);
                        x = poq.jk;
                        c = poq.iop;
                    }
                }
                if (sql.Update_ST_Data(new ST_Data()
                {
                    ID = IdGroupResult[0],
                    start_admin_note = c,
                    start_guid_note = x,
                    start_periodic_exam = double.Parse(z)
                }) <= 0) goto m;
            m: if (sql.Update_st_report(new st_report()
            {
                id = IdGroupResult[0],
                reff = double.Parse(z),
                factorh = (100 - double.Parse(z)) / 2
            }) <= 0) goto l;
            l: sql.Delete_wstdataa(new wstdataa()
            {
                name = GridView23.Rows[indx - 1].Cells[2].Text
            });
                loadadstudents();
            }

            if (e.CommandName == "del")
            {


                sql.Delete_wstdataa(new wstdataa()
                {
                    name = GridView23.Rows[indx - 1].Cells[2].Text
                });
                loadadstudents();
            }
        }
        #endregion
        #region Edit student data
        protected void btneditsave_Click(object sender, EventArgs e)
        {
            Open_sql();
            cmd = new SqlCommand("UPDATE [dbo].[ST_Data] SET [Name] = @na,[ST_Phone] =@sp ,[parent_Phone] = @pp where ID=@id", sqlconn);
            cmd.Parameters.AddWithValue("@id", txteditid.Text);
            cmd.Parameters.AddWithValue("@na", txteditname.Text);
            cmd.Parameters.AddWithValue("@pp", txteditpp.Text);
            cmd.Parameters.AddWithValue("@sp", txteditsp.Text);
            cmd.ExecuteNonQuery();
            Close_sql();
            txteditid.Text = "";
            txteditpp.Text = "";
            txteditsp.Text = "";
            txteditname.Text = "";
        }
        protected void btnshowedit_Click(object sender, EventArgs e)
        {
            if (txteditid.Text.Length == 5)
            {
                Open_sql();
                cmd = new SqlCommand("SELECT [Name],[ST_Phone],[parent_Phone] FROM [dbo].[ST_Data] where [ID]=@id", sqlconn);
                cmd.Parameters.AddWithValue("@id", txteditid.Text);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    txteditname.Text = dr.GetValue(0).ToString();
                    txteditpp.Text = dr.GetValue(2).ToString();
                    txteditsp.Text = dr.GetValue(1).ToString();
                }
                Close_sql();
            }
            else
            {
                txteditpp.Text = "";
                txteditsp.Text = "";
                txteditname.Text = "";
            }
        }
        #endregion
        #region delete student
        protected void TextBox12_TextChanged(object sender, EventArgs e)
        {
            Label20.Text = "";
            string dayy = dateday();
            string monthyn = datemon();
            string yeary = dateyear();
            string datenow = dayy + "/" + monthyn + "/" + yeary;
            string cheak = "null";
            TextBox13.Text = "";
            Open_sql();
            cmd = new SqlCommand("SELECT [Name] FROM [dbo].[ST_Data] WHERE ID=@st", sqlconn);
            cmd.Parameters.AddWithValue("@st", TextBox12.Text);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                TextBox13.Text = dr.GetValue(0).ToString();
                cheak = dr.GetValue(0).ToString();
            }
            Close_sql();
            string monyy = "";
            Open_sql();
            cmd = new SqlCommand("SELECT [mony] FROM [dbo].[" + monthy(int.Parse(monthyn)) + "_Data] WHERE ID=@st", sqlconn);
            cmd.Parameters.AddWithValue("@st", TextBox12.Text);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                monyy = dr.GetValue(0).ToString();
            }
            Close_sql();
            if (monyy == "Y")
            {
                Label20.Text = "لا يمكن حذف الطالب هذا الشهر";
            }
            if (cheak != "null" && TextBox12.Text.Length == 5)
            {
                Button7.Enabled = true;
            }
            else if (cheak == "null" && TextBox12.Text.Length == 5)
            {
                TextBox13.Text = "";
                Button7.Enabled = false;
                Label20.Text = "لا يمكن حذف الطالب هذا الشهر";
            }
            else
            {
                TextBox13.Text = "";
                Button7.Enabled = false;
            }
        }
        protected void Button7_Click(object sender, EventArgs e)
        {
            try
            {
                if (int.Parse(TextBox11.Text) <= 0)
                    Label20.Text = "يرجي ادخال عدد الاشهر";
                else
                {
                    Button5.Visible = true;
                    Button6.Visible = true;
                    Button7.Visible = false;
                }
            }
            catch
            {
                Label20.Text = "يرجي ادخال عدد الاشهر";
            }
        }
        protected void Button5_Click(object sender, EventArgs e)
        {
            Button5.Visible = false;
            Button6.Visible = false;
            Button7.Visible = true;
            TextBox11.Text = "0";
            TextBox12.Text = "";
            TextBox13.Text = "";
            Label20.Text = "";
            CheckBox5.Checked = false;
        }
        protected void Button6_Click(object sender, EventArgs e)
        {
            if (CheckBox5.Checked == false)
            {

                Open_sql();
                cmd = new SqlCommand("Deleting_student", sqlconn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", TextBox12.Text);
                cmd.Parameters.AddWithValue("@mn", int.Parse(TextBox11.Text));
                cmd.Parameters.AddWithValue("@note", TextBox18.Text);
                cmd.ExecuteNonQuery();
                Label20.Text = "لقد تم الحذف";
                Close_sql();
                Button5.Visible = false;
                Button6.Visible = false;
                Button7.Visible = true;
                TextBox11.Text = "0";
                TextBox12.Text = "";
                TextBox13.Text = "";
                Label20.Text = "";
                CheckBox5.Checked = false;
                TextBox18.Text = "";
            }
            else
            {
                Open_sql();
                cmd = new SqlCommand("Deleting_student_all", sqlconn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", TextBox12.Text);
                cmd.ExecuteNonQuery();
                Label20.Text = "لقد تم الحذف";
                Close_sql();
                Button5.Visible = false;
                Button6.Visible = false;
                Button7.Visible = true;
                TextBox11.Text = "0";
                TextBox12.Text = "";
                TextBox13.Text = "";
                Label20.Text = "";

                CheckBox5.Checked = false;

            }
        }
        protected void CheckBox104_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox104.Checked == true)
            {
                Button5.Visible = false;
                Button6.Visible = false;
                Button7.Visible = false;
                DataTable table = new DataTable();
                table.Columns.Add("id");
                table.Columns.Add("nm");
                table.Columns.Add("lvl");
                cmd = new SqlCommand("select [ID],[Name] , [Note]  from Deleted_IDs ", sqlconn);
                Open_sql();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DataRow row = table.NewRow();
                    row["id"] = dr.GetValue(0).ToString();
                    row["nm"] = dr.GetValue(1).ToString();
                    row["lvl"] = dr.GetValue(2).ToString();
                    table.Rows.Add(row);
                }
                Close_sql();
                GridView14.DataSource = table;
                GridView14.DataBind();
                GridView14.Visible = true;
            }
            if (CheckBox104.Checked == false)
            {
                Button5.Visible = true;
                Button6.Visible = true;
                Button7.Visible = true;
                GridView14.Visible = false;
            }

        }

        #endregion
        #region tasks destribution
        protected void RadioButton9_CheckedChanged(object sender, EventArgs e)
        {
            Button19.Visible = false;
            Button8.Visible = false;
            Label49.Text = "";
            trdt.Visible = false;
            tredt.Visible = false;
            GridView19.Visible = false;
            DropDownList8.Visible = false;
            DropDownList9.Visible = false;
            DropDownList14.Visible = false;
            if (RadioButton9.Checked == true)
            {
                DropDownList8.Items.Clear();
                DropDownList8.Items.Add("Select group");
                string grd = "", typ = "", cls = "";
                string grdd = "", typp = "", clss = "";
                Open_sql();
                cmd = new SqlCommand("select distinct leval  , type , Class from ST_Data", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    grdd = dr.GetValue(0).ToString();
                    typp = dr.GetValue(1).ToString();
                    clss = dr.GetValue(2).ToString();
                    if (grdd == "10Th")
                    {
                        grd = "2f";
                    }
                    else if (grdd == "9Th")
                    {
                        grd = "3f";
                    }
                    else if (grdd == "8Th")
                    {
                        grd = "4f";
                    }
                    else if (grdd == "7Th")
                    {
                        grd = "5f";
                    }
                    else if (grdd == "6Th")
                    {
                        grd = "6f";
                    }
                    else if (grdd == "5Th")
                    {
                        grd = "1g";
                    }
                    else if (grdd == "4Th")
                    {
                        grd = "2g";
                    }
                    else if (grdd == "3rd")
                    {
                        grd = "3g";
                    }
                    else if (grdd == "2nd")
                    {
                        grd = "1h";
                    }
                    else if (grdd == "1st")
                    {
                        grd = "2h";
                    }
                    else if (grdd == "Ready")
                    {
                        grd = "3h";
                    }
                    if (typp == "لغات")
                    {
                        typ = "e";
                    }
                    else if (typp == "عربي")
                    {
                        typ = "a";
                    }
                    cls = dr.GetValue(2).ToString();
                    string id = grd + typ + cls;
                    DropDownList8.Items.Add(id);
                    grd = ""; typ = ""; cls = "";
                }
                Close_sql();
                Open_sql();
                cmd = new SqlCommand("select distinct GroupName from Groups_table_dates", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DropDownList8.Items.Remove(dr.GetValue(0).ToString());
                }
                Close_sql();
                if (DropDownList8.Items.Count == 1)
                {
                    Label49.Text = "New student must be added";
                }
                if (DropDownList8.Items.Count > 1)
                {
                    DropDownList8.Visible = true;
                }
            }
            if (RadioButton9.Checked == false)
            {
                Label49.Text = "";
            }
        }
        protected void RadioButton16_CheckedChanged(object sender, EventArgs e)
        {
            Button19.Visible = false;
            Button8.Visible = false;
            Label49.Text = "";
            GridView19.Visible = false;
            trdt.Visible = false;
            tredt.Visible = false;
            DropDownList8.Visible = false;
            DropDownList9.Visible = false;
            DropDownList14.Visible = false;
            if (RadioButton16.Checked == true)
            {
                DropDownList8.Items.Clear();
                DropDownList8.Items.Add("Select group");
                Open_sql();
                cmd = new SqlCommand("select groupid from HW_CLASS_cheak_increment", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DropDownList8.Items.Add(dr.GetValue(0).ToString());
                }
                Close_sql();
                DropDownList8.Visible = true;

            }
            if (RadioButton16.Checked == false)
            {
                Label49.Text = "";
            }
        }
        protected void RadioButton12_CheckedChanged1(object sender, EventArgs e)
        {
            DropDownList8.Visible = false;
            DropDownList9.Visible = false;
            DropDownList14.Visible = false;
            if (RadioButton12.Checked == true)
            {
                tredt.Visible = true;
                DropDownList8.Items.Clear();
                DropDownList8.Items.Add("Select group");
                Open_sql();
                cmd = new SqlCommand("select groupid from HW_CLASS_cheak_increment", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DropDownList8.Items.Add(dr.GetValue(0).ToString());
                }
                Close_sql();
            }
            else if (RadioButton12.Checked == false)
            {
                tredt.Visible = false;
            }
        }
        protected void RadioButton15_CheckedChanged(object sender, EventArgs e)
        {

            Button19.Visible = false;
            Button8.Visible = false;
            Label49.Text = "";
            trdt.Visible = false;
            tredt.Visible = false;
            DropDownList8.Visible = false;
            DropDownList9.Visible = false;
            DropDownList14.Visible = false;
            if (RadioButton15.Checked == true)
            {
                DropDownList8.Items.Clear();
                DropDownList8.Items.Add("Select group");
                Open_sql();
                cmd = new SqlCommand("select groupid from HW_CLASS_cheak_increment", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DropDownList8.Items.Add(dr.GetValue(0).ToString());
                }
                Close_sql();
                DropDownList8.Visible = true;
            }
            else if (RadioButton15.Checked == false)
            {
                tredt.Visible = false;
            }
        }
        protected void RadioButton17_CheckedChanged(object sender, EventArgs e)
        {
            if (RadioButton17.Checked == true)
                DropDownList8.Visible = true;
        }
        protected void RadioButton18_CheckedChanged(object sender, EventArgs e)
        {
            if (RadioButton18.Checked == true)
                DropDownList8.Visible = true;
        }
        protected void RadioButton19_CheckedChanged(object sender, EventArgs e)
        {
            if (RadioButton19.Checked == true)
                DropDownList8.Visible = true;
        }
        protected void RadioButton20_CheckedChanged(object sender, EventArgs e)
        {
            if (RadioButton20.Checked == true)
                DropDownList8.Visible = true;
        }
        protected void DropDownList8_SelectedIndexChanged(object sender, EventArgs e)
        {
            Button19.Visible = false;
            Button8.Visible = false;
            trdt.Visible = false;
            DropDownList9.Visible = false;
            DropDownList14.Visible = false;
            GridView19.Visible = false;
            if (DropDownList8.SelectedItem.Text == "Select group") { }
            else
            {
                string fd = "", df = "";
                string[] gid = Split_s(DropDownList8.SelectedItem.Text);
                string cls = gid[3];
                string sde = gid[0] + gid[1] + gid[2];
                Open_sql();
                cmd = new SqlCommand("select leval ,type from ST_data where id like N'" + sde + "%'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    fd = dr.GetValue(0).ToString();
                    df = dr.GetValue(0).ToString();
                }
                Close_sql();
                if (RadioButton16.Checked == true)
                {
                    Open_sql();
                    cmd = new SqlCommand("Delete_group", sqlconn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id", DropDownList8.SelectedItem.Text);
                    cmd.Parameters.AddWithValue("@cls", cls);
                    cmd.Parameters.AddWithValue("@css", fd);
                    cmd.Parameters.AddWithValue("@sss", df);
                    cmd.ExecuteNonQuery();
                    Close_sql();
                    Label49.Text = "'" + DropDownList8.SelectedItem.Text + "' :has deleted ";
                }
                if (RadioButton9.Checked == true || RadioButton15.Checked == true)
                {
                    DropDownList9.Items.Clear();
                    DropDownList9.Items.Add("Select guide");
                    DropDownList17.Items.Clear();
                    DropDownList17.Items.Add("Select evaluator");
                    Open_sql();
                    cmd = new SqlCommand("select id from Admins where id like N'GD%'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        DropDownList9.Items.Add(dr.GetValue(0).ToString());
                        DropDownList17.Items.Add(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                    DropDownList9.Visible = true;
                    DropDownList17.Visible = true;
                }
                else if (RadioButton12.Checked == true)
                {
                    DataTable table = new DataTable();
                    table.Columns.Add("rnk");
                    table.Columns.Add("ID");
                    table.Columns.Add("nm");
                    table.Columns.Add("lvl");
                    table.Columns.Add("cs");
                    int xy = 1;

                    Open_sql();
                    cmd = new SqlCommand("select   [GroupName] , [DayData],[Enter],[Out]  from [Groups_table_dates] where [GroupName]='" + DropDownList8.SelectedItem.Text + "'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        DataRow row = table.NewRow();
                        row["rnk"] = xy;
                        row["ID"] = dr.GetValue(0).ToString();
                        row["nm"] = dr.GetValue(1).ToString();
                        row["lvl"] = dr.GetValue(2).ToString();
                        row["cs"] = dr.GetValue(3).ToString();
                        table.Rows.Add(row);
                        xy++;
                    }
                    Close_sql();
                    GridView19.DataSource = table;
                    GridView19.DataBind();
                    GridView19.Visible = true;
                    if (RadioButton17.Checked == true)
                    {
                        DropDownList14.Visible = true;
                    }

                    else if (RadioButton18.Checked == true || RadioButton19.Checked == true || RadioButton20.Checked == true)
                    {
                        DropDownList14.Visible = true;
                        Label49.Text = "Select day you need to change";
                    }
                }
            }
        }
        protected void DropDownList9_SelectedIndexChanged(object sender, EventArgs e)
        {
            string mon = "";
            mon = datemon();
            if (RadioButton9.Checked == true)
            {
                Button19.Visible = false;
                Button8.Visible = false;
                DropDownList14.Visible = true;
                if (DropDownList8.SelectedItem.Text == "Select group") { }
                else
                {
                    trdt.Visible = true;
                    incr.Text = "1";
                    GridView19.Visible = false;
                }
            }
            else if (RadioButton15.Checked == true)
            {
                Open_sql();
                cmd = new SqlCommand("update Groups_table_dates set Guidid='" + DropDownList9.SelectedItem.Text + "' where GroupName='" + DropDownList8.SelectedItem.Text + "'", sqlconn);
                cmd.ExecuteNonQuery();
                Close_sql();
                Open_sql();
                cmd = new SqlCommand("update groups_avg set guide = '" + DropDownList9.SelectedItem.Text + "' where gid='" + DropDownList8.SelectedItem.Text + "' and month ='" + mon + "'", sqlconn);
                cmd.ExecuteNonQuery();
                Close_sql();
                Label49.Text = "guide has been changed";
                DropDownList9.SelectedIndex = 0;
            }
        }
        protected void DropDownList17_SelectedIndexChanged(object sender, EventArgs e)
        {
            string mon = "";
            mon = datemon();
            if (RadioButton9.Checked == true)
            {
                Button19.Visible = false;
                Button8.Visible = false;
                DropDownList14.Visible = true;
                if (DropDownList8.SelectedItem.Text == "Select group") { }
                else
                {
                    trdt.Visible = true;
                    incr.Text = "1";
                    GridView19.Visible = false;
                }
            }
            else if (RadioButton15.Checked == true)
            {
                Open_sql();
                cmd = new SqlCommand("update Groups_table_dates set evalid='" + DropDownList17.SelectedItem.Text + "' where GroupName='" + DropDownList8.SelectedItem.Text + "'", sqlconn);
                cmd.ExecuteNonQuery();
                Close_sql();
                Open_sql();
                cmd = new SqlCommand("update groups_avg set eval = '" + DropDownList17.SelectedItem.Text + "' where gid='" + DropDownList8.SelectedItem.Text + "' and month ='" + mon + "'", sqlconn);
                cmd.ExecuteNonQuery();
                Close_sql();
                Label49.Text = "Evaluator has been changed";
                DropDownList9.SelectedIndex = 0;
            }
        }
        protected void DropDownList14_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (RadioButton12.Checked == true && RadioButton17.Checked == true)
            {
                if (datt.Text == "N")
                {
                    datt.Text = DropDownList14.SelectedItem.Text;
                    DropDownList14.SelectedIndex = 0;
                    Label49.Text = "Select new day";
                }
                else if (datt.Text != "N" && DropDownList14.SelectedIndex != 0)
                {
                    Open_sql();
                    cmd = new SqlCommand("update Groups_table_dates set DayData='" + DropDownList14.SelectedItem.Text + "' where GroupName='" + DropDownList8.SelectedItem.Text + "' and DayData='" + datt.Text + "'", sqlconn);
                    cmd.ExecuteNonQuery();
                    Close_sql();
                    Label49.Text = "day is changed";
                    DataTable table = new DataTable();
                    table.Columns.Add("rnk");
                    table.Columns.Add("ID");
                    table.Columns.Add("nm");
                    table.Columns.Add("lvl");
                    table.Columns.Add("cs");
                    int xy = 1;
                    Open_sql();
                    cmd = new SqlCommand("select   [GroupName] , [DayData],[Enter],[Out]  from [Groups_table_dates] where [GroupName]='" + DropDownList8.SelectedItem.Text + "'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        DataRow row = table.NewRow();
                        row["rnk"] = xy;
                        row["ID"] = dr.GetValue(0).ToString();
                        row["nm"] = dr.GetValue(1).ToString();
                        row["lvl"] = dr.GetValue(2).ToString();
                        row["cs"] = dr.GetValue(3).ToString();
                        table.Rows.Add(row);
                        xy++;
                    }
                    Close_sql();
                    GridView19.DataSource = table;
                    GridView19.DataBind();
                    GridView19.Visible = true;
                    DropDownList14.Visible = true;
                    DropDownList14.SelectedIndex = 0;
                    DropDownList14.Visible = false;
                    DropDownList8.SelectedIndex = 0;
                    datt.Text = "N";
                }
            }
            else if (RadioButton9.Checked == true)
            {
                Button19.Visible = true;
            }
            else if (RadioButton12.Checked == true && RadioButton18.Checked == true)
            {
                trdt.Visible = true;
                TextBox26.ReadOnly = true;
                TextBox25.ReadOnly = true;
                Button19.Visible = true;
            }
            else if (RadioButton12.Checked == true && RadioButton19.Checked == true)
            {
                trdt.Visible = true;
                TextBox26.ReadOnly = true;
                TextBox24.ReadOnly = true;
                Button19.Visible = true;
            }
            else if (RadioButton12.Checked == true && RadioButton20.Checked == true)
            {
                if (datt.Text == "N")
                {
                    datt.Text = DropDownList14.SelectedItem.Text;
                    DropDownList14.SelectedIndex = 0;
                    Label49.Text = "Select new day";
                    DropDownList14.SelectedIndex = 0;
                }
                else if (datt.Text != "N")
                {
                    trdt.Visible = true;
                    TextBox26.ReadOnly = true;
                    Button19.Visible = true;
                }
            }
        }
        protected void Button19_Click(object sender, EventArgs e)
        {
            int inc = Convert.ToInt16(incr.Text);
            string[] gid = Split_s(DropDownList8.SelectedItem.Text);
            string cls = gid[3];
            DataTable table = new DataTable();
            table.Columns.Add("rnk");
            table.Columns.Add("ID");
            table.Columns.Add("nm");
            table.Columns.Add("lvl");
            table.Columns.Add("cs");
            if (RadioButton9.Checked == true)
            {
                if (TextBox24.Text == "" || TextBox25.Text == "" || DropDownList14.SelectedItem.Text == "Select day") { }
                else if (TextBox24.Text != "" && TextBox25.Text != "" && DropDownList14.SelectedItem.Text != "Select day")
                {
                    if (GridView19.Rows.Count >= 3)
                    {
                        Label49.Text = " Maximum dates is three!";
                    }
                    else if (GridView19.Rows.Count <= 3)
                    {
                        int xx = 0;
                        for (int i = 0; i < GridView19.Rows.Count; i++)
                        {
                            DataRow row = table.NewRow();
                            row["rnk"] = i + 1;
                            row["ID"] = GridView19.Rows[i].Cells[1].Text;
                            row["nm"] = GridView19.Rows[i].Cells[2].Text;
                            row["lvl"] = GridView19.Rows[i].Cells[3].Text;
                            row["cs"] = GridView19.Rows[i].Cells[4].Text;
                            table.Rows.Add(row);
                            xx = i + 1;

                        }
                        DataRow row2 = table.NewRow();
                        row2["rnk"] = xx + 1;
                        row2["ID"] = DropDownList8.SelectedItem.Text;
                        row2["nm"] = DropDownList14.SelectedItem.Text;
                        row2["lvl"] = TextBox24.Text;
                        row2["cs"] = TextBox25.Text;
                        table.Rows.Add(row2);
                        GridView19.DataSource = table;
                        GridView19.DataBind();
                        GridView19.Visible = true;
                        Button8.Visible = true;
                    }
                }
            }
            else if (RadioButton12.Checked == true)
            {
                if (RadioButton18.Checked == true && TextBox24.Text != "")
                {
                    Open_sql();
                    cmd = new SqlCommand("update Groups_table_dates set Enter='" + TextBox24.Text + "' where GroupName='" + DropDownList8.SelectedItem.Text + "' and DayData='" + DropDownList14.SelectedItem.Text + "'", sqlconn);
                    cmd.ExecuteNonQuery();
                    Close_sql();
                }
                else if (RadioButton19.Checked == true && TextBox25.Text != "")
                {
                    Open_sql();
                    cmd = new SqlCommand("update Groups_table_dates set Out='" + TextBox25.Text + "' where GroupName='" + DropDownList8.SelectedItem.Text + "' and DayData='" + DropDownList14.SelectedItem.Text + "'", sqlconn);
                    cmd.ExecuteNonQuery();
                    Close_sql();
                }
                else if (RadioButton20.Checked == true)
                {
                    if (datt.Text == "N" || TextBox24.Text == "" || TextBox25.Text == "")
                    {
                        datt.Text = DropDownList14.SelectedItem.Text;
                        DropDownList14.SelectedIndex = 0;
                        if (datt.Text == "N")
                            Label49.Text = "Select new day";
                        else if (TextBox24.Text == "")
                            Label49.Text = "Select Starting time";
                        else if (TextBox25.Text == "")
                            Label49.Text = "Select end time";
                    }
                    else if (datt.Text != "N" && DropDownList14.SelectedIndex != 0 && TextBox24.Text != "" && TextBox25.Text != "")
                    {
                        Open_sql();
                        cmd = new SqlCommand("update Groups_table_dates set Out='" + TextBox25.Text + "', Enter='" + TextBox24.Text + "',DayData='" + DropDownList14.SelectedItem.Text + "' where GroupName='" + DropDownList8.SelectedItem.Text + "' and DayData='" + datt.Text + "'", sqlconn);
                        cmd.ExecuteNonQuery();
                        Close_sql();
                        datt.Text = "N";
                        Label49.Text = "this date changed";
                        DropDownList8.SelectedIndex = 0;
                    }

                }
                int xy = 1;
                Open_sql();
                cmd = new SqlCommand("select   [GroupName] , [DayData],[Enter],[Out]  from [Groups_table_dates] where [GroupName]='" + DropDownList8.SelectedItem.Text + "'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DataRow row = table.NewRow();
                    row["rnk"] = xy;
                    row["ID"] = dr.GetValue(0).ToString();
                    row["nm"] = dr.GetValue(1).ToString();
                    row["lvl"] = dr.GetValue(2).ToString();
                    row["cs"] = dr.GetValue(3).ToString();
                    table.Rows.Add(row);
                    xy++;
                }
                Close_sql();
                GridView19.DataSource = table;
                GridView19.DataBind();
                GridView19.Visible = true;
                DropDownList14.SelectedIndex = 0;
                TextBox24.ReadOnly = false;
                TextBox25.ReadOnly = false;
                TextBox26.ReadOnly = false;
                trdt.Visible = false;


            }

        }
        protected void GridView19_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "dell")
            {
                int indx = int.Parse(e.CommandArgument.ToString()) - 1;
                DataTable table = new DataTable();
                table.Columns.Add("rnk");
                table.Columns.Add("ID");
                table.Columns.Add("nm");
                table.Columns.Add("lvl");
                table.Columns.Add("cs");
                int xx = 1;
                int sum = 0;
                for (int i = 0; i < GridView19.Rows.Count; i++)
                {
                    if (i != indx)
                    {
                        DataRow row = table.NewRow();
                        row["rnk"] = xx;
                        row["ID"] = GridView19.Rows[i].Cells[1].Text;
                        row["nm"] = GridView19.Rows[i].Cells[2].Text;
                        row["lvl"] = GridView19.Rows[i].Cells[3].Text;
                        row["cs"] = GridView19.Rows[i].Cells[4].Text;
                        table.Rows.Add(row);
                        xx++;

                    }
                }
                GridView19.DataSource = table;
                GridView19.DataBind();
            }

        }
        protected void Button8_Click(object sender, EventArgs e)
        {
            if (GridView19.Rows.Count != 3)
            {
                Label49.Text = "Each group has 3 dates";
            }
            else if (GridView19.Rows.Count == 3)
            {


                string nmnb = "Hall " + TextBox26.Text;
                Open_sql();
                cmd = new SqlCommand("[Adding_New_avg]", sqlconn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", DropDownList8.SelectedItem.Text);
                cmd.Parameters.AddWithValue("@zx", GridView19.Rows[0].Cells[2].Text);
                cmd.Parameters.AddWithValue("@zy", GridView19.Rows[0].Cells[3].Text);
                cmd.Parameters.AddWithValue("@zw", GridView19.Rows[0].Cells[4].Text);
                cmd.Parameters.AddWithValue("@zv", nmnb);
                cmd.Parameters.AddWithValue("@gf", DropDownList9.SelectedItem.Text);
                cmd.Parameters.AddWithValue("@za", GridView19.Rows[1].Cells[2].Text);
                cmd.Parameters.AddWithValue("@zb", GridView19.Rows[1].Cells[3].Text);
                cmd.Parameters.AddWithValue("@zc", GridView19.Rows[1].Cells[4].Text);
                cmd.Parameters.AddWithValue("@zl", GridView19.Rows[2].Cells[2].Text);
                cmd.Parameters.AddWithValue("@zm", GridView19.Rows[2].Cells[3].Text);
                cmd.Parameters.AddWithValue("@zn", GridView19.Rows[2].Cells[4].Text);
                cmd.ExecuteNonQuery();
                Close_sql();

                Button8.Visible = false;
                GridView19.Visible = false;
                Button19.Visible = false;
            }

        }
        #endregion
        #region Guide attendence
        protected void CheckBox6_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox10.Checked != true)
            {
                DropDownList7.Items.Clear();
                string dayy = dateday();
                string monthy = datemon();
                string yeary = dateyear();
                string datenow = dayy + "/" + monthy + "/" + yeary;
                if (CheckBox6.Checked != true)
                {
                    edt.Visible = false;
                    CheckBox7.Visible = true;
                    CheckBox8.Visible = true;
                    CheckBox9.Visible = true;
                }
                if (CheckBox6.Checked == true)
                {
                    edt.Visible = true;
                    CheckBox7.Visible = false;
                    CheckBox8.Visible = false;
                    CheckBox9.Visible = false;
                    Open_sql();
                    cmd = new SqlCommand("select Guidid from Admins_register where day='" + dayy + "' and month='" + monthy + "' and Guidid like N'GD%'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        DropDownList7.Items.Add(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                    Label34.Text = "Enter new attendence: ";
                    Label34.Visible = true;
                    TextBox15.Visible = true;
                    TextBox16.Visible = false;
                }
            }
            if (CheckBox10.Checked == true)
            {
                DropDownList7.Items.Clear();
                string dyy = Calendar1.SelectedDate.Day.ToString();
                string moh = Calendar1.SelectedDate.Month.ToString();
                if (CheckBox6.Checked != true)
                {
                    edt.Visible = false;
                    CheckBox7.Visible = true;
                    CheckBox8.Visible = true;
                    CheckBox9.Visible = true;
                }
                if (CheckBox6.Checked == true)
                {
                    edt.Visible = true;
                    CheckBox7.Visible = false;
                    CheckBox8.Visible = false;
                    CheckBox9.Visible = false;
                    Open_sql();
                    cmd = new SqlCommand("select Guidid from Admins_register where day='" + dyy + "' and month='" + moh + "' and Guidid like N'GD%'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        DropDownList7.Items.Add(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                    Label34.Text = "Enter new attendence: ";
                    Label34.Visible = true;
                    TextBox15.Visible = true;
                    TextBox16.Visible = false;
                }
            }
        }
        protected void CheckBox7_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox10.Checked != true)
            {
                DropDownList7.Items.Clear();
                string dayy = dateday();
                string monthy = datemon();
                string yeary = dateyear();
                string datenow = dayy + "/" + monthy + "/" + yeary;
                if (CheckBox7.Checked != true)
                {
                    edt.Visible = false;
                    CheckBox6.Visible = true;
                    CheckBox8.Visible = true;
                    CheckBox9.Visible = true;
                }
                if (CheckBox7.Checked == true)
                {
                    edt.Visible = true;
                    CheckBox6.Visible = false;
                    CheckBox8.Visible = false;
                    CheckBox9.Visible = false;
                    Open_sql();
                    cmd = new SqlCommand("select Guidid from Admins_register where day='" + dayy + "' and month='" + monthy + "' and Guidid like N'GD%'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        DropDownList7.Items.Add(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                    Label34.Text = "Enter new Departure: ";
                    Label34.Visible = true;
                    TextBox15.Visible = true;
                    TextBox16.Visible = false;
                }
            }
            if (CheckBox10.Checked == true)
            {
                DropDownList7.Items.Clear();
                string dyy = Calendar1.SelectedDate.Day.ToString();
                string moh = Calendar1.SelectedDate.Month.ToString();
                if (CheckBox7.Checked != true)
                {
                    edt.Visible = false;
                    CheckBox6.Visible = true;
                    CheckBox8.Visible = true;
                    CheckBox9.Visible = true;
                }
                if (CheckBox7.Checked == true)
                {
                    edt.Visible = true;
                    CheckBox6.Visible = false;
                    CheckBox8.Visible = false;
                    CheckBox9.Visible = false;
                    Open_sql();
                    cmd = new SqlCommand("select Guidid from Admins_register where day='" + dyy + "' and month='" + moh + "' and Guidid like N'GD%'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        DropDownList7.Items.Add(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                    Label34.Text = "Enter new Departure: ";
                    Label34.Visible = true;
                    TextBox15.Visible = true;
                    TextBox16.Visible = false;
                }
            }
        }
        protected void CheckBox8_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox10.Checked != true)
            {
                DropDownList7.Items.Clear();
                string dayy = dateday();
                string monthy = datemon();
                string yeary = dateyear();
                string datenow = dayy + "/" + monthy + "/" + yeary;
                if (CheckBox8.Checked != true)
                {
                    edt.Visible = false;
                    CheckBox6.Visible = true;
                    CheckBox7.Visible = true;
                    CheckBox9.Visible = true;
                }
                if (CheckBox8.Checked == true)
                {
                    edt.Visible = true;
                    CheckBox6.Visible = false;
                    CheckBox7.Visible = false;
                    CheckBox9.Visible = false;
                    Open_sql();
                    cmd = new SqlCommand("select Guidid from Admins_register where day='" + dayy + "' and month='" + monthy + "' and Guidid like N'GD%'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        DropDownList7.Items.Add(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                    Label34.Text = "Enter new actual time: ";
                    Label34.Visible = true;
                    TextBox15.Visible = false;
                    TextBox16.Visible = true;
                }
            }
            if (CheckBox10.Checked == true)
            {
                DropDownList7.Items.Clear();
                string dyy = Calendar1.SelectedDate.Day.ToString();
                string moh = Calendar1.SelectedDate.Month.ToString();
                if (CheckBox8.Checked != true)
                {
                    edt.Visible = false;
                    CheckBox6.Visible = true;
                    CheckBox7.Visible = true;
                    CheckBox9.Visible = true;
                }
                if (CheckBox8.Checked == true)
                {
                    edt.Visible = true;
                    CheckBox6.Visible = false;
                    CheckBox7.Visible = false;
                    CheckBox9.Visible = false;
                    Open_sql();
                    cmd = new SqlCommand("select Guidid from Admins_register where day='" + dyy + "' and month='" + moh + "' and Guidid like N'GD%'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        DropDownList7.Items.Add(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                    Label34.Text = "Enter new actual time: ";
                    Label34.Visible = true;
                    TextBox15.Visible = false;
                    TextBox16.Visible = true;
                }
            }
        }
        protected void CheckBox9_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox10.Checked != true)
            {
                DropDownList7.Items.Clear();
                string dayy = dateday();
                string monthy = datemon();
                string yeary = dateyear();
                string datenow = dayy + "/" + monthy + "/" + yeary;
                if (CheckBox9.Checked != true)
                {
                    edt.Visible = false;
                    CheckBox6.Visible = true;
                    CheckBox7.Visible = true;
                    CheckBox8.Visible = true;
                }
                if (CheckBox9.Checked == true)
                {
                    edt.Visible = true;
                    CheckBox6.Visible = false;
                    CheckBox7.Visible = false;
                    CheckBox8.Visible = false;
                    Open_sql();
                    cmd = new SqlCommand("select Guidid from Admins_register where day='" + dayy + "' and month='" + monthy + "' and Guidid like N'GD%'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        DropDownList7.Items.Add(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                    Label34.Visible = false;
                    TextBox15.Visible = false;
                    Button7.Visible = false;
                    TextBox16.Visible = false;
                }
            }
            if (CheckBox10.Checked == true)
            {
                DropDownList7.Items.Clear();
                string dyy = Calendar1.SelectedDate.Day.ToString();
                string moh = Calendar1.SelectedDate.Month.ToString();
                if (CheckBox9.Checked != true)
                {
                    edt.Visible = false;
                    CheckBox6.Visible = true;
                    CheckBox7.Visible = true;
                    CheckBox8.Visible = true;
                }
                if (CheckBox9.Checked == true)
                {
                    edt.Visible = true;
                    CheckBox6.Visible = false;
                    CheckBox7.Visible = false;
                    CheckBox8.Visible = false;
                    Open_sql();
                    cmd = new SqlCommand("select Guidid from Admins_register where day='" + dyy + "' and month='" + moh + "' and Guidid like N'GD%'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        DropDownList7.Items.Add(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                    Label34.Visible = false;
                    TextBox15.Visible = false;
                    Button7.Visible = false;
                    TextBox16.Visible = false;
                }

            }
        }
        protected void CheckBox10_CheckedChanged(object sender, EventArgs e)
        {
            Calendar1.Visible = true;
        }
        protected void Calendar1_SelectionChanged(object sender, EventArgs e)
        {
            string dyy = Calendar1.SelectedDate.Day.ToString();
            string moh = Calendar1.SelectedDate.Month.ToString();
            DataTable table = new DataTable();
            table.Columns.Add("id");
            table.Columns.Add("nm");
            table.Columns.Add("at");
            table.Columns.Add("dp");
            table.Columns.Add("dt");
            Open_sql();
            cmd = new SqlCommand("SELECT  dbo.Admins_register.Guidid, dbo.Admins.Name, dbo.Admins_register.enter, dbo.Admins_register.outt, dbo.Admins_register.actual_hourss FROM  dbo.Admins_register cross JOIN  dbo.Admins  where  dbo.Admins_register.Guidid= dbo.Admins.ID and  dbo.Admins_register.day ='" + dyy + "'and dbo.Admins_register.month='" + moh + "' and dbo.Admins_register.Guidid like N'GD%'", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                DataRow row = table.NewRow();
                row["id"] = dr.GetValue(0).ToString();
                row["nm"] = dr.GetValue(1).ToString();
                row["at"] = dr.GetValue(2).ToString();
                row["dp"] = dr.GetValue(3).ToString();
                row["dt"] = dr.GetValue(4).ToString();
                table.Rows.Add(row);
            }
            Close_sql();
            GridView6.DataSource = table;
            GridView6.DataBind();
            GridView6.Visible = true;

        }
        protected void DropDownList7_SelectedIndexChanged(object sender, EventArgs e)
        {
            Button7.Visible = true;
        }
        protected void Button17_Click(object sender, EventArgs e)
        {
            string dayy = dateday();
            string monthy = datemon();
            string yeary = dateyear();
            string datenow = dayy + "/" + monthy + "/" + yeary;
            if (CheckBox10.Checked != true)
            {

                if (CheckBox6.Checked == true)
                {
                    Open_sql();
                    cmd = new SqlCommand("update [Admins_register] set [enter]=@tm where [Guidid]=@gd  and [day]=@dd and [month]=@mm", sqlconn);
                    cmd.Parameters.AddWithValue("@tm", TextBox15.Text);
                    cmd.Parameters.AddWithValue("@gd", DropDownList7.SelectedItem.Text);
                    cmd.Parameters.AddWithValue("@dd", dayy);
                    cmd.Parameters.AddWithValue("@mm", monthy);
                    cmd.ExecuteNonQuery();
                    Close_sql();
                }
                if (CheckBox7.Checked == true)
                {
                    Open_sql();
                    cmd = new SqlCommand("update [Admins_register] set [outt]=@tm where [Guidid]=@gd  and [day]=@dd and [month]=@mm", sqlconn);
                    cmd.Parameters.AddWithValue("@tm", TextBox15.Text);
                    cmd.Parameters.AddWithValue("@gd", DropDownList7.SelectedItem.Text);
                    cmd.Parameters.AddWithValue("@dd", dayy);
                    cmd.Parameters.AddWithValue("@mm", monthy);
                    cmd.ExecuteNonQuery();
                    Close_sql();
                    string full = ""; string enter = "";
                    Open_sql();
                    cmd = new SqlCommand("select [enter] , [outt] from  [Admins_register]where [Guidid]=@gd and [day]=@dd and [month]=@mm ", sqlconn);
                    cmd.Parameters.AddWithValue("@gd", DropDownList7.SelectedItem.Text);
                    cmd.Parameters.AddWithValue("@dd", dayy);
                    cmd.Parameters.AddWithValue("@mm", monthy);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        enter = dr.GetValue(0).ToString();
                        full = dr.GetValue(1).ToString();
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
                    cmd = new SqlCommand("UPDATE [dbo].[Admins_register] SET [actual_hourss] = @hhr WHERE [Guidid]=@gd and [day]=@dd and [month]=@mm", sqlconn);
                    cmd.Parameters.AddWithValue("@gd", DropDownList7.SelectedItem.Text);
                    cmd.Parameters.AddWithValue("@dd", dayy);
                    cmd.Parameters.AddWithValue("@mm", monthy);
                    cmd.Parameters.AddWithValue("@hhr", Math.Round(hhur, 2));
                    cmd.ExecuteNonQuery();
                    Close_sql();
                    Open_sql(); double oiu = 0; double poy = 0;
                    cmd = new SqlCommand("select  count (distinct day) from Admins_register where month='" + monthy + "'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        oiu = double.Parse(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                    Open_sql();
                    cmd = new SqlCommand("select sum (actual_hourss) from Admins_register where month='" + monthy + "' and guidid='" + DropDownList7.SelectedItem.Text + "'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        poy = double.Parse(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                    double zx = (poy / (oiu * 6)) * 50;
                    Open_sql();
                    cmd = new SqlCommand("update [inspection] set [Time_Management_total]='" + zx + "' where [ID]='" + DropDownList7.SelectedItem.Text + "'and month ='" + monthy + "'", sqlconn);
                    cmd.ExecuteNonQuery();
                    Close_sql();
                }
                if (CheckBox8.Checked == true)
                {
                    Open_sql();
                    cmd = new SqlCommand("update [Admins_register] set [actual_hourss]=@tm where [Guidid]=@gd  and [day]=@dd and [month]=@mm", sqlconn);
                    cmd.Parameters.AddWithValue("@tm", TextBox16.Text);
                    cmd.Parameters.AddWithValue("@gd", DropDownList7.SelectedItem.Text);
                    cmd.Parameters.AddWithValue("@dd", dayy);
                    cmd.Parameters.AddWithValue("@mm", monthy);
                    cmd.ExecuteNonQuery();
                    Close_sql();
                    Open_sql(); double oiu = 0; double poy = 0;
                    cmd = new SqlCommand("select  count (distinct day) from Admins_register where month='" + monthy + "'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        oiu = double.Parse(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                    Open_sql();
                    cmd = new SqlCommand("select sum (actual_hourss) from Admins_register where month='" + monthy + "' and guidid='" + DropDownList7.SelectedItem.Text + "'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        poy = double.Parse(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                    double zx = (poy / (oiu * 6)) * 50;
                    Open_sql();
                    cmd = new SqlCommand("update [inspection] set [Time_Management_total]='" + zx + "' where [ID]='" + DropDownList7.SelectedItem.Text + "'and month ='" + monthy + "'", sqlconn);
                    cmd.ExecuteNonQuery();
                    Close_sql();
                }
                if (CheckBox9.Checked == true)
                {
                    Open_sql();
                    cmd = new SqlCommand("update [Admins_register] set [outt]='N' where [Guidid]=@gd  and [day]=@dd and [month]=@mm", sqlconn);
                    cmd.Parameters.AddWithValue("@gd", DropDownList7.SelectedItem.Text);
                    cmd.Parameters.AddWithValue("@dd", dayy);
                    cmd.Parameters.AddWithValue("@mm", monthy);
                    cmd.ExecuteNonQuery();
                    Close_sql();
                }
                DataTable table = new DataTable();
                table.Columns.Add("id");
                table.Columns.Add("nm");
                table.Columns.Add("at");
                table.Columns.Add("dp");
                table.Columns.Add("dt");
                Open_sql();
                cmd = new SqlCommand("SELECT  dbo.Admins_register.Guidid, dbo.Admins.Name, dbo.Admins_register.enter, dbo.Admins_register.outt, dbo.Admins_register.actual_hourss FROM  dbo.Admins_register cross JOIN  dbo.Admins  where  dbo.Admins_register.Guidid= dbo.Admins.ID and  dbo.Admins_register.day ='" + dayy + "'and dbo.Admins_register.month='" + monthy + "' and dbo.Admins_register.Guidid like N'GD%'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DataRow row = table.NewRow();
                    row["id"] = dr.GetValue(0).ToString();
                    row["nm"] = dr.GetValue(1).ToString();
                    row["at"] = dr.GetValue(2).ToString();
                    row["dp"] = dr.GetValue(3).ToString();
                    row["dt"] = dr.GetValue(4).ToString();
                    table.Rows.Add(row);
                }
                Close_sql();
                GridView6.DataSource = table;
                GridView6.DataBind();
                GridView6.Visible = true;
            }
            if (CheckBox10.Checked == true)
            {
                string dyy = Calendar1.SelectedDate.Day.ToString();
                string moh = Calendar1.SelectedDate.Month.ToString();
                if (CheckBox6.Checked == true)
                {
                    Open_sql();
                    cmd = new SqlCommand("update [Admins_register] set [enter]=@tm where [Guidid]=@gd  and [day]=@dd and [month]=@mm", sqlconn);
                    cmd.Parameters.AddWithValue("@tm", TextBox15.Text);
                    cmd.Parameters.AddWithValue("@gd", DropDownList7.SelectedItem.Text);
                    cmd.Parameters.AddWithValue("@dd", dyy);
                    cmd.Parameters.AddWithValue("@mm", moh);
                    cmd.ExecuteNonQuery();
                    Close_sql();
                }
                if (CheckBox7.Checked == true)
                {
                    Open_sql();
                    cmd = new SqlCommand("update [Admins_register] set [outt]=@tm where [Guidid]=@gd  and [day]=@dd and [month]=@mm", sqlconn);
                    cmd.Parameters.AddWithValue("@tm", TextBox15.Text);
                    cmd.Parameters.AddWithValue("@gd", DropDownList7.SelectedItem.Text);
                    cmd.Parameters.AddWithValue("@dd", dyy);
                    cmd.Parameters.AddWithValue("@mm", moh);
                    cmd.ExecuteNonQuery();
                    Close_sql();
                    string full = ""; string enter = "";
                    Open_sql();
                    cmd = new SqlCommand("select [enter] , [outt] from  [Admins_register]where [Guidid]=@gd and [day]=@dd and [month]=@mm ", sqlconn);
                    cmd.Parameters.AddWithValue("@gd", DropDownList7.SelectedItem.Text);
                    cmd.Parameters.AddWithValue("@dd", dyy);
                    cmd.Parameters.AddWithValue("@mm", moh);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        enter = dr.GetValue(0).ToString();
                        full = dr.GetValue(1).ToString();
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
                    cmd = new SqlCommand("UPDATE [dbo].[Admins_register] SET [actual_hourss] = @hhr WHERE [Guidid]=@gd and [day]=@dd and [month]=@mm", sqlconn);
                    cmd.Parameters.AddWithValue("@gd", DropDownList7.SelectedItem.Text);
                    cmd.Parameters.AddWithValue("@dd", dyy);
                    cmd.Parameters.AddWithValue("@mm", moh);
                    cmd.Parameters.AddWithValue("@hhr", Math.Round(hhur, 2));
                    cmd.ExecuteNonQuery();
                    Close_sql();
                    Open_sql(); double oiu = 0; double poy = 0;
                    cmd = new SqlCommand("select  count (distinct day) from Admins_register where month='" + monthy + "'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        oiu = double.Parse(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                    Open_sql();
                    cmd = new SqlCommand("select sum (actual_hourss) from Admins_register where month='" + monthy + "' and guidid='" + DropDownList7.SelectedItem.Text + "'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        poy = double.Parse(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                    double zx = (poy / (oiu * 6)) * 50;
                    Open_sql();
                    cmd = new SqlCommand("update [inspection] set [Time_Management_total]='" + zx + "' where [ID]='" + DropDownList7.SelectedItem.Text + "'and month ='" + monthy + "'", sqlconn);
                    cmd.ExecuteNonQuery();
                    Close_sql();
                }
                if (CheckBox8.Checked == true)
                {
                    Open_sql();
                    cmd = new SqlCommand("update [Admins_register] set [actual_hourss]=@tm where [Guidid]=@gd  and [day]=@dd and [month]=@mm", sqlconn);
                    cmd.Parameters.AddWithValue("@tm", TextBox16.Text);
                    cmd.Parameters.AddWithValue("@gd", DropDownList7.SelectedItem.Text);
                    cmd.Parameters.AddWithValue("@dd", dyy);
                    cmd.Parameters.AddWithValue("@mm", moh);
                    cmd.ExecuteNonQuery();
                    Close_sql();
                    Open_sql(); double oiu = 0; double poy = 0;
                    cmd = new SqlCommand("select  count (distinct day) from Admins_register where month='" + monthy + "'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        oiu = double.Parse(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                    Open_sql();
                    cmd = new SqlCommand("select sum (actual_hourss) from Admins_register where month='" + monthy + "' and guidid='" + DropDownList7.SelectedItem.Text + "'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        poy = double.Parse(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                    double zx = (poy / (oiu * 6)) * 50;
                    Open_sql();
                    cmd = new SqlCommand("update [inspection] set [Time_Management_total]='" + zx + "' where [ID]='" + DropDownList7.SelectedItem.Text + "'and month ='" + monthy + "'", sqlconn);
                    Close_sql();
                }
                if (CheckBox9.Checked == true)
                {
                    Open_sql();
                    cmd = new SqlCommand("update [Admins_register] set [outt]='N' where [Guidid]=@gd  and [day]=@dd and [month]=@mm", sqlconn);
                    cmd.Parameters.AddWithValue("@gd", DropDownList7.SelectedItem.Text);
                    cmd.Parameters.AddWithValue("@dd", dyy);
                    cmd.Parameters.AddWithValue("@mm", moh);
                    cmd.ExecuteNonQuery();
                    Close_sql();
                }
                DataTable table = new DataTable();
                table.Columns.Add("id");
                table.Columns.Add("nm");
                table.Columns.Add("at");
                table.Columns.Add("dp");
                table.Columns.Add("dt");
                Open_sql();
                cmd = new SqlCommand("SELECT  dbo.Admins_register.Guidid, dbo.Admins.Name, dbo.Admins_register.enter, dbo.Admins_register.outt, dbo.Admins_register.actual_hourss FROM  dbo.Admins_register cross JOIN  dbo.Admins  where  dbo.Admins_register.Guidid= dbo.Admins.ID and  dbo.Admins_register.day ='" + dyy + "'and dbo.Admins_register.month='" + moh + "' and dbo.Admins_register.Guidid like N'GD%'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DataRow row = table.NewRow();
                    row["id"] = dr.GetValue(0).ToString();
                    row["nm"] = dr.GetValue(1).ToString();
                    row["at"] = dr.GetValue(2).ToString();
                    row["dp"] = dr.GetValue(3).ToString();
                    row["dt"] = dr.GetValue(4).ToString();
                    table.Rows.Add(row);
                }
                Close_sql();
                GridView6.DataSource = table;
                GridView6.DataBind();
                GridView6.Visible = true;



            }
        }
        #endregion
        #region Guides adminstration
        protected void DropDownList10_SelectedIndexChanged(object sender, EventArgs e)
        {
            CheckBox11.Visible = false;
            CheckBox105.Visible = false;
            GridView13.Visible = false;
            GridView7.Visible = false;
            GridView8.Visible = false;
            GridView9.Visible = false;
            GridView12.Visible = false;
            zee.Visible = false;
            string tsk = "", dttsk = "";
            string dayy = dateday();
            string monthy = datemon();
            string monthyy = datemon();
            string yeary = dateyear();
            double qs = double.Parse(dayy) + 1; string nday = Convert.ToString(qs);
            double sp = double.Parse(dayy) + 2; string nnday = Convert.ToString(sp);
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
            string dtenow = nday + "/" + monthy + "/" + yeary;
            string datnex = nnday + "/" + monthyy + "/" + yeary;
            string det = dayy + monthy;
            if (RadioButton11.Checked)
            {
                GridView7.Visible = false;
                taskdt.Text = "";
                {

                    {
                        cmd = new SqlCommand("select (Date)  from Guidtasks where DAte = '" + dtenow + "' and Guidid=@st  ", sqlconn);
                        Open_sql();
                        cmd.Parameters.AddWithValue("@st", DropDownList10.SelectedItem.Text);
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            tsk = (dr.GetValue(0).ToString());
                        }
                        Close_sql();
                        if (tsk == "")
                        {
                            cmd = new SqlCommand("select (Date)  from Guidtasks where DAte = '" + datnex + "' and Guidid=@st  ", sqlconn);
                            Open_sql();
                            cmd.Parameters.AddWithValue("@st", DropDownList10.SelectedItem.Text);
                            dr = cmd.ExecuteReader();
                            while (dr.Read())
                            {
                                tsk = (dr.GetValue(0).ToString());
                            }
                            Close_sql();
                        }

                        if (tsk != "")
                        {
                            taskdt.Visible = true;
                            taskdt.Text = "Scope has been added";
                            DataTable table = new DataTable();
                            table.Columns.Add("id");
                            table.Columns.Add("hw");
                            table.Columns.Add("cl");
                            table.Columns.Add("ls");
                            table.Columns.Add("nhw");
                            {
                                Open_sql();
                                cmd = new SqlCommand("select [Guidid], [Task1] , [Task2] , [Task3] ,[Task4] from Guidtasks where Date = '" + tsk + "' and Guidid=@st", sqlconn);
                                cmd.Parameters.AddWithValue("@st", DropDownList10.SelectedItem.Text);
                                dr = cmd.ExecuteReader();
                                while (dr.Read())
                                {
                                    DataRow row = table.NewRow();
                                    row["id"] = dr.GetValue(0).ToString();
                                    row["hw"] = dr.GetValue(1).ToString();
                                    row["cl"] = dr.GetValue(2).ToString();
                                    row["ls"] = dr.GetValue(3).ToString();
                                    row["nhw"] = dr.GetValue(4).ToString();
                                    table.Rows.Add(row);
                                }
                                Close_sql();
                                GridView8.DataSource = table;
                                GridView8.DataBind();
                                GridView8.Visible = true;
                            }

                        }
                        else if (tsk == "")
                        {
                            taskdt.Visible = true;
                            taskdt.Text = "Scope is missing";
                        }
                    }
                }
            }
            if (RadioButton10.Checked)
            {
                taskdt.Visible = false; taskdt0.Visible = false; ; taskdt1.Visible = false; ; taskdt2.Visible = false; ;
                taskdt.Text = "";

                if (DropDownList10.SelectedItem.Text == "Choose GD!")
                {
                    taskdt.Visible = true;
                    taskdt.Text = "You must select GD";
                }
                else if (DropDownList10.SelectedItem.Text != "Choose GD!")
                {
                    ListBox lis = new ListBox(); ListBox lig = new ListBox();
                    ListBox lits = new ListBox(); ListBox litg = new ListBox();
                    if (dateweek(-1).ToLower() == "friday")
                        cmd = new SqlCommand("SELECT distinct [GroupName] FROM [dbo].[Groups_table_dates] WHERE (Guidid=@id or evalid=@id) AND DayData='" + dateweek(-2).ToLower() + "'", sqlconn);
                    else
                        cmd = new SqlCommand("SELECT distinct [GroupName] FROM [dbo].[Groups_table_dates] WHERE (Guidid=@id or evalid=@id) AND DayData='" + dateweek(-1).ToLower() + "'", sqlconn);
                    cmd.Parameters.AddWithValue("@id", DropDownList10.SelectedItem.Text);
                    Open_sql();
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        lis.Items.Add(dr.GetValue(0).ToString());
                        lits.Items.Add(dr.GetValue(0).ToString());
                        lig.Items.Add(dr.GetValue(0).ToString());
                        litg.Items.Add(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                    cmd = new SqlCommand("SELECT [ID] FROM [dbo].[cheakCL] WHERE CGD=@dt", sqlconn);
                    cmd.Parameters.AddWithValue("@dt", datenow);
                    Open_sql();
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        lis.Items.Remove(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                    cmd = new SqlCommand("SELECT [ID] FROM [dbo].[cheakCL] WHERE HGD=@dt", sqlconn);
                    cmd.Parameters.AddWithValue("@dt", datenow);
                    Open_sql();
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        lits.Items.Remove(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                    cmd = new SqlCommand("SELECT [ID] FROM [dbo].[cheakCL] WHERE HD=@dt", sqlconn);
                    cmd.Parameters.AddWithValue("@dt", det);
                    Open_sql();
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        lig.Items.Remove(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                    cmd = new SqlCommand("SELECT [ID] FROM [dbo].[cheakCL] WHERE CD=@dt", sqlconn);
                    cmd.Parameters.AddWithValue("@dt", det);
                    Open_sql();
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        litg.Items.Remove(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                    int wq = lis.Items.Count; int qw = lits.Items.Count; int fw = lig.Items.Count; int qf = litg.Items.Count;

                    if (qw != 0 || wq != 0 || fw != 0 || qf != 0)
                    {
                        int[] arr = { wq, qw, fw, qf };
                        int arry = arr.Max();

                        DataTable table = new DataTable();
                        table.Columns.Add("hw");
                        table.Columns.Add("cl");
                        table.Columns.Add("hwav");
                        table.Columns.Add("clav");
                        for (int i = 0; i < arry; i++)
                        {
                            DataRow row = table.NewRow();
                            if (i < lits.Items.Count)
                                row["hw"] = lits.Items[i].Text;
                            else
                                row["hw"] = "";
                            if (i < lis.Items.Count)
                                row["cl"] = lis.Items[i].Text;
                            else
                                row["cl"] = "";
                            if (i < lig.Items.Count)
                                row["hwav"] = lig.Items[i].Text;
                            else
                                row["hwav"] = "";
                            if (i < litg.Items.Count)
                                row["clav"] = litg.Items[i].Text;
                            else
                                row["clav"] = "";
                            table.Rows.Add(row);
                            GridView13.DataSource = table;
                            GridView13.DataBind();
                            GridView13.Visible = true;
                        }
                        taskdt.Visible = true; taskdt0.Visible = true; taskdt1.Visible = true; taskdt2.Visible = true;
                        taskdt.Text = "Guide has :(" + wq + ")' HW ' "; taskdt0.Text = "Guide has :(" + qw + ")' CL ' ";
                        taskdt1.Text = "Admin has :(" + fw + ")' HW ' "; taskdt2.Text = "Admin has :(" + wq + ")' CL ' ";
                    }
                    else if (qw == 0 && wq == 0 && fw == 0 && qf == 0)
                    {
                        taskdt.Visible = true;
                        taskdt.Text = "You can evaluate now";
                        string grp = "";
                        cmd = new SqlCommand("SELECT  top 1 [GroupName] FROM Groups_table_dates WHERE DayData=@dy and ([Guidid]='" + DropDownList10.SelectedItem.Text + "'or evalid='" + DropDownList10.SelectedItem.Text + "') ", sqlconn);
                        cmd.Parameters.AddWithValue("@dy", lblday.Text);
                        Open_sql();
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            grp = (dr.GetValue(0).ToString());
                        }
                        Close_sql();
                        string gh = ""; string gc = ""; double lm = 0, nm = 0; string cv = "";
                        cmd = new SqlCommand("SELECT  [admincheakHW] , [admincheakCL] from  HW_CLASS_cheak_increment where groupid='" + grp + "'", sqlconn);
                        Open_sql();
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            gh = dr.GetValue(0).ToString();
                            gc = dr.GetValue(1).ToString();
                        }
                        Close_sql();
                        Open_sql(); string yu = "";
                        cmd = new SqlCommand("select  note" + gh + " from inspection where ID='" + DropDownList10.SelectedItem.Text + "' and month='" + monthy + "'", sqlconn);
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            yu = dr.GetValue(0).ToString();
                        }
                        Close_sql();
                        cmd = new SqlCommand("select [inc] from [inspection] where [ID]='" + DropDownList10.SelectedItem.Text + "' and [month]='" + monthy + "'", sqlconn);
                        Open_sql();
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            cv = dr.GetValue(0).ToString();
                        }
                        Close_sql();
                        Label60.Text = Convert.ToString(double.Parse(cv));
                        lm = double.Parse(evnr.Text);
                        string ml = Convert.ToString(lm);
                        nm = double.Parse(evnr.Text);
                        string mn = Convert.ToString(nm);
                        double of = 0;
                        of = (double.Parse(gh));
                        if (lm == 0)
                        {
                            taskdt.Text = "No Score ha been observe";
                        }
                        if (yu != "")
                        {
                            taskdt.Text = "guide evaluation is done";
                        }
                        else
                        {

                            DataTable tbleee = new DataTable();
                            tbleee.Columns.Add("gr");
                            tbleee.Columns.Add("hw");
                            tbleee.Columns.Add("cl");
                            tbleee.Columns.Add("hwav");
                            tbleee.Columns.Add("clav");
                            Open_sql();
                            cmd = new SqlCommand("select [gid] , [h" + cv + "],[c" + cv + "],[hav],[cav] from groups_avg where [month]= '" + monthy + "' and ([guide]='" + DropDownList10.SelectedItem.Text + "'or eval= '" + DropDownList10.SelectedItem.Text + "')", sqlconn);
                            dr = cmd.ExecuteReader();
                            while (dr.Read())
                            {
                                DataRow row = tbleee.NewRow();
                                row["gr"] = dr.GetValue(0).ToString();
                                row["hw"] = Math.Round((double.Parse(dr.GetValue(1).ToString()) * 10), 2) + "%";
                                row["cl"] = Math.Round((double.Parse(dr.GetValue(2).ToString()) * 10), 2) + "%";
                                row["hwav"] = Math.Round(((double.Parse(dr.GetValue(3).ToString())) * 10), 2) + "%";
                                row["clav"] = Math.Round(((double.Parse(dr.GetValue(4).ToString()) * 10)), 2) + "%";
                                tbleee.Rows.Add(row);
                            }
                            Close_sql();
                            GridView7.DataSource = tbleee;
                            GridView7.DataBind();
                            GridView7.Visible = true;
                            editee.Visible = true;
                            CheckBox105.Visible = true;
                            CheckBox11.Visible = true;
                        }
                    }
                }
            }
        }
        protected void RadioButton11_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox11.Visible = false;
            CheckBox105.Visible = false;
            taskdt.Visible = false; taskdt0.Visible = false; ; taskdt1.Visible = false; ; taskdt2.Visible = false; ;
            GridView7.Visible = false; GridView8.Visible = false; GridView9.Visible = false; GridView12.Visible = false;
            Label38.Text = "";
            taskdt.Text = "";
            zee.Visible = false;
            DropDownList10.Items.Clear();
            DropDownList10.Items.Add("Choose GD!");
            string dday = dateday();
            string dmonth = datemon();
            ListBox lid = new ListBox();
            if (dateweek(-1).ToLower() == "friday")
                lblday.Text = dateweek(-2).ToLower();
            else
                lblday.Text = dateweek(-1).ToLower();
            cmd = new SqlCommand("select id from Admins where id like N'GD%' ", sqlconn);
            Open_sql();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                DropDownList10.Items.Add(dr.GetValue(0).ToString());
                lid.Items.Add(dr.GetValue(0).ToString());
            }
            Close_sql();
            DropDownList10.Visible = true;
            Label60.Text = "";


        }
        protected void RadioButton10_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox11.Visible = false;
            CheckBox105.Visible = false;
            taskdt.Visible = false; taskdt0.Visible = false; ; taskdt1.Visible = false; ; taskdt2.Visible = false; ;
            GridView7.Visible = false; GridView8.Visible = false; GridView9.Visible = false; GridView12.Visible = false;
            Label38.Text = "";
            zee.Visible = false;
            taskdt.Text = "";
            DropDownList10.Items.Clear();
            DropDownList10.Items.Add("Choose GD!");
            string dday = dateday();
            string dmonth = datemon();
            ListBox lid = new ListBox();

            if (dateweek(-1).ToLower() == "friday")
                lblday.Text = dateweek(-2).ToLower();
            else
                lblday.Text = dateweek(-1).ToLower();
            if (dateweek(-1).ToLower() == "friday")
                cmd = new SqlCommand("SELECT  distinct[Guidid] FROM [dbo].[Groups_table_dates] WHERE DayData='" + dateweek(-2).ToLower() + "'", sqlconn);
            else
                cmd = new SqlCommand("SELECT distinct[Guidid] FROM [dbo].[Groups_table_dates] WHERE DayData='" + dateweek(-1).ToLower() + "'", sqlconn);
            Open_sql();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                DropDownList10.Items.Add(dr.GetValue(0).ToString());
                lid.Items.Add(dr.GetValue(0).ToString());
            }
            Close_sql();
            if (dateweek(-1).ToLower() == "friday")
                cmd = new SqlCommand("SELECT  distinct[evalid] FROM [dbo].[Groups_table_dates] WHERE DayData='" + dateweek(-2).ToLower() + "'and Guidid not like  evalid", sqlconn);
            else
                cmd = new SqlCommand("SELECT distinct[evalid] FROM [dbo].[Groups_table_dates] WHERE DayData='" + dateweek(-1).ToLower() + "'and Guidid not like  evalid", sqlconn);
            Open_sql();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                DropDownList10.Items.Add(dr.GetValue(0).ToString());
                lid.Items.Add(dr.GetValue(0).ToString());
            }
            Close_sql();
            Open_sql(); string mnb = "";
            cmd = new SqlCommand("select top 1 (GroupName) from [Groups_table_dates] where [DayData]='" + lblday.Text + "'", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                mnb = dr.GetValue(0).ToString();
            }
            Close_sql();
            Open_sql(); string hgj = ""; double tyu = 0;

            cmd = new SqlCommand("select [guidecheakCL] from [HW_CLASS_cheak_increment] where [groupid]='" + mnb + "'", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                hgj = dr.GetValue(0).ToString();
            }
            Close_sql();
            if (double.Parse(hgj) < 10)
            {
                tyu = double.Parse(hgj) - 1;

            }
            if (double.Parse(hgj) == 10)
            {
                ListBox nbv = new ListBox();
                string pl = ""; string zxc = monthyrv(Convert.ToInt16(dmonth));
                Open_sql();
                cmd = new SqlCommand("select  distinct (id) from inspection where date9 not like''and month = '" + dmonth + "'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lid.Items.Remove(dr.GetValue(0).ToString());
                }
                Close_sql();
                if (lid.Items.Count > 0)
                    tyu = double.Parse(hgj) ;
                else if (lid.Items.Count == 0)
                    tyu = double.Parse(hgj);
            }
            evnr.Text = Convert.ToString(tyu);

            if (tyu == 0)
            {
                taskdt.Text = "No work has observe";
            }
            else
            {
                Open_sql();
                cmd = new SqlCommand("select  distinct (id) from inspection where date" + tyu + " not like''and month = '" + dmonth + "'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DropDownList10.Items.Remove(dr.GetValue(0).ToString());
                }
                Close_sql();
            }
            DropDownList10.Visible = true;
            Label60.Text = "";

        }
        protected void CheckBox11_CheckedChanged(object sender, EventArgs e)
        {
            GridView12.Visible = false;
            zee.Visible = false;
            Label38.Text = "";
            CheckBox105.Checked = false;
            if (CheckBox11.Checked == true)
            {
                GridView12.Visible = false;
                DataTable table = new DataTable();
                table.Columns.Add("gr");
                table.Columns.Add("sd");
                table.Columns.Add("ow");
                Open_sql();
                cmd = new SqlCommand("select [tecn] ,[admin] ,[office] from [evaluation]", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DataRow row = table.NewRow();
                    row["gr"] = dr.GetValue(0).ToString();
                    row["sd"] = dr.GetValue(1).ToString();
                    row["ow"] = dr.GetValue(2).ToString();
                    DropDownList11.Items.Add(dr.GetValue(0).ToString());
                    table.Rows.Add(row);
                }
                Close_sql();
                GridView9.DataSource = table;
                GridView9.DataBind();
                GridView9.Visible = true;
                Button11.Visible = true;

            }
            if (CheckBox11.Checked != true)
            {
                GridView9.Visible = false;
                CheckBox105.Checked = false;
                GridView12.Visible = false;
                zee.Visible = false;
            }
        }
        protected void Button11_Click(object sender, EventArgs e)
        {
            string dayy = dateday();
            string monthy = datemon();
            string yeary = dateyear();
            string datenow = dayy + "/" + monthy + "/" + yeary; string mnb = ""; string hgj = ""; double tyu = 0;
            Open_sql();
            cmd = new SqlCommand("select top 1 (GroupName) from [Groups_table_dates] where [guidid]='" + DropDownList10.SelectedItem.Text + "'and [DayData]='" + lblday.Text + "'", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                mnb = dr.GetValue(0).ToString();
            }
            Close_sql();
            Open_sql();
            cmd = new SqlCommand("select [admincheakHW] from [HW_CLASS_cheak_increment] where [groupid]='" + mnb + "'", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                hgj = dr.GetValue(0).ToString();
            }
            Close_sql();
            tyu = double.Parse(evnr.Text);
            string uyt = Convert.ToString(tyu);
            string zxcv = "";
            if (TextBox17.Text == "")
            {
                zxcv = "لا توجد ملاحظات ";
            }
            else if (TextBox17.Text != "")
            {
                zxcv = TextBox17.Text;
            }

            Open_sql();
            cmd = new SqlCommand("update [dbo].[inspection] set technician" + Label60.Text + "='" + Label35.Text + "' , Class_management" + Label60.Text + "='" + Label36.Text + "' , hard" + Label60.Text + "='" + Label39.Text + "',note" + Label60.Text + "=N'" + zxcv + "',[date" + Label60.Text + "]='" + datenow + "' where [ID]='" + DropDownList10.SelectedItem.Text + "'and [month]='" + monthy + "'", sqlconn);
            cmd.ExecuteNonQuery();
            Close_sql();
            Open_sql();
            cmd = new SqlCommand("update [inspection] set [technician_total]=([technician1]+[technician2]+[technician3]+[technician4]+[technician5]+[technician6]+[technician7]+[technician8]+[technician9]+[technician10]) where [month]='" + monthy + "'and [ID]='" + DropDownList10.SelectedItem.Text + "'", sqlconn);
            cmd.ExecuteNonQuery();
            Close_sql();
            Open_sql();
            cmd = new SqlCommand("update [inspection] set [hard_total]=([hard1]+[hard2]+[hard3]+[hard4]+[hard5]+[hard6]+[hard7]+[hard8]+[hard9]+[hard10]) where [month]='" + monthy + "'and [ID]='" + DropDownList10.SelectedItem.Text + "'", sqlconn);
            cmd.ExecuteNonQuery();
            Close_sql();
            Open_sql();
            cmd = new SqlCommand("update [inspection] set [Class_management_total]=([Class_management1]+[Class_management2]+[Class_management3]+[Class_management4]+[Class_management5]+[Class_management6]+[Class_management7]+[Class_management8]+[Class_management9]+[Class_management10]) where [month]='" + monthy + "'and [ID]='" + DropDownList10.SelectedItem.Text + "'", sqlconn);
            cmd.ExecuteNonQuery();
            Close_sql();
            Open_sql();
            cmd = new SqlCommand("update [inspection] set [total]=([technician_total]+[Class_management_total]+[hard_total]+[Time_Management_total]) where [month]='" + monthy + "' and [ID]='" + DropDownList10.SelectedItem.Text + "'", sqlconn);
            cmd.ExecuteNonQuery();
            Close_sql();
            string qwe = Convert.ToString(double.Parse(Label60.Text) + 1);
            Open_sql();
            cmd = new SqlCommand("update [inspection] set [inc]='" + qwe + "' where [month]='" + monthy + "' and [ID]='" + DropDownList10.SelectedItem.Text + "'", sqlconn);
            cmd.ExecuteNonQuery();
            Close_sql();
            zee.Visible = false;
            GridView7.Visible = false;
            GridView12.Visible = false;
            CheckBox105.Visible = false;
            CheckBox11.Checked = false;
            RadioButton10.Checked = false;
            RadioButton11.Checked = false;
            GridView9.Visible = false;
            DropDownList10.Visible = false;

        }
        protected void RadioButton12_CheckedChanged(object sender, EventArgs e)
        {

            /*   if (RadioButton12.Checked)
               {
                   GridView9.Visible = false;
                   Label38.Text = "";
                   //
                   if (CheckBox11.Checked == true)
                   {
                       ListBox dfg = new ListBox();
                       for (int i = 0; i < 5; i++)
                       {
                           if (((CheckBox)GridView9.Rows[i].FindControl("CheckBox101")).Checked == true)
                           {
                               dfg.Items.Add("1");
                           }
                       }
                       int avd = 5 - dfg.Items.Count;
                       Label35.Text = Convert.ToString(avd);


                       ListBox afc = new ListBox();
                       for (int i = 0; i < 5; i++)
                       {
                           if (((CheckBox)GridView9.Rows[i].FindControl("CheckBox102")).Checked == true)
                           {
                               afc.Items.Add("1");
                           }
                       }
                       int zsd = 5 - afc.Items.Count;
                       Label36.Text = Convert.ToString(zsd);


                       ListBox gfc = new ListBox();
                       for (int i = 0; i < 5; i++)
                       {
                           if (((CheckBox)GridView9.Rows[i].FindControl("CheckBox103")).Checked == true)
                           {
                               gfc.Items.Add("1");
                           }
                       }
                       int asd = 5 - gfc.Items.Count;
                       Label39.Text = Convert.ToString(asd);
                   }
                   DataTable table = new DataTable();
                   table.Columns.Add("id");
                   table.Columns.Add("te");
                   table.Columns.Add("ca");
                   table.Columns.Add("ow");
                   DataRow row = table.NewRow();
                   row["id"] = "Score";
                   row["te"] = Label35.Text;
                   row["ca"] = Label36.Text;
                   row["ow"] = Label39.Text;
                   table.Rows.Add(row);
                   GridView12.DataSource = table;
                   GridView12.DataBind();
                   GridView12.Visible = true;
               }
               zee.Visible = true;*/
        }
        protected void CheckBox105_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox105.Checked == true)
            {
                // GridView9.Visible = false;
                Label38.Text = "";
                TextBox17.Text = "";
                if (CheckBox11.Checked == true)
                {
                    ListBox dfg = new ListBox();
                    for (int i = 0; i < 5; i++)
                    {
                        if (((CheckBox)GridView9.Rows[i].FindControl("CheckBox101")).Checked == true)
                        {
                            dfg.Items.Add("1");
                        }
                    }
                    int avd = 5 - dfg.Items.Count;
                    Label35.Text = Convert.ToString(avd);


                    ListBox afc = new ListBox();
                    for (int i = 0; i < 5; i++)
                    {
                        if (((CheckBox)GridView9.Rows[i].FindControl("CheckBox102")).Checked == true)
                        {
                            afc.Items.Add("1");
                        }
                    }
                    int zsd = 5 - afc.Items.Count;
                    Label36.Text = Convert.ToString(zsd);


                    ListBox gfc = new ListBox();
                    for (int i = 0; i < 5; i++)
                    {
                        if (((CheckBox)GridView9.Rows[i].FindControl("CheckBox103")).Checked == true)
                        {
                            gfc.Items.Add("1");
                        }
                    }
                    int asd = 5 - gfc.Items.Count;
                    Label39.Text = Convert.ToString(asd);

                    DataTable table = new DataTable();
                    table.Columns.Add("id");
                    table.Columns.Add("te");
                    table.Columns.Add("ca");
                    table.Columns.Add("ow");
                    DataRow row = table.NewRow();
                    row["id"] = "Score";
                    row["te"] = Label35.Text;
                    row["ca"] = Label36.Text;
                    row["ow"] = Label39.Text;
                    table.Rows.Add(row);
                    GridView12.DataSource = table;
                    GridView12.DataBind();
                    GridView12.Visible = true;
                }
                zee.Visible = true;
            }
            if (CheckBox105.Checked == false)
            {
                DropDownList11.Visible = false;
                GridView12.Visible = false;
                zee.Visible = false;
            }
        }
        #endregion
        #region Guides review
        protected void DropDownList12_SelectedIndexChanged(object sender, EventArgs e)
        {
            string monthy = datemon();
            DataTable table = new DataTable();
            table.Columns.Add("id");
            table.Columns.Add("te");

            for (int i = 1; i <= 10; i++)
            {
                cmd = new SqlCommand("select [note" + i + "] from [inspection] where [ID] ='" + DropDownList12.SelectedItem.Text + "' and month='" + monthy + "' ", sqlconn);
                Open_sql();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DataRow row = table.NewRow();
                    row["id"] = i;
                    row["te"] = dr.GetValue(0).ToString();
                    table.Rows.Add(row);
                }
                Close_sql();
            }

            GridView11.DataSource = table;
            GridView11.DataBind();
            GridView11.Visible = true;
        }
        #endregion
        # region monthly report
        protected void DropDownList13_SelectedIndexChanged(object sender, EventArgs e)
        {
            string dayy = dateday();
            string monthy = datemon();
            string yeary = dateyear();
            string datenow = dayy + "/" + monthy + "/" + yeary;
            Open_sql(); double fc = 0; ListBox cv = new ListBox(); int fg = 1;
            cmd = new SqlCommand("select distinct(day) from [Admins_register] where [month]='" + DropDownList13.SelectedItem.Text + "'", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                cv.Items.Add(dr.GetValue(0).ToString());
            }
            Close_sql();
            fg = cv.Items.Count;
            DataTable table = new DataTable();
            table.Columns.Add("id");
            table.Columns.Add("te");
            table.Columns.Add("cl");
            table.Columns.Add("ow");
            table.Columns.Add("at");
            table.Columns.Add("tot");
            Open_sql();
            cmd = new SqlCommand("select [ID], [technician_total] ,[Class_management_total],[hard_total],[Time_Management_total] from [inspection] where [month]='" + DropDownList13.SelectedItem.Text + "'", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                DataRow row = table.NewRow();
                row["id"] = dr.GetValue(0).ToString();
                row["te"] = Math.Round(((double.Parse(dr.GetValue(1).ToString()) / 50) * 100), 2) + "%";
                row["cl"] = Math.Round(((double.Parse(dr.GetValue(2).ToString()) / 50) * 100), 2) + "%";
                row["ow"] = Math.Round(((double.Parse(dr.GetValue(3).ToString()) / 50) * 100), 2) + "%";
                row["at"] = Math.Round(((double.Parse(dr.GetValue(4).ToString()) / 50) * 100), 2) + "%";
                row["tot"] = Math.Round((((((double.Parse(dr.GetValue(4).ToString()))) + ((double.Parse(dr.GetValue(1).ToString()))) + ((double.Parse(dr.GetValue(2).ToString()))) + ((double.Parse(dr.GetValue(3).ToString())))) / 200) * 100), 2) + "%";
                table.Rows.Add(row);
            }
            Close_sql();
            GridView17.DataSource = table;
            GridView17.DataBind();
            GridView17.Visible = true;
        }

        #endregion
        #region Payment
        protected void chfeespicial_CheckedChanged(object sender, EventArgs e)
        {
            txtfeeid.Text = "";
            lblfeename.Text = "";
            txtfeespicial.Text = "";
            txtspicialvalue.Text = "";
            txtfeevalue.Text = "";
            lblspicialfeeerror.Text = "";
            lblfeesvalues.Text = "";
            lblfeeerror.Text = "";
            lsfeevalues.Items.Clear();
            lsfeevalues.Visible = false;
            btnfeepay1.Visible = false;
            btnfeepay2.Visible = false;
            btnfeeconfirm1.Visible = false;
            btnfeeconfirm2.Visible = false;
            btnfeepaycancel.Visible = false;
            btnspicialpaycancel.Visible = false;
            btnfeespicialconfirm.Visible = false;
            btnfeespicialpay.Visible = false;
            if (chfeespicial.Checked)
            {
                trfeemain1.Visible = false;
                trfeemain2.Visible = false;
                trfeemain3.Visible = false;
                trspicial1.Visible = true;
                trspicial2.Visible = true;
                trspicial3.Visible = true;
                btnfeespicialpay.Visible = true;
            }
            else
            {
                trfeemain1.Visible = true;
                trfeemain2.Visible = true;
                trfeemain3.Visible = true;
                trspicial1.Visible = false;
                trspicial2.Visible = false;
                trspicial3.Visible = false;
            }
        }
        protected void lsfeevalues_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsfeevalues.SelectedIndex != 0)
            {
                int feevalue = 0;
                double allfees = 0;
                int feesvalue = -1, Spfeevalue = -1, Spstfeevalue = -1;
                char[] splid = Split(txtfeeid.Text.ToLower());
                string gid = splid[0].ToString() + splid[1].ToString() + splid[2].ToString();
                Open_sql();
                cmd = new SqlCommand("SELECT [feevalue] FROM [dbo].[free_spcial_fee] where ID=@st", sqlconn);
                cmd.Parameters.AddWithValue("@st", txtfeeid.Text.ToLower());
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Spstfeevalue = int.Parse(dr.GetValue(0).ToString());
                }
                Close_sql();
                Open_sql();
                cmd = new SqlCommand("SELECT [Value] FROM [dbo].[FeesValue] WHERE Grade=@st", sqlconn);
                cmd.Parameters.AddWithValue("@st", gid);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    feesvalue = int.Parse(dr.GetValue(0).ToString());
                }
                Close_sql();
                if (listmonthfees.Items.Count > 0)
                    for (int i = 0; i < lsfeevalues.SelectedIndex; i++)
                    {
                        if (Spstfeevalue > -1)
                            feevalue = Spstfeevalue;
                        else
                        {
                            Open_sql();
                            cmd = new SqlCommand("SELECT [Value] FROM [dbo].[Specialfeesvalue] where [Grade]=@st and [month]=@mn", sqlconn);
                            cmd.Parameters.AddWithValue("@st", gid);
                            cmd.Parameters.AddWithValue("@mn", listmonthfees.Items[i].ToString());
                            dr = cmd.ExecuteReader();
                            while (dr.Read())
                            {
                                Spfeevalue = int.Parse(dr.GetValue(0).ToString());
                            }
                            Close_sql();
                            if (Spfeevalue > -1)
                                feevalue = Spfeevalue;
                            else
                                feevalue = feesvalue;
                        }
                        if (liststfeday.Items[i].ToString() == "0")
                            allfees = allfees + double.Parse(feevalue.ToString());
                        else
                        {
                            double feevalday = double.Parse(feevalue.ToString()) / 30;
                            double feeval_days = double.Parse(liststfeday.Items[i].ToString());
                            double fevl = feeval_days * feevalday;
                            allfees = allfees + Math.Ceiling(fevl);
                        }
                    }
                lblfeesvalues.Text = allfees.ToString();
                btnfeepay1.Visible = false;
                btnfeepay2.Visible = true;
                btnfeeconfirm1.Visible = false;
                btnfeeconfirm2.Visible = false;
                btnfeepaycancel.Visible = false;
                lblfeeerror.Text = "قيمه المبلغ هي : " + lblfeesvalues.Text;
            }
        }
        protected void btnfeespicialconfirm_Click(object sender, EventArgs e)
        {
            try
            {
                string dayy = dateday();
                string monthy = datemon();
                string yeary = dateyear();
                string datenow = dayy + "/" + monthy + "/" + yeary;
                if (int.Parse(txtspicialvalue.Text) > 0)
                {
                    Open_sql();
                    cmd = new SqlCommand("INSERT INTO [dbo].[daylyfees] ([STid],[name],[value],[monthcount],[date]) VALUES(@st,@sn,@vl,@mn,@dt)", sqlconn);
                    cmd.Parameters.AddWithValue("@st", "SPL00");
                    cmd.Parameters.AddWithValue("@sn", "دفع خاص");
                    cmd.Parameters.AddWithValue("@vl", int.Parse(txtspicialvalue.Text));
                    cmd.Parameters.AddWithValue("@mn", 1);
                    cmd.Parameters.AddWithValue("@dt", datenow);
                    cmd.ExecuteNonQuery();
                    Close_sql();
                    Open_sql();
                    cmd = new SqlCommand("INSERT INTO [dbo].[Special_fee] ([value],[note],[date]) VALUES(@vl,@nt,@dt)", sqlconn);
                    cmd.Parameters.AddWithValue("@vl", int.Parse(txtspicialvalue.Text));
                    cmd.Parameters.AddWithValue("@nt", richTextBox1.Text);
                    cmd.Parameters.AddWithValue("@dt", datenow);
                    if (cmd.ExecuteNonQuery() > 0)
                    {
                        lblspicialfeeerror.Text = "تم تسديد القيمه";
                    }
                    Close_sql();
                    richTextBox1.Text = string.Empty;
                    txtspicialvalue.Text = string.Empty;
                }
                else
                {
                    lblspicialfeeerror.Text = "برجاء ادخال فيمه صحيحه";
                }
            }
            catch
            {
                lblspicialfeeerror.Text = "برجاء ادخال البيانات صحيحه";
            }
        }
        protected void btnspicialpaycancel_Click(object sender, EventArgs e)
        {
            txtfeespicial.Text = "";
            txtspicialvalue.Text = "";
            lblspicialfeeerror.Text = "";
            btnspicialpaycancel.Visible = false;
            btnfeespicialconfirm.Visible = false;
            btnfeespicialpay.Visible = false;
        }
        protected void txtfeeid_TextChanged(object sender, EventArgs e)
        {
            string dayy = dateday();
            string monthy = datemon();
            string yeary = dateyear();
            string datenow = dayy + "/" + monthy + "/" + yeary;
            listmonthfees.Items.Clear();
            liststfeday.Items.Clear();
            lsfeevalues.Items.Clear();
            lsfeevalues.Visible = false;
            lsfeevalues.Items.Add("اختر عدد الاشهر");
            int feevalue = 0;
            string stname = "";
            int monthindex = 1;
            double allfees = 0;
            int feesvalue = -1, Spfeevalue = -1, Spstfeevalue = -1;
            if (chfeespicial.Checked == false)
            {
                richTextBox1.Visible = false;
                if (txtfeeid.Text.Length == 5)
                {
                    string startprog = "";
                    Open_sql();
                    cmd = new SqlCommand("SELECT [comand_value] FROM [dbo].[Setting] where [comand_name]='start_date'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        startprog = dr.GetValue(0).ToString();
                    }
                    Close_sql();
                    string stdateent = "null";
                    Open_sql();
                    cmd = new SqlCommand("SELECT [Date],[Name] FROM [dbo].[ST_Data] WHERE ID=@st", sqlconn);
                    cmd.Parameters.AddWithValue("@st", txtfeeid.Text.ToLower());
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        stdateent = dr.GetValue(0).ToString();
                        stname = dr.GetValue(1).ToString();
                    }
                    Close_sql();
                    lblfeename.Text = stname;
                    if (stdateent != "null")
                    {
                        if (DateTime.Compare(DateTime.Parse(datenow, new CultureInfo("en-GB")), DateTime.Parse(startprog, new CultureInfo("en-GB"))) >= 0)
                        {
                            if (DateTime.Compare(DateTime.Parse(stdateent, new CultureInfo("en-GB")), DateTime.Parse(startprog, new CultureInfo("en-GB"))) < 0)
                                stdateent = startprog;
                            char[] splid = Split(txtfeeid.Text.ToLower());
                            string gid = splid[0].ToString() + splid[1].ToString() + splid[2].ToString();
                            Open_sql();
                            cmd = new SqlCommand("SELECT [feevalue] FROM [dbo].[free_spcial_fee] where ID=@st", sqlconn);
                            cmd.Parameters.AddWithValue("@st", txtfeeid.Text.ToLower());
                            dr = cmd.ExecuteReader();
                            while (dr.Read())
                            {
                                Spstfeevalue = int.Parse(dr.GetValue(0).ToString());
                            }
                            Close_sql();
                            Open_sql();
                            cmd = new SqlCommand("SELECT [Value] FROM [dbo].[FeesValue] WHERE Grade=@st", sqlconn);
                            cmd.Parameters.AddWithValue("@st", gid);
                            dr = cmd.ExecuteReader();
                            while (dr.Read())
                            {
                                feesvalue = int.Parse(dr.GetValue(0).ToString());
                            }
                            Close_sql();
                            for (int i = Monthy(DateTime.Parse(stdateent, new CultureInfo("en-GB")).Month); i < Monthy(int.Parse(monthy, new CultureInfo("en-GB"))) + 1; i++)
                            {
                                Open_sql();
                                cmd = new SqlCommand("SELECT [mony],[dayleft] FROM [dbo].[" + monthyrv(i) + "_Data] WHERE ID=@st", sqlconn);
                                cmd.Parameters.AddWithValue("@st", txtfeeid.Text.ToLower());
                                dr = cmd.ExecuteReader();
                                while (dr.Read())
                                {
                                    if (dr.GetValue(0).ToString() == "N")
                                    {
                                        listmonthfees.Items.Add(Monthyret(i).ToString());
                                        liststfeday.Items.Add(dr.GetValue(1).ToString());
                                    }
                                }
                                Close_sql();
                            }
                            if (listmonthfees.Items.Count > 0)
                                for (int i = 0; i < listmonthfees.Items.Count; i++)
                                {
                                    if (Spstfeevalue > -1)
                                        feevalue = Spstfeevalue;
                                    else
                                    {
                                        Open_sql();
                                        cmd = new SqlCommand("SELECT [Value] FROM [dbo].[Specialfeesvalue] where [Grade]=@st and [month]=@mn", sqlconn);
                                        cmd.Parameters.AddWithValue("@st", gid);
                                        cmd.Parameters.AddWithValue("@mn", listmonthfees.Items[i].ToString());
                                        dr = cmd.ExecuteReader();
                                        while (dr.Read())
                                        {
                                            Spfeevalue = int.Parse(dr.GetValue(0).ToString());
                                        }
                                        Close_sql();
                                        if (Spfeevalue > -1)
                                            feevalue = Spfeevalue;
                                        else
                                            feevalue = feesvalue;
                                    }
                                    if (liststfeday.Items[i].ToString() == "0")
                                    {
                                        allfees = allfees + double.Parse(feevalue.ToString());
                                        lsfeevalues.Items.Add(month_fee(monthindex));
                                        monthindex++;
                                    }
                                    else
                                    {
                                        double feevalday = double.Parse(feevalue.ToString()) / 30;
                                        double feeval_days = double.Parse(liststfeday.Items[i].ToString());
                                        double fevl = feeval_days * feevalday;
                                        allfees = allfees + Math.Ceiling(fevl);
                                        lsfeevalues.Items.Add(month_fee(monthindex));
                                        monthindex++;
                                    }
                                }
                            btnfeepay1.Visible = false;
                            btnfeepay2.Visible = false;
                            btnfeeconfirm1.Visible = false;
                            btnfeeconfirm2.Visible = false;
                            btnfeepaycancel.Visible = false;
                            if (lsfeevalues.Items.Count < 3)
                            {
                                btnfeepay1.Visible = true;
                            }
                            if (allfees > 0)
                            {
                                txtfeevalue.Text = allfees.ToString();
                                if (lsfeevalues.Items.Count > 2)
                                {
                                    lsfeevalues.Visible = true;
                                }
                                lblfeeerror.Text = "";
                            }
                            else
                            {
                                lblfeeerror.Text = "لا توجد اي مستحقات?";
                                btnfeepay1.Visible = false;
                                btnfeepay2.Visible = false;
                            }
                        }
                        else
                        {
                            lblfeeerror.Text = "لا توجد اي مستحقات";
                            btnfeepay1.Visible = false;
                            btnfeepay2.Visible = false;
                        }
                    }
                    else
                    {
                        lblfeename.Text = "";
                    }
                }
                else
                {
                    lblfeename.Text = "";
                    lsfeevalues.Items.Clear();
                    liststfeday.Items.Clear();
                    txtfeevalue.Text = "";
                    btnfeepay1.Visible = false;
                    btnfeepay2.Visible = false;
                    btnfeeconfirm1.Visible = false;
                    btnfeeconfirm2.Visible = false;
                    btnfeepaycancel.Visible = false;
                    lsfeevalues.Items.Add("اختر عدد الاشهر");
                }
            }
        }
        protected void btnfeeconfirm1_Click(object sender, EventArgs e)
        {
            string dayy = dateday();
            string monthy = datemon();
            string yeary = dateyear();
            string datenow = dayy + "/" + monthy + "/" + yeary;
            int index = 0;
            string startprog = "";
            Open_sql();
            cmd = new SqlCommand("SELECT [comand_value] FROM [dbo].[Setting] where [comand_name]='start_date'", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                startprog = dr.GetValue(0).ToString();
            }
            Close_sql();
            string stdateent = "null";
            Open_sql();
            cmd = new SqlCommand("SELECT [Date] FROM [dbo].[ST_Data] WHERE ID=@st", sqlconn);
            cmd.Parameters.AddWithValue("@st", txtfeeid.Text.ToLower());
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                stdateent = dr.GetValue(0).ToString();
            }
            Close_sql();
            int[] monthnum = new int[12];
            if (DateTime.Compare(DateTime.Parse(stdateent, new CultureInfo("en-GB")), DateTime.Parse(startprog, new CultureInfo("en-GB"))) < 0)
                stdateent = startprog;
            for (int i = Monthy(DateTime.Parse(stdateent, new CultureInfo("en-GB")).Month); i < Monthy(int.Parse(monthy)) + 1; i++)
            {
                Open_sql();
                cmd = new SqlCommand("SELECT [mony] FROM [dbo].[" + monthyrv(i) + "_Data] WHERE ID=@st", sqlconn);
                cmd.Parameters.AddWithValue("@st", txtfeeid.Text.ToLower());
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    if (dr.GetValue(0).ToString() == "N")
                    {
                        index = i;
                        break;
                    }
                }
                Close_sql();
            }
            if (index > 0)
            {
                Open_sql();
                cmd = new SqlCommand("UPDATE [dbo].[" + monthyrv(index) + "_Data] SET [mony] = @dy WHERE ID=@st", sqlconn);
                cmd.Parameters.AddWithValue("@st", txtfeeid.Text);
                cmd.Parameters.AddWithValue("@dy", "Y");
                if (cmd.ExecuteNonQuery() > 0) { }
                Close_sql();
                int mony = 0;
                string note = "";
                Open_sql();
                cmd = new SqlCommand("SELECT [" + monthyrv(Monthy(int.Parse(monthy))) + "],[note" + monthyrv(Monthy(int.Parse(monthy))) + "] FROM [dbo].[St_Fees] WHERE ID=@st", sqlconn);
                cmd.Parameters.AddWithValue("@st", txtfeeid.Text);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    mony = int.Parse(dr.GetValue(0).ToString());
                    note = dr.GetValue(1).ToString();
                }
                Close_sql();
                mony = mony + int.Parse(txtfeevalue.Text);
                note = note + "\n    " + "سداد شهر";
                Open_sql();
                cmd = new SqlCommand("INSERT INTO [dbo].[daylyfees] ([STid],[name],[value],[monthcount],[date]) VALUES(@st,@sn,@vl,@mn,@dt)", sqlconn);
                cmd.Parameters.AddWithValue("@st", txtfeeid.Text);
                cmd.Parameters.AddWithValue("@sn", lblfeename.Text);
                cmd.Parameters.AddWithValue("@vl", int.Parse(txtfeevalue.Text));
                cmd.Parameters.AddWithValue("@mn", 1);
                cmd.Parameters.AddWithValue("@dt", datenow);
                cmd.ExecuteNonQuery();
                Close_sql();
                Open_sql();
                cmd = new SqlCommand("UPDATE [dbo].[St_Fees] SET [" + monthyrv(Monthy(int.Parse(monthy))) + "] = @mn ,[note" + monthyrv(Monthy(int.Parse(monthy))) + "] = @nt ,[date" + monthyrv(Monthy(int.Parse(monthy))) + "] = @dt WHERE ID=@st", sqlconn);
                cmd.Parameters.AddWithValue("@st", txtfeeid.Text);
                cmd.Parameters.AddWithValue("@mn", mony);
                cmd.Parameters.AddWithValue("@nt", note);
                cmd.Parameters.AddWithValue("@dt", datenow);
                cmd.ExecuteNonQuery();
                Close_sql();
                lblfeeerror.Text = "تم دفع الاشتراك";
                lsfeevalues.Items.Clear();
                liststfeday.Items.Clear();
                txtfeevalue.Text = "";
                btnfeepay1.Visible = false;
                btnfeepay2.Visible = false;
                btnfeeconfirm1.Visible = false;
                btnfeeconfirm2.Visible = false;
                btnfeepaycancel.Visible = false;
                lsfeevalues.Items.Add("اختر عدد الاشهر");
                txtfeeid.Text = "";
                txtfeeid.Focus();
            }
        }
        protected void btnfeeconfirm2_Click(object sender, EventArgs e)
        {
            if (lsfeevalues.SelectedIndex != 0)
            {
                string dayy = dateday();
                string monthy = datemon();
                string yeary = dateyear();
                string datenow = dayy + "/" + monthy + "/" + yeary;
                for (int i = 0; i < lsfeevalues.SelectedIndex; i++)
                {
                    Open_sql();
                    cmd = new SqlCommand("UPDATE [dbo].[" + monthyrv(Monthy(int.Parse(listmonthfees.Items[i].ToString()))) + "_Data] SET [mony] = @dy WHERE ID=@st", sqlconn);
                    cmd.Parameters.AddWithValue("@st", txtfeeid.Text);
                    cmd.Parameters.AddWithValue("@dy", "Y");
                    if (cmd.ExecuteNonQuery() > 0) { }
                    Close_sql();
                }
                int mony = 0;
                string note = "";
                Open_sql();
                cmd = new SqlCommand("SELECT [" + monthyrv(Monthy(int.Parse(monthy))) + "],[note" + monthyrv(Monthy(int.Parse(monthy))) + "] FROM [dbo].[St_Fees] WHERE ID=@st", sqlconn);
                cmd.Parameters.AddWithValue("@st", txtfeeid.Text);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    mony = int.Parse(dr.GetValue(0).ToString());
                    note = dr.GetValue(1).ToString();
                }
                Close_sql();
                Open_sql();
                cmd = new SqlCommand("INSERT INTO [dbo].[daylyfees] ([STid],[name],[value],[monthcount],[date]) VALUES(@st,@sn,@vl,@mn,@dt)", sqlconn);
                cmd.Parameters.AddWithValue("@st", txtfeeid.Text);
                cmd.Parameters.AddWithValue("@sn", lblfeename.Text);
                cmd.Parameters.AddWithValue("@vl", lblfeesvalues.Text);
                cmd.Parameters.AddWithValue("@mn", lsfeevalues.SelectedIndex);
                cmd.Parameters.AddWithValue("@dt", datenow);
                cmd.ExecuteNonQuery();
                Close_sql();
                mony = mony + int.Parse(lblfeesvalues.Text);
                note = note + "\n     " + "سداد " + lsfeevalues.SelectedItem.ToString();
                Open_sql();
                cmd = new SqlCommand("UPDATE [dbo].[St_Fees] SET [" + monthyrv(Monthy(int.Parse(monthy))) + "] = @mn ,[note" + monthyrv(Monthy(int.Parse(monthy))) + "] = @nt ,[date" + monthyrv(Monthy(int.Parse(monthy))) + "] = @dt WHERE ID=@st", sqlconn);
                cmd.Parameters.AddWithValue("@st", txtfeeid.Text);
                cmd.Parameters.AddWithValue("@mn", mony);
                cmd.Parameters.AddWithValue("@nt", note);
                cmd.Parameters.AddWithValue("@dt", datenow);
                cmd.ExecuteNonQuery();
                Close_sql();
                lblfeeerror.Text = "تم دفع الاشتراك";
                lsfeevalues.Items.Clear();
                liststfeday.Items.Clear();
                txtfeevalue.Text = "";
                btnfeepay1.Visible = false;
                btnfeepay2.Visible = false;
                btnfeeconfirm1.Visible = false;
                btnfeeconfirm2.Visible = false;
                btnfeepaycancel.Visible = false;
                lsfeevalues.Items.Add("اختر عدد الاشهر");
                txtfeeid.Text = "";
                txtfeeid.Focus();
            }
        }
        protected void btnfeepay2_Click(object sender, EventArgs e)
        {
            btnfeeconfirm2.Visible = true;
            btnfeepay2.Visible = false;
            btnfeepaycancel.Visible = true;
        }
        protected void btnfeepay1_Click(object sender, EventArgs e)
        {
            btnfeeconfirm1.Visible = true;
            btnfeepay1.Visible = false;
            btnfeepaycancel.Visible = true;
        }
        #endregion
        #region Daily payment review
        protected void DropDownList24_SelectedIndexChanged(object sender, EventArgs e)
        {

            Label47.Text = "";
            DropDownList15.Visible = false;
            DropDownList16.Visible = false;
            TextBox27.Enabled = true;
            TextBox27.Visible = false;
            Button18.Visible = false;
            Button24.Visible = false;
            TextBox19.Visible = false;
            TextBox20.Visible = false;
            TextBox33.Visible = false;
            Calendar2.Visible = false;
            if (DropDownList24.SelectedItem.Text == "Select type")
            {

            }
            if (DropDownList24.SelectedItem.Text == "Import")
            {
                DropDownList15.Items.Clear();
                DropDownList15.Items.Add("Import categories");
                DropDownList15.Items.Add("New category");
                var a = sql.GetAll_Special_fee().Select(p => p.cases).Distinct().ToList();
                foreach (var q in a)
                {
                    DropDownList15.Items.Add(q);
                }
                DropDownList15.Visible = true;
            }
            if (DropDownList24.SelectedItem.Text == "Export")
            {
                DropDownList15.Items.Clear();
                DropDownList15.Items.Add("Export categories");
                DropDownList15.Items.Add("New category");
                var a = sql.GetAll_AdminfeeRule().Select(p => p.form).Distinct().ToList();
                foreach (var q in a)
                {
                    DropDownList15.Items.Add(q);
                }
                DropDownList15.Visible = true;
            }
        }
        protected void DropDownList15_SelectedIndexChanged(object sender, EventArgs e)
        {


            Label47.Text = "";
            TextBox27.Enabled = true;
            TextBox27.Visible = false;
            Button12.Visible = false;
            DropDownList16.Visible = false;
            Button24.Visible = false;
            TextBox19.Visible = false;
            TextBox20.Visible = false;
            TextBox33.Visible = false;
            Calendar2.Visible = false;
            if (DropDownList15.SelectedItem.Text == "Import categories" || DropDownList15.SelectedItem.Text == "Export categories")
            {

            }
            if (DropDownList15.SelectedItem.Text != "Import categories" || DropDownList15.SelectedItem.Text != "Export categories" || DropDownList15.SelectedItem.Text != "New category")
            {
                DropDownList16.Items.Clear();
                DropDownList16.Items.Add("Financiar");
                DropDownList16.Items.Add("New financiar");
                if (DropDownList24.SelectedItem.Text == "Import")
                {
                    var a = sql.GetAll_Special_fee().Where(p => p.cases == DropDownList15.SelectedItem.Text).Select(p => p.Financiar).Distinct().ToList();
                    foreach (var q in a)
                    {
                        DropDownList16.Items.Add(q);
                    }
                    //if (TextBox27.Text != "")
                    //{
                    //    DropDownList16.Items.Add(TextBox27.Text);
                    //}
                }
                if (DropDownList24.SelectedItem.Text == "Export")
                {
                    DropDownList16.Items.Clear();
                    DropDownList16.Items.Add("Items");
                    DropDownList16.Items.Add("New item");
                    if (DropDownList15.SelectedItem.Text == "Salary")
                    {
                        Calendar2.Visible = true;
                        var a = sql.GetAll_Admins().Select(p => p.Name).Distinct().ToList();
                        foreach (var q in a)
                        {
                            DropDownList16.Items.Add(q);
                        }
                        Calendar2.Visible = true;
                    }
                    else
                    {
                        var s = sql.GetAll_AdminfeeRule().Where(p => p.form == DropDownList15.SelectedItem.Text).Select(p => p.note).Distinct().ToList();
                        foreach (var w in s)
                        {
                            DropDownList16.Visible = true;
                            DropDownList16.Items.Add(w);
                        }
                        if (TextBox27.Text != "")
                        {
                            DropDownList16.Items.Add(TextBox27.Text);
                        }
                    }
                }
                DropDownList16.Visible = true;
            }
            if (DropDownList15.SelectedItem.Text == "New category")
            {
                DropDownList16.Visible = false;
                TextBox27.Text = "";
                Button12.Text = "Add";
                TextBox27.Visible = true;
                Button24.Visible = true;

            }

        }
        protected void Button24_Click(object sender, EventArgs e)
        {
            if (DropDownList15.SelectedItem.Text == "New category")
            {
                DropDownList15.Items.Add(TextBox27.Text);
                TextBox27.Visible = false;
                Button24.Visible = false;

            }
            if (DropDownList16.SelectedItem.Text == "New financiar" || DropDownList16.SelectedItem.Text == "New item")
            {
                DropDownList16.Items.Add(TextBox33.Text);
                TextBox18.Visible = false;
                Button24.Visible = false;

            }
        }
        protected void DropDownList16_SelectedIndexChanged(object sender, EventArgs e)
        {

            Label47.Text = "";
            TextBox19.Visible = false;
            TextBox20.Visible = false;
            Button18.Visible = false;
            if (DropDownList16.SelectedItem.Text == "Financiar" || DropDownList16.SelectedItem.Text == "Item" || DropDownList16.SelectedItem.Text == "New financiar" || DropDownList16.SelectedItem.Text == "New item")
            {

            }
            else
            {
                TextBox19.Visible = true;
                TextBox20.Visible = true;
                TextBox19.Text = "";
                TextBox20.Text = "";
                if (DropDownList24.SelectedItem.Text == "Import") { Button18.Text = "Import"; }
                if (DropDownList24.SelectedItem.Text == "Export")
                {
                    Button18.Text = "Export";
                    if (DropDownList15.SelectedItem.Text == "Salary") { TextBox19.Text = datemon(); }
                }

                Button18.Visible = true;
            }
            if (DropDownList16.SelectedItem.Text == "New financiar" || DropDownList16.SelectedItem.Text == "New item")
            {
                TextBox33.Text = "";
                TextBox33.Visible = true;
                Button24.Visible = true;
                //DropDownList16.Items.Add(TextBox33.Text);
            }
        }
        protected void Button18_Click(object sender, EventArgs e)
        {
            //if (DropDownList15.SelectedIndex == 0)
            //{
            //    Label23.Text = "Discription missing";
            //}
            //else if (TextBox19.Text == string.Empty)
            //{
            //    Label47.Text = "Discription missing";
            //}
            //else
            //{
            //    if (TextBox20.Text == string.Empty)
            //    {
            //        Label47.Text = "Value missing";
            //    }
            //    else
            //    {
            //        if (int.Parse(TextBox20.Text) <= 0)
            //        {
            //            Label47.Text = "Wrong value";
            //        }
            //        else
            //        {
            //            string day = dateday();
            //            string mon = datemon();
            //            string year = dateyear();
            //            string date = day + "/" + mon + "/" + year;
            //            double s = 0, f = 0, h = 0;
            //            s = double.Parse(txttotalfees.Text);
            //            Open_sql();
            //            cmd = new SqlCommand("INSERT INTO [dbo].[AdminfeeRule]([note],[vale],[date],[ID],[form]) VALUES(@nt,@vl,@dt,@id,@fm)", sqlconn);
            //            cmd.Parameters.AddWithValue("@id", lblid.Text);
            //            cmd.Parameters.AddWithValue("@nt", TextBox19.Text);
            //            cmd.Parameters.AddWithValue("@vl", int.Parse(TextBox20.Text));
            //            cmd.Parameters.AddWithValue("@dt", date);
            //            cmd.Parameters.AddWithValue("@fm", DropDownList15.SelectedItem.Text);
            //            cmd.ExecuteNonQuery();
            //            Label23.Text = "لقد تم الاضافه";
            //            Close_sql();
            //            TextBox19.Text = string.Empty;
            //            TextBox20.Text = string.Empty;
            //            Open_sql();
            //            cmd = new SqlCommand("select sum (vale)from [AdminfeeRule] where [date] like N'" + date + "%' and [ID]='" + lblid.Text + "'", sqlconn);
            //            dr = cmd.ExecuteReader();
            //            while (dr.Read())
            //            {
            //                f = double.Parse(dr.GetValue(0).ToString());
            //            }
            //            Close_sql();
            //            h = s - f;
            //            TextBox22.Text = Convert.ToString(f);
            //            TextBox23.Text = Convert.ToString(h);
            //            Label44.Visible = true;
            //            Label45.Visible = true;
            //            TextBox22.Visible = true;
            //            TextBox23.Visible = true;

            //        }
            //    }
            //}
            if (DropDownList24.SelectedItem.Text == "Import")
            {
                if (TextBox20.Text == "" || TextBox19.Text == "")
                {
                    Label47.Text = "Value missing";
                }
                else
                {
                    if (sql.insert_Special_fee(new Special_fee()
                    {
                        value = Convert.ToInt16(TextBox20.Text),
                        note = TextBox19.Text,
                        date = dateday() + "/" + datemon() + "/" + dateyear(),
                        cases = DropDownList15.SelectedItem.Text,
                        Financiar = DropDownList16.SelectedItem.Text
                    }) > 0)
                        Label47.Text = "لقد تم الاضافه";
                    TextBox19.Text = "";
                    TextBox20.Text = "";
                }
            }
            if (DropDownList24.SelectedItem.Text == "Export")
            {
                string x = TextBox19.Text;
                if (TextBox20.Text == "" || TextBox19.Text == "")
                {
                    Label47.Text = "Value missing";
                }
                else
                {
                    if (DropDownList15.SelectedItem.Text == "Salary")
                    {
                        goto y;
                    }
                h: if (sql.insert_AdminfeeRule(new AdminfeeRule()
                {
                    note = DropDownList16.SelectedItem.Text,
                    vale = Convert.ToInt16(TextBox20.Text),
                    date = dateday() + "/" + datemon() + "/" + dateyear(),
                    ID = lblid.Text,
                    form = DropDownList15.SelectedItem.Text,
                    discreption = x
                }) > 0)
                        Label47.Text = "لقد تم الاضافه";
                    goto E;
                y: x = Calendar2.SelectedDate.Month.ToString();
                    var a = sql.GetAll_Admins().Where(p => p.Name == DropDownList16.SelectedItem.Text).Select(p => p.salary).ToList();
                    foreach (var q in a)
                    {
                        var s = sql.GetAll_AdminfeeRule().Where(p => p.note == DropDownList16.SelectedItem.Text && p.discreption == x).Select(p => p.vale).ToList();
                        foreach (var w in s)
                        {
                            double z = double.Parse(q) - (w);
                            TextBox19.Text = x;
                            if (w == 0) { goto h; }
                            else if (w != 0 || z > 0) { Label47.Text = w + "لقد تم صرف"; goto h; }
                            else if (z == 0) { Label47.Text = "لقد تم صرف الراتب"; }
                        }
                    }
                }
            E:
                TextBox19.Text = "";
                TextBox20.Text = "";
            }
        }
        protected void CheckBox107_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox107.Checked == true)
            {
                CheckBox12.Checked = false;
                string asdf = DateTime.Now.Month.ToString();
                Label43.Visible = true;
                TextBox21.Visible = true;
                DataTable dt = new DataTable();
                dt.Columns.Add("rule", typeof(string));
                dt.Columns.Add("value", typeof(string));
                dt.Columns.Add("ID", typeof(string));
                dt.Columns.Add("date", typeof(string));
                GridView16.Columns[0].HeaderText = "البند";
                GridView16.Columns[1].HeaderText = "القيمه";
                GridView16.Columns[2].HeaderText = "المسئول";
                GridView16.Columns[3].HeaderText = "التاريخ";
                int sum = 0;
                Open_sql();
                if (lbltit.Text == "SP")
                    cmd = new SqlCommand("SELECT [note],[vale],[date],[ID] FROM [dbo].[AdminfeeRule]where [date] like N'%/" + asdf + "/%'or [date] like N'%/0" + asdf + "/%'", sqlconn);
                else if (lbltit.Text == "GM")
                    cmd = new SqlCommand("SELECT [note],[vale],[date],[ID] FROM [dbo].[AdminfeeRule]where ([date] like N'%/" + asdf + "/%'or [date] like N'%/0" + asdf + "/%') and ([ID]like N'G%' or [ID] like'A%')", sqlconn);
                else if (lbltit.Text == "AD")
                    cmd = new SqlCommand("SELECT [note],[vale],[date],[ID] FROM [dbo].[AdminfeeRule]where ( [date] like N'%/" + asdf + "/%'or [date] like N'%/0" + asdf + "/%') and [ID]='" + lblid.Text + "'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {


                    {
                        DataRow row = dt.NewRow();
                        row["ID"] = dr.GetValue(3).ToString();
                        ////////////////
                        string[] txt = Split_s(dr.GetValue(0).ToString());
                        if (txt.Length > 24)
                        {
                            string tx = "";
                            for (int j = 0; j < 11; j++)
                                tx += txt[j];
                            if (tx == "expenditure")
                            {
                                string xt = "";
                                for (int j = 23; j < dr.GetValue(0).ToString().Length; j++)
                                    xt += txt[j];
                                row["rule"] = xt;
                            }
                            else
                                row["rule"] = dr.GetValue(0).ToString();
                        }
                        else
                            row["rule"] = dr.GetValue(0).ToString();
                        /////////////////
                        row["date"] = dr.GetValue(2).ToString();
                        row["value"] = dr.GetValue(1).ToString();
                        if (Split_s(dr.GetValue(3).ToString())[0] + Split(dr.GetValue(3).ToString())[1] == "SP")
                        {
                            sum += int.Parse(dr.GetValue(1).ToString());
                            dt.Rows.Add(row);
                        }
                        else if (Split_s(dr.GetValue(3).ToString())[0] + Split(dr.GetValue(3).ToString())[1] != "SP")
                        {
                            sum += int.Parse(dr.GetValue(1).ToString());
                            dt.Rows.Add(row);
                        }

                    }
                }

                Close_sql();

                GridView16.DataSource = dt;
                GridView16.DataBind();
                GridView16.Visible = true;

                TextBox21.Text = sum.ToString();
            }
            if (CheckBox107.Checked == false)
            {
                Label43.Visible = false;
                TextBox21.Visible = false;
            }
        }
        protected void CheckBox12_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox12.Checked == true)
            {
                CheckBox107.Checked = false;
                DropDownList26.Visible = false;
                DropDownList25.Visible = true;
                DropDownList25.Items.Clear();
                DropDownList25.Items.Add("Select case");
                var a =sql.GetAll_Special_fee().Select(p=>p.cases).Distinct().ToList();
                foreach (var q in a)
                {
                    DropDownList25.Items.Add(q);
                }
            }
            
            if (CheckBox12.Checked == false)
            {
                Label43.Visible = false;
                TextBox21.Visible = false;
                DropDownList25.Visible = false;
                DropDownList26.Visible = false;
            }
        }
        protected void DropDownList25_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList26.Items.Clear();
            DropDownList26.Items.Add("Select Financiar");
            if (DropDownList25.SelectedItem.Text != "Select case")
            {
                var a = sql.GetAll_Special_fee().Where(p => p.cases == DropDownList25.SelectedItem.Text).Select(p => p.Financiar).Distinct().ToList();
                foreach (var q in a)
                {
                    string zx = q;
                    DropDownList26.Items.Add(q);
                }
                DropDownList26.Visible = true;
            }
        }
        protected void DropDownList26_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (DropDownList26.SelectedItem.Text != "Select Financiar" && DropDownList25.SelectedItem.Text != "Select case")
            {
                string asdf = DateTime.Now.Month.ToString();
                Label43.Visible = true;
                TextBox21.Visible = true;
                DataTable dt = new DataTable();
                dt.Columns.Add("rule", typeof(string));
                dt.Columns.Add("value", typeof(string));
                dt.Columns.Add("ID", typeof(string));
                dt.Columns.Add("date", typeof(string));
                GridView16.Columns[0].HeaderText = "البند";
                GridView16.Columns[1].HeaderText = "القيمه";
                GridView16.Columns[2].HeaderText = "المسئول";
                GridView16.Columns[3].HeaderText = "التاريخ";
                int sum = 0;
                var a = sql.GetAll_Special_fee().Where(p => p.cases == DropDownList25.SelectedItem.Text && p.Financiar == DropDownList26.SelectedItem.Text && p.date.Contains("/" + asdf + "/")).Select(p => new { z = p.note, x = p.value, c = p.date }).ToList();
                foreach (var q in a)
                {
                    string rule = q.z;
                    string value = q.x.ToString();
                    string date = q.c;


                    DataRow row = dt.NewRow();
                    row["rule"] = rule;
                    row["value"] = value;
                    row["date"] = date;
                    dt.Rows.Add(row);
                }
                GridView16.DataSource = dt;
                GridView16.DataBind();
                GridView16.Visible = true;
            }
        }
        #endregion
        #region Peyment history
        protected void searchfees_Click(object sender, EventArgs e)
        {
            DataTable table = new DataTable();
            table.Columns.Add("value", typeof(string));
            table.Columns.Add("month count", typeof(string));
            table.Columns.Add("date", typeof(string));
            table.Columns["value"].ReadOnly = true;
            table.Columns["date"].ReadOnly = true;
            table.Columns["month count"].ReadOnly = true;
            Open_sql();
            cmd = new SqlCommand("SELECT [value],[monthcount],[date] FROM [dbo].[daylyfees] where [STid]=@st", sqlconn);
            cmd.Parameters.AddWithValue("@st", txtfeeidsearch.Text);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                DataRow row = table.NewRow();
                row["value"] = dr.GetValue(0).ToString();
                row["month count"] = dr.GetValue(1).ToString();
                row["date"] = dr.GetValue(2).ToString();
                table.Rows.Add(row);
            }
            Close_sql();
            gvstfees.DataSource = table;
            gvstfees.DataBind();
        }
        protected void btnfeepaycancel_Click(object sender, EventArgs e)
        {
            txtfeeid.Text = "";
            lblfeename.Text = "";
            txtfeevalue.Text = "";
            lsfeevalues.Visible = false;
            lblfeeerror.Text = "";
            btnfeepay1.Visible = false;
            btnfeepay2.Visible = false;
            btnfeeconfirm1.Visible = false;
            btnfeeconfirm2.Visible = false;
            btnfeepaycancel.Visible = false;
        }
        #endregion
        #region Upload &download
        /*    protected void Button9_Click(object sender, EventArgs e)
        {
            lblupload.Visible = false;
            if (FileUpload1.HasFile)
            {
                string[] name = FileUpload1.PostedFile.FileName.Split('.');
                string fe = Path.GetExtension(FileUpload1.PostedFile.FileName);
                if (fe.ToLower() == ".xlsx" || fe.ToLower() == ".xls" || fe.ToLower() == ".pdf" || fe.ToLower() == ".docx" || fe.ToLower() == ".doc" || fe.ToLower() == ".txt" || fe.ToLower() == ".png" || fe.ToLower() == ".jpg")
                {
                    if (!Directory.Exists(Server.MapPath("~\\taskes\\" + lblid.Text.ToUpper())))
                        Directory.CreateDirectory(Server.MapPath("~\\taskes\\" + lblid.Text.ToUpper()));
                    FileUpload1.PostedFile.SaveAs(Server.MapPath("~\\taskes\\" + lblid.Text.ToUpper() + "\\") + name[0] + "_" + lblid.Text + "_" + datemon() + "_" + dateday() + fe);
                    DroplisthwGR.Visible = true;
                    Button8.Visible = false;
                    lblupload.Visible = false;
                    FileUpload1.Visible = false;
                }
                else
                    lblupload.Visible = true;
            }
        }*/

        #endregion
        # region Booking
        protected void CheckBox109_CheckedChanged(object sender, EventArgs e)
        {
            DropDownList19.Visible = false;
            GridView18.Visible = false;
            GridView22.Visible = false;
            add.Visible = false;
            if (CheckBox109.Checked == true)
            {
                CheckBox110.Checked = false;
                DropDownList18.Visible = true;
                CheckBox108.Visible = true;
            }
            if (CheckBox109.Checked == false)
            {
                DropDownList18.Visible = false;
                CheckBox108.Visible = false;

            }
        }
        protected void CheckBox110_CheckedChanged(object sender, EventArgs e)
        {
            DropDownList19.Visible = false;
            GridView18.Visible = false;
            GridView22.Visible = false;
            add.Visible = false;
            if (CheckBox110.Checked == true)
            {
                CheckBox109.Checked = false;
                DropDownList18.Visible = true;
                CheckBox108.Visible = true;
            }
            if (CheckBox110.Checked == false)
            {
                DropDownList18.Visible = false;
                CheckBox108.Visible = false;
            }
        }
        protected void DropDownList18_SelectedIndexChanged(object sender, EventArgs e)
        {
            add.Visible = false;
            GridView22.Visible = false;
            GridView18.Visible = false;
            DropDownList19.Visible = false;
            Button20.Visible = false;
            Button21.Visible = false;
            Button22.Visible = false;
            if (DropDownList18.SelectedItem.Text == "Select stage") { }
            else if (DropDownList18.SelectedItem.Text == "Primary")
            {
                DropDownList19.Items.Clear();
                DropDownList19.Items.Add("Select grade");
                DropDownList19.Items.Add("first");
                DropDownList19.Items.Add("Second");
                DropDownList19.Items.Add("Third");
                DropDownList19.Items.Add("Fourth");
                DropDownList19.Items.Add("Fifth");
                DropDownList19.Items.Add("Sixth");
                DropDownList19.Visible = true;
            }
            else if (DropDownList18.SelectedItem.Text == "Prepratory")
            {
                DropDownList19.Items.Clear();
                DropDownList19.Items.Add("Select grade");
                DropDownList19.Items.Add("first");
                DropDownList19.Items.Add("Second");
                DropDownList19.Items.Add("Third");
                DropDownList19.Visible = true;
            }
            else if (DropDownList18.SelectedItem.Text == "Secondary")
            {
                DropDownList19.Items.Clear();
                DropDownList19.Items.Add("Select grade");
                DropDownList19.Items.Add("first");
                DropDownList19.Items.Add("Second");
                DropDownList19.Items.Add("Third");
                DropDownList19.Visible = true;
            }
        }
        protected void DropDownList19_SelectedIndexChanged(object sender, EventArgs e)
        {
            add.Visible = false;
            GridView22.Visible = false;
            GridView18.Visible = false;
            string grd = "";
            Button20.Visible = false;
            Button21.Visible = false;
            Button22.Visible = false;
            if (CheckBox108.Checked == true)
            {
                Button20.Visible = false;
                Button21.Visible = false;
                Button22.Visible = false;

                if (DropDownList19.SelectedItem.Text == "Select grade") { }
                else if (DropDownList19.SelectedItem.Text == "first")
                {
                    if (DropDownList18.SelectedItem.Text == "Primary")
                    {
                        Button22.Text = "2faA";
                        Button20.Text = "2faB";
                        Button21.Text = "2faC";
                        grd = "2fa";
                        Label62.Text = "ابتدائي";
                        Label63.Text = "10Th";
                        Label64.Text = "عربي";

                    }
                    if (DropDownList18.SelectedItem.Text == "Prepratory")
                    {
                        Button22.Text = "1gaA";
                        Button20.Text = "1gaB";
                        Button21.Text = "1gaC";
                        grd = "1ga";
                        Label62.Text = "اعدادي";
                        Label63.Text = "5Th";
                        Label64.Text = "عربي";

                    }
                    if (DropDownList18.SelectedItem.Text == "Secondary")
                    {
                        Button22.Text = "1haA";
                        Button20.Text = "1haB";
                        Button21.Text = "1haC";
                        grd = "1ha";
                        Label62.Text = "ثانوي";
                        Label63.Text = "2nd";
                        Label64.Text = "عربي";

                    }
                    Button20.Visible = true;
                    Button21.Visible = true;
                    Button22.Visible = true;
                }
                else if (DropDownList19.SelectedItem.Text == "Second")
                {

                    if (DropDownList18.SelectedItem.Text == "Primary")
                    {
                        Button22.Text = "2faA";
                        Button20.Text = "2faB";
                        Button21.Text = "2faC";
                        grd = "2fa";
                        Label62.Text = "ابتدائي";
                        Label63.Text = "10Th";
                        Label64.Text = "عربي";
                    }
                    if (DropDownList18.SelectedItem.Text == "Prepratory")
                    {
                        Button22.Text = "2gaA";
                        Button20.Text = "2gaB";
                        Button21.Text = "2gaC";
                        grd = "2ga";
                        Label62.Text = "اعدادي";
                        Label63.Text = "4Th";
                        Label64.Text = "عربي";
                    }
                    if (DropDownList18.SelectedItem.Text == "Secondary")
                    {
                        Button22.Text = "2haA";
                        Button20.Text = "2haB";
                        Button21.Text = "2haC";
                        grd = "2ha";
                        Label62.Text = "ثانوي";
                        Label63.Text = "1st";
                        Label64.Text = "عربي";
                    }
                    Button20.Visible = true;
                    Button21.Visible = true;
                    Button22.Visible = true;
                }
                else if (DropDownList19.SelectedItem.Text == "Third")
                {

                    if (DropDownList18.SelectedItem.Text == "Primary")
                    {
                        Button22.Text = "3faA";
                        Button20.Text = "3faB";
                        Button21.Text = "3faC";
                        grd = "3fa";
                        Label62.Text = "ابتدائي";
                        Label63.Text = "9Th";
                        Label64.Text = "عربي";
                    }
                    if (DropDownList18.SelectedItem.Text == "Prepratory")
                    {
                        Button22.Text = "3gaA";
                        Button20.Text = "3gaB";
                        Button21.Text = "3gaC";
                        grd = "3ga";
                        Label62.Text = "اعدادي";
                        Label63.Text = "3rd";
                        Label64.Text = "عربي";
                    }
                    if (DropDownList18.SelectedItem.Text == "Secondary")
                    {
                        Button22.Text = "3haA";
                        Button20.Text = "3haB";
                        Button21.Text = "3haC";
                        grd = "3ha";
                        Label62.Text = "ثانوي";
                        Label63.Text = "Ready";
                        Label64.Text = "عربي";
                    }
                    Button20.Visible = true;
                    Button21.Visible = true;
                    Button22.Visible = true;
                }
                else if (DropDownList19.SelectedItem.Text == "Fourth")
                {

                    if (DropDownList18.SelectedItem.Text == "Primary")
                    {
                        Button22.Text = "4faA";
                        Button20.Text = "4faB";
                        Button21.Text = "4faC";
                        grd = "4fa";
                        Label62.Text = "ابتدائي";
                        Label63.Text = "8Th";
                        Label64.Text = "عربي";
                    }
                    Button20.Visible = true;
                    Button21.Visible = true;
                    Button22.Visible = true;
                }
                else if (DropDownList19.SelectedItem.Text == "Fifth")
                {

                    if (DropDownList18.SelectedItem.Text == "Primary")
                    {
                        Button22.Text = "5faA";
                        Button20.Text = "5faB";
                        Button21.Text = "5faC";
                        grd = "5fa";
                        Label62.Text = "ابتدائي";
                        Label63.Text = "7Th";
                        Label64.Text = "عربي";
                    }
                    Button20.Visible = true;
                    Button21.Visible = true;
                    Button22.Visible = true;
                }
                else if (DropDownList19.SelectedItem.Text == "Sixth")
                {
                    if (DropDownList18.SelectedItem.Text == "Primary")
                    {
                        Button22.Text = "6faA";
                        Button20.Text = "6faB";
                        Button21.Text = "6faC";
                        grd = "6fa";
                        Label62.Text = "ابتدائي";
                        Label63.Text = "6Th";
                        Label64.Text = "عربي";
                    }
                    Button20.Visible = true;
                    Button21.Visible = true;
                    Button22.Visible = true;
                }
            }
            if (CheckBox108.Checked == false)
            {
                Button20.Visible = false;
                Button21.Visible = false;
                Button22.Visible = false;

                if (DropDownList19.SelectedItem.Text == "Select grade") { }
                else if (DropDownList19.SelectedItem.Text == "first")
                {
                    if (DropDownList18.SelectedItem.Text == "Primary")
                    {
                        Button22.Text = "2faA";
                        Button20.Text = "2faB";
                        Button21.Text = "2faC";
                        grd = "2fa";
                        Label62.Text = "ابتدائي";
                        Label63.Text = "10Th";
                        Label64.Text = "عربي";

                    }
                    if (DropDownList18.SelectedItem.Text == "Prepratory")
                    {
                        Button22.Text = "1geA";
                        Button20.Text = "1geB";
                        Button21.Text = "1geC";
                        grd = "1ge";
                        Label62.Text = "اعدادي";
                        Label63.Text = "5Th";
                        Label64.Text = "لغات";

                    }
                    if (DropDownList18.SelectedItem.Text == "Secondary")
                    {
                        Button22.Text = "1heA";
                        Button20.Text = "1heB";
                        Button21.Text = "1heC";
                        grd = "1he";
                        Label62.Text = "ثانوي";
                        Label63.Text = "2nd";
                        Label64.Text = "لغات";

                    }
                    Button20.Visible = true;
                    Button21.Visible = true;
                    Button22.Visible = true;
                }
                else if (DropDownList19.SelectedItem.Text == "Second")
                {

                    if (DropDownList18.SelectedItem.Text == "Primary")
                    {
                        Button22.Text = "2feA";
                        Button20.Text = "2feB";
                        Button21.Text = "2feC";
                        grd = "2fe";
                        Label62.Text = "ابتدائي";
                        Label63.Text = "10Th";
                        Label64.Text = "لغات";
                    }
                    if (DropDownList18.SelectedItem.Text == "Prepratory")
                    {
                        Button22.Text = "2geA";
                        Button20.Text = "2geB";
                        Button21.Text = "2geC";
                        grd = "2ge";
                        Label62.Text = "اعدادي";
                        Label63.Text = "4Th";
                        Label64.Text = "لغات";
                    }
                    if (DropDownList18.SelectedItem.Text == "Secondary")
                    {
                        Button22.Text = "2heA";
                        Button20.Text = "2heB";
                        Button21.Text = "2heC";
                        grd = "2he";
                        Label62.Text = "ثانوي";
                        Label63.Text = "1st";
                        Label64.Text = "لغات";
                    }
                    Button20.Visible = true;
                    Button21.Visible = true;
                    Button22.Visible = true;
                }
                else if (DropDownList19.SelectedItem.Text == "Third")
                {

                    if (DropDownList18.SelectedItem.Text == "Primary")
                    {
                        Button22.Text = "3feA";
                        Button20.Text = "3feB";
                        Button21.Text = "3feC";
                        grd = "3fe";
                        Label62.Text = "ابتدائي";
                        Label63.Text = "9Th";
                        Label64.Text = "لغات";
                    }
                    if (DropDownList18.SelectedItem.Text == "Prepratory")
                    {
                        Button22.Text = "3geA";
                        Button20.Text = "3geB";
                        Button21.Text = "3geC";
                        grd = "3ge";
                        Label62.Text = "اعدادي";
                        Label63.Text = "3rd";
                        Label64.Text = "لغات";
                    }
                    if (DropDownList18.SelectedItem.Text == "Secondary")
                    {
                        Button22.Text = "3heA";
                        Button20.Text = "3heB";
                        Button21.Text = "3heC";
                        grd = "3he";
                        Label62.Text = "ثانوي";
                        Label63.Text = "Ready";
                        Label64.Text = "لغات";
                    }
                    Button20.Visible = true;
                    Button21.Visible = true;
                    Button22.Visible = true;
                }
                else if (DropDownList19.SelectedItem.Text == "Fourth")
                {

                    if (DropDownList18.SelectedItem.Text == "Primary")
                    {
                        Button22.Text = "4feA";
                        Button20.Text = "4feB";
                        Button21.Text = "4feC";
                        grd = "4fe";
                        Label62.Text = "ابتدائي";
                        Label63.Text = "8Th";
                        Label64.Text = "لغات";
                    }
                    Button20.Visible = true;
                    Button21.Visible = true;
                    Button22.Visible = true;
                }
                else if (DropDownList19.SelectedItem.Text == "Fifth")
                {

                    if (DropDownList18.SelectedItem.Text == "Primary")
                    {
                        Button22.Text = "5feA";
                        Button20.Text = "5feB";
                        Button21.Text = "5feC";
                        grd = "5fe";
                        Label62.Text = "ابتدائي";
                        Label63.Text = "7Th";
                        Label64.Text = "لغات";
                    }
                    Button20.Visible = true;
                    Button21.Visible = true;
                    Button22.Visible = true;
                }
                else if (DropDownList19.SelectedItem.Text == "Sixth")
                {
                    if (DropDownList18.SelectedItem.Text == "Primary")
                    {
                        Button22.Text = "6feA";
                        Button20.Text = "6feB";
                        Button21.Text = "6feC";
                        grd = "6fe";
                        Label62.Text = "ابتدائي";
                        Label63.Text = "6Th";
                        Label64.Text = "لغات";
                    }
                    Button20.Visible = true;
                    Button21.Visible = true;
                    Button22.Visible = true;
                }
            }
            if (CheckBox109.Checked == true)
            {
                Label61.Text = grd;
                int i = 1;
                DataTable table = new DataTable();
                table.Columns.Add("nm");
                table.Columns.Add("ev");
                table.Columns.Add("in");
                table.Columns.Add("tot");
                table.Columns.Add("rt");
                Open_sql();
                cmd = new SqlCommand("select name ,eval,exam ,total from clasify where grade='" + grd + "' order by total desc ", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DataRow row = table.NewRow();
                    row["nm"] = dr.GetValue(0).ToString();
                    row["ev"] = dr.GetValue(1).ToString();
                    row["in"] = dr.GetValue(2).ToString();
                    row["tot"] = dr.GetValue(3).ToString();
                    row["rt"] = i++;
                    table.Rows.Add(row);
                }
                Close_sql();
                GridView22.DataSource = table;
                GridView22.DataBind();
                GridView22.Visible = true;
            }
        }
        protected void Button22_Click(object sender, EventArgs e)
        {
            GridView22.Visible = false;
            Label65.Text = "A";

            GridView18.Visible = false;
            if (CheckBox109.Checked == true)
            {
                add.Visible = true;
                DataTable table = new DataTable();
                table.Columns.Add("id");
                table.Columns.Add("dy");
                table.Columns.Add("in");
                table.Columns.Add("out");
                table.Columns.Add("rdy");
                table.Columns.Add("rin");
                table.Columns.Add("rout");
                Open_sql();
                cmd = new SqlCommand("select gid,day,[inn],outt,rday,rin,rout from sugdates where gid='" + Button22.Text + "' ", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DataRow row = table.NewRow();
                    row["id"] = dr.GetValue(0).ToString();
                    row["dy"] = dr.GetValue(1).ToString();
                    row["in"] = dr.GetValue(2).ToString();
                    row["out"] = dr.GetValue(3).ToString();
                    row["rdy"] = dr.GetValue(4).ToString();
                    row["rin"] = dr.GetValue(5).ToString();
                    row["rout"] = dr.GetValue(6).ToString();
                    table.Rows.Add(row);
                }
                Close_sql();
                GridView18.DataSource = table;
                GridView18.DataBind();
                GridView18.Visible = true;
                TextBox28.Visible = true;
                TextBox29.Visible = true;
                TextBox30.Visible = true;

            }
            if (CheckBox110.Checked == true)
            {
                GridView22.Columns[0].HeaderText = "Name";
                GridView22.Columns[1].HeaderText = "Parent phone";
                GridView22.Columns[2].HeaderText = "Student phone";
                GridView22.Columns[3].HeaderText = "Type";
                GridView22.Columns[4].HeaderText = "Class";
                DataTable table = new DataTable();
                table.Columns.Add("nm");
                table.Columns.Add("ev");
                table.Columns.Add("in");
                table.Columns.Add("tot");
                table.Columns.Add("rt");
                Open_sql();
                cmd = new SqlCommand("select name , pphone,sphone,type ,class  from wstdataa where grade= N'" + Label62.Text + "'and type= N'" + Label64.Text + "' and class='" + Label65.Text + "'and level=N'" + Label63.Text + "'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DataRow row = table.NewRow();
                    row["nm"] = dr.GetValue(0).ToString();
                    row["ev"] = dr.GetValue(1).ToString();
                    row["in"] = dr.GetValue(2).ToString();
                    row["tot"] = dr.GetValue(3).ToString();
                    row["rt"] = dr.GetValue(4).ToString();
                    table.Rows.Add(row);
                }
                Close_sql();
                GridView22.DataSource = table;
                GridView22.DataBind();
                GridView22.Visible = true;
            }
        }
        protected void Button20_Click(object sender, EventArgs e)
        {
            GridView22.Visible = false;
            GridView18.Visible = false;
            Label65.Text = "B";
            if (CheckBox109.Checked == true)
            {
                add.Visible = true;
                DataTable table = new DataTable();
                table.Columns.Add("id");
                table.Columns.Add("dy");
                table.Columns.Add("in");
                table.Columns.Add("out");
                table.Columns.Add("rdy");
                table.Columns.Add("rin");
                table.Columns.Add("rout");
                Open_sql();
                cmd = new SqlCommand("select gid,day,[inn],outt,rday,rin,rout from sugdates where gid='" + Button20.Text + "' ", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DataRow row = table.NewRow();
                    row["id"] = dr.GetValue(0).ToString();
                    row["dy"] = dr.GetValue(1).ToString();
                    row["in"] = dr.GetValue(2).ToString();
                    row["out"] = dr.GetValue(3).ToString();
                    row["rdy"] = dr.GetValue(4).ToString();
                    row["rin"] = dr.GetValue(5).ToString();
                    row["rout"] = dr.GetValue(6).ToString();
                    table.Rows.Add(row);
                }
                Close_sql();
                GridView18.DataSource = table;
                GridView18.DataBind();
                GridView18.Visible = true;
                TextBox28.Visible = true;
                TextBox29.Visible = true;
                TextBox30.Visible = true;
            }
            if (CheckBox110.Checked == true)
            {
                GridView22.Columns[0].HeaderText = "Name";
                GridView22.Columns[1].HeaderText = "Parent phone";
                GridView22.Columns[2].HeaderText = "Student phone";
                GridView22.Columns[3].HeaderText = "Type";
                GridView22.Columns[4].HeaderText = "Class";
                DataTable table = new DataTable();
                table.Columns.Add("nm");
                table.Columns.Add("ev");
                table.Columns.Add("in");
                table.Columns.Add("tot");
                table.Columns.Add("rt");
                Open_sql();
                cmd = new SqlCommand("select name , pphone,sphone,type ,class  from wstdataa where grade= N'" + Label62.Text + "'and type= N'" + Label64.Text + "' and class='" + Label65.Text + "'and level=N'" + Label63.Text + "'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DataRow row = table.NewRow();
                    row["nm"] = dr.GetValue(0).ToString();
                    row["ev"] = dr.GetValue(1).ToString();
                    row["in"] = dr.GetValue(2).ToString();
                    row["tot"] = dr.GetValue(3).ToString();
                    row["rt"] = dr.GetValue(4).ToString();
                    table.Rows.Add(row);
                }
                Close_sql();
                GridView22.DataSource = table;
                GridView22.DataBind();
                GridView22.Visible = true;
            }
        }
        protected void Button21_Click(object sender, EventArgs e)
        {
            GridView22.Visible = false;
            GridView18.Visible = false;
            Label65.Text = "C";
            if (CheckBox109.Checked == true)
            {
                add.Visible = true;
                DataTable table = new DataTable();
                table.Columns.Add("id");
                table.Columns.Add("dy");
                table.Columns.Add("in");
                table.Columns.Add("out");
                table.Columns.Add("rdy");
                table.Columns.Add("rin");
                table.Columns.Add("rout");
                Open_sql();
                cmd = new SqlCommand("select gid,day,[inn],outt,rday,rin,rout from sugdates where gid='" + Button21.Text + "' ", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DataRow row = table.NewRow();
                    row["id"] = dr.GetValue(0).ToString();
                    row["dy"] = dr.GetValue(1).ToString();
                    row["in"] = dr.GetValue(2).ToString();
                    row["out"] = dr.GetValue(3).ToString();
                    row["rdy"] = dr.GetValue(4).ToString();
                    row["rin"] = dr.GetValue(5).ToString();
                    row["rout"] = dr.GetValue(6).ToString();
                    table.Rows.Add(row);
                }
                Close_sql();
                GridView18.DataSource = table;
                GridView18.DataBind();
                GridView18.Visible = true;
                TextBox28.Visible = true;
                TextBox29.Visible = true;
                TextBox30.Visible = true;
            }
            if (CheckBox110.Checked == true)
            {
                GridView22.Columns[0].HeaderText = "Name";
                GridView22.Columns[1].HeaderText = "Parent phone";
                GridView22.Columns[2].HeaderText = "Student phone";
                GridView22.Columns[3].HeaderText = "Type";
                GridView22.Columns[4].HeaderText = "Class";
                DataTable table = new DataTable();
                table.Columns.Add("nm");
                table.Columns.Add("ev");
                table.Columns.Add("in");
                table.Columns.Add("tot");
                table.Columns.Add("rt");
                Open_sql();
                cmd = new SqlCommand("select name , pphone,sphone,type ,class  from wstdataa where grade= N'" + Label62.Text + "'and type= N'" + Label64.Text + "' and class='" + Label65.Text + "'and level=N'" + Label63.Text + "'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DataRow row = table.NewRow();
                    row["nm"] = dr.GetValue(0).ToString();
                    row["ev"] = dr.GetValue(1).ToString();
                    row["in"] = dr.GetValue(2).ToString();
                    row["tot"] = dr.GetValue(3).ToString();
                    row["rt"] = dr.GetValue(4).ToString();
                    table.Rows.Add(row);
                }
                Close_sql();
                GridView22.DataSource = table;
                GridView22.DataBind();
                GridView22.Visible = true;
            }
        }
        protected void Button23_Click(object sender, EventArgs e)
        {
            if (TextBox28.Text == "") { Label59.Text = "يجب إدخال إسم الطالب"; }
            else if (TextBox29.Text.Length != 11 || TextBox30.Text.Length != 11) { Label59.Text = "يجب إدخال رقم التليفون صحيح"; }
            else if (double.Parse(TextBox32.Text) < 50) { Label59.Text = "يجب ان يجتاز الطالب الامتحان"; }
            else
            {
                var weststudent = sql.GetAll_wstdataa().FirstOrDefault(p => p.pphone == TextBox29.Text && p.sphone == TextBox30.Text && p.clasS == Label65.Text && p.level == Label63.Text);
                bool flage = false;
                if (weststudent == null)
                {
                    var student = sql.GetAll_ST_Data().FirstOrDefault(p => p.ID == TextBox31.Text);
                    if (student == null)
                    {
                        if (sql.insert_wstdataa(new wstdataa()
                        {
                            name = TextBox28.Text,
                            pphone = TextBox29.Text,
                            sphone = TextBox30.Text,
                            grade = Label62.Text,
                            level = Label63.Text,
                            type = Label64.Text,
                            clasS = Label65.Text,
                            guid_note = "",
                            admin_note = "",
                            periodic_exam = double.Parse(TextBox32.Text)
                        }) > 0)
                            flage = true;
                    }
                    else
                    {
                        if (sql.insert_wstdataa(new wstdataa()
                        {
                            name = TextBox28.Text,
                            pphone = TextBox29.Text,
                            sphone = TextBox30.Text,
                            grade = Label62.Text,
                            level = Label63.Text,
                            type = Label64.Text,
                            clasS = Label65.Text,
                            guid_note = student.end_guid_note,
                            admin_note = student.end_admin_note,
                            periodic_exam = double.Parse(TextBox32.Text)
                        }) > 0)
                            flage = true;
                    }
                    if (flage)
                    {
                        GridView18.Visible = false;
                        TextBox28.Text = "";
                        TextBox29.Text = "";
                        TextBox30.Text = "";
                        GridView22.Columns[0].HeaderText = "Name";
                        GridView22.Columns[1].HeaderText = "Parent phone";
                        GridView22.Columns[2].HeaderText = "Student phone";
                        GridView22.Columns[3].HeaderText = "Type";
                        GridView22.Columns[4].HeaderText = "Class";
                        DataTable table = new DataTable();
                        table.Columns.Add("nm");
                        table.Columns.Add("ev");
                        table.Columns.Add("in");
                        table.Columns.Add("tot");
                        table.Columns.Add("rt");
                        var wsdata = sql.GetAll_wstdataa().Where(p => p.grade == Label62.Text && p.type == Label64.Text && p.clasS == Label65.Text && p.level == Label63.Text);
                        foreach (var item in wsdata)
                        {
                            DataRow row = table.NewRow();
                            row["nm"] = item.name;
                            row["ev"] = item.pphone;
                            row["in"] = item.sphone;
                            row["tot"] = item.type;
                            row["rt"] = item.clasS;
                            table.Rows.Add(row);
                        }
                        GridView22.DataSource = table;
                        GridView22.DataBind();
                        GridView22.Visible = true;
                    }
                }
                else
                {
                    Label59.Text = "Stusent is exist";
                    TextBox28.Text = weststudent.name;
                    TextBox28.ForeColor = red;
                }
            }
        }
        protected void Button9_Click(object sender, EventArgs e)
        {
            var student = sql.GetAll_ST_Data().FirstOrDefault(p => p.ID == TextBox31.Text);
            if (student.ID.Length == 5)
            {
                TextBox28.Text = student.Name;
                TextBox29.Text = student.parent_Phone;
                TextBox30.Text = student.ST_Phone;
                if (student.end_periodic_exam != null)
                    TextBox32.Text = student.end_periodic_exam.ToString();
                else
                    TextBox32.Text = "0";
            }
        }
        #endregion
        #region Profile
        protected void TextBox6_TextChanged(object sender, EventArgs e)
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
            if (TextBox6.Text == pass)
            {
                Label4.Visible = false;
                TextBox6.Visible = false;
                Label8.Visible = true;
                TextBox7.Visible = true;
                Button10.Visible = false;
            }
        }
        protected void TextBox7_TextChanged(object sender, EventArgs e)
        {
            Button10.Visible = true;
        }
        protected void Button10_Click1(object sender, EventArgs e)
        {
            cmd = new SqlCommand("UPDATE [dbo].[Admins] SET [pass] = @ps WHERE ID=@id", sqlconn);
            cmd.Parameters.AddWithValue("@ps", TextBox7.Text);
            cmd.Parameters.AddWithValue("@id", lblid.Text);
            Open_sql();
            if (cmd.ExecuteNonQuery() > 0)
            {
                Label9.Text = "Your password changed";
                TextBox6.Text = "";
                TextBox7.Text = "";
            }
            Close_sql();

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
            Response.Redirect("Log_in.aspx");
        }
        #endregion
        protected void ASPxPageControl1_ActiveTabChanged(object source, DevExpress.Web.TabControlEventArgs e)
        {
#region T1
            if (ASPxPageControl1.ActiveTabPage.Name == "T1")
            {
                HttpCookie cookie = new HttpCookie("list_Qans", "aaaaaaaaaa");
                cookie.Expires = DateTime.Now.AddMinutes(30);
                Response.Cookies.Add(cookie);
                cookie = new HttpCookie("Qans_num", "aaaaaaaaaa");
                cookie.Expires = DateTime.Now.AddMinutes(30);
                Response.Cookies.Add(cookie);
            }
                #endregion
                #region T2
            else if (ASPxPageControl1.ActiveTabPage.Name == "T2")
            {
                dpexam.Items.Clear();
                dpmonthexam.Items.Clear();
                dpexam.Items.Add("2fe");
                dpexam.Items.Add("2fa");
                dpexam.Items.Add("3fe");
                dpexam.Items.Add("3fa");
                dpexam.Items.Add("4fe");
                dpexam.Items.Add("4fa");
                dpexam.Items.Add("5fe");
                dpexam.Items.Add("5fa");
                dpexam.Items.Add("6fe");
                dpexam.Items.Add("6fa");
                dpexam.Items.Add("1ge");
                dpexam.Items.Add("1ga");
                dpexam.Items.Add("2ge");
                dpexam.Items.Add("2ga");
                dpexam.Items.Add("3ge");
                dpexam.Items.Add("3ga");
                dpexam.Items.Add("1he");
                dpexam.Items.Add("1ha");
                dpexam.Items.Add("2he");
                dpexam.Items.Add("2ha");
                dpexam.Items.Add("3he");
                dpexam.Items.Add("3ha");
                dpmonthexam.Items.Add("1");
                dpmonthexam.Items.Add("2");
                dpmonthexam.Items.Add("3");
                dpmonthexam.Items.Add("4");
                dpmonthexam.Items.Add("5");
                dpmonthexam.Items.Add("6");
                dpmonthexam.Items.Add("7");
                dpmonthexam.Items.Add("8");
                dpmonthexam.Items.Add("9");
                dpmonthexam.Items.Add("10");
                dpmonthexam.Items.Add("11");
                dpmonthexam.Items.Add("12");
            }
                #endregion
                #region T3
            else if (ASPxPageControl1.ActiveTabPage.Name == "T3")
            {
                loadaddstudent();
            }
                #endregion
                #region T13
            else if (ASPxPageControl1.ActiveTabPage.Name == "T13")
            {

            }
                #endregion
                #region T4
            else if (ASPxPageControl1.ActiveTabPage.Name == "T4")
            {

            }
                #endregion
                #region T5
            else if (ASPxPageControl1.ActiveTabPage.Name == "T5")
            {
                trfeemain1.Visible = true;
                trfeemain2.Visible = true;
                trfeemain3.Visible = true;
                trspicial1.Visible = false;
                trspicial2.Visible = false;
                trspicial3.Visible = false;
                txtfeeid.Text = "";
                lblfeename.Text = "";
                txtfeespicial.Text = "";
                txtspicialvalue.Text = "";
                txtfeevalue.Text = "";
                lblspicialfeeerror.Text = "";
                lblfeeerror.Text = "";
                lblfeesvalues.Text = "";
                lsfeevalues.Items.Clear();
                DataTable table = new DataTable();
                table.Columns.Add("gr", typeof(string));
                table.Columns.Add("vl", typeof(string));
                var a = sql.GetAll_FeesValue().Select(p => new { zx = p.Grade, cv = p.Value }).ToList();
                foreach (var q in a)
                {
                    DataRow row = table.NewRow();
                    row["gr"] = q.zx;
                    row["vl"] = q.cv;
                    table.Rows.Add(row);
                }
                GridView25.DataSource = table;
                GridView25.DataBind();
            }
                #endregion
                #region T6
            else if (ASPxPageControl1.ActiveTabPage.Name == "T6")
            {
                finance();
                double s = 0, f = 0, h = 0;
                string dayy = dateday();
                string monthy = datemon();
                string yeary = dateyear();
                string datenow = dayy + "/" + monthy + "/" + yeary;

                DataTable table = new DataTable();
                table.Columns.Add("ID", typeof(string));
                table.Columns.Add("name", typeof(string));
                table.Columns.Add("value", typeof(string));
                table.Columns.Add("month count", typeof(string));
                table.Columns["ID"].ReadOnly = true;
                table.Columns["name"].ReadOnly = true;
                table.Columns["value"].ReadOnly = true;
                table.Columns["month count"].ReadOnly = true;
                Open_sql();
                int sum = 0;

                cmd = new SqlCommand("SELECT [STid],[name],[value],[monthcount] FROM [dbo].[daylyfees] where [date]=@dt", sqlconn);
                cmd.Parameters.AddWithValue("@dt", datenow);
                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    DataRow row = table.NewRow();
                    row["ID"] = dr.GetValue(0).ToString();
                    row["name"] = dr.GetValue(1).ToString();
                    row["value"] = dr.GetValue(2).ToString();
                    sum += int.Parse(dr.GetValue(2).ToString());
                    row["month count"] = dr.GetValue(3).ToString();
                    table.Rows.Add(row);
                }
                Close_sql();
                txttotalfees.Text = sum.ToString();
                if (txttotalfees.Text != "0")
                {
                    GVdalyfees.DataSource = table;
                    GVdalyfees.DataBind();
                    /*GVdalyfees.Columns[0].HeaderText = "ID";
                    GVdalyfees.Columns[1].HeaderText = "الاسم";
                    GVdalyfees.Columns[2].HeaderText = "القيمه";
                    GVdalyfees.Columns[3].HeaderText = "عدد الاشهر";*/
                    TextBox19.Visible = false;
                    TextBox20.Visible = false;
                    Button18.Visible = false;
                    Label44.Visible = false;
                    Label45.Visible = false;
                    TextBox22.Visible = false;
                    TextBox23.Visible = false;
                    Open_sql();
                    if (lbltit.Text == "SP")
                        cmd = new SqlCommand("select sum (vale)from [AdminfeeRule] where [date] like N'" + datenow + "%' ", sqlconn);
                    else
                        cmd = new SqlCommand("select sum (vale)from [AdminfeeRule] where [date] like N'" + datenow + "%' and [ID]='" + lblid.Text + "'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        if (dr.GetValue(0).ToString() == "")
                            f = 0;
                        else
                            f = double.Parse(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                    if (f != 0)
                    {
                        s = double.Parse(txttotalfees.Text);
                        h = s - f;
                        TextBox22.Text = Convert.ToString(f);
                        TextBox23.Text = Convert.ToString(h);
                        Label44.Visible = true;
                        Label45.Visible = true;
                        TextBox22.Visible = true;
                        TextBox23.Visible = true;
                    }
                }

                else if (txttotalfees.Text == "0")
                {
                    txttotalfees.Text = "0";
                }

            }
                #endregion
                #region T8
            else if (ASPxPageControl1.ActiveTabPage.Name == "T8")
            {
                Label16.Text = "";
                TextBox8.Text = "";
                TextBox9.Text = "";
                TextBox10.Text = "";
                Button2.Visible = false;
                Button4.Visible = false;
                Button1.Visible = true;
                RadioButton1.Checked = false;
                RadioButton2.Checked = false;
                RadioButton3.Checked = false;
                RadioButton4.Checked = false;
                RadioButton5.Checked = false;
                RadioButton6.Checked = false;
                RadioButton7.Checked = false;
                RadioButton8.Checked = false;
                DropDownList2.Items.Clear();
            }
                #endregion
                #region T9
            else if (ASPxPageControl1.ActiveTabPage.Name == "T9")
            {
                Label16.Text = "";
                TextBox11.Text = "0";
                TextBox12.Text = "";
                TextBox13.Text = "";
                Button5.Visible = false;
                Button6.Visible = false;
                Button7.Visible = true;
                CheckBox5.Checked = false;
            }
                #endregion
                #region T10
            else if (ASPxPageControl1.ActiveTabPage.Name == "T10")
            {
                Response.Redirect("uploadpage.aspx");
            }
                #endregion
                #region T11
            else if (ASPxPageControl1.ActiveTabPage.Name == "T11")
            {
                Drepshow.Items.Clear();
                Drepshow.Items.Add("Select group");
                string dday = dateday();
                string dmonth = datemon();
                ListBox lid = new ListBox();
                if (dateweek(0).ToLower() == "friday")
                    lblday.Text = dateweek(-1).ToLower();
                else
                    lblday.Text = dateweek(0).ToLower();
                cmd = new SqlCommand("SELECT [GroupName] FROM Groups_table_dates WHERE DayData=@dy", sqlconn);
                cmd.Parameters.AddWithValue("@dy", lblday.Text);
                Open_sql();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Drepshow.Items.Add(dr.GetValue(0).ToString());
                    lid.Items.Add(dr.GetValue(0).ToString());
                }
                Close_sql();
                cmd = new SqlCommand("SELECT [ID] FROM [dbo].[cheakCL] WHERE CD=@dt", sqlconn);
                cmd.Parameters.AddWithValue("@dt", dday + dmonth);
                Open_sql();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Drepshow.Items.Remove(dr.GetValue(0).ToString());
                    lid.Items.Remove(dr.GetValue(0).ToString());
                }
                Close_sql();
                for (int i = 0; i < lid.Items.Count; i++)
                {
                    int chids = 1;
                    char[] spid = Split(lid.Items[i].ToString());
                    string fid = spid[0].ToString() + spid[1].ToString() + spid[2].ToString();
                    cmd = new SqlCommand("SELECT count([ID]) FROM [dbo].[ST_Data] where ID like '" + fid + "%' and Class= '" + spid[3].ToString() + "'", sqlconn);
                    Open_sql();
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        chids = int.Parse(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                    if (chids == 0)
                        Drepshow.Items.Remove(lid.Items[i].ToString());
                }
            }
                #endregion
                #region T14
            else if (ASPxPageControl1.ActiveTabPage.Name == "T14")
            {
                string dayy = dateday();
                string monthy = datemon();
                string yeary = dateyear();
                string datenow = dayy + "/" + monthy + "/" + yeary;
                DataTable table = new DataTable();
                table.Columns.Add("id");
                table.Columns.Add("nm");
                table.Columns.Add("at");
                table.Columns.Add("dp");
                table.Columns.Add("dt");
                Open_sql();
                cmd = new SqlCommand("SELECT  dbo.Admins_register.Guidid, dbo.Admins.Name, dbo.Admins_register.enter, dbo.Admins_register.outt, dbo.Admins_register.actual_hourss FROM  dbo.Admins_register cross JOIN  dbo.Admins  where  dbo.Admins_register.Guidid= dbo.Admins.ID and  dbo.Admins_register.day ='" + dayy + "'and dbo.Admins_register.month='" + monthy + "' and dbo.Admins_register.Guidid like N'GD%'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DataRow row = table.NewRow();
                    row["id"] = dr.GetValue(0).ToString();
                    row["nm"] = dr.GetValue(1).ToString();
                    row["at"] = dr.GetValue(2).ToString();
                    row["dp"] = dr.GetValue(3).ToString();
                    row["dt"] = dr.GetValue(4).ToString();
                    table.Rows.Add(row);
                }
                Close_sql();
                GridView6.DataSource = table;
                GridView6.DataBind();
                GridView6.Visible = true;
            }
                #endregion
                #region T15
            else if (ASPxPageControl1.ActiveTabPage.Name == "T15")
            {
                taskdt.Visible = false; taskdt0.Visible = false; ; taskdt1.Visible = false; ; taskdt2.Visible = false; ;
                taskdt.Text = "";
                CheckBox11.Visible = false;
                CheckBox105.Visible = false;
                GridView13.Visible = false;
                GridView7.Visible = false;
                GridView8.Visible = false;
                GridView9.Visible = false;
                GridView12.Visible = false;
                zee.Visible = false;
                DropDownList10.Visible = false;
                RadioButton10.Checked = false;
                RadioButton11.Checked = false;
            }
                #endregion
                #region T16
            else if (ASPxPageControl1.ActiveTabPage.Name == "T16")
            {
                string dayy = dateday();
                string monthy = datemon();
                string yeary = dateyear();
                string datenow = dayy + "/" + monthy + "/" + yeary;
                Open_sql(); double fc = 0; ListBox cv = new ListBox(); string fg = "";
                cmd = new SqlCommand("select top 1(inc) from inspection where month = '" + monthy + "' order by inc desc", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    fg = (dr.GetValue(0).ToString());
                }
                Close_sql();
                double cff = double.Parse(fg) - 1;
                string ffc = Convert.ToString(cff);
                fc = (double.Parse(fg) - 1) * 5;
                if (fc == 0) { fc = 1; }
                DataTable table = new DataTable();
                table.Columns.Add("id");
                table.Columns.Add("te");
                table.Columns.Add("ca");
                table.Columns.Add("ow");
                Open_sql();
                cmd = new SqlCommand("select  [ID],[technician_total] ,[Class_management_total],[hard_total] from [inspection] where [month]='" + monthy + "'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DataRow row = table.NewRow();
                    row["id"] = dr.GetValue(0).ToString();
                    row["te"] = Math.Round(((double.Parse(dr.GetValue(1).ToString()) / fc) * 100), 2) + "%";
                    row["ca"] = Math.Round(((double.Parse(dr.GetValue(2).ToString()) / fc) * 100), 2) + "%";
                    row["ow"] = Math.Round(((double.Parse(dr.GetValue(3).ToString()) / fc) * 100), 2) + "%";
                    table.Rows.Add(row);
                }
                Close_sql();
                GridView10.DataSource = table;
                GridView10.DataBind();
                GridView10.Visible = true;
                DropDownList12.Items.Clear();
                DropDownList12.Items.Add("Select guide");
                cmd = new SqlCommand("SELECT  distinct[Guidid] FROM Groups_table_dates", sqlconn);
                Open_sql();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DropDownList12.Items.Add(dr.GetValue(0).ToString());
                }
                Close_sql();
                DataTable tble = new DataTable();
                tble.Columns.Add("te");
                tble.Columns.Add("cf");

                cmd = new SqlCommand("SELECT  note" + ffc + " from [inspection] where [month]='" + monthy + "'and [ID]='" + lblid.Text + "'", sqlconn);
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
                GridView11.Visible = false;
            }
                #endregion
                #region T17
            else if (ASPxPageControl1.ActiveTabPage.Name == "T17")
            {
                var students = sql.GetAll_ST_Data();
                if (students.Count > 0)
                {
                    DataTable table = new DataTable();
                    table.Columns.Add("id", typeof(string));
                    table.Columns.Add("st", typeof(string));
                    table.Columns.Add("ph", typeof(string));
                    table.Columns.Add("sph", typeof(string));
                    table.Columns.Add("mn", typeof(string));
                    table.Columns.Add("vl", typeof(string));
                    List<FeesNotEurnedFromStudents> STFees = new List<FeesNotEurnedFromStudents>();
                    var GroupFess = sql.GetAll_FeesValue();
                    var FreeFee = sql.GetAll_free_spcial_fee();
                    foreach(var student in students)
                    {
                        FeesNotEurnedFromStudents STFee = new FeesNotEurnedFromStudents();
                        STFee.Id = student.ID;
                        STFee.name = student.Name;
                        STFee.ParentPhone = student.parent_Phone;
                        STFee.StudentPhone = student.ST_Phone;
                        STFee.Value = 0;
                        for (int i = 1; i < Helper.MonthIntRevarse(DateTime.Now.Month); i++)
                        {
                            var monthfee = sql.GetAll_Month_Data(Helper.MonthyRevarseString(i)).FirstOrDefault(p=>p.ID==student.ID&&p.mony=="N");
                            if (monthfee != null)
                            {
                                var STFree = FreeFee.FirstOrDefault(p => p.ID == student.ID);
                                if (STFree != null)
                                {
                                    STFee.Value += STFree.feevalue;
                                    STFee.Months += Helper.MonthRevarseInt(i) + " , ";
                                }
                                else
                                {
                                    STFee.Value += GroupFess.FirstOrDefault(p => p.Grade.ToLower() == Helper.GetGrade(student.ID).ToLower()).Value;
                                    STFee.Months += Helper.MonthRevarseInt(i) + " , ";
                                }
                            }
                        }
                        if (STFee.Value > 0)
                            STFees.Add(STFee);
                    }
                    foreach (var Fee in STFees)
                    {
                        DataRow row = table.NewRow();
                        row["ID"] = Fee.Id;
                        row["st"] = Fee.name;
                        row["ph"] = Fee.ParentPhone;
                        row["sph"] = Fee.StudentPhone;
                        row["mn"] = Fee.Months;
                        row["vl"] = Fee.Value;
                        table.Rows.Add(row);
                    }
                    GridView15.DataSource = table;
                    GridView15.DataBind();
                    GridView15.Columns[0].HeaderText = "ID";
                    GridView15.Columns[1].HeaderText = "Student name";
                    GridView15.Columns[2].HeaderText = "Phone";
                    GridView15.Columns[3].HeaderText = "Student phone";
                    GridView15.Columns[4].HeaderText = "Months";
                    GridView15.Columns[5].HeaderText = "Debt value";
                    GridView15.Visible = true;
                }
                #region Old Code
                /*
                listidds.Items.Clear();
                Open_sql();
                cmd = new SqlCommand("SELECT [ID] FROM [dbo].[ST_Data]", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    listidds.Items.Add(dr.GetValue(0).ToString());
                }
                Close_sql();
                if (listidds.Items.Count > 0)
                {
                    DataTable table = new DataTable();
                    table.Columns.Add("id", typeof(string));
                    table.Columns.Add("st", typeof(string));
                    table.Columns.Add("ph", typeof(string));
                    table.Columns.Add("sph", typeof(string));
                    table.Columns.Add("mn", typeof(string));
                    table.Columns.Add("vl", typeof(string));
                    for (int idd = 0; idd < listidds.Items.Count; idd++)
                    {
                        liststfecheak.Items.Clear();
                        liststfeday.Items.Clear();
                        ///////////////////////////////////////
                        string name = "", pp = "", sp = "", startprog = "", stdateent = "";
                        int[] index = new int[12];
                        int ind = 0;
                        Open_sql();
                        cmd = new SqlCommand("SELECT [comand_value] FROM [dbo].[Setting] where [comand_name]='start_date'", sqlconn);
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            startprog = dr.GetValue(0).ToString();
                        }
                        Close_sql();
                        //////////////////////////////
                        Open_sql();
                        cmd = new SqlCommand("SELECT [Name],[parent_Phone],[ST_Phone],[Date] FROM [dbo].[ST_Data] WHERE ID=@st", sqlconn);
                        cmd.Parameters.AddWithValue("@st", listidds.Items[idd].ToString().ToLower());
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            stdateent = dr.GetValue(3).ToString();
                            name = dr.GetValue(0).ToString();
                            pp = dr.GetValue(1).ToString();
                            sp = dr.GetValue(2).ToString();
                        }
                        Close_sql();
                        if (DateTime.Compare(DateTime.Parse(DateTime.Parse(stdateent, new CultureInfo("en-GB")).ToShortDateString()), DateTime.Parse(startprog, new CultureInfo("en-GB"))) <= 0)
                            stdateent = startprog;
                        for (int i = Monthy(DateTime.Parse(stdateent, new CultureInfo("en-GB")).Month); i < Monthy(DateTime.Now.Month); i++)
                        {
                            //int x = int.Parse(DateTime.Now.ToLongDateString());
                            Open_sql();
                            cmd = new SqlCommand("SELECT [mony],[dayleft] FROM [dbo].[" + monthyrv(i) + "_Data] WHERE ID=@st", sqlconn);
                            cmd.Parameters.AddWithValue("@st", listidds.Items[idd].ToString().ToLower());
                            dr = cmd.ExecuteReader();
                            while (dr.Read())
                            {
                                liststfecheak.Items.Add(dr.GetValue(0).ToString());
                                liststfeday.Items.Add(dr.GetValue(1).ToString());
                                if (dr.GetValue(0).ToString() == "N")
                                {
                                    index[ind] = i;
                                    ind++;
                                }
                            }
                            Close_sql();
                        }
                        string monthes = "";
                        if (ind > 0)
                            monthes = Monthyret(index[0]).ToString();
                        for (int i = 1; i < ind; i++)
                            monthes = monthes + " , " + Monthyret(index[i]);
                        /////////////////////
                        if (liststfecheak.Items.Count > 1)
                        {
                            char[] splid = Split(listidds.Items[idd].ToString().ToLower());
                            string gid = splid[0].ToString() + splid[1].ToString() + splid[2].ToString();
                            double feevalue = 0, allfees = 0;
                            double spicial_val = -1;
                            Open_sql();
                            cmd = new SqlCommand("SELECT [feevalue] FROM [dbo].[free_spcial_fee] where ID=@st and del='N'", sqlconn);
                            cmd.Parameters.AddWithValue("@st", listidds.Items[idd].ToString().ToLower());
                            dr = cmd.ExecuteReader();
                            while (dr.Read())
                            {
                                spicial_val = double.Parse(dr.GetValue(0).ToString());
                            }
                            Close_sql();
                            if (spicial_val == -1)
                            {
                                Open_sql();
                                cmd = new SqlCommand("SELECT [Value] FROM [dbo].[FeesValue] WHERE Grade=@st", sqlconn);
                                cmd.Parameters.AddWithValue("@st", gid);
                                dr = cmd.ExecuteReader();
                                while (dr.Read())
                                {
                                    feevalue = double.Parse(dr.GetValue(0).ToString());
                                }
                                Close_sql();
                            }
                            else
                                feevalue = spicial_val;
                            for (int i = 0; i < liststfecheak.Items.Count; i++)
                                if (liststfecheak.Items[i].ToString() == "N")
                                {
                                    if (liststfeday.Items[i].ToString() == "0")
                                        allfees = allfees + feevalue;
                                    else
                                    {
                                        double feevalday = feevalue / 30;
                                        double feeval_days = double.Parse(liststfeday.Items[i].ToString());
                                        double fevl = feeval_days * feevalday;
                                        allfees = allfees + Math.Ceiling(fevl);
                                    }
                                }
                            ////////////////////
                            DataRow row = table.NewRow();
                            row["ID"] = listidds.Items[idd].ToString().ToLower();
                            row["st"] = name;
                            row["ph"] = pp;
                            row["sph"] = sp;
                            row["mn"] = monthes;
                            row["vl"] = allfees;
                            if (allfees > 0)
                                table.Rows.Add(row);

                        }
                    }
                    GridView15.DataSource = table;
                    GridView15.DataBind();
                    GridView15.Columns[0].HeaderText = "ID";
                    GridView15.Columns[1].HeaderText = "Student name";
                    GridView15.Columns[2].HeaderText = "Phone";
                    GridView15.Columns[3].HeaderText = "Student phone";
                    GridView15.Columns[4].HeaderText = "Months";
                    GridView15.Columns[5].HeaderText = "Debt value";
                    GridView15.Visible = true;
                }*/
                #endregion

            }
                #endregion
                #region T19
            else if (ASPxPageControl1.ActiveTabPage.Name == "T19")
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
                table.Columns.Add("id");
                table.Columns.Add("te");
                table.Columns.Add("cl");
                table.Columns.Add("ow");
                table.Columns.Add("at");
                table.Columns.Add("tot");
                Open_sql();
                cmd = new SqlCommand("select [ID], [technician_total] ,[Class_management_total],[hard_total],[Time_Management_total] from [inspection] where [month]='" + monthy + "'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DataRow row = table.NewRow();
                    row["id"] = dr.GetValue(0).ToString();
                    row["te"] = Math.Round(((double.Parse(dr.GetValue(1).ToString()) / 50) * 100), 2) + "%";
                    row["cl"] = Math.Round(((double.Parse(dr.GetValue(2).ToString()) / 50) * 100), 2) + "%";
                    row["ow"] = Math.Round(((double.Parse(dr.GetValue(3).ToString()) / 50) * 100), 2) + "%";
                    row["at"] = Math.Round(((double.Parse(dr.GetValue(4).ToString()) / 50) * 100), 2) + "%";
                    row["tot"] = Math.Round((((((double.Parse(dr.GetValue(4).ToString()))) + ((double.Parse(dr.GetValue(1).ToString()))) + ((double.Parse(dr.GetValue(2).ToString()))) + ((double.Parse(dr.GetValue(3).ToString())))) / 200) * 100), 2) + "%";
                    table.Rows.Add(row);
                }
                Close_sql();
                GridView17.DataSource = table;
                GridView17.DataBind();
                GridView17.Visible = true;
            }
                #endregion
                #region T20
            else if (ASPxPageControl1.ActiveTabPage.Name == "T20")
            {
                RadioButton9.Checked = false;
                RadioButton16.Checked = false;
                RadioButton12.Checked = false;
                RadioButton15.Checked = false;
                GridView19.Visible = false;
                trdt.Visible = false;
                tredt.Visible = false;
                DropDownList8.Visible = false;
                DropDownList9.Visible = false;
                DropDownList14.Visible = false;

            }
#endregion
        }
        protected void CheckBox113_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox113.Checked)
            {
                DropDownList5.Items.Clear();
                DropDownList5.Items.Add("Select group");
                Open_sql();
                cmd = new SqlCommand("select distinct [GroupName] from [Groups_table_dates]", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DropDownList5.Items.Add(dr.GetValue(0).ToString());
                }
                Close_sql();
            }
            else
                TBAdminNote.Visible = false;
        }
        protected void Button12_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < GridView24.Rows.Count; i++)
            {
                sql.Update_ST_Data(new ST_Data()
                {
                    ID = GridView24.Rows[i].Cells[0].Text,
                    end_admin_note = ((TextBox)GridView24.Rows[i].FindControl("txtnote")).Text
                });
            }
            GridView24.Visible = false;
        }
        /////////////////////////////////////////
    }
}
