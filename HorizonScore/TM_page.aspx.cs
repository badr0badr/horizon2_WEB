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
using DevExpress.XtraExport;
using DevExpress.XtraEditors;
using System.Drawing;
using System.Text;
using Microsoft.Office;
using System.Threading.Tasks;
namespace HorizonScore
{
    public partial class TM_page : System.Web.UI.Page
    {
        # region Mainfn
        private static string con = ConfigurationManager.ConnectionStrings["sqlcon"].ConnectionString;
        private static SqlConnection sqlconn = new SqlConnection(con);
        private static SqlCommand cmd;
        private static SqlDataReader dr;
        private Color green = Color.Green;
        private Color brown = Color.Orange;
        private Color red = Color.FromArgb(255, 51, 0);
        private Color purple = Color.FromArgb(155, 61, 0);
        private Color white = Color.White;
        public string[] Split(string idcode)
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
        public string dateyear()
        {
            cmd = new SqlCommand("select DATEPART(YY,GETDATE())", sqlconn);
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
        public string daty()
        {
            string asa = "", aas = "", saa = "";
            asa = dateday();
            aas = datemon();
            saa = dateyear();
            string dates = asa + "/" + aas + "/" + saa;
            return dates;
        }
        SQLSheet sql = new SQLSheet();
        protected void Page_Load(object sender, EventArgs e)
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
                if (lbltit.Text == "GD" || lbltit.Text == "AD")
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
            if (dateweek(-1).ToLower() == "friday")
                cmd = new SqlCommand("SELECT distinct [GroupName] FROM [dbo].[Groups_table_dates] WHERE  DayData='" + dateweek(-2).ToLower() + "'", sqlconn);
            else
                cmd = new SqlCommand("SELECT distinct [GroupName] FROM [dbo].[Groups_table_dates] WHERE  DayData='" + dateweek(-1).ToLower() + "'", sqlconn);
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

                DataTable tabl = new DataTable();
                tabl.Columns.Add("ID");
                tabl.Columns.Add("name");
                tabl.Columns.Add("hwre");
                tabl.Columns.Add("clrev");
                for (int i = 0; i < arry; i++)
                {
                    DataRow row = tabl.NewRow();
                    if (i < lits.Items.Count)
                        row["ID"] = lits.Items[i].Text;
                    else
                        row["ID"] = "";
                    if (i < lis.Items.Count)
                        row["name"] = lis.Items[i].Text;
                    else
                        row["name"] = "";
                    if (i < lig.Items.Count)
                        row["hwre"] = lig.Items[i].Text;
                    else
                        row["hwre"] = "";
                    if (i < litg.Items.Count)
                        row["clrev"] = litg.Items[i].Text;
                    else
                        row["clrev"] = "";
                    tabl.Rows.Add(row);
                    GridView21.DataSource = tabl;
                    GridView21.DataBind();
                    GridView21.Visible = true;
                }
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
        #endregion

        # region Exam setting
        protected void CheckBox1_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox3.Visible = false;
            DropDownList5.Visible = false;
            if (CheckBox1.Checked == true)
            {
                CheckBox2.Checked = false;
                Label10.Text = "Exam type :";
                Label11.Text = "Number of all questions";
                Label16.Text = "Month : ";
                Label13.Text = "Exam time";
                Label14.Text = "Essay questions : ";
                Label12.Text = "Select subject";
                tbdet.Visible = true;
                Calendar2.Visible = false;
                DropDownList1.Enabled = true;
                DropDownList1.Items.Clear();
                DropDownList1.Items.Add("Select Grade");
                DropDownList1.Items.Add("1h");
                DropDownList1.Items.Add("2h");
                DropDownList1.Items.Add("3h");
                Button1.Visible = false;
                DropDownList2.Visible = true;
                DropDownList3.Visible = true;
                TextBox2.Visible = true;
                TextBox3.Visible = true;
                TextBox8.Visible = true;
                DropDownList4.Visible = true;
            }
            if (CheckBox1.Checked == false)
            {
                tbdet.Visible = false;
            }
        }
        protected void CheckBox2_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox3.Visible = false;
            if (CheckBox2.Checked == true)
            {
                CheckBox1.Checked = false;
                Label7.Text = " ";
                Label10.Text = "";
                Label13.Text = "";
                Label14.Text = " ";
                Label12.Text = "";
                Label16.Text = "";
                Label11.Text = "";
                //Label7.Text = "Exam type : ";
                //Label10.Text = "Select group :";
                //Label13.Text = "Lesson";
                //Label14.Text = "Essay questions : ";
                //Label12.Text = "Select subject";
                tbdet.Visible = true;
                Calendar2.Visible = false;
                DropDownList1.Enabled = true;
                DropDownList2.Visible = false;
                DropDownList3.Visible = false;
                DropDownList4.Visible = false;
                DropDownList5.Visible = false;
                TextBox2.Visible = false;
                TextBox8.Visible = false;
                TextBox3.Visible = false;
                TextBox1.Visible = false;
                Open_sql();
                DropDownList1.Items.Clear();
                DropDownList1.Items.Add("Select type");
                cmd = new SqlCommand("select distinct [Etype] from [New_Exam_Setting] ", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DropDownList1.Items.Add(dr.GetValue(0).ToString());
                }
                Close_sql();
                Button4.Visible = false;
                Label7.Text = "Exam type : ";
            }
            if (CheckBox2.Checked == false)
            {
                tbdet.Visible = false;
            }
        }
        protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
        {
            CheckBox3.Visible = false;
            Calendar2.Visible = false;
            if (CheckBox1.Checked == true)
            {
                if (DropDownList1.SelectedIndex == 0) { }
                if (DropDownList1.SelectedIndex != 0)
                {
                    DropDownList2.Items.Clear();
                    DropDownList2.Items.Add("Select type");
                    DropDownList2.Items.Add("Weekly exam");
                    DropDownList2.Items.Add("Monthly exam");
                    DropDownList2.Items.Add("Periodic exam");
                    DropDownList3.Items.Clear();
                    DropDownList3.Items.Add("Select subject");
                    Open_sql();
                    cmd = new SqlCommand("select distinct(type) from [hw_data] where [groupid] like N'" + DropDownList1.SelectedItem.Text + "%'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        DropDownList3.Items.Add(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                    DropDownList3.Visible = true;
                }
            }
            else if (CheckBox2.Checked == true)
            {
                Calendar2.Visible = false;
                DropDownList2.Visible = false;
                DropDownList3.Visible = false;
                DropDownList4.Visible = false;
                TextBox2.Visible = false;
                TextBox8.Visible = false;
                TextBox3.Visible = false;
                TextBox1.Visible = false;
                DropDownList2.Items.Clear();
                DropDownList2.Items.Add("Select grade");
                Open_sql();
                cmd = new SqlCommand("select [groupid] from [New_Exam_Setting]  where [Etype]='" + DropDownList1.SelectedItem.Text + "'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DropDownList2.Items.Add(dr.GetValue(0).ToString());
                }
                Close_sql();
                DropDownList2.Visible = true;
                Label10.Text = "Select group :";
            }
        }
        protected void DropDownList2_SelectedIndexChanged(object sender, EventArgs e)
        {
            CheckBox3.Visible = false;
            if (CheckBox1.Checked == true)
            {
                if (DropDownList2.SelectedItem.Text == "Periodic exam")
                {
                    Calendar2.Visible = true;
                }
                else
                {
                    Calendar2.Visible = false;
                }
            }
            else if (CheckBox2.Checked == true)
            {
                Calendar2.Visible = false;
                DropDownList3.Visible = false;
                DropDownList4.Visible = false;
                TextBox2.Visible = false;
                TextBox8.Visible = false;
                TextBox3.Visible = false;
                TextBox1.Visible = false;
                DropDownList4.Items.Clear();
                DropDownList4.Items.Add("Select type");
                Open_sql();
                cmd = new SqlCommand("select [department]  from [New_Exam_Setting] where [Etype]='" + DropDownList1.SelectedItem.Text + "' and [groupid]='" + DropDownList2.SelectedItem.Text + "'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DropDownList4.Items.Add(dr.GetValue(0).ToString());
                }
                Close_sql();
                DropDownList4.Visible = true;
                Label16.Text = "Select subject";
            }


        }
        protected void DropDownList3_SelectedIndexChanged(object sender, EventArgs e)
        {

            CheckBox3.Visible = false;
            if (CheckBox1.Checked == true) { }

            if (CheckBox2.Checked == true)
            {
                DropDownList5.Items.Clear();
                DropDownList5.Items.Add("Select lesson");
                Open_sql();
                cmd = new SqlCommand("select distinct[Q_unit] from [" + lblgrd.Text + "_examination_Q_data] where department='" + DropDownList3.SelectedItem.Text + "' ", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DropDownList5.Items.Add(dr.GetValue(0).ToString());
                }
                Close_sql();
                DropDownList5.Visible = true;
                TextBox3.Visible = true;
                Button1.Visible = true;
            }
        }
        protected void DropDownList4_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CheckBox2.Checked == true)
            {
                lblgrd.Text = ""; lbltpe.Text = "e"; lblgrd.Text = DropDownList2.SelectedItem.Text + lbltpe.Text;
                lblexm.Text = DropDownList1.SelectedItem.Text;
                // if (DropDownList1.SelectedItem.Text == "Periodic exam")
                {
                    ListBox ids = new ListBox();
                    Open_sql();
                    cmd = new SqlCommand("select [ID] from [ST_Data] where [ID] like N'" + lblgrd.Text + "%'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        ids.Items.Add(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                    string qwe = "", uyt = "";
                    Open_sql();
                    cmd = new SqlCommand("select distinct(month) from New_Exams_Data where id like N'" + DropDownList2.SelectedItem.Text + "%' and [Etype]='Monthly exam'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        qwe = dr.GetValue(0).ToString();
                    }
                    Close_sql();
                    Open_sql();
                    cmd = new SqlCommand("select distinct(month) from New_Exam_Setting where groupid like N'" + DropDownList2.SelectedItem.Text + "%' and [Etype]='Monthly exam'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        uyt = dr.GetValue(0).ToString();
                    }
                    Close_sql();
                    Calendar2.Visible = false;
                    DropDownList3.Visible = false;

                    TextBox2.Visible = false;
                    TextBox8.Visible = false;
                    TextBox3.Visible = false;
                    TextBox1.Visible = false;
                    Label13.Text = "Lesson";
                    Label14.Text = "Number of questions : ";
                    DataTable table = new DataTable();
                    table.Columns.Add("gd");
                    table.Columns.Add("ext");
                    table.Columns.Add("dep");
                    table.Columns.Add("mn");
                    table.Columns.Add("tix");
                    table.Columns.Add("nr");
                    table.Columns.Add("es");
                    Open_sql();
                    cmd = new SqlCommand("select [groupid],[Etype],[department],[month],[timer_min] ,[NQ],[essay] from [New_Exam_Setting] where [Etype]='" + DropDownList1.SelectedItem.Text + "'and [groupid]='" + DropDownList2.SelectedItem.Text + "' and [department]='" + DropDownList4.SelectedItem.Text + "'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {

                        DataRow row = table.NewRow();
                        row["gd"] = dr.GetValue(0).ToString();
                        row["ext"] = dr.GetValue(1).ToString();
                        row["dep"] = dr.GetValue(2).ToString();
                        row["mn"] = dr.GetValue(3).ToString();
                        row["tix"] = dr.GetValue(4).ToString();
                        row["nr"] = dr.GetValue(5).ToString();
                        row["es"] = dr.GetValue(6).ToString();
                        table.Rows.Add(row);

                    }
                    Close_sql();
                    GridView2.DataSource = table;
                    GridView2.DataBind();
                    GridView2.Visible = true;



                    if (qwe != uyt)
                    {
                        for (int i = 0; i < ids.Items.Count; i++)
                        {
                            Open_sql();
                            cmd = new SqlCommand("delete [New_Exams_Data] where [ID]='" + ids.Items[i].Text + "' and [Etype]='" + DropDownList1.SelectedItem.Text + "'and [department]='" + DropDownList4.SelectedItem.Text + "'", sqlconn);
                            cmd.ExecuteNonQuery();
                            Close_sql();
                        }
                        for (int i = 0; i < ids.Items.Count; i++)
                        {
                            Open_sql();
                            cmd = new SqlCommand("INSERT INTO [dbo].[New_Exams_Data] ([ID]  ,[month]  ,[Etype] ,[department]  ,[Timein_out] ,[Date] ,[result] ,[Last_index] ,[NQ],[qanswer] ,[ST_answers] ,[answers] ,[paths],[finshed]) values('" + ids.Items[i].Text + "','" + GridView2.Rows[0].Cells[3].Text + "','" + GridView2.Rows[0].Cells[1].Text + "','" + GridView2.Rows[0].Cells[2].Text + "','','','0','1','" + GridView2.Rows[0].Cells[5].Text + "','','','','','0')", sqlconn);
                            cmd.ExecuteNonQuery();
                            Close_sql();
                        }
                    }
                    Calendar2.Visible = false;
                    DropDownList3.Visible = false;


                    DropDownList3.Items.Clear();
                    DropDownList3.Items.Add("Select department");
                    Open_sql();
                    cmd = new SqlCommand("select distinct[department]  from [" + lblgrd.Text + "_examination_Q_data] ", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        DropDownList3.Items.Add(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                    DropDownList3.Visible = true;
                    Label12.Text = "Select department";
                }

            }
        }
        protected void Button4_Click(object sender, EventArgs e)
        {

            CheckBox3.Visible = false;
            string qww = "";
            Open_sql();
            cmd = new SqlCommand("select [department] from [New_Exam_Setting] where [groupid]= '" + DropDownList1.SelectedItem.Text + "' and [Etype]='" + DropDownList2.SelectedItem.Text + "'and [department]='" + DropDownList3.SelectedItem.Text + "'", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                qww = dr.GetValue(0).ToString();
            }
            Close_sql();
            if (DropDownList2.SelectedItem.Text == "Monthly exam")
            {
                if (qww == "")
                {
                    if (TextBox3.Text == "")
                        TextBox3.Text = "0";
                    Open_sql();
                    cmd = new SqlCommand("INSERT INTO [dbo].[New_Exam_Setting] ([groupid] ,[department] ,[Etype] ,[month] ,[date] ,[timer_min] ,[NQ],[essay]) VALUES ('" + DropDownList1.SelectedItem.Text + "','" + DropDownList3.SelectedItem.Text + "','" + DropDownList2.SelectedItem.Text + "','" + DropDownList4.SelectedItem.Text + "','','" + TextBox2.Text + "','" + TextBox8.Text + "' ,'" + TextBox3.Text + "')", sqlconn);
                    cmd.ExecuteNonQuery();
                    Close_sql();
                }
                if (qww != "")
                {
                    if (TextBox3.Text == "")
                        TextBox3.Text = "0";
                    Open_sql();
                    cmd = new SqlCommand("update [New_Exam_Setting] set [month] ='" + DropDownList4.SelectedItem.Text + "' ,[timer_min]='" + TextBox2.Text + "' ,[NQ]='" + TextBox8.Text + "', [essay]='" + TextBox3.Text + "' where [groupid]= '" + DropDownList1.SelectedItem.Text + "' and [Etype]='" + DropDownList2.SelectedItem.Text + "'and [department]='" + DropDownList3.SelectedItem.Text + "'", sqlconn);
                    cmd.ExecuteNonQuery();
                    Close_sql();
                }
            }
            else if (DropDownList2.SelectedItem.Text == "Periodic exam")
            {
                string d = Calendar2.SelectedDate.Day.ToString();
                string m = Calendar2.SelectedDate.Month.ToString();
                string y = Calendar2.SelectedDate.Year.ToString();
                string date = d + "/" + m + "/" + y;
                if (qww == "")
                {
                    if (TextBox3.Text == "")
                        TextBox3.Text = "0";
                    Open_sql();
                    cmd = new SqlCommand("INSERT INTO [dbo].[New_Exam_Setting] ([groupid] ,[department] ,[Etype] ,[month] ,[date] ,[timer_min] ,[NQ],[essay]) VALUES ('" + DropDownList1.SelectedItem.Text + "','" + DropDownList3.SelectedItem.Text + "','" + DropDownList2.SelectedItem.Text + "','" + DropDownList4.SelectedItem.Text + "','" + date + "','" + TextBox2.Text + "','" + TextBox8.Text + "' ,'" + TextBox3.Text + "')", sqlconn);
                    cmd.ExecuteNonQuery();
                    Close_sql();
                }
                if (qww != "")
                {
                    if (TextBox3.Text == "")
                        TextBox3.Text = "0";
                    Open_sql();
                    cmd = new SqlCommand("update [New_Exam_Setting] set [month] ='" + DropDownList4.SelectedItem.Text + "' ,[timer_min]='" + TextBox2.Text + "' ,[NQ]='" + TextBox8.Text + "', [essay]='" + TextBox3.Text + "',[date]='" + date + "' where [groupid]= '" + DropDownList1.SelectedItem.Text + "' and [Etype]='" + DropDownList2.SelectedItem.Text + "'and [department]='" + DropDownList3.SelectedItem.Text + "'", sqlconn);
                    cmd.ExecuteNonQuery();
                    Close_sql();
                }
            }
        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            if (CheckBox3.Checked == false)
            {
                TextBox1.Visible = true;
                DataTable table = new DataTable();
                table.Columns.Add("num");
                table.Columns.Add("txt1");
                table.Columns.Add("txt2");
                table.Columns.Add("txt3");
                int xx = 1;
                int sum = 0;
                for (int i = 0; i < GridView1.Rows.Count; i++)
                {
                    DataRow row = table.NewRow();
                    row["num"] = xx;
                    row["txt1"] = GridView1.Rows[i].Cells[1].Text;
                    row["txt2"] = GridView1.Rows[i].Cells[2].Text;
                    row["txt3"] = GridView1.Rows[i].Cells[3].Text;
                    table.Rows.Add(row);
                    xx++;
                    sum += int.Parse(GridView1.Rows[i].Cells[3].Text);
                }
                DataRow row2 = table.NewRow();
                row2["num"] = xx;
                row2["txt1"] = DropDownList3.SelectedItem.Text;
                row2["txt2"] = DropDownList5.SelectedItem.Text;
                row2["txt3"] = TextBox3.Text;
                sum += int.Parse(TextBox3.Text);
                table.Rows.Add(row2);
                GridView1.DataSource = table;
                GridView1.DataBind();
                TextBox1.Text = (int.Parse(GridView2.Rows[0].Cells[5].Text) - (int.Parse(GridView2.Rows[0].Cells[6].Text) + sum)).ToString();
                TextBox2.Text = "";
                TextBox3.Text = "";
                if (int.Parse(TextBox1.Text) == 0)
                {
                    string esy = (GridView2.Rows[0].Cells[6].Text);
                    if (esy == "0")
                    {
                        Button2.Enabled = true;
                        Button2.Visible = true;
                    }
                    else if (esy != "0")
                    {
                        CheckBox3.Visible = true;
                    }
                }
                else
                    Button2.Enabled = false;
            }
            else if (CheckBox3.Checked == true)
            {
                TextBox1.Visible = true;
                DataTable tabl = new DataTable();
                tabl.Columns.Add("num");
                tabl.Columns.Add("txt1");
                tabl.Columns.Add("txt2");
                tabl.Columns.Add("txt3");
                int xx = 1;
                int sum = 0;
                for (int i = 0; i < GridView3.Rows.Count; i++)
                {
                    DataRow row = tabl.NewRow();
                    row["num"] = xx;
                    row["txt1"] = GridView3.Rows[i].Cells[1].Text;
                    row["txt2"] = GridView3.Rows[i].Cells[2].Text;
                    row["txt3"] = GridView3.Rows[i].Cells[3].Text;
                    tabl.Rows.Add(row);
                    xx++;
                    sum += int.Parse(GridView3.Rows[i].Cells[3].Text);
                }
                DataRow row2 = tabl.NewRow();
                row2["num"] = xx;
                row2["txt1"] = DropDownList3.SelectedItem.Text;
                row2["txt2"] = DropDownList5.SelectedItem.Text;
                row2["txt3"] = TextBox3.Text;
                sum += int.Parse(TextBox3.Text);
                tabl.Rows.Add(row2);
                GridView3.DataSource = tabl;
                GridView3.DataBind();
                TextBox1.Text = (int.Parse(GridView2.Rows[0].Cells[6].Text) - sum).ToString();
                TextBox2.Text = "";
                TextBox3.Text = "";
                if (int.Parse(TextBox1.Text) == 0)
                {

                    Button2.Visible = true;

                }
                else
                    Button2.Visible = false;
                Button2.Enabled = true;
            }
        }
        protected void Button2_Click(object sender, EventArgs e)
        {

            ListBox qwe = new ListBox(); ListBox que = new ListBox(); ListBox quep = new ListBox();
            Open_sql();
            cmd = new SqlCommand("select [ID] from [New_Exams_Data] where [Etype]='" + GridView2.Rows[0].Cells[1].Text + "' and [ID] like N'" + GridView2.Rows[0].Cells[0].Text + "%'", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                qwe.Items.Add(dr.GetValue(0).ToString());
            }
            Close_sql();
            if (GridView2.Rows[0].Cells[1].Text == "Monthly exam")
            {
                for (int k = 0; k < qwe.Items.Count; k++)
                {
                    que.Items.Clear();
                    for (int j = 0; j < GridView1.Rows.Count; j++)
                    {
                        Open_sql();
                        cmd = new SqlCommand("select top " + GridView1.Rows[j].Cells[3].Text + " [Q_path] from [" + lblgrd.Text + "_examination_Q_data] where [department] = '" + GridView1.Rows[j].Cells[1].Text + "' and [Q_unit]='" + GridView1.Rows[j].Cells[2].Text + "'and [Q_path] not like N'%f%'order by NEWID()", sqlconn);
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            que.Items.Add(dr.GetValue(0).ToString());
                        }
                        Close_sql();
                    }

                    if (GridView2.Rows[0].Cells[6].Text != "0")
                    {
                        for (int j = 0; j < GridView3.Rows.Count; j++)
                        {
                            Open_sql();
                            cmd = new SqlCommand("select top " + GridView3.Rows[j].Cells[3].Text + " [Q_path] from [" + lblgrd.Text + "_examination_Q_data] where [department] = '" + GridView3.Rows[j].Cells[1].Text + "' and [Q_unit]='" + GridView3.Rows[j].Cells[2].Text + "'and [Q_path]  like N'%f%'order by NEWID()", sqlconn);
                            dr = cmd.ExecuteReader();
                            while (dr.Read())
                            {
                                que.Items.Add(dr.GetValue(0).ToString());
                            }
                            Close_sql();
                        }
                    }
                    else { }
                    string answers = ""; string pathss = ""; string stanswers = "";

                    for (int i = 0; i < que.Items.Count; i++)
                    {
                        string ans = Split(que.Items[i].ToString())[que.Items[i].ToString().Length - 6];
                        pathss += (que.Items[i].ToString()) + "*";

                        {
                            answers += ans.ToUpper();
                            stanswers += "N";
                        }
                    }
                    Open_sql();
                    cmd = new SqlCommand("update [New_Exams_Data] set [NQ]='" + que.Items.Count + "',[answers]='" + answers + "',[ST_answers]='' , [paths]='" + pathss + "' where [ID]='" + qwe.Items[k].Text + "'and [Etype]='" + GridView2.Rows[0].Cells[1].Text + "' and [department]='" + GridView2.Rows[0].Cells[2].Text + "'", sqlconn);
                    cmd.ExecuteNonQuery();
                    Close_sql();


                }
            }

            if (GridView2.Rows[0].Cells[1].Text != "Monthly exam")
            {

                Open_sql();
                cmd = new SqlCommand("delete [Randomexam] where [Groupid]='" + lblgrd.Text + "'", sqlconn);
                cmd.ExecuteNonQuery();
                Close_sql();
                for (int j = 0; j < GridView1.Rows.Count; j++)
                {
                    Open_sql();
                    cmd = new SqlCommand("select top " + GridView1.Rows[j].Cells[3].Text + " [Q_path] from [" + lblgrd.Text + "_examination_Q_data] where [department] = '" + GridView1.Rows[j].Cells[1].Text + "' and [Q_unit]='" + GridView1.Rows[j].Cells[2].Text + "'and [Q_path] not like N'%f%'order by NEWID()", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        que.Items.Add(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                }

                if (GridView2.Rows[0].Cells[6].Text != "0")
                {
                    for (int j = 0; j < GridView3.Rows.Count; j++)
                    {
                        Open_sql();
                        cmd = new SqlCommand("select top " + GridView3.Rows[j].Cells[3].Text + " [Q_path] from [" + lblgrd.Text + "_examination_Q_data] where [department] = '" + GridView3.Rows[j].Cells[1].Text + "' and [Q_unit]='" + GridView3.Rows[j].Cells[2].Text + "'and [Q_path]  like N'%f%'order by NEWID()", sqlconn);
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            que.Items.Add(dr.GetValue(0).ToString());
                        }
                        Close_sql();
                    }
                }
                else { }

                for (int i = 0; i < que.Items.Count; i++)
                {
                    Open_sql();
                    cmd = new SqlCommand("insert into [Randomexam]  ([groupid],[Q_path]) values('" + lblgrd.Text + "','" + qwe.Items[i].Text + "')", sqlconn);
                    cmd.ExecuteNonQuery();
                    Close_sql();
                }
                for (int k = 0; k < qwe.Items.Count; k++)
                {
                    Open_sql();
                    cmd = new SqlCommand("select [Q_path] from [Randomexam] where [Groupid]= '" + lblgrd.Text + "'order by NEWID()", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        quep.Items.Add(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                    string answers = ""; string pathss = "";
                    for (int i = 0; i < quep.Items.Count; i++)
                    {
                        string ans = Split(quep.Items[i].ToString())[quep.Items[i].ToString().Length - 6];
                        pathss += (quep.Items[i].ToString()) + "*";

                        {
                            answers += ans.ToUpper();
                        }
                    }
                    Open_sql();
                    cmd = new SqlCommand("update [New_Exams_Data] set[NQ]='" + quep.Items.Count + "', [answers]='" + answers + "' , [paths]='" + pathss + "' where [ID]='" + qwe.Items[k].Text + "'and [Etype]='" + GridView2.Rows[0].Cells[1].Text + "' and [department]='" + GridView2.Rows[0].Cells[2].Text + "'", sqlconn);
                    cmd.ExecuteNonQuery();
                    Close_sql();
                }
            }
            tbdet.Visible = false;
            GridView2.Visible = false;
        }
        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "del")
            {
                int indx = int.Parse(e.CommandArgument.ToString()) - 1;
                DataTable table = new DataTable();
                table.Columns.Add("num");
                table.Columns.Add("txt1");
                table.Columns.Add("txt2");
                table.Columns.Add("txt3");
                int xx = 1;
                int sum = 0;
                for (int i = 0; i < GridView1.Rows.Count; i++)
                {
                    if (i != indx)
                    {
                        DataRow row = table.NewRow();
                        row["num"] = xx;
                        row["txt1"] = GridView1.Rows[i].Cells[1].Text;
                        row["txt2"] = GridView1.Rows[i].Cells[2].Text;
                        row["txt3"] = GridView1.Rows[i].Cells[3].Text;
                        table.Rows.Add(row);
                        xx++;
                        sum += int.Parse(GridView1.Rows[i].Cells[3].Text);
                    }
                }
                TextBox1.Text = (int.Parse(GridView2.Rows[0].Cells[5].Text) - sum).ToString();
                GridView1.DataSource = table;
                GridView1.DataBind();
            }
            if (e.CommandName == "dl")
            {
                int indx = int.Parse(e.CommandArgument.ToString()) - 1;
                DataTable tabl = new DataTable();
                tabl.Columns.Add("num");
                tabl.Columns.Add("txt1");
                tabl.Columns.Add("txt2");
                tabl.Columns.Add("txt3");
                int xx = 1;
                int sum = 0;
                for (int i = 0; i < GridView3.Rows.Count; i++)
                {
                    if (i != indx)
                    {
                        DataRow row = tabl.NewRow();
                        row["num"] = xx;
                        row["txt1"] = GridView3.Rows[i].Cells[1].Text;
                        row["txt2"] = GridView3.Rows[i].Cells[2].Text;
                        row["txt3"] = GridView3.Rows[i].Cells[3].Text;
                        tabl.Rows.Add(row);
                        xx++;
                        sum += int.Parse(GridView3.Rows[i].Cells[3].Text);
                    }
                }
                TextBox1.Text = (int.Parse(GridView2.Rows[0].Cells[5].Text) - sum).ToString();
                GridView3.DataSource = tabl;
                GridView3.DataBind();
            }
        }
        protected void CheckBox6_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox6.Checked == false)
            {
                Tbltime.Visible = false;
            }
            else if (CheckBox6.Checked == true)
            {
                Tbltime.Visible = true;
            }
        }
        protected void CheckBox4_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox4.Checked == false)
            {
                DropDownList6.Visible = false;
                Calendar3.Visible = false;
                TextBox9.Visible = false;
                Button11.Visible = false;
            }
            if (CheckBox4.Checked == true)
            {
                CheckBox5.Checked = false;
                DropDownList6.Visible = true;

                Button11.Visible = true;
                DropDownList6.Items.Clear();
                DropDownList6.Items.Add("Select student");
                Open_sql();
                cmd = new SqlCommand("select [ID] from [New_Exams_Data] where [Etype]= 'Monthly exam' and [ID] like N'" + lblgrd.Text + "%'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DropDownList6.Items.Add(dr.GetValue(0).ToString());
                }
                Close_sql();
            }
        }
        protected void CheckBox5_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox5.Checked == false)
            {
                DropDownList6.Visible = false;
                Calendar3.Visible = false;
                TextBox9.Visible = false;
                Button11.Visible = false;
            }
            if (CheckBox5.Checked == true)
            {
                CheckBox4.Checked = false;
                Button11.Visible = true;
                Calendar3.Visible = true;
                TextBox9.Visible = true;
            }
        }
        protected void Button11_Click(object sender, EventArgs e)
        {
            string dy = Calendar3.SelectedDate.Day.ToString();
            string mon = Calendar3.SelectedDate.Month.ToString();
            string yer = Calendar3.SelectedDate.Year.ToString();
            string day = dy + "/" + mon + "/" + yer;
            string date = TextBox9.Text;
            string tm = "";

            if (CheckBox4.Checked == true)
            {
                Open_sql();
                cmd = new SqlCommand("select [timer_min] from [New_Exam_Setting] where [Etype]='Monthly exam' and [department]='" + GridView2.Rows[0].Cells[2].Text + "' and [groupid] = '" + GridView2.Rows[0].Cells[0].Text + "'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    tm = (dr.GetValue(0).ToString());
                }
                Close_sql();
                string outt = DateTime.Parse(date, new CultureInfo("en-GB")).AddMinutes(double.Parse(tm)).ToShortTimeString();
                string inn = DateTime.Parse(date, new CultureInfo("en-GB")).ToShortTimeString();
                string[] df = outt.Split(' ');
                string time = date + "/" + outt;
                Open_sql();
                cmd = new SqlCommand("update [New_Exams_Data] set [Timein_out]='" + time + "',[Date]='" + day + "' where [ID]='" + DropDownList6.SelectedItem.Text + "' and [Etype]='Monthly exam' and [department]='" + GridView2.Rows[0].Cells[2].Text + "'", sqlconn);
                cmd.ExecuteNonQuery();
                Close_sql();
            }


            if (CheckBox5.Checked == true)
            {
                ListBox sid = new ListBox();
                CheckBox4.Checked = false;
                Open_sql();
                cmd = new SqlCommand("select [timer_min] from [New_Exam_Setting] where [Etype]='Periodic Exam' and [department]='" + GridView2.Rows[0].Cells[2].Text + "' and [groupid] = '" + GridView2.Rows[0].Cells[0].Text + "'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    tm = (dr.GetValue(0).ToString());
                }
                Close_sql();
                string outt = Convert.ToString(DateTime.Parse(date, new CultureInfo("en-GB")).AddMinutes(double.Parse(tm)));
                string[] df = outt.Split(' ');
                string bv = df[1];
                string time = date + "/" + bv;
                Open_sql();
                cmd = new SqlCommand("update [New_Exams_Data] set [Timein_out]='" + time + "',[Date]='" + day + "' where [ID] like N'" + lblgrd.Text + "%' and [Etype]='Periodic Exam' and [department]='" + GridView2.Rows[0].Cells[2].Text + "'", sqlconn);
                cmd.ExecuteNonQuery();
                Close_sql();
                Open_sql();
                cmd = new SqlCommand("select id from ST_Data where id like N'" + GridView2.Rows[0].Cells[0].Text + "e%'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    sid.Items.Add(dr.GetValue(0).ToString());
                }
                Close_sql();
                for (int i = 0; i < sid.Items.Count; i++)
                {
                    ListBox qus = new ListBox();
                    Open_sql();
                    cmd = new SqlCommand("select q_path from Randomexam where Groupid=N'" + GridView2.Rows[0].Cells[0].Text + "e' order by NEWID()", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        qus.Items.Add(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                    string answers = ""; string pathss = "", an = "";
                    for (int j = 0; j < qus.Items.Count; j++)
                    {
                        string ans = Split(qus.Items[j].ToString())[qus.Items[j].ToString().Length - 6];
                        pathss += (qus.Items[j].ToString()) + "*";

                        {
                            answers += ans.ToUpper();
                        }
                        an += "N";
                    }
                    Open_sql();
                    cmd = new SqlCommand("update [New_Exams_Data] set[NQ]='" + qus.Items.Count + "', [answers]='" + answers + "' , [paths]='" + pathss + "',[St_answers]='" + an + "' where [ID]='" + sid.Items[i].Text + "'and [Etype]='" + GridView2.Rows[0].Cells[1].Text + "' and [department]='" + GridView2.Rows[0].Cells[2].Text + "'", sqlconn);
                    cmd.ExecuteNonQuery();
                    Close_sql();
                }
            }
        }
        protected void DropDownList6_SelectedIndexChanged(object sender, EventArgs e)
        {
            Calendar3.Visible = true;
            TextBox9.Visible = true;
        }
        #endregion

        # region Edite Groups
        protected void CheckBox7_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox7.Checked == true)
            {
                CheckBox8.Checked = false;
                CheckBox9.Checked = false;
                gdscp.Visible = false;
                DropDownList8.Items.Clear();
                DropDownList8.Items.Add("Select guide");
                Open_sql();
                cmd = new SqlCommand("select id from Admins where id like N'GD%'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DropDownList8.Items.Add(dr.GetValue(0).ToString());
                }
                Close_sql();
                DropDownList8.Visible = true;
            }
            if (CheckBox7.Checked == false)
            {
                DropDownList8.Visible = false;
                Calendar1.Visible = false;
                gdscp.Visible = false;
                Button3.Visible = false;
                CheckBox8.Checked = false;
                CheckBox9.Checked = false;
            }
        }
        protected void CheckBox8_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox8.Checked == true)
            {
                CheckBox7.Checked = false;
                CheckBox9.Checked = false;
                gdscp.Visible = false;
                Calendar1.Visible = false;
                DropDownList8.Items.Clear();
                DropDownList8.Items.Add("Select group");
                Open_sql();
                cmd = new SqlCommand("select distinct [groupName] from [Groups_table_dates]", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DropDownList8.Items.Add(dr.GetValue(0).ToString());
                }
                Close_sql();
                DropDownList8.Visible = true;
            }
            if (CheckBox8.Checked == false)
            {
                DropDownList8.Visible = false;
                Calendar1.Visible = false;
                gdscp.Visible = false;
                Button3.Visible = false;
                CheckBox7.Checked = false;
                CheckBox9.Checked = false;
            }
        }
        protected void CheckBox9_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox9.Checked == true)
            {
                CheckBox7.Checked = false;
                CheckBox8.Checked = false;
                gdscp.Visible = false;
                DropDownList8.Visible = false;
                Calendar1.Visible = false;
                Button3.Visible = false;
                Response.Redirect("Recovery_guide.aspx");
            }
            if (CheckBox9.Checked == false)
            {
                DropDownList8.Visible = false;
                Calendar1.Visible = false;
                gdscp.Visible = false;
                Button3.Visible = false;
                CheckBox7.Checked = false;
                CheckBox8.Checked = false;
                CheckBox9.Checked = false;
            }
        }
        protected void DropDownList8_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CheckBox8.Checked == true)
            {
                string ds = ""; int df = 0;
                Open_sql();
                cmd = new SqlCommand("select distinct [monthhw],[admincheakHW] from [HW_CLASS_cheak_increment] where [groupid]='" + DropDownList8.SelectedItem.Text + "'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    ds = dr.GetValue(0).ToString();
                    df = Convert.ToInt16(dr.GetValue(1).ToString()) - 1;
                }
                Close_sql();
                DataTable tbl = new DataTable();
                tbl.Columns.Add("name");
                tbl.Columns.Add("year");
                tbl.Columns.Add("class");
                tbl.Columns.Add("type");
                tbl.Columns.Add("asd");
                GridView4.Columns[1].HeaderText = "H.W." + df;
                GridView4.Columns[2].HeaderText = "Class" + df;
                GridView4.Columns[3].HeaderText = "H.W. avrage";
                GridView4.Columns[4].HeaderText = "Class avrage";
                Open_sql();
                cmd = new SqlCommand("select gid, h" + df + ",c" + df + " ,hav,cav from groups_avg  where gid='" + DropDownList8.SelectedItem.Text + "' and [month]='" + ds + "'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DataRow raw = tbl.NewRow();
                    raw["name"] = dr.GetValue(0).ToString();
                    raw["year"] = dr.GetValue(1).ToString();
                    raw["class"] = dr.GetValue(2).ToString();
                    raw["type"] = dr.GetValue(3).ToString();
                    raw["asd"] = dr.GetValue(4).ToString();
                    tbl.Rows.Add(raw);
                }
                Close_sql();
                GridView4.DataSource = tbl;
                GridView4.DataBind();
                GridView4.Columns[0].HeaderText = "Group";


            }
            Button3.Visible = true;
            Calendar1.Visible = true;
        }
        protected void Button3_Click(object sender, EventArgs e)
        {
            if (CheckBox7.Checked == true)
            {
                gdscp.Visible = true;
                txttask1.Text = "";
                txttask2.Text = "";
                txttask3.Text = "";
                txttask4.Text = "";
                string dy = Calendar1.SelectedDate.Date.Day.ToString();
                string mn = Calendar1.SelectedDate.Date.Month.ToString();
                string yr = Calendar1.SelectedDate.Date.Year.ToString();
                string date = dy + "/" + mn + "/" + yr;
                cmd = new SqlCommand("SELECT [Task1],[Task2],[Task3],[Task4],[Date] FROM [dbo].[Guidtasks] where Guidid=@st and [Date]=@dt", sqlconn);
                cmd.Parameters.AddWithValue("@st", DropDownList8.SelectedItem.Text);
                cmd.Parameters.AddWithValue("@dt", date);
                Open_sql();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    txttask1.Text = dr.GetValue(0).ToString();
                    txttask2.Text = dr.GetValue(1).ToString();
                    txttask3.Text = dr.GetValue(2).ToString();
                    txttask4.Text = dr.GetValue(3).ToString();
                }
                Close_sql();
                gdscp.Visible = true;

            }
            if (CheckBox8.Checked == true)
            {

                Response.Redirect("Guideclasses.aspx");
            }

        }
        protected void Button21_Click(object sender, EventArgs e)
        {
            string dy = Calendar1.SelectedDate.Date.Day.ToString();
            string mn = Calendar1.SelectedDate.Date.Month.ToString();
            string yr = Calendar1.SelectedDate.Date.Year.ToString();
            string date = dy + "/" + mn + "/" + yr;
            var a =sql.GetAll_Guidtasks().Where(p=>p.Guidid==DropDownList8.SelectedItem.Text && p.Date==date).Select(p=>p.taskcheacked1).ToList();
            foreach (var q in a)
            {
                if (q == "N")
                {
                    if (sql.Update_Guidtasks(new Guidtasks()
                 {
                    Guidid= DropDownList8.SelectedItem.Text,
                    Date = date,
                     taskcheacked1 = TextBox19.Text,

                 }) <= 0)
                    {

                    }
                }
            }            

        }
        # endregion

        #region periodic score
        protected void DropDownList29_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList30.Visible = true;
            DropDownList31.Visible = false;
            DropDownList32.Visible = false;
            DropDownList33.Visible = false;
            DropDownList34.Visible = false;
            DropDownList35.Visible = false;
            Button15.Visible = false;
            Label63.Text = "";
        }
        protected void DropDownList30_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (DropDownList30.SelectedIndex == 1)
            {
                DropDownList31.Visible = true;
                DropDownList32.Visible = false;
                DropDownList33.Visible = false;
                DropDownList34.Visible = false;
                DropDownList35.Visible = false;
                Button15.Visible = false;
                Label63.Text = "";
            }
            else if (DropDownList30.SelectedIndex == 2)
            {
                DropDownList31.Visible = true;
                DropDownList32.Visible = true;
                DropDownList33.Visible = false;
                DropDownList34.Visible = false;
                DropDownList35.Visible = false;
                Button15.Visible = false;
                Label63.Text = "";
            }
            else if (DropDownList30.SelectedIndex == 3)
            {
                DropDownList31.Visible = true;
                DropDownList32.Visible = true;
                DropDownList33.Visible = true;
                DropDownList34.Visible = false;
                DropDownList35.Visible = false;
                Button15.Visible = false;
                Label63.Text = "";
            }
            else if (DropDownList30.SelectedIndex == 4)
            {
                DropDownList31.Visible = true;
                DropDownList32.Visible = true;
                DropDownList33.Visible = true;
                DropDownList34.Visible = true;
                DropDownList35.Visible = false;
                Button15.Visible = false;
                Label63.Text = "";
            }
            else { Label63.Text = "you can evaluate 4 months at most"; }
        }
        protected void DropDownList31_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (DropDownList30.SelectedIndex == 1)
            {

                DropDownList35.Visible = true;
                Button15.Visible = false;
                Label63.Text = "";
            }
            else { }
        }
        protected void DropDownList32_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (DropDownList30.SelectedIndex == 2)
            {
                DropDownList35.Visible = true;
                Button15.Visible = false;
                Label63.Text = "";
            }
            else { }
        }
        protected void DropDownList33_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (DropDownList30.SelectedIndex == 3)
            {
                DropDownList35.Visible = true;
                Button15.Visible = false;
                Label63.Text = "";
            }
            else { }
        }
        protected void DropDownList34_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (DropDownList30.SelectedIndex == 4)
            {
                DropDownList35.Visible = true;
                Button15.Visible = false;
                Label63.Text = "";
            }
            else { }
        }
        protected void DropDownList35_SelectedIndexChanged(object sender, EventArgs e)
        {
            Button15.Visible = true;
            Label63.Text = "";
        }
        protected void Button15_Click(object sender, EventArgs e)
        {
            if (DropDownList30.SelectedIndex == 1)
            {
                Open_sql();
                cmd = new SqlCommand("update " + DropDownList35.SelectedItem.Text + "_Data set " + DropDownList35.SelectedItem.Text + "_Data.HWSum=(" + DropDownList31.SelectedItem.Text + "_Data.HWSum) , " + DropDownList35.SelectedItem.Text + "_Data.CLSum=(" + DropDownList31.SelectedItem.Text + "_Data.CLSum), " + DropDownList35.SelectedItem.Text + "_Data.[horizon score]=(" + DropDownList31.SelectedItem.Text + "_Data.[horizon score])*4 from " + DropDownList31.SelectedItem.Text + "_Data  inner join " + DropDownList35.SelectedItem.Text + "_Data on " + DropDownList35.SelectedItem.Text + "_Data.ID= " + DropDownList31.SelectedItem.Text + "_Data.ID  ", sqlconn);
                cmd.ExecuteNonQuery();
                Close_sql();
                Label63.Text = "Score has been edited";
            }
            else if (DropDownList30.SelectedIndex == 2)
            {
                Open_sql();
                cmd = new SqlCommand("update " + DropDownList35.SelectedItem.Text + "_Data set " + DropDownList35.SelectedItem.Text + "_Data.HWSum=(" + DropDownList31.SelectedItem.Text + "_Data.HWSum+" + DropDownList32.SelectedItem.Text + "_Data.HWSum)/2 , " + DropDownList35.SelectedItem.Text + "_Data.CLSum=(" + DropDownList31.SelectedItem.Text + "_Data.CLSum+" + DropDownList32.SelectedItem.Text + "_Data.CLSum)/2, " + DropDownList35.SelectedItem.Text + "_Data.[horizon score]=(" + DropDownList31.SelectedItem.Text + "_Data.[horizon score]+" + DropDownList32.SelectedItem.Text + "_Data.[horizon score])*2 from " + DropDownList31.SelectedItem.Text + "_Data inner join " + DropDownList32.SelectedItem.Text + "_Data on " + DropDownList31.SelectedItem.Text + "_Data.ID=" + DropDownList32.SelectedItem.Text + "_Data.id inner join " + DropDownList35.SelectedItem.Text + "_Data on " + DropDownList35.SelectedItem.Text + "_Data.ID= " + DropDownList31.SelectedItem.Text + "_Data.ID  ", sqlconn);
                cmd.ExecuteNonQuery();
                Close_sql();
                Label63.Text = "Score has been edited";
            }
            else if (DropDownList30.SelectedIndex == 3)
            {
                Open_sql();
                cmd = new SqlCommand("update " + DropDownList35.SelectedItem.Text + "_Data set " + DropDownList35.SelectedItem.Text + "_Data.HWSum=(" + DropDownList31.SelectedItem.Text + "_Data.HWSum+" + DropDownList32.SelectedItem.Text + "_Data.HWSum+" + DropDownList33.SelectedItem.Text + "_Data.HWSum)/3 , " + DropDownList35.SelectedItem.Text + "_Data.CLSum=(" + DropDownList31.SelectedItem.Text + "_Data.CLSum+" + DropDownList32.SelectedItem.Text + "_Data.CLSum+" + DropDownList33.SelectedItem.Text + "_Data.CLSum)/3, " + DropDownList35.SelectedItem.Text + "_Data.[horizon score]=(" + DropDownList31.SelectedItem.Text + "_Data.[horizon score]+" + DropDownList32.SelectedItem.Text + "_Data.[horizon score]+" + DropDownList33.SelectedItem.Text + "_Data.[horizon score])*4/3 from " + DropDownList31.SelectedItem.Text + "_Data inner join " + DropDownList32.SelectedItem.Text + "_Data on " + DropDownList31.SelectedItem.Text + "_Data.ID=" + DropDownList32.SelectedItem.Text + "_Data.id inner join " + DropDownList35.SelectedItem.Text + "_Data on " + DropDownList35.SelectedItem.Text + "_Data.ID= " + DropDownList31.SelectedItem.Text + "_Data.ID inner join " + DropDownList33.SelectedItem.Text + "_Data on " + DropDownList33.SelectedItem.Text + "_Data.ID=" + DropDownList31.SelectedItem.Text + "_Data.ID ", sqlconn);
                cmd.ExecuteNonQuery();
                Close_sql();
                Label63.Text = "Score has been edited";
            }
            else if (DropDownList30.SelectedIndex == 4)
            {
                Open_sql();
                cmd = new SqlCommand("update " + DropDownList35.SelectedItem.Text + "_Data set " + DropDownList35.SelectedItem.Text + "_Data.HWSum=(" + DropDownList31.SelectedItem.Text + "_Data.HWSum+" + DropDownList32.SelectedItem.Text + "_Data.HWSum+" + DropDownList33.SelectedItem.Text + "_Data.HWSum+" + DropDownList34.SelectedItem.Text + "_Data.HWSum)/4 , " + DropDownList35.SelectedItem.Text + "_Data.CLSum=(" + DropDownList31.SelectedItem.Text + "_Data.CLSum+" + DropDownList32.SelectedItem.Text + "_Data.CLSum+" + DropDownList33.SelectedItem.Text + "_Data.CLSum+" + DropDownList34.SelectedItem.Text + "_Data.CLSum)/4, " + DropDownList35.SelectedItem.Text + "_Data.[horizon score]=(" + DropDownList31.SelectedItem.Text + "_Data.[horizon score]+" + DropDownList32.SelectedItem.Text + "_Data.[horizon score]+" + DropDownList33.SelectedItem.Text + "_Data.[horizon score]+" + DropDownList34.SelectedItem.Text + "_Data.[horizon score]) from " + DropDownList31.SelectedItem.Text + "_Data inner join " + DropDownList32.SelectedItem.Text + "_Data on " + DropDownList31.SelectedItem.Text + "_Data.ID=" + DropDownList32.SelectedItem.Text + "_Data.id inner join " + DropDownList35.SelectedItem.Text + "_Data on " + DropDownList35.SelectedItem.Text + "_Data.ID= " + DropDownList31.SelectedItem.Text + "_Data.ID inner join " + DropDownList33.SelectedItem.Text + "_Data on " + DropDownList33.SelectedItem.Text + "_Data.ID=" + DropDownList31.SelectedItem.Text + "_Data.ID inner join " + DropDownList34.SelectedItem.Text + "_Data on " + DropDownList34.SelectedItem.Text + "_Data.ID=" + DropDownList31.SelectedItem.Text + "_Data.ID ", sqlconn);
                cmd.ExecuteNonQuery();
                Close_sql();
                Label63.Text = "Score has been edited";
            }
            else { Label63.Text = "you can evaluate 4 months at most"; }
        }
        #endregion

        #region Import/Export
        protected void DropDownList40_SelectedIndexChanged(object sender, EventArgs e)
        {
            Label23.Text = "";
            DropDownList41.Visible = false;
            DropDownList42.Visible = false;
            TextBox17.Enabled = true;
            TextBox17.Visible = false;
            Button12.Visible = false;
            Button18.Visible = false;
            TextBox10.Visible = false;
            TextBox11.Visible = false;
            TextBox18.Visible = false;
            Calendar4.Visible = false;
            if (DropDownList40.SelectedItem.Text == "Select type")
            {

            }
            if (DropDownList40.SelectedItem.Text == "Import")
            {
                DropDownList41.Items.Clear();
                DropDownList41.Items.Add("Import categories");            
                var a = sql.GetAll_Special_fee().Select(p => p.cases).Distinct().ToList();
                foreach (var q in a)
                {
                    DropDownList41.Items.Add(q);
                }
                DropDownList41.Items.Add("New category");
                DropDownList41.Visible = true;
            }
            if (DropDownList40.SelectedItem.Text == "Export")
            {
                DropDownList41.Items.Clear();
                DropDownList41.Items.Add("Export categories");           
                var a = sql.GetAll_AdminfeeRule().Select(p => p.form).Distinct().ToList();
                foreach (var q in a)
                {
                    DropDownList41.Items.Add(q);
                }
                DropDownList41.Items.Add("New category");
                DropDownList41.Visible = true;
            }
        }
        protected void DropDownList41_SelectedIndexChanged(object sender, EventArgs e)
        {
            Label23.Text = "";
            TextBox17.Enabled = true;
            TextBox17.Visible = false;
            Button12.Visible = false;
            DropDownList42.Visible = false;
            Button18.Visible = false;
            TextBox10.Visible = false;
            TextBox11.Visible = false;
            TextBox18.Visible = false;
            Calendar4.Visible=false;
            if (DropDownList41.SelectedItem.Text == "Import categories" || DropDownList41.SelectedItem.Text == "Export categories")
            {

            }
            if (DropDownList41.SelectedItem.Text != "Import categories" || DropDownList41.SelectedItem.Text != "Export categories" || DropDownList41.SelectedItem.Text != "New category")
            {
                DropDownList42.Items.Clear();
                DropDownList42.Items.Add("Financiar");
                DropDownList42.Items.Add("New financiar");
                if (DropDownList40.SelectedItem.Text == "Import")
                {
                    var a = sql.GetAll_Special_fee().Where(p=>p.cases==DropDownList41.SelectedItem.Text).Select(p => p.Financiar).Distinct().ToList();
                    foreach (var q in a)
                    {
                        DropDownList42.Items.Add(q);
                    }
                    if (TextBox17.Text != "")
                    {
                        DropDownList42.Items.Add(TextBox17.Text);
                    }
                }
                if (DropDownList40.SelectedItem.Text == "Export")
                {
                    DropDownList42.Items.Clear();
                    DropDownList42.Items.Add("Items");
                    DropDownList42.Items.Add("New item");
                    if (DropDownList41.SelectedItem.Text == "Salary")
                    {
                        Calendar4.Visible=true;
                        var a = sql.GetAll_Admins().Select(p => p.Name).Distinct().ToList();
                        foreach (var q in a)
                        {
                            DropDownList42.Items.Add(q);
                        }
                        Calendar4.Visible = true;
                    }
                    else
                    {
                        var s = sql.GetAll_AdminfeeRule().Where(p=>p.form==DropDownList41.SelectedItem.Text).Select(p => p.note).Distinct().ToList();
                        foreach (var w in s)
                        {
                            DropDownList42.Items.Add(w);
                        }
                        if (TextBox17.Text != "")
                        {
                            DropDownList42.Items.Add(TextBox17.Text);
                        }
                    }
                }
                DropDownList42.Visible = true;
            }
            if (DropDownList41.SelectedItem.Text == "New category")
            {
                TextBox10.Text = "";
                Button12.Text = "Add";
                TextBox17.Visible = true;
                Button18.Visible = true;
                
            }

        }
        protected void DropDownList42_SelectedIndexChanged(object sender, EventArgs e)
        {
            Label23.Text = "";
            TextBox10.Visible = false;
            TextBox11.Visible = false;
            Button12.Visible = false;
            if (DropDownList42.SelectedItem.Text == "Financiar" || DropDownList42.SelectedItem.Text == "Item")
            {

            }
            if (DropDownList42.SelectedItem.Text != "Financiar" || DropDownList42.SelectedItem.Text != "Item" || DropDownList42.SelectedItem.Text != "New financiar" || DropDownList42.SelectedItem.Text != "New item")
            {
                TextBox10.Visible = true;
                TextBox11.Visible = true;
                TextBox10.Text = "";
                TextBox11.Text = "";
                if (DropDownList40.SelectedItem.Text == "Import") { Button12.Text = "Import"; }
                if (DropDownList40.SelectedItem.Text == "Export") 
                {
                    Button12.Text = "EXport";
                    if (DropDownList41.SelectedItem.Text == "Salary")
                    {
                        DataTable asa = new DataTable();
                        asa.Columns.Add("s");
                        asa.Columns.Add("dt");
                        asa.Columns.Add("vl");
                        asa.Columns.Add("vll");
                        var s = sql.GetAll_inspection().Where(p => p.ID.Contains("GD")).Select(p => p.ID).Distinct().ToList();
                        foreach (var w in s)
                        {
                            DataRow po = asa.NewRow();
                            po["s"] = w;
                            var d = sql.GetAll_Admins().Where(p => p.ID == w).Select(p => p.salary).ToList();
                            foreach (var i in d)
                            {
                                po["dt"] = i;
                                var f = sql.GetAll_inspection().Where(p => p.ID == w && p.month == Calendar4.SelectedDate.Month.ToString()).Select(p => p.technician_total).ToList();
                                foreach (var r in f)
                                {
                                    var g = sql.GetAll_inspection().Where(p => p.ID == w && p.month == Calendar4.SelectedDate.Month.ToString()).Select(p => p.Class_management_total).ToList();
                                    foreach (var t in g)
                                    {
                                        var h = sql.GetAll_inspection().Where(p => p.ID == w && p.month == Calendar4.SelectedDate.Month.ToString()).Select(p => p.hard_total).ToList();
                                        foreach (var y in h)
                                        {
                                            var j = sql.GetAll_inspection().Where(p => p.ID == w && p.month == Calendar4.SelectedDate.Month.ToString()).Select(p => p.Time_Management_total).ToList();
                                            foreach (var u in j)
                                            {
                                                double c = Math.Round((((r + t + y + u) / 200) * 100), 2);
                                                po["vl"] = c + "%";
                                                if (c >= 80) { po["vll"] = i; }
                                                if (c < 80) { po["vll"] = Math.Round((double.Parse(i) * c/100), 0); }
                                                asa.Rows.Add(po);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        GridView24.DataSource = asa;
                        GridView24.DataBind();
                        GridView24.Visible = true;
                        TextBox10.Text = datemon();
                    }
                }

                Button12.Visible = true;
            }
            if (DropDownList42.SelectedItem.Text == "New financiar" || DropDownList42.SelectedItem.Text == "New item")
            {
                TextBox18.Text = "";
                TextBox18.Visible = true;
                Button18.Visible = true;
                DropDownList42.Items.Add(TextBox18.Text);
            }
        }
        protected void Button18_Click(object sender, EventArgs e)
        {
            if (DropDownList41.SelectedItem.Text == "New category")
            {
                DropDownList41.Items.Add(TextBox17.Text);
                TextBox17.Visible = false;
                Button18.Visible = false;
               
            }
            if (DropDownList42.SelectedItem.Text == "New financiar" || DropDownList42.SelectedItem.Text == "New item")
            {
                DropDownList42.Items.Add(TextBox18.Text);
                TextBox18.Visible = false;
                Button18.Visible = false;

            }
        }
        protected void Button12_Click(object sender, EventArgs e)
        {
            if (DropDownList40.SelectedItem.Text == "Import")
            {
                if (TextBox11.Text == "" || TextBox10.Text == "")
                {
                    Label23.Text = "Value missing";
                }
                else
                {
                    if (sql.insert_Special_fee(new Special_fee()
                    {
                        value = Convert.ToInt16(TextBox11.Text),
                        note = TextBox10.Text,
                        date = dateday() + "/" + datemon() + "/" + dateyear(),
                        cases = DropDownList41.SelectedItem.Text,
                        Financiar = DropDownList42.SelectedItem.Text
                    }) > 0)
                        Label23.Text = "لقد تم الاضافه";
                    TextBox10.Text = "";
                    TextBox11.Text = "";
                }
            }
            if (DropDownList40.SelectedItem.Text == "Export")
            {
                string x = TextBox10.Text;
                if (TextBox11.Text == "" || TextBox10.Text == "")
                {
                    Label23.Text = "Value missing";
                }
                else
                {
                    if (DropDownList41.SelectedItem.Text == "Salary")
                    {
                        x = Calendar4.SelectedDate.Month.ToString();
                        var a = sql.GetAll_Admins().Where(p => p.Name == DropDownList42.SelectedItem.Text).Select(p => p.salary).ToList();
                        foreach (var q in a)
                        {
                            var s = sql.GetAll_AdminfeeRule().Where(p => p.note == DropDownList42.SelectedItem.Text && p.discreption == x).Select(p => p.vale).ToList();
                            foreach (var w in s)
                            {
                                double z =double.Parse(q)-(w);
                                TextBox10.Text = x;
                                if (w == 0) { goto h; }
                                else if (w != 0 || z > 0) { Label23.Text = w+ "لقد تم صرف"; goto h; }
                                else if (z == 0) { Label23.Text = "لقد تم صرف الراتب"; }
                            }
                        }
                    }
                h: if (sql.insert_AdminfeeRule(new AdminfeeRule()
                {
                    note = DropDownList42.SelectedItem.Text,
                    vale = Convert.ToInt16(TextBox11.Text),
                    date = dateday() + "/" + datemon() + "/" + dateyear(),
                    ID = lblid.Text,
                    form = DropDownList41.SelectedItem.Text,
                    discreption = x
                }) > 0)
                        Label23.Text = "لقد تم الاضافه";
                    TextBox10.Text = "";
                    TextBox11.Text = "";
                }
            }

        }
        protected void CheckBox11_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox11.Checked == false)
            {
                TextBox10.Visible = false;
                TextBox11.Visible = false;
                Button12.Visible = false;
                TextBox4.Visible = false;
                TextBox5.Visible = false;
                Label23.Text = "";
                CheckBox12.Visible = false;
                Label57.Visible = false;
                TextBox12.Visible = false;
                Label60.Visible = false;
                Label61.Visible = false;
            }
            if (CheckBox11.Checked == true)
            {
                TextBox11.Visible = false;
                Button12.Visible = false;
                Label23.Text = "";
                CheckBox12.Visible = false;
                trnewtp.Visible = false;
                CheckBox15.Checked = false;
                TextBox4.Visible = false;
                TextBox5.Visible = false;
                CheckBox12.Visible = true;
                tr1.Visible = false;
                Label57.Visible = false;
                TextBox12.Visible = false;
                Label60.Visible = false;
                Label61.Visible = false;

            }
        }
        protected void CheckBox12_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox12.Checked == true)
            {

                string asdf = DateTime.Now.Month.ToString();
                if (lbltit.Text == "SP")
                {
                    Label17.Visible = true;
                    TextBox4.Visible = true;
                    TextBox5.Visible = true;
                }
                DataTable dt = new DataTable();
                dt.Columns.Add("rule", typeof(string));
                dt.Columns.Add("value", typeof(string));
                dt.Columns.Add("ID", typeof(string));
                dt.Columns.Add("date", typeof(string));
                int sum = 0;
                Open_sql();
                cmd = new SqlCommand("SELECT [note],[vale],[date],[ID] FROM [dbo].[AdminfeeRule]where [date] like N'%/" + asdf + "/%'or [date] like N'%/0" + asdf + "/%'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {


                    {
                        DataRow row = dt.NewRow();
                        row["ID"] = dr.GetValue(3).ToString();
                        ////////////////
                        string[] txt = Split(dr.GetValue(0).ToString());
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
                        if (lbltit.Text == "SP")
                        {
                            sum += int.Parse(dr.GetValue(1).ToString());
                            dt.Rows.Add(row);
                        }
                        else if (Split(dr.GetValue(3).ToString())[0] + Split(dr.GetValue(3).ToString())[1] != "SP")
                        {
                            sum += int.Parse(dr.GetValue(1).ToString());
                            dt.Rows.Add(row);
                        }

                    }
                }

                Close_sql();

                GridView5.DataSource = dt;
                GridView5.DataBind();
                GridView5.Visible = true;
                GridView5.Columns[0].HeaderText = "البند";
                GridView5.Columns[1].HeaderText = "التاريخ";
                GridView5.Columns[2].HeaderText = "القيمه";
                TextBox5.Text = sum.ToString();
            }
            if (CheckBox12.Checked == false)
            {
                GridView5.Visible = false;
                TextBox4.Visible = false;
                TextBox5.Visible = false;
                Label57.Visible = false;
                TextBox12.Visible = false;

            }
        }
        protected void CheckBox14_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox14.Checked == false)
            {
                trnewtp.Visible = false;
                TextBox10.Visible = false;
                TextBox11.Visible = false;
                Button12.Visible = false;
                TextBox4.Visible = false;
                TextBox5.Visible = false;
                Label23.Text = "";
                DropDownList15.Visible = false;
            }
            if (CheckBox14.Checked == true)
            {
                CheckBox15.Checked = false;
                trnewtp.Visible = true;
                DropDownList15.Visible = false;
                Calendar4.Visible = false;
                trnewtp.Visible = false;
                TextBox4.Visible = false;
                TextBox5.Visible = false;
                CheckBox12.Visible = true;
            }
        }
        protected void CheckBox15_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox15.Checked == false)
            {
                trnewtp.Visible = false;
                TextBox10.Visible = false;
                TextBox11.Visible = false;
                Button12.Visible = false;
                TextBox4.Visible = false;
                TextBox5.Visible = false;
                Label23.Text = "";
                DropDownList15.Visible = false;
                GridView5.Visible = false;
            }
            if (CheckBox15.Checked == true)
            {
                CheckBox11.Checked = false;
                CheckBox14.Checked = false;
                trnewtp.Visible = true;
                DropDownList15.Visible = false;
                tr1.Visible = true;
                Calendar4.Visible = true;
                string day = dateday();
                string mon = datemon();
                string year = dateyear();
                string now = day + "/" + mon + "/" + year;
                DataTable dt = new DataTable();
                dt.Columns.Add("rule", typeof(string));
                dt.Columns.Add("value", typeof(string));
                dt.Columns.Add("ID", typeof(string));
                dt.Columns.Add("date", typeof(string));
                int faw = 0, waf = 0; double sum1 = 0, sum2 = 0;
                Open_sql();
                cmd = new SqlCommand("select count(STid)  from [daylyfees] where [date]='" + now + "'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    faw = Convert.ToInt16(dr.GetValue(0).ToString());
                }
                Close_sql();
                Open_sql();
                cmd = new SqlCommand("select count (value) from [Special_fee] where [date]='" + now + "'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    waf = Convert.ToInt16(dr.GetValue(0).ToString());
                }
                Close_sql();
                Open_sql();
                cmd = new SqlCommand("select sum (value) from [daylyfees] where [date]='" + now + "'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    if (dr.GetValue(0).ToString() == "")
                        sum1 = 0;
                    else
                        sum1 = double.Parse(dr.GetValue(0).ToString());
                }
                Close_sql();
                Open_sql();
                cmd = new SqlCommand("select sum (value) from [Special_fee] where [date]='" + now + "'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    if (dr.GetValue(0).ToString() == "")
                        sum2 = 0;
                    else
                        sum2 = double.Parse(dr.GetValue(0).ToString());
                }
                Close_sql();
                Open_sql();
                {
                    int i = 0;
                    cmd = new SqlCommand("select [STid] , [name] , [value] from [daylyfees] where [date]='" + now + "'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {

                        DataRow row = dt.NewRow();

                        row["rule"] = i++;
                        //////////////

                        ///////////////
                        row["value"] = dr.GetValue(0).ToString();
                        row["ID"] = dr.GetValue(1).ToString();
                        row["date"] = dr.GetValue(2).ToString();
                        dt.Rows.Add(row);
                    }
                }
                Close_sql();
                Open_sql();
                int j = faw;
                {
                    cmd = new SqlCommand("select [note] , [value] ,[cases] from [Special_fee] where [date]='" + now + "'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        {
                            DataRow row = dt.NewRow();
                            row["rule"] = j++;
                            //////////////

                            ///////////////
                            row["value"] = dr.GetValue(2).ToString();
                            row["ID"] = dr.GetValue(0).ToString();
                            row["date"] = dr.GetValue(1).ToString();
                            dt.Rows.Add(row);
                        }
                    }
                }
                Close_sql();
                double summ = sum1 + sum2;
                GridView5.DataSource = dt;
                GridView5.DataBind();
                GridView5.Visible = true;
                GridView5.Columns[0].HeaderText = "مسلسل";
                GridView5.Columns[1].HeaderText = " البند";
                GridView5.Columns[2].HeaderText = "وصف البند";
                GridView5.Columns[3].HeaderText = "القيمه";
                TextBox5.Text = summ.ToString();
                TextBox5.Visible = true;
            }
        }
        protected void CheckBox16_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox16.Checked == false)
            {
                trnewtp.Visible = false;
                TextBox10.Visible = false;
                TextBox11.Visible = false;
                Button12.Visible = false;
                TextBox4.Visible = false;
                TextBox5.Visible = false;
                Label23.Text = "";
                DropDownList15.Visible = false;
                GridView5.Visible = false;
            }
            if (CheckBox16.Checked == true)
            {
                CheckBox17.Checked = false;
                trnewtp.Visible = true;
                DropDownList15.Visible = true;
            }

        }
        protected void CheckBox17_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox17.Checked == false)
            {
                trnewtp.Visible = false;
                TextBox10.Visible = false;
                TextBox11.Visible = false;
                Button12.Visible = false;
                TextBox4.Visible = false;
                TextBox5.Visible = false;
                Label23.Text = "";
                DropDownList15.Visible = false;
                GridView5.Visible = false;
            }
            if (CheckBox17.Checked == true)
            {
                CheckBox16.Checked = false;
                trnewtp.Visible = true;
                DropDownList15.Visible = true;
                Calendar4.Visible = true;
                tr1.Visible = true;
                Calendar4.Visible = true;
                string day = dateday();
                string mon = datemon();
                string year = dateyear();
                string now = day + "/" + mon + "/" + year;
                DataTable dt = new DataTable();
                dt.Columns.Add("rule", typeof(string));
                dt.Columns.Add("value", typeof(string));
                dt.Columns.Add("ID", typeof(string));
                dt.Columns.Add("date", typeof(string));
                int faw = 0, waf = 0; double sum1 = 0, sum2 = 0;
                Open_sql();
                cmd = new SqlCommand("select count(STid)  from [daylyfees] where [date]='" + now + "'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    faw = Convert.ToInt16(dr.GetValue(0).ToString());
                }
                Close_sql();
                Open_sql();
                cmd = new SqlCommand("select count (value) from [Special_fee] where [date]='" + now + "'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    waf = Convert.ToInt16(dr.GetValue(0).ToString());
                }
                Close_sql();
                Open_sql();
                cmd = new SqlCommand("select sum (value) from [daylyfees] where [date]='" + now + "'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    if (dr.GetValue(0).ToString() == "")
                        sum1 = 0;
                    else
                        sum1 = double.Parse(dr.GetValue(0).ToString());
                }
                Close_sql();
                Open_sql();
                cmd = new SqlCommand("select sum (value) from [Special_fee] where [date]='" + now + "'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    if (dr.GetValue(0).ToString() == "")
                        sum2 = 0;
                    else
                        sum2 = double.Parse(dr.GetValue(0).ToString());
                }
                Close_sql();
                Open_sql();
                {
                    int i = 0;
                    cmd = new SqlCommand("select [STid] , [name] , [value] from [daylyfees] where [date]='" + now + "'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {

                        DataRow row = dt.NewRow();

                        row["rule"] = i++;
                        //////////////

                        ///////////////
                        row["value"] = dr.GetValue(0).ToString();
                        row["ID"] = dr.GetValue(1).ToString();
                        row["date"] = dr.GetValue(2).ToString();
                        dt.Rows.Add(row);
                    }
                }
                Close_sql();
                Open_sql();
                int j = faw;
                {
                    cmd = new SqlCommand("select [note] , [value] ,[cases] from [Special_fee] where [date]='" + now + "'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        {
                            DataRow row = dt.NewRow();
                            row["rule"] = j++;
                            //////////////

                            ///////////////
                            row["value"] = dr.GetValue(2).ToString();
                            row["ID"] = dr.GetValue(0).ToString();
                            row["date"] = dr.GetValue(1).ToString();
                            dt.Rows.Add(row);
                        }
                    }
                }
                Close_sql();
                double summ = sum1 + sum2;
                GridView5.DataSource = dt;
                GridView5.DataBind();
                GridView5.Visible = true;
                GridView5.Columns[0].HeaderText = "مسلسل";
                GridView5.Columns[1].HeaderText = " البند";
                GridView5.Columns[2].HeaderText = "وصف البند";
                GridView5.Columns[3].HeaderText = "القيمه";
                TextBox5.Text = summ.ToString();
                TextBox5.Visible = true;
            }
        }
        #endregion

        # region Reports edit
        private void classification()
        {
            int mon = Convert.ToInt16(DropDownList10.SelectedIndex.ToString());
            string month = monthy(mon);
            var a = sql.GetAll_ST_Data().Where(p => p.Leval == DropDownList12.SelectedItem.Text).Select(p => p.ID).ToList();
            foreach (var q in a)
            {
                string chw = "", ccl = "", cex = "", ctot = "";
                double hw = 0, cl = 0, ex = 0, tot = 0, reff = 0, factor = 0,
                        rhw = 0, rcl = 0, rex = 0, rtot = 0;
                if (month == "jan")
                {
                    var aa = sql.GetAll_jan_Data().Where(p => p.ID == q).Select(p => new { q = p.HWSum, w = p.CLSum, e = p.Exam, r = p.TotalSum }).ToList();
                    foreach (var qq in aa)
                    {
                        hw = qq.q;
                        cl = qq.w;
                        ex = qq.e;
                        tot = qq.r;
                    }
                }
                if (month == "feb")
                {
                    var aa = sql.GetAll_feb_Data().Where(p => p.ID == q).Select(p => new { q = p.HWSum, w = p.CLSum, e = p.Exam, r = p.TotalSum }).ToList();
                    foreach (var qq in aa)
                    {
                        hw = qq.q;
                        cl = qq.w;
                        ex = qq.e;
                        tot = qq.r;
                    }

                }
                if (month == "march")
                {
                    var aa = sql.GetAll_march_Data().Where(p => p.ID == q).Select(p => new { q = p.HWSum, w = p.CLSum, e = p.Exam, r = p.TotalSum }).ToList();
                    foreach (var qq in aa)
                    {
                        hw = qq.q;
                        cl = qq.w;
                        ex = qq.e;
                        tot = qq.r;
                    }
                }
                if (month == "apr")
                {
                    var aa = sql.GetAll_apr_Data().Where(p => p.ID == q).Select(p => new { q = p.HWSum, w = p.CLSum, e = p.Exam, r = p.TotalSum }).ToList();
                    foreach (var qq in aa)
                    {
                        hw = qq.q;
                        cl = qq.w;
                        ex = qq.e;
                        tot = qq.r;
                    }
                }
                if (month == "may")
                {
                    var aa = sql.GetAll_may_Data().Where(p => p.ID == q).Select(p => new { q = p.HWSum, w = p.CLSum, e = p.Exam, r = p.TotalSum }).ToList();
                    foreach (var qq in aa)
                    {
                        hw = qq.q;
                        cl = qq.w;
                        ex = qq.e;
                        tot = qq.r;
                    }
                }
                if (month == "jun")
                {
                    var aa = sql.GetAll_jun_Data().Where(p => p.ID == q).Select(p => new { q = p.HWSum, w = p.CLSum, e = p.Exam, r = p.TotalSum }).ToList();
                    foreach (var qq in aa)
                    {
                        hw = qq.q;
                        cl = qq.w;
                        ex = qq.e;
                        tot = qq.r;
                    }
                }
                if (month == "jul")
                {
                    var aa = sql.GetAll_jul_Data().Where(p => p.ID == q).Select(p => new { q = p.HWSum, w = p.CLSum, e = p.Exam, r = p.TotalSum }).ToList();
                    foreach (var qq in aa)
                    {
                        hw = qq.q;
                        cl = qq.w;
                        ex = qq.e;
                        tot = qq.r;
                    }
                }
                if (month == "aug")
                {
                    var aa = sql.GetAll_aug_Data().Where(p => p.ID == q).Select(p => new { q = p.HWSum, w = p.CLSum, e = p.Exam, r = p.TotalSum }).ToList();
                    foreach (var qq in aa)
                    {
                        hw = qq.q;
                        cl = qq.w;
                        ex = qq.e;
                        tot = qq.r;
                    }
                }
                if (month == "sep")
                {
                    var aa = sql.GetAll_sep_Data().Where(p => p.ID == q).Select(p => new { q = p.HWSum, w = p.CLSum, e = p.Exam, r = p.TotalSum }).ToList();
                    foreach (var qq in aa)
                    {
                        hw = qq.q;
                        cl = qq.w;
                        ex = qq.e;
                        tot = qq.r;
                    }
                }
                if (month == "oct")
                {
                    var aa = sql.GetAll_oct_Data().Where(p => p.ID == q).Select(p => new { q = p.HWSum, w = p.CLSum, e = p.Exam, r = p.TotalSum }).ToList();
                    foreach (var qq in aa)
                    {
                        hw = qq.q;
                        cl = qq.w;
                        ex = qq.e;
                        tot = qq.r;
                    }
                }
                if (month == "nov")
                {
                    var aa = sql.GetAll_nov_Data().Where(p => p.ID == q).Select(p => new { q = p.HWSum, w = p.CLSum, e = p.Exam, r = p.TotalSum }).ToList();
                    foreach (var qq in aa)
                    {
                        hw = qq.q;
                        cl = qq.w;
                        ex = qq.e;
                        tot = qq.r;
                    }
                }
                if (month == "dec")
                {
                    var aa = sql.GetAll_dec_Data().Where(p => p.ID == q).Select(p => new { q = p.HWSum, w = p.CLSum, e = p.Exam, r = p.TotalSum }).ToList();
                    foreach (var qq in aa)
                    {
                        hw = qq.q;
                        cl = qq.w;
                        ex = qq.e;
                        tot = qq.r;
                    }

                }
                var refff = sql.GetAll_st_report().Where(p => p.id == q).Select(p => p.reff).ToList(); foreach (var o in refff) { reff = o; }
                var tor = sql.GetAll_st_report().Where(p => p.id == q).Select(p => p.factorh).ToList(); foreach (var o in tor) { factor = o; }
                double hwf=0; if ((hw - reff)==0){ hwf=0.1;}else hwf = (hw - reff); rhw = hwf / factor;
                double clf = 0; if ((cl - reff) == 0) { clf = 0.1; } else clf=(cl - reff); rcl = clf / factor;
                double exf = 0; if ((ex - reff) == 0) { exf = 0.1; } else exf = (ex - reff); rex = exf / factor;
                     rtot=(((tot/400)*100)-reff)/factor;
                     if (rhw < -2 || rtot < -2 || rex < -2 || rcl < -2)
                     {
                         ctot = " لا جدوى من تواجدى خلال هذا الشهر";
                     }
                     else
                     {
                         if (-2 < rhw && rhw < -1) { chw = "يبدو اننى احتاج الى ضبط الاولويات"; }
                         if (-2 < rcl && rcl < -1) { ccl = "احتاج الى التجاوب مع النظام العام"; }
                         if (-2 < rex && rex < -1) { cex = "مستوى تركيزى فى تراجع"; }
                         if (-2 < rtot && rtot < -1) { ctot = " احتاج الى اعاده النظر فى حياتى وضبط اولوياتى"; }
                         if (-1 <= rhw && rhw < 0.5) { chw = "احتاج الى التركيز اكثر اثناء حل الواجب"; }
                         if (-1 <= rcl && rcl < 0.5) { ccl = "يجب الدخول الى الحصه صافى الذهن "; }
                         if (-1 <= rex && rex < 0.5) { cex = "لم اظهر التحسن الكافى بعد"; }
                         if (-1 <= rtot && rtot < 0.5) { ctot = " احتاج الى مزيد من الاستقرار والانتظام"; }
                         if (0.5 <= rhw && rhw < 1.5) { chw = "انتظامى واصرارى بدأ يأتى بثماره"; }
                         if (0.5 <= rcl && rcl < 1.5) { ccl = "أصبحت استفاد من الحصه استفاده جيده  "; }
                         if (0.5 <= rex && rex < 1.5) { cex = " أجنى ثمار التزامى"; }
                         if (0.5 <= rtot && rtot < 1.5) { ctot = " احقق اهدافى بثبات"; }
                         if (1.5 <= rhw && rhw <= 2) { chw = "انا الآن قادر على التطور المستمر"; }
                         if (1.5 <= rcl && rcl <= 2) { ccl = "أطبق ما اتعلمه بشكل فعلى  "; }
                         if (1.5 <= rex && rex <= 2) { cex = " أكتسب الآن سمات المتفوق الواعى"; }
                         if (1.5 <= rtot && rtot <= 2) { ctot = " آدائى يعكس وعيا ذاتيا متطورا"; }
                     }
                     if (mon == 1)
                     {
                         if (sql.Update_st_report(new st_report()
                         {
                             id = q,
                             hw1 = hw,
                             cl1 = cl,
                             ex1 = ex,
                             tot1 = Math.Round(rtot,2),
                             hwc1 = chw,
                             clc1 = ccl,
                             exc1 = cex,
                             totc1 = ctot
                         }) <= 0) ;
                     }
                     if (mon == 2)
                     {
                         if (sql.Update_st_report(new st_report()
                         {
                             id = q,
                             hw2 = hw,
                             cl2 = cl,
                             ex2 = ex,
                             tot2 =  Math.Round(rtot,2),
                             hwc2 = chw,
                             clc2 = ccl,
                             exc2 = cex,
                             totc2 = ctot
                         }) <= 0) ;
                     }
                     if (mon == 3)
                     {
                         if (sql.Update_st_report(new st_report()
                         {
                             id = q,
                             hw3 = hw,
                             cl3 = cl,
                             ex3 = ex,
                             tot3 =  Math.Round(rtot,2),
                             hwc3 = chw,
                             clc3 = ccl,
                             exc3 = cex,
                             totc3 = ctot
                         }) <= 0) ;
                     }
                if (mon == 4)
                     {
                         if (sql.Update_st_report(new st_report()
                         {
                             id = q,
                             hw4 = hw,
                             cl4 = cl,
                             ex4 = ex,
                             tot4 =  Math.Round(rtot,2),
                             hwc4 = chw,
                             clc4 = ccl,
                             exc4 = cex,
                             totc4 = ctot
                         }) <= 0) ;
                     }
                if (mon == 5)
                     {
                         if (sql.Update_st_report(new st_report()
                         {
                             id = q,
                             hw5 = hw,
                             cl5 = cl,
                             ex5 = ex,
                             tot5 =  Math.Round(rtot,2),
                             hwc5 = chw,
                             clc5 = ccl,
                             exc5 = cex,
                             totc5 = ctot
                         }) <= 0) ;
                     }
                if (mon == 6)
                     {
                         if (sql.Update_st_report(new st_report()
                         {
                             id = q,
                             hw6 = hw,
                             cl6 = cl,
                             ex6 = ex,
                             tot6 = Math.Round(rtot,2),
                             hwc6 = chw,
                             clc6 = ccl,
                             exc6 = cex,
                             totc6 = ctot
                         }) <= 0) ;
                     }
                 if (mon == 7)
                     {
                         if (sql.Update_st_report(new st_report()
                         {
                             id = q,
                             hw7 = hw,
                             cl7 = cl,
                             ex7 = ex,
                             tot7 =  Math.Round(rtot,2),
                             hwc7 = chw,
                             clc7 = ccl,
                             exc7 = cex,
                             totc7 = ctot
                         }) <= 0) ;
                     }
                 if (mon == 8)
                     {
                         if (sql.Update_st_report(new st_report()
                         {
                             id = q,
                             hw8 = hw,
                             cl8 = cl,
                             ex8 = ex,
                             tot8 =  Math.Round(rtot,2),
                             hwc8 = chw,
                             clc8 = ccl,
                             exc8 = cex,
                             totc8 = ctot
                         }) <= 0) ;
                     }
                 if (mon == 9)
                     {
                         if (sql.Update_st_report(new st_report()
                         {
                             id = q,
                             hw9 = hw,
                             cl9 = cl,
                             ex9 = ex,
                             tot9 =  Math.Round(rtot,2),
                             hwc9 = chw,
                             clc9 = ccl,
                             exc9 = cex,
                             totc9 = ctot
                         }) <= 0) ;
                     }
                 if (mon == 10)
                     {
                         if (sql.Update_st_report(new st_report()
                         {
                             id = q,
                             hw10= hw,
                             cl10= cl,
                             ex10= ex,
                             tot10=  Math.Round(rtot,2),
                             hwc10= chw,
                             clc10= ccl,
                             exc10= cex,
                             totc10= ctot
                         }) <= 0) ;
                     }
                 if (mon == 11)
                     {
                         if (sql.Update_st_report(new st_report()
                         {
                             id = q,
                             hw11= hw,
                             cl11= cl,
                             ex11= ex,
                             tot11=  Math.Round(rtot,2),
                             hwc11= chw,
                             clc11= ccl,
                             exc11= cex,
                             totc11= ctot
                         }) <= 0) ;
                     }
                 if (mon == 12)
                     {
                         if (sql.Update_st_report(new st_report()
                         {
                             id = q,
                             hw12= hw,
                             cl12= cl,
                             ex12= ex,
                             tot12=  Math.Round(rtot,2),
                             hwc12= chw,
                             clc12= ccl,
                             exc12= cex,
                             totc12= ctot
                         }) <= 0) ;
                     }
            }
            if (DropDownList12.SelectedItem.Text == "Select grade" || DropDownList9.SelectedItem.Text == "Select exam type" || DropDownList10.SelectedItem.Text == "Select month" || DropDownList11.SelectedItem.Text == "Select grade" || DropDownList13.SelectedItem.Text == "Select type") { }
            else
            {
                string rty = "", uyt = "", re = "", er = "";
                Open_sql();
                cmd = new SqlCommand("select top 1(ID) from ST_Data where leval='" + DropDownList12.SelectedItem.Text + "' and grade=N'" + DropDownList11.SelectedItem.Text + "' and type =N'لغات'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    rty = dr.GetValue(0).ToString();
                }
                Close_sql();
                Open_sql();
                cmd = new SqlCommand("select top 1(ID) from ST_Data where leval='" + DropDownList12.SelectedItem.Text + "' and grade=N'" + DropDownList11.SelectedItem.Text + "' and type =N'عربي'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    re = dr.GetValue(0).ToString();
                }
                Close_sql();
                if (rty != "")
                {
                    string[] mnb = Split(rty);
                    string gfd = mnb[0] + mnb[1] + mnb[2];
                    Open_sql();
                    cmd = new SqlCommand("select  value from FeesValue where [Grade]='" + gfd + "'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        uyt = dr.GetValue(0).ToString();
                    }
                    Close_sql();
                }
                if (re != "")
                {
                    string[] mb = Split(re);
                    string gd = mb[0] + mb[1] + mb[2];
                    Open_sql();
                    cmd = new SqlCommand("select  value from FeesValue where [Grade]='" + gd + "'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        er = dr.GetValue(0).ToString();
                    }
                    Close_sql();
                }
                string mnt = monthy(DropDownList10.SelectedIndex);
                DataTable table = new DataTable();
                table.Columns.Add("ID");
                table.Columns.Add("Name");
                table.Columns.Add("grade");
                table.Columns.Add("level");
                table.Columns.Add("class");
                table.Columns.Add("type");
                table.Columns.Add("parent_phone");
                table.Columns.Add("date");
                table.Columns.Add("rate");
                table.Columns.Add("mony");
                table.Columns.Add("fees");
                table.Columns.Add("hwsum");
                table.Columns.Add("clsum");
                table.Columns.Add("exam");
                table.Columns.Add("Horizon Score");
                table.Columns.Add("Total sum");
                table.Columns.Add("Notes");
                table.Columns.Add("d");
                table.Columns.Add("aa");
                table.Columns.Add("bb");
                table.Columns.Add("cc");
                table.Columns.Add("dd");
                Open_sql();

                    cmd = new SqlCommand("SELECT  dbo.ST_Data.ID, dbo.ST_Data.Name, dbo.ST_Data.Grade, dbo.ST_Data.Leval, dbo.ST_Data.Class, dbo.ST_Data.Type, dbo.ST_Data.parent_Phone, dbo.ST_Data.Date, dbo." + mnt + "_Data.rate, dbo.St_Fees." + mnt + ", dbo." + mnt + "_Data.mony,   dbo." + mnt + "_Data.HWSum, dbo." + mnt + "_Data.CLSum, dbo." + mnt + "_Data.Exam, dbo." + mnt + "_Data.[horizon score], dbo." + mnt + "_Data.TotalSum, dbo." + mnt + "_Data.notes ,dbo.st_report.hw" + DropDownList10.SelectedIndex.ToString() + ",dbo.st_report.cl" + DropDownList10.SelectedIndex.ToString() + ",dbo.st_report.ex" + DropDownList10.SelectedIndex.ToString() + ",dbo.st_report.tot" + DropDownList10.SelectedIndex.ToString() + ",dbo.st_report.hwc" + DropDownList10.SelectedIndex.ToString() + ",dbo.st_report.clc" + DropDownList10.SelectedIndex.ToString() + ",dbo.st_report.exc" + DropDownList10.SelectedIndex.ToString() + ",dbo.st_report.totc" + DropDownList10.SelectedIndex.ToString() + " FROM dbo.ST_Data INNER JOIN dbo.St_Fees ON dbo.ST_Data.ID = dbo.St_Fees.ID INNER JOIN dbo." + mnt + "_Data ON dbo.ST_Data.ID = dbo." + mnt + "_Data.ID INNER JOIN dbo.st_report ON dbo.ST_Data.ID = dbo.st_report.id where ST_Data.Leval='"+DropDownList12.SelectedItem.Text+"'", sqlconn);

                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DataRow raw = table.NewRow();
                    raw["ID"] = dr.GetValue(0).ToString();
                    raw["Name"] = dr.GetValue(1).ToString();
                    raw["grade"] = dr.GetValue(2).ToString();
                    raw["level"] = dr.GetValue(3).ToString();
                    raw["class"] = dr.GetValue(4).ToString();
                    string q = dr.GetValue(5).ToString();
                    raw["type"] = dr.GetValue(5).ToString();
                    raw["parent_phone"] = dr.GetValue(6).ToString();
                    raw["date"] = dr.GetValue(7).ToString();
                    raw["rate"] = dr.GetValue(8).ToString();
                    string lkm = dr.GetValue(10).ToString();
                    if (lkm == "Y")
                        raw["mony"] = "تم تسديد الاشتراك الشهرى";
                    else if (lkm == "N")
                        raw["mony"] = "لم تم تسديد الاشتراك الشهرى";
                    if (q == "لغات")
                        raw["fees"] = uyt;
                    if (q == "عربي")
                        raw["fees"] = er;
                    raw["hwsum"] = dr.GetValue(11).ToString();
                    raw["clsum"] = dr.GetValue(12).ToString();
                    raw["exam"] = dr.GetValue(13).ToString();
                    raw["Horizon Score"] = dr.GetValue(14).ToString();
                    raw["Total sum"] = dr.GetValue(15).ToString();
                    raw["Notes"] = dr.GetValue(16).ToString();
                    raw["d"] = dr.GetValue(20).ToString();
                    raw["aa"] = dr.GetValue(21).ToString();
                    raw["bb"] = dr.GetValue(22).ToString();
                    raw["cc"] = dr.GetValue(23).ToString();
                    raw["dd"] = dr.GetValue(24).ToString();
                    table.Rows.Add(raw);
                }
                Close_sql();
                GridView18.DataSource = table;
                GridView18.DataBind();
                GridView18.Visible = true;
                Button14.Visible = true;
            }
        }
        private void honor_list()
        {
            DataTable table = new DataTable();
            table.Columns.Add("ID");
            table.Columns.Add("Name");
            table.Columns.Add("grade");
            if (CheckBox25.Checked == true)
            {
                var k = sql.GetAll_ST_Data().Select(p => p.Grade).Distinct().ToList();
                {
                    foreach (var o in k)
                    {
                        var a = sql.GetAll_ST_Data().Where(p=>p.Grade==o).Select(p => p.Leval).Distinct().ToList();
                        foreach (var q in a)
                        {
                            string c = "", v = "";
                            Open_sql();
                            cmd = new SqlCommand("select top 1 (ID) from ST_Data where leval='" + q + "'", sqlconn);
                            dr = cmd.ExecuteReader();
                            while (dr.Read())
                            {
                                string[] x = Split(dr.GetValue(0).ToString());
                                c = x[0] + x[1];
                            }
                            Close_sql();
                            Open_sql();
                            cmd = new SqlCommand("select top 1 (id) from st_report where id like N'" + c + "%' order by tot" + DropDownList10.SelectedIndex.ToString() + " desc", sqlconn);
                            dr = cmd.ExecuteReader();
                            while (dr.Read())
                            {
                                v = dr.GetValue(0).ToString();
                            }
                            Close_sql();

                            Open_sql();
                            cmd = new SqlCommand("select ST_Data.ID, ST_Data.Name, st_report.tot" + DropDownList10.SelectedIndex.ToString() + " from ST_Data inner join st_report on ST_Data.ID= st_report.id where ST_Data.ID='" + v + "'", sqlconn);
                            dr = cmd.ExecuteReader();
                            while (dr.Read())
                            {
                                DataRow raw = table.NewRow();
                                raw["ID"] = dr.GetValue(0).ToString();
                                raw["Name"] = dr.GetValue(1).ToString();
                                raw["grade"] = dr.GetValue(2).ToString();
                                table.Rows.Add(raw);
                            }
                            Close_sql();
                        }
                    }
                }
            }

                if (CheckBox25.Checked == false)
                {
                    Open_sql();
                    cmd = new SqlCommand("select ST_Data.ID, ST_Data.Name, st_report.tot"+DropDownList10.SelectedIndex.ToString()+" from ST_Data inner join st_report on ST_Data.ID= st_report.id where ST_Data.Leval='"+DropDownList12.SelectedItem.Text+"' order by st_report.tot"+DropDownList10.SelectedIndex.ToString()+" desc", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        DataRow raw = table.NewRow();
                        raw["ID"] = dr.GetValue(0).ToString();
                        raw["Name"] = dr.GetValue(1).ToString();
                        raw["grade"] = dr.GetValue(2).ToString();
                        table.Rows.Add(raw);
                    }
                    Close_sql();
                }
                GridView19.DataSource = table;
                GridView19.DataBind();
                GridView19.Visible = true;

        }
        protected void Button20_Click(object sender, EventArgs e)
        {
            honor_list();
        }
        protected void DropDownList9_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList10.Visible = false;
            DropDownList11.Visible = false;
            DropDownList12.Visible = false;

            Button13.Visible = false;

            if (DropDownList9.SelectedIndex == 0) { }
            else if (DropDownList9.SelectedIndex == 1)
            {
                DropDownList10.Items.Clear();
                DropDownList10.Items.Add("Select month");
                DropDownList10.Items.Add("January");
                DropDownList10.Items.Add("February");
                DropDownList10.Items.Add("March");
                DropDownList10.Items.Add("April");
                DropDownList10.Items.Add("May");
                DropDownList10.Items.Add("june");
                DropDownList10.Items.Add("July");
                DropDownList10.Items.Add("August");
                DropDownList10.Items.Add("September");
                DropDownList10.Items.Add("October");
                DropDownList10.Items.Add("November");
                DropDownList10.Items.Add("December");
            }
            else if (DropDownList9.SelectedIndex == 2)
            {
                DropDownList10.Items.Clear();
                DropDownList10.Items.Add("Select Type");
                DropDownList10.Items.Add("First periodic");
                DropDownList10.Items.Add("Second periodic");
            }
            DropDownList10.Visible = true;
            DropDownList9.Enabled = false;
            Button19.Visible = false;
        }
        protected void DropDownList10_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList11.Items.Clear();
            DropDownList11.Items.Add("Select Stage");
            DropDownList11.Items.Add("Select all");
            Open_sql();
            cmd = new SqlCommand("select distinct [Grade] from [ST_Data]", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                DropDownList11.Items.Add(dr.GetValue(0).ToString());
            }
            Close_sql();
            DropDownList11.Visible = true;
            DropDownList12.Visible = false;
            Button13.Visible = false;
            Button19.Visible = false;
        }
        protected void DropDownList11_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (DropDownList11.SelectedItem.Text == "Select stage") { }
            if (DropDownList11.SelectedItem.Text != "Select all" || DropDownList11.SelectedItem.Text != "Select stage")
            {
                DropDownList12.Items.Clear();
                DropDownList12.Items.Add("Select grade");
                DropDownList12.Items.Add("Select all");
                Open_sql();
                cmd = new SqlCommand("select distinct [leval] from [ST_Data] where [grade] = N'" + DropDownList11.SelectedItem.Text + "'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DropDownList12.Items.Add(dr.GetValue(0).ToString());
                }
                Close_sql();
                DropDownList12.Visible = true;
                Button12.Visible = true;
            }
            if (DropDownList11.SelectedItem.Text == "Select all")
            {


                string mnt = monthy(DropDownList10.SelectedIndex);
                DataTable table = new DataTable();
                table.Columns.Add("ID");
                table.Columns.Add("Name");
                table.Columns.Add("grade");
                table.Columns.Add("level");
                table.Columns.Add("class");
                table.Columns.Add("type");
                table.Columns.Add("parent_phone");
                table.Columns.Add("date");
                table.Columns.Add("rate");
                table.Columns.Add("mony");
                table.Columns.Add("fees");
                table.Columns.Add("hwsum");
                table.Columns.Add("clsum");
                table.Columns.Add("exam");
                table.Columns.Add("Horizon Score");
                table.Columns.Add("Total sum");
                table.Columns.Add("Notes");
                if (DropDownList9.SelectedIndex == 1)
                {
                    Open_sql();
                    if (CheckBox13.Checked == true)
                    {

                        cmd = new SqlCommand("SELECT dbo.ST_Data.ID, dbo.ST_Data.Name, dbo.ST_Data.Grade, dbo.ST_Data.Leval, dbo.ST_Data.Class, dbo.ST_Data.Type, dbo.ST_Data.parent_Phone, dbo.ST_Data.Date, dbo." + mnt + "_Data.rate, dbo.St_Fees." + mnt + ", dbo." + mnt + "_Data.mony,   dbo." + mnt + "_Data.HWSum, dbo." + mnt + "_Data.CLSum, dbo." + mnt + "_Data.Exam, dbo." + mnt + "_Data.[horizon score], dbo." + mnt + "_Data.TotalSum, dbo." + mnt + "_Data.notes FROM  dbo.ST_Data INNER JOIN  dbo." + mnt + "_Data ON dbo.ST_Data.ID = dbo." + mnt + "_Data.ID INNER JOIN  dbo.St_Fees ON dbo.ST_Data.ID = dbo.St_Fees.ID    order by dbo." + mnt + "_Data.TotalSum desc", sqlconn);
                    }
                    if (CheckBox13.Checked == false)
                    {
                        cmd = new SqlCommand("SELECT dbo.ST_Data.ID, dbo.ST_Data.Name, dbo.ST_Data.Grade, dbo.ST_Data.Leval, dbo.ST_Data.Class, dbo.ST_Data.Type, dbo.ST_Data.parent_Phone, dbo.ST_Data.Date, dbo." + mnt + "_Data.rate, dbo.St_Fees." + mnt + ", dbo." + mnt + "_Data.mony,   dbo." + mnt + "_Data.HWSum, dbo." + mnt + "_Data.CLSum, dbo." + mnt + "_Data.Exam, dbo." + mnt + "_Data.[horizon score], dbo." + mnt + "_Data.TotalSum, dbo." + mnt + "_Data.notes FROM  dbo.ST_Data INNER JOIN  dbo." + mnt + "_Data ON dbo.ST_Data.ID = dbo." + mnt + "_Data.ID INNER JOIN  dbo.St_Fees ON dbo.ST_Data.ID = dbo.St_Fees.ID ", sqlconn);
                    }
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        DataRow raw = table.NewRow();
                        raw["ID"] = dr.GetValue(0).ToString();
                        raw["Name"] = dr.GetValue(1).ToString();
                        raw["grade"] = dr.GetValue(2).ToString();
                        raw["level"] = dr.GetValue(3).ToString();
                        raw["class"] = dr.GetValue(4).ToString();
                        raw["type"] = dr.GetValue(5).ToString();
                        raw["parent_phone"] = dr.GetValue(6).ToString();
                        raw["date"] = dr.GetValue(7).ToString();
                        raw["rate"] = dr.GetValue(8).ToString();
                        string lkm = dr.GetValue(9).ToString();
                        if (lkm == "Y")
                            raw["mony"] = "تم تسديد الاشتراك الشهرى";
                        else if (lkm == "N")
                            raw["mony"] = "لم تم تسديد الاشتراك الشهرى";
                        raw["fees"] = "0";
                        raw["hwsum"] = dr.GetValue(11).ToString();
                        raw["clsum"] = dr.GetValue(12).ToString();
                        raw["exam"] = dr.GetValue(13).ToString();
                        raw["Horizon Score"] = dr.GetValue(14).ToString();
                        raw["Total sum"] = dr.GetValue(15).ToString();
                        raw["Notes"] = dr.GetValue(16).ToString();
                        table.Rows.Add(raw);
                    }
                    Close_sql();
                    GridView6.DataSource = table;
                    GridView6.DataBind();
                    GridView6.Visible = true;
                    Button19.Visible = false;
                }
            }
        }
        protected void DropDownList12_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (DropDownList12.SelectedItem.Text == "Select grade") { }
            else if (DropDownList12.SelectedIndex == 2 || DropDownList12.SelectedIndex == 3 || DropDownList12.SelectedIndex == 4 || DropDownList12.SelectedIndex == 5 || DropDownList12.SelectedIndex == 6)
            {
                DropDownList13.Visible = true;
                Button19.Visible = true;
            }
            else if (DropDownList12.SelectedItem.Text == "Select all")
            {
                string mnt = monthy(DropDownList10.SelectedIndex);
                DataTable table = new DataTable();
                table.Columns.Add("ID");
                table.Columns.Add("Name");
                table.Columns.Add("grade");
                table.Columns.Add("level");
                table.Columns.Add("class");
                table.Columns.Add("type");
                table.Columns.Add("parent_phone");
                table.Columns.Add("date");
                table.Columns.Add("rate");
                table.Columns.Add("mony");
                table.Columns.Add("fees");
                table.Columns.Add("hwsum");
                table.Columns.Add("clsum");
                table.Columns.Add("exam");
                table.Columns.Add("Horizon Score");
                table.Columns.Add("Total sum");
                table.Columns.Add("Notes");
                Open_sql();
                if (CheckBox13.Checked == true)
                {

                    cmd = new SqlCommand("SELECT dbo.ST_Data.ID, dbo.ST_Data.Name, dbo.ST_Data.Grade, dbo.ST_Data.Leval, dbo.ST_Data.Class, dbo.ST_Data.Type, dbo.ST_Data.parent_Phone, dbo.ST_Data.Date, dbo." + mnt + "_Data.rate, dbo.St_Fees." + mnt + ", dbo." + mnt + "_Data.mony,   dbo." + mnt + "_Data.HWSum, dbo." + mnt + "_Data.CLSum, dbo." + mnt + "_Data.Exam, dbo." + mnt + "_Data.[horizon score], dbo." + mnt + "_Data.TotalSum, dbo." + mnt + "_Data.notes FROM  dbo.ST_Data INNER JOIN  dbo." + mnt + "_Data ON dbo.ST_Data.ID = dbo." + mnt + "_Data.ID INNER JOIN  dbo.St_Fees ON dbo.ST_Data.ID = dbo.St_Fees.ID where dbo.ST_Data.Grade = N'" + DropDownList11.SelectedItem.Text + "'  order by dbo." + mnt + "_Data.TotalSum desc", sqlconn);
                }
                if (CheckBox13.Checked == false)
                {
                    cmd = new SqlCommand("SELECT dbo.ST_Data.ID, dbo.ST_Data.Name, dbo.ST_Data.Grade, dbo.ST_Data.Leval, dbo.ST_Data.Class, dbo.ST_Data.Type, dbo.ST_Data.parent_Phone, dbo.ST_Data.Date, dbo." + mnt + "_Data.rate, dbo.St_Fees." + mnt + ", dbo." + mnt + "_Data.mony,   dbo." + mnt + "_Data.HWSum, dbo." + mnt + "_Data.CLSum, dbo." + mnt + "_Data.Exam, dbo." + mnt + "_Data.[horizon score], dbo." + mnt + "_Data.TotalSum, dbo." + mnt + "_Data.notes FROM  dbo.ST_Data INNER JOIN  dbo." + mnt + "_Data ON dbo.ST_Data.ID = dbo." + mnt + "_Data.ID INNER JOIN  dbo.St_Fees ON dbo.ST_Data.ID = dbo.St_Fees.ID where dbo.ST_Data.Grade = N'" + DropDownList11.SelectedItem.Text + "' ", sqlconn);
                }
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DataRow raw = table.NewRow();
                    raw["ID"] = dr.GetValue(0).ToString();
                    raw["Name"] = dr.GetValue(1).ToString();
                    raw["grade"] = dr.GetValue(2).ToString();
                    raw["level"] = dr.GetValue(3).ToString();
                    raw["class"] = dr.GetValue(4).ToString();
                    raw["type"] = dr.GetValue(5).ToString();
                    raw["parent_phone"] = dr.GetValue(6).ToString();
                    raw["date"] = dr.GetValue(7).ToString();
                    raw["rate"] = dr.GetValue(8).ToString();
                    string lkm = dr.GetValue(9).ToString();
                    if (lkm == "Y")
                        raw["mony"] = "تم تسديد الاشتراك الشهرى";
                    else if (lkm == "N")
                        raw["mony"] = "لم تم تسديد الاشتراك الشهرى";
                    raw["fees"] = "0";
                    raw["hwsum"] = dr.GetValue(11).ToString();
                    raw["clsum"] = dr.GetValue(12).ToString();
                    raw["exam"] = dr.GetValue(13).ToString();
                    raw["Horizon Score"] = dr.GetValue(14).ToString();
                    raw["Total sum"] = dr.GetValue(15).ToString();
                    raw["Notes"] = dr.GetValue(16).ToString();
                    table.Rows.Add(raw);
                }
                Close_sql();
                GridView6.DataSource = table;
                GridView6.DataBind();
                GridView6.Visible = true;
               
            }
        }
        protected void DropDownList13_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (DropDownList13.SelectedIndex == 0) { }
            if (DropDownList13.SelectedIndex != 0 || DropDownList13.SelectedIndex != 1)
            {
                if (DropDownList9.SelectedIndex == 2)
                {
                    DropDownList14.Visible = true;
                }
                Button13.Visible = true;
                CheckBox13.Visible = true;
            }
            if (DropDownList13.SelectedIndex == 1)
            {
                string rty = "", uyt = "", re = "", er = "";
                Open_sql();
                cmd = new SqlCommand("select top 1(ID) from ST_Data where leval='" + DropDownList12.SelectedItem.Text + "' and grade=N'" + DropDownList11.SelectedItem.Text + "' and type =N'لغات'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    rty = dr.GetValue(0).ToString();
                }
                Close_sql();
                Open_sql();
                cmd = new SqlCommand("select top 1(ID) from ST_Data where leval='" + DropDownList12.SelectedItem.Text + "' and grade=N'" + DropDownList11.SelectedItem.Text + "' and type =N'عربي'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    re = dr.GetValue(0).ToString();
                }
                Close_sql();
                if (rty != "")
                {
                    string[] mnb = Split(rty);
                    string gfd = mnb[0] + mnb[1] + mnb[2];
                    Open_sql();
                    cmd = new SqlCommand("select  value from FeesValue where [Grade]='" + gfd + "'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        uyt = dr.GetValue(0).ToString();
                    }
                    Close_sql();
                }
                if (re != "")
                {
                    string[] mb = Split(re);
                    string gd = mb[0] + mb[1] + mb[2];
                    Open_sql();
                    cmd = new SqlCommand("select  value from FeesValue where [Grade]='" + gd + "'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        er = dr.GetValue(0).ToString();
                    }
                    Close_sql();
                }
                string mnt = monthy(DropDownList10.SelectedIndex);
                DataTable table = new DataTable();
                table.Columns.Add("ID");
                table.Columns.Add("Name");
                table.Columns.Add("grade");
                table.Columns.Add("level");
                table.Columns.Add("class");
                table.Columns.Add("type");
                table.Columns.Add("parent_phone");
                table.Columns.Add("date");
                table.Columns.Add("rate");
                table.Columns.Add("mony");
                table.Columns.Add("fees");
                table.Columns.Add("hwsum");
                table.Columns.Add("clsum");
                table.Columns.Add("exam");
                table.Columns.Add("Horizon Score");
                table.Columns.Add("Total sum");
                table.Columns.Add("Notes");
                Open_sql();
                if (CheckBox13.Checked == true)
                {

                    cmd = new SqlCommand("SELECT dbo.ST_Data.ID, dbo.ST_Data.Name, dbo.ST_Data.Grade, dbo.ST_Data.Leval, dbo.ST_Data.Class, dbo.ST_Data.Type, dbo.ST_Data.parent_Phone, dbo.ST_Data.Date, dbo." + mnt + "_Data.rate, dbo.St_Fees." + mnt + ", dbo." + mnt + "_Data.mony,   dbo." + mnt + "_Data.HWSum, dbo." + mnt + "_Data.CLSum, dbo." + mnt + "_Data.Exam, dbo." + mnt + "_Data.[horizon score], dbo." + mnt + "_Data.TotalSum, dbo." + mnt + "_Data.notes FROM  dbo.ST_Data INNER JOIN  dbo." + mnt + "_Data ON dbo.ST_Data.ID = dbo." + mnt + "_Data.ID INNER JOIN  dbo.St_Fees ON dbo.ST_Data.ID = dbo.St_Fees.ID where dbo.ST_Data.Leval = '" + DropDownList12.SelectedItem.Text + "'  order by dbo." + mnt + "_Data.TotalSum desc", sqlconn);
                }
                if (CheckBox13.Checked == false)
                {
                    cmd = new SqlCommand("SELECT dbo.ST_Data.ID, dbo.ST_Data.Name, dbo.ST_Data.Grade, dbo.ST_Data.Leval, dbo.ST_Data.Class, dbo.ST_Data.Type, dbo.ST_Data.parent_Phone, dbo.ST_Data.Date, dbo." + mnt + "_Data.rate, dbo.St_Fees." + mnt + ", dbo." + mnt + "_Data.mony,   dbo." + mnt + "_Data.HWSum, dbo." + mnt + "_Data.CLSum, dbo." + mnt + "_Data.Exam, dbo." + mnt + "_Data.[horizon score], dbo." + mnt + "_Data.TotalSum, dbo." + mnt + "_Data.notes FROM  dbo.ST_Data INNER JOIN  dbo." + mnt + "_Data ON dbo.ST_Data.ID = dbo." + mnt + "_Data.ID INNER JOIN  dbo.St_Fees ON dbo.ST_Data.ID = dbo.St_Fees.ID where dbo.ST_Data.Leval = '" + DropDownList12.SelectedItem.Text + "' ", sqlconn);
                }
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DataRow raw = table.NewRow();
                    raw["ID"] = dr.GetValue(0).ToString();
                    raw["Name"] = dr.GetValue(1).ToString();
                    raw["grade"] = dr.GetValue(2).ToString();
                    raw["level"] = dr.GetValue(3).ToString();
                    raw["class"] = dr.GetValue(4).ToString();
                    string q = dr.GetValue(5).ToString();
                    raw["type"] = dr.GetValue(5).ToString();
                    raw["parent_phone"] = dr.GetValue(6).ToString();
                    raw["date"] = dr.GetValue(7).ToString();
                    raw["rate"] = dr.GetValue(8).ToString();
                    string lkm = dr.GetValue(10).ToString();
                    if (lkm == "Y")
                        raw["mony"] = "تم تسديد الاشتراك الشهرى";
                    else if (lkm == "N")
                        raw["mony"] = "لم يتم تسديد الاشتراك الشهرى";
                    if (q == "لغات")
                        raw["fees"] = uyt;
                    if (q == "عربي")
                        raw["fees"] = er;
                    raw["hwsum"] = dr.GetValue(11).ToString();
                    raw["clsum"] = dr.GetValue(12).ToString();
                    raw["exam"] = dr.GetValue(13).ToString();
                    raw["Horizon Score"] = dr.GetValue(14).ToString();
                    raw["Total sum"] = dr.GetValue(15).ToString();
                    raw["Notes"] = dr.GetValue(16).ToString();
                    table.Rows.Add(raw);
                }
                Close_sql();
                GridView6.DataSource = table;
                GridView6.DataBind();
                GridView6.Visible = true;
                Button14.Visible = true;
            }
        }
        protected void Button13_Click(object sender, EventArgs e)
        {
            if (DropDownList12.SelectedItem.Text == "Select grade" || DropDownList9.SelectedItem.Text == "Select exam type" || DropDownList10.SelectedItem.Text == "Select month" || DropDownList11.SelectedItem.Text == "Select grade" || DropDownList13.SelectedItem.Text == "Select type") { }
            else
            {
                string rty = "", uyt = "", re = "", er = "";
                Open_sql();
                cmd = new SqlCommand("select top 1(ID) from ST_Data where leval='" + DropDownList12.SelectedItem.Text + "' and grade=N'" + DropDownList11.SelectedItem.Text + "' and type =N'لغات'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    rty = dr.GetValue(0).ToString();
                }
                Close_sql();
                Open_sql();
                cmd = new SqlCommand("select top 1(ID) from ST_Data where leval='" + DropDownList12.SelectedItem.Text + "' and grade=N'" + DropDownList11.SelectedItem.Text + "' and type =N'عربي'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    re = dr.GetValue(0).ToString();
                }
                Close_sql();
                if (rty != "")
                {
                    string[] mnb = Split(rty);
                    string gfd = mnb[0] + mnb[1] + mnb[2];
                    Open_sql();
                    cmd = new SqlCommand("select  value from FeesValue where [Grade]='" + gfd + "'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        uyt = dr.GetValue(0).ToString();
                    }
                    Close_sql();
                }
                if (re != "")
                {
                    string[] mb = Split(re);
                    string gd = mb[0] + mb[1] + mb[2];
                    Open_sql();
                    cmd = new SqlCommand("select  value from FeesValue where [Grade]='" + gd + "'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        er = dr.GetValue(0).ToString();
                    }
                    Close_sql();
                }
                string mnt = monthy(DropDownList10.SelectedIndex);
                DataTable table = new DataTable();
                table.Columns.Add("ID");
                table.Columns.Add("Name");
                table.Columns.Add("grade");
                table.Columns.Add("level");
                table.Columns.Add("class");
                table.Columns.Add("type");
                table.Columns.Add("parent_phone");
                table.Columns.Add("date");
                table.Columns.Add("rate");
                table.Columns.Add("mony");
                table.Columns.Add("fees");
                table.Columns.Add("hwsum");
                table.Columns.Add("clsum");
                table.Columns.Add("exam");
                table.Columns.Add("Horizon Score");
                table.Columns.Add("Total sum");
                table.Columns.Add("Notes");
                Open_sql();
                if (CheckBox13.Checked == true)
                {
                    cmd = new SqlCommand("SELECT dbo.ST_Data.ID, dbo.ST_Data.Name, dbo.ST_Data.Grade, dbo.ST_Data.Leval, dbo.ST_Data.Class, dbo.ST_Data.Type, dbo.ST_Data.parent_Phone, dbo.ST_Data.Date, dbo." + mnt + "_Data.rate, dbo.St_Fees." + mnt + ", dbo." + mnt + "_Data.mony,   dbo." + mnt + "_Data.HWSum, dbo." + mnt + "_Data.CLSum, dbo." + mnt + "_Data.Exam, dbo." + mnt + "_Data.[horizon score], dbo." + mnt + "_Data.TotalSum, dbo." + mnt + "_Data.notes FROM  dbo.ST_Data INNER JOIN  dbo." + mnt + "_Data ON dbo.ST_Data.ID = dbo." + mnt + "_Data.ID INNER JOIN  dbo.St_Fees ON dbo.ST_Data.ID = dbo.St_Fees.ID where dbo.ST_Data.Leval = '" + DropDownList12.SelectedItem.Text + "' and dbo.ST_Data.Type=N'" + DropDownList13.SelectedItem.Text + "' order by dbo." + mnt + "_Data.TotalSum desc", sqlconn);
                }
                if (CheckBox13.Checked == false)
                {
                    cmd = new SqlCommand("SELECT dbo.ST_Data.ID, dbo.ST_Data.Name, dbo.ST_Data.Grade, dbo.ST_Data.Leval, dbo.ST_Data.Class, dbo.ST_Data.Type, dbo.ST_Data.parent_Phone, dbo.ST_Data.Date, dbo." + mnt + "_Data.rate, dbo.St_Fees." + mnt + ", dbo." + mnt + "_Data.mony,   dbo." + mnt + "_Data.HWSum, dbo." + mnt + "_Data.CLSum, dbo." + mnt + "_Data.Exam, dbo." + mnt + "_Data.[horizon score], dbo." + mnt + "_Data.TotalSum, dbo." + mnt + "_Data.notes FROM  dbo.ST_Data INNER JOIN  dbo." + mnt + "_Data ON dbo.ST_Data.ID = dbo." + mnt + "_Data.ID INNER JOIN  dbo.St_Fees ON dbo.ST_Data.ID = dbo.St_Fees.ID where dbo.ST_Data.Leval = '" + DropDownList12.SelectedItem.Text + "' and dbo.ST_Data.Type=N'" + DropDownList13.SelectedItem.Text + "'", sqlconn);
                }
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DataRow raw = table.NewRow();
                    raw["ID"] = dr.GetValue(0).ToString();
                    raw["Name"] = dr.GetValue(1).ToString();
                    raw["grade"] = dr.GetValue(2).ToString();
                    raw["level"] = dr.GetValue(3).ToString();
                    raw["class"] = dr.GetValue(4).ToString();
                    string q = dr.GetValue(5).ToString();
                    raw["type"] = dr.GetValue(5).ToString();
                    raw["parent_phone"] = dr.GetValue(6).ToString();
                    raw["date"] = dr.GetValue(7).ToString();
                    raw["rate"] = dr.GetValue(8).ToString();
                    string lkm = dr.GetValue(9).ToString();
                    if (lkm == "Y")
                        raw["mony"] = "تم تسديد الاشتراك الشهرى";
                    else if (lkm == "N")
                        raw["mony"] = "لم تم تسديد الاشتراك الشهرى";
                    if (q == "لغات")
                        raw["fees"] = uyt;
                    if (q == "عربي")
                        raw["fees"] = er;
                    raw["hwsum"] = dr.GetValue(11).ToString();
                    raw["clsum"] = dr.GetValue(12).ToString();
                    raw["exam"] = dr.GetValue(13).ToString();
                    raw["Horizon Score"] = dr.GetValue(14).ToString();
                    raw["Total sum"] = dr.GetValue(15).ToString();
                    raw["Notes"] = dr.GetValue(16).ToString();
                    table.Rows.Add(raw);
                }
                Close_sql();
                GridView6.DataSource = table;
                GridView6.DataBind();
                GridView6.Visible = true;
                Button14.Visible = true;
            }

        }
        protected void Button19_Click(object sender, EventArgs e)
        {
            classification();
        }
        protected void Button14_Click(object sender, EventArgs e)
        {
            Label56.Text = "";
            string re = "";
            Open_sql();
            cmd = new SqlCommand("select top 1 id from ST_Data where leval=N'" + DropDownList12.SelectedItem.Text + "'", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                re = dr.GetValue(0).ToString();
            }
            Close_sql();
            string[] asd = Split(re);
            string aas = asd[0] + asd[1];
            Label56.Text = aas + "_" + DropDownList10.SelectedItem.Text;
            Microsoft.Office.Interop.Excel._Application app = new Microsoft.Office.Interop.Excel.Application();
            Microsoft.Office.Interop.Excel._Workbook workbook = app.Workbooks.Add(Type.Missing);
            Microsoft.Office.Interop.Excel._Worksheet worksheet = null;
            worksheet = workbook.Sheets["Sheet1"];
            worksheet = workbook.ActiveSheet;
            worksheet.Name = "Ditales";
            //worksheet.Columns[7].NumberFormat = "@";
            //worksheet.Columns[8].NumberFormat = "@";
            for (int i = 1; i < GridView18.Columns.Count + 1; i++)
            {
                worksheet.Cells[1, i] = GridView18.Columns[i - 1].HeaderText;
            }
            for (int i = 0; i < GridView18.Rows.Count; i++)
            {
                for (int j = 0; j < GridView18.Columns.Count; j++)
                {
                    worksheet.Cells[i + 2, j + 1] = GridView18.Rows[i].Cells[j].Text.ToString();
                }
            }
            workbook.SaveAs(Server.MapPath(("~\\taskes\\") + Label56.Text + "_" + "report.xlsx"), Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlExclusive, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing);
            app.Quit();
            Response.Redirect("TM_page.aspx");

        }
        #endregion

        # region  finances
        protected void Button17_Click(object sender, EventArgs e)
        {
            Button17.Visible = false;
            if (TextBox16.Text == "لا حول ولا قوه الا بالله")
            {
                DropDownList37.Visible = true;             
                TextBox16.Visible = false;             
            }
            else { TextBox16.Text = "no data defined"; }

        }
        protected void DropDownList37_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (DropDownList37.SelectedItem.Text == "Choose path")
            {
                DropDownList38.Visible = false;
                CheckBox23.Visible = false;
                CheckBox24.Visible = false;
                setting.Visible = false;
            }
            if (DropDownList37.SelectedItem.Text == "Reads")
            {
                DropDownList38.Visible = false;
                CheckBox23.Visible = true;
                CheckBox24.Visible = true;
                setting.Visible = true;
                string qw = daty(); int wq = Convert.ToInt16(datemon());
                string nom = monthy(wq);
                DataTable tabl = new DataTable();
                tabl.Columns.Add("st");
                tabl.Columns.Add("pay");
                tabl.Columns.Add("wait");
                tabl.Columns.Add("daily");
                tabl.Columns.Add("total");
                DataRow row = tabl.NewRow();
                cmd = new SqlCommand("select count(mony) from " + nom + "_Data ", sqlconn);
                Open_sql();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    row["st"] = dr.GetValue(0).ToString();
                }
                Close_sql();
                cmd = new SqlCommand("select count(mony) from " + nom + "_Data where mony='Y'", sqlconn);
                Open_sql();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    row["pay"] = dr.GetValue(0).ToString();
                }
                Close_sql();
                cmd = new SqlCommand("select count(mony) from " + nom + "_Data where mony='N'", sqlconn);
                Open_sql();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    row["wait"] = dr.GetValue(0).ToString();
                }
                Close_sql();
                cmd = new SqlCommand("select sum(value)from daylyfees where date='" + qw + "'", sqlconn);
                Open_sql();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    row["daily"] = dr.GetValue(0).ToString();
                }
                Close_sql();
                cmd = new SqlCommand("select sum(value)from daylyfees where (date like N'%/" + wq + "/%'or date like N'%/0" + wq + "/%')", sqlconn);
                Open_sql();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    row["total"] = dr.GetValue(0).ToString();
                }
                Close_sql();
                tabl.Rows.Add(row);
                GridView7.DataSource = tabl;
                GridView7.DataBind();
                GridView7.Visible = true;
            }
            if (DropDownList37.SelectedItem.Text == "Totals")
            {
                DropDownList38.Visible = true;
                CheckBox23.Visible = false;
                CheckBox24.Visible = false;
                setting.Visible = false;
            }
        }
        protected void CheckBox24_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox24.Checked == true)
            {
                CheckBox23.Checked = false;
                DropDownList7.Visible = true;
                Calendar5.Visible = true;
                string sa = datemon();
                month.Text = mont(sa);
                lblmonth.Text = sa;
                dateee.Text = daty();
                numers();
                DataTable tabl = new DataTable();
                tabl.Columns.Add("st");
                tabl.Columns.Add("pay");
                tabl.Columns.Add("wait");
                tabl.Columns.Add("daily");
                tabl.Columns.Add("total");
                DataRow row = tabl.NewRow();
                row["st"] = student.Text;
                row["pay"] = creditt.Text;
                row["wait"] = deptt.Text;
                row["daily"] = daily.Text;
                row["total"] = requiered.Text;
                tabl.Rows.Add(row);
                GridView7.Columns[0].HeaderText = "Student";
                GridView7.Columns[1].HeaderText = "Paid";
                GridView7.Columns[2].HeaderText = "Wait";
                GridView7.Columns[3].HeaderText = "Daily";
                GridView7.Columns[4].HeaderText = "Total income";
                GridView7.DataSource = tabl;
                GridView7.DataBind();
                GridView7.Visible = true;
            }
            if (CheckBox24.Checked == false)
            {
                DropDownList7.Visible = false;
                Calendar5.Visible = false;
            }
        }
        protected void CheckBox23_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox23.Checked == true)
            {
                CheckBox24.Checked = false;
                DropDownList7.Visible = true;
                string sa = datemon();
                month.Text = mont(sa);
                dept();
                credit();
                required();
                DataTable tabl = new DataTable();
                tabl.Columns.Add("st");
                tabl.Columns.Add("pay");
                tabl.Columns.Add("wait");
                tabl.Columns.Add("daily");
                tabl.Columns.Add("total");
                DataRow row = tabl.NewRow();
                row["st"] = "";
                row["pay"] = creditt.Text;
                row["wait"] = deptt.Text;
                row["daily"] = "";
                row["total"] = requiered.Text;
                tabl.Rows.Add(row);
                GridView7.Columns[0].HeaderText = "";
                GridView7.Columns[1].HeaderText = "Credit";
                GridView7.Columns[2].HeaderText = "dept";
                GridView7.Columns[3].HeaderText = "";
                GridView7.Columns[4].HeaderText = "requiered";
                GridView7.DataSource = tabl;
                GridView7.DataBind();
                GridView7.Visible = true;
            }
            if (CheckBox23.Checked == false)
            {
                DropDownList7.Visible = false;
                Calendar5.Visible = false;
            }
        }
        private void dept()
        {
            ListBox id = new ListBox();
            string grd = "", cxz = "";
            double vl = 0;
            Open_sql();
            cmd = new SqlCommand("select id from " + month.Text + "_Data where mony ='N'", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                id.Items.Add(dr.GetValue(0).ToString());
            }
            Close_sql();
            for (int i = 0; i < id.Items.Count; i++)
            {
                cxz = "";
                string[] q = Split(id.Items[i].Text);
                grd = q[0] + q[1] + q[2];
                double dl = 0, avl = 0;
                Open_sql();
                cmd = new SqlCommand("select dayleft from " + month.Text + "_Data where id='" + id.Items[i].Text + "'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    if (dr.GetValue(0).ToString() == "") { dl = 0; }
                    else { dl = double.Parse(dr.GetValue(0).ToString()); }
                }
                Close_sql();
                if (dl == 0) { avl = 1; }
                else { avl = Math.Round(dl / 30, 2); }
                Open_sql();
                cmd = new SqlCommand("select feevalue from free_spcial_fee where ID='" + id.Items[i].Text + "'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    if (dr.GetValue(0).ToString() == "")
                    {
                        vl += 0;
                        cxz = dr.GetValue(0).ToString();
                    }
                    else
                        vl += Math.Round((double.Parse(dr.GetValue(0).ToString()) * avl), 0);
                    cxz = dr.GetValue(0).ToString();
                }
                Close_sql();
                if (cxz == "")
                {
                    Open_sql();
                    cmd = new SqlCommand("select value from FeesValue where Grade='" + grd + "'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        if (dr.GetValue(0).ToString() == "") { vl += 0; }
                        else
                            vl += Math.Round((double.Parse(dr.GetValue(0).ToString()) * avl), 0);
                    }
                    Close_sql();
                }
            }
            deptt.Text = Convert.ToString(vl);
        }
        private void credit()
        {
            ListBox id = new ListBox();
            string grd = "", cxz = "";
            double vl = 0;
            Open_sql();
            cmd = new SqlCommand("select id from " + month.Text + "_Data where mony ='Y'", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                id.Items.Add(dr.GetValue(0).ToString());
            }
            Close_sql();
            for (int i = 0; i < id.Items.Count; i++)
            {
                string[] q = Split(id.Items[i].Text);
                grd = q[0] + q[1] + q[2];
                double dl = 0, avl = 0;
                Open_sql();
                cmd = new SqlCommand("select dayleft from " + month.Text + "_Data where id='" + id.Items[i].Text + "'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    if (dr.GetValue(0).ToString() == "") { dl = 0; }
                    else { dl = double.Parse(dr.GetValue(0).ToString()); }
                }
                Close_sql();
                if (dl == 0) { avl = 1; }
                else { avl = Math.Round(dl / 30, 2); }
                Open_sql();
                cxz = "";
                cmd = new SqlCommand("select feevalue from free_spcial_fee where ID='" + id.Items[i].Text + "'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    if (dr.GetValue(0).ToString() == "")
                    {
                        vl += 0;
                        cxz = dr.GetValue(0).ToString(); ;
                    }
                    else
                        vl += Math.Round((double.Parse(dr.GetValue(0).ToString()) * avl), 0);
                    cxz = dr.GetValue(0).ToString(); ;
                }
                Close_sql();
                if (cxz == "")
                {
                    Open_sql();
                    cmd = new SqlCommand("select value from FeesValue where Grade='" + grd + "'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        if (dr.GetValue(0).ToString() == "") { vl += 0; }
                        else
                            vl += Math.Round((double.Parse(dr.GetValue(0).ToString()) * avl), 0);
                    }
                    Close_sql();
                }
            }
            creditt.Text = Convert.ToString(vl);
        }
        private void required()
        {
            ListBox id = new ListBox();
            string grd = "", cxz = "";
            double vl = 0;
            Open_sql();
            cmd = new SqlCommand("select id from " + month.Text + "_Data ", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                id.Items.Add(dr.GetValue(0).ToString());
            }
            Close_sql();
            for (int i = 0; i < id.Items.Count; i++)
            {
                cxz = "";
                string[] q = Split(id.Items[i].Text);
                grd = q[0] + q[1] + q[2];
                double dl = 0, avl = 0;
                Open_sql();
                cmd = new SqlCommand("select dayleft from " + month.Text + "_Data where id='" + id.Items[i].Text + "'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    if (dr.GetValue(0).ToString() == "") { dl = 0; }
                    else { dl = double.Parse(dr.GetValue(0).ToString()); }
                }
                Close_sql();
                if (dl == 0) { avl = 1; }
                else { avl = Math.Round(dl / 30, 2); }
                Open_sql();
                cmd = new SqlCommand("select feevalue from free_spcial_fee where ID='" + id.Items[i].Text + "'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    if (dr.GetValue(0).ToString() == "")
                    {
                        vl += 0;
                        cxz = dr.GetValue(0).ToString();
                    }
                    else
                        vl += Math.Round((double.Parse(dr.GetValue(0).ToString()) * avl), 0);
                    cxz = dr.GetValue(0).ToString();
                }
                Close_sql();
                if (cxz == "")
                {
                    Open_sql();
                    cmd = new SqlCommand("select value from FeesValue where Grade='" + grd + "'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        if (dr.GetValue(0).ToString() == "") { vl += 0; }
                        else
                            vl += Math.Round((double.Parse(dr.GetValue(0).ToString()) * avl), 0);
                    }
                    Close_sql();
                }
            }
            requiered.Text = Convert.ToString(vl);
        }
        private void numers()
        {
            ListBox id = new ListBox();
            string qw = daty();

            cmd = new SqlCommand("select count(mony) from " + month.Text + "_Data ", sqlconn);
            Open_sql();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                student.Text = dr.GetValue(0).ToString();
            }
            Close_sql();
            cmd = new SqlCommand("select count(mony) from " + month.Text + "_Data where mony='Y'", sqlconn);
            Open_sql();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                creditt.Text = dr.GetValue(0).ToString();
            }
            Close_sql();
            cmd = new SqlCommand("select count(mony) from " + month.Text + "_Data where mony='N'", sqlconn);
            Open_sql();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                deptt.Text = dr.GetValue(0).ToString();
            }
            Close_sql();
            cmd = new SqlCommand("select sum(value)from daylyfees where date='" + dateee.Text + "'", sqlconn);
            Open_sql();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                daily.Text = dr.GetValue(0).ToString();
            }
            Close_sql();
            cmd = new SqlCommand("select sum(value)from daylyfees where (date like N'%/" + lblmonth.Text + "/%'or date like N'%/0" + lblmonth.Text + "/%')", sqlconn);
            Open_sql();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                requiered.Text = dr.GetValue(0).ToString();
            }
            Close_sql();

        }
        protected void DropDownList7_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblmonth.Text = Convert.ToString(DropDownList7.SelectedIndex);
            month.Text = DropDownList7.SelectedItem.Text;
            dateee.Text = daty();
            if (CheckBox24.Checked == true)
            {
                numers();
                DataTable tabl = new DataTable();
                tabl.Columns.Add("st");
                tabl.Columns.Add("pay");
                tabl.Columns.Add("wait");
                tabl.Columns.Add("daily");
                tabl.Columns.Add("total");
                DataRow row = tabl.NewRow();
                row["st"] = student.Text;
                row["pay"] = creditt.Text;
                row["wait"] = deptt.Text;
                row["daily"] = daily.Text;
                row["total"] = requiered.Text;
                tabl.Rows.Add(row);
                GridView7.Columns[0].HeaderText = "Student";
                GridView7.Columns[1].HeaderText = "Paid";
                GridView7.Columns[2].HeaderText = "Wait";
                GridView7.Columns[3].HeaderText = "Daily";
                GridView7.Columns[4].HeaderText = "Total income";
                GridView7.DataSource = tabl;
                GridView7.DataBind();
                GridView7.Visible = true;
            }
            if (CheckBox23.Checked == true)
            {
                dept();
                credit();
                required();
                DataTable tabl = new DataTable();
                tabl.Columns.Add("st");
                tabl.Columns.Add("pay");
                tabl.Columns.Add("wait");
                tabl.Columns.Add("daily");
                tabl.Columns.Add("total");
                DataRow row = tabl.NewRow();
                row["st"] = "";
                row["pay"] = creditt.Text;
                row["wait"] = deptt.Text;
                row["daily"] = "";
                row["total"] = requiered.Text;
                tabl.Rows.Add(row);
                GridView7.Columns[0].HeaderText = "";
                GridView7.Columns[1].HeaderText = "Credit";
                GridView7.Columns[2].HeaderText = "dept";
                GridView7.Columns[3].HeaderText = "";
                GridView7.Columns[4].HeaderText = "requiered";
                GridView7.DataSource = tabl;
                GridView7.DataBind();
                GridView7.Visible = true;
            }
  
        }
        protected void Calendar5_SelectionChanged(object sender, EventArgs e)
        {
            string d = Calendar5.SelectedDate.Day.ToString();
            string y = Calendar5.SelectedDate.Year.ToString();
            int wq = Convert.ToInt16(Calendar5.SelectedDate.Month.ToString());
            string qw = d + "/" + wq + "/" + y;
            dateee.Text = qw;
            month.Text = monthy(wq);
            lblmonth.Text = Convert.ToString(wq);
            numers();
            DataTable tabl = new DataTable();
            tabl.Columns.Add("st");
            tabl.Columns.Add("pay");
            tabl.Columns.Add("wait");
            tabl.Columns.Add("daily");
            tabl.Columns.Add("total");
            DataRow row = tabl.NewRow();
            row["st"] = student.Text;
            row["pay"] = creditt.Text;
            row["wait"] = deptt.Text;
            row["daily"] = daily.Text;
            row["total"] = requiered.Text;
            tabl.Rows.Add(row);
            GridView7.Columns[0].HeaderText = "Student";
            GridView7.Columns[1].HeaderText = "Paid";
            GridView7.Columns[2].HeaderText = "Wait";
            GridView7.Columns[3].HeaderText = "Daily";
            GridView7.Columns[4].HeaderText = "Total income";
            GridView7.DataSource = tabl;
            GridView7.DataBind();
            GridView7.Visible = true;
        }
        protected void DropDownList38_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList25.Visible = false;
            if (DropDownList38.SelectedItem.Text == "Select type")
            {
                GridView16.Visible = false;
                GridView7.Visible = false;
            }
            if (DropDownList38.SelectedItem.Text == "All totals")
            {
                GridView16.Visible = false; double credit = 0, debt = 0, fees = 0, salary = 0, expen = 0, service = 0, total = 0;
                DataTable tabl = new DataTable();
                tabl.Columns.Add("st");
                tabl.Columns.Add("pay");
                tabl.Columns.Add("wait");
                tabl.Columns.Add("daily");
                tabl.Columns.Add("daly");
                tabl.Columns.Add("dily");
                tabl.Columns.Add("dly");
                tabl.Columns.Add("total");
                tabl.Columns.Add("day");
                var a = sql.GetAll_finance().Select(p => p.month).ToList();
                foreach (var q in a)
                {
                    DataRow row = tabl.NewRow();
                    row["st"] = q;
                    var s = sql.GetAll_finance().Where(p => p.month == q).Select(p => p.credit).ToList();
                    foreach (var w in s)
                    {
                        row["pay"] = w;
                        credit += double.Parse(w);
                    }
                    var d = sql.GetAll_finance().Where(p => p.month == q).Select(p => p.debt).ToList();
                    foreach (var r in d)
                    {
                        row["wait"] = r;
                        debt += double.Parse(r);
                    }
                    var f = sql.GetAll_finance().Where(p => p.month == q).Select(p => p.fees).ToList();
                    foreach (var t in f)
                    {
                        row["daily"] = t;
                        fees += double.Parse(t);
                    }
                    var g = sql.GetAll_finance().Where(p => p.month == q).Select(p => p.salary).ToList();
                    foreach (var y in g)
                    {
                        row["daly"] = y;
                        salary += double.Parse(y);
                    }
                    var h = sql.GetAll_finance().Where(p => p.month == q).Select(p => p.expenditure).ToList();
                    foreach (var u in h)
                    {
                        row["dily"] = u;
                        expen += double.Parse(u);
                    }
                    var j = sql.GetAll_finance().Where(p => p.month == q).Select(p => p.service).ToList();
                    foreach (var i in j)
                    {
                        row["dly"] = i;
                        service += double.Parse(i);
                    }
                    var k = sql.GetAll_finance().Where(p => p.month == q).Select(p => p.total).ToList();
                    foreach (var o in k)
                    {
                        row["total"] = o;
                        total += double.Parse(o);
                    }
                    var l = sql.GetAll_finance().Where(p => p.month == q).Select(p => p.casee).ToList();
                    foreach (var p in l)
                    {
                        row["day"] = p;
                        tabl.Rows.Add(row);
                    }
                }
                DataRow rw = tabl.NewRow();
                rw["st"] = "Total";
                rw["pay"] = credit.ToString();
                rw["wait"] = debt.ToString();
                rw["daily"] = fees.ToString();
                rw["daly"] = salary.ToString();
                rw["dily"] = expen.ToString();
                rw["dly"] = service.ToString();
                rw["total"] = total.ToString();
                if(total> 0){rw["day"] ="Profit";}
                if (total < 0) { rw["day"] = "Loss"; }
                if (total == 0) { rw["day"] = "Delay"; }
                tabl.Rows.Add(rw);
                GridView16.DataSource = tabl;
                GridView16.DataBind();
                for (int i = 0; i < GridView16.Rows.Count; i++)
                {
                    if (GridView16.Rows[i].Cells[0].Text == "Total") { GridView16.Rows[i].BackColor = green; GridView16.Rows[i].ForeColor = red; }
                    if (GridView16.Rows[i].Cells[8].Text == "Profit") { GridView16.Rows[i].Cells[8].ForeColor = green; }
                    if (GridView16.Rows[i].Cells[8].Text == "loss") { GridView16.Rows[i].Cells[8].ForeColor = red; }
                    if (GridView16.Rows[i].Cells[8].Text == "Delay") { GridView16.Rows[i].Cells[8].ForeColor = brown; }
                }
                GridView16.Visible = true;

            }
            if (DropDownList38.SelectedItem.Text == "Imports")
            {   
                DropDownList25.Items.Clear();
                DropDownList25.Items.Add("Select import");
                var a = sql.GetAll_Special_fee().Select(p => p.cases).Distinct().ToList();
                foreach (var q in a)
                {
                    DropDownList25.Items.Add(q);
                }
                DropDownList25.Visible = true;

            }
            if (DropDownList38.SelectedItem.Text == "Exports")
            {
                GridView16.Visible = false;
                DropDownList25.Items.Clear();
                DropDownList25.Items.Add("Select exmport");
                var a = sql.GetAll_AdminfeeRule().Select(p => p.form).Distinct().ToList();
                foreach (var q in a)
                {
                    DropDownList25.Items.Add(q);
                }
                DropDownList25.Visible = true;
            }
        }
        protected void DropDownList25_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridView25.Visible = false;
            if (DropDownList38.SelectedItem.Text == "Exports")
            {
                forms();
            }
            if (DropDownList38.SelectedItem.Text == "Imports")
            {
                cases();
            }
        }
        private void forms()
        {

            DataTable tabl = new DataTable();
            tabl.Columns.Add("st");
            tabl.Columns.Add("total"); double z = 0;
            var a = sql.GetAll_AdminfeeRule().Where(p=>p.form==DropDownList25.SelectedItem.Text).Select(p => p.note).Distinct().ToList();
            foreach (var q in a)
            {
                var b = sql.GetAll_AdminfeeRule().Where(p => p.form == DropDownList25.SelectedItem.Text && p.note == q).Select(p => p.vale).Sum().ToString();
                z += double.Parse(b);
                DataRow rw = tabl.NewRow();
                rw["st"] = q;
                rw["total"] = b;
                tabl.Rows.Add(rw);
            }
            DataRow raw = tabl.NewRow();
            raw["st"] = "Total";
            raw["total"] = z.ToString(); ;
            tabl.Rows.Add(raw);
            GridView17.DataSource = tabl;
            GridView17.DataBind();
            GridView17.Columns[0].HeaderText = DropDownList25.SelectedItem.Text;
            for (int i = 0; i < GridView17.Rows.Count; i++)
            {
                if (GridView17.Rows[i].Cells[0].Text == "Total") { GridView17.Rows[i].BackColor = green; GridView17.Rows[i].ForeColor = red; }
            }
            GridView17.Visible = true;
        }
        private void cases()
        {
            DataTable tabl = new DataTable();
            tabl.Columns.Add("st");
            tabl.Columns.Add("total"); double z = 0;
            var a = sql.GetAll_Special_fee().Where(p => p.cases == DropDownList25.SelectedItem.Text).Select(p => p.note).Distinct().ToList();
            foreach (var q in a)
            {
                var b = sql.GetAll_Special_fee().Where(p => p.cases == DropDownList25.SelectedItem.Text && p.note == q).Select(p => p.value).Sum().ToString();
                z += double.Parse(b);
                DataRow rw = tabl.NewRow();
                rw["st"] = q;
                rw["total"] = b;
                tabl.Rows.Add(rw);
            }
            DataRow raw = tabl.NewRow();
            raw["st"] = "Total";
            raw["total"] = z.ToString(); ;
            tabl.Rows.Add(raw);
            GridView17.DataSource = tabl;
            GridView17.DataBind();
            for (int i = 0; i < GridView17.Rows.Count; i++)
            {
                if (GridView17.Rows[i].Cells[0].Text == "Total") { GridView17.Rows[i].BackColor = green; GridView17.Rows[i].ForeColor = red; }
            }
            GridView17.Visible = true;
        }

        #endregion

        #region Over view
        private string getgroup(string i)
        {
            string saa = "";

            if (i == "Ready") { saa = ("3h"); }
            if (i == "1st") { saa = ("2h"); }
            if (i == "2nd") { saa = ("1h"); }
            if (i == "3rd") { saa = ("3g"); }
            if (i == "4Th") { saa = ("2g"); }
            if (i == "5Th") { saa = ("1g"); }
            if (i == "6Th") { saa = ("6f"); }
            if (i == "7Th") { saa = ("5f"); }
            if (i == "8Th") { saa = ("4f"); }
            if (i == "9Th") { saa = ("3f"); }
            if (i == "10Th") { saa = ("2f"); }
     
            return saa;
        }
        private string getlevel(string i)
        {
            string saa = "";

            if (i == "3h") { saa = ("Ready"); }
            if (i == "2h") { saa = ("1st"); }
            if (i == "1h") { saa = ("2nd"); }
            if (i == "3g") { saa = ("3rd"); }
            if (i == "2g") { saa = ("3rd"); }
            if (i == "1g") { saa = ("5Th"); }
            if (i == "6f") { saa = ("6Th"); }
            if (i == "5f") { saa = ("7Th"); }
            if (i == "4f") { saa = ("8Th"); }
            if (i == "3f") { saa = ("9Th"); }
            if (i == "2f") { saa = ("10Th"); }

            return saa;
        }
        private string gettype(string s)
        {
            string tp = "";
            if (s == "لغات") { tp = "e"; }
            if (s == "عربي") { tp = "a"; }
            return tp;

        }
        private string getstype(string s)
        {
            string tp = "";
            if (s == "e") { tp = "لغات"; }
            if (s == "a") { tp = "عربي"; }
            return tp;

        }
        private string getsqlmonthgrpupnumbers(string d, string e)
        {
            string gr="";

            if (d == "jan") { gr = (sql.GetAll_jan_Data().Where(p => p.ID.Contains(e)).Select(p => p.ID).Count().ToString());  }
            if (d == "feb") { gr = (sql.GetAll_feb_Data().Where(p => p.ID.Contains(e)).Select(p => p.ID).Count().ToString());  }
            if (d == "march"){ gr= (sql.GetAll_march_Data().Where(p => p.ID.Contains(e)).Select(p => p.ID).Count().ToString());}
            if (d == "apr") { gr = (sql.GetAll_apr_Data().Where(p => p.ID.Contains(e)).Select(p => p.ID).Count().ToString());  }
            if (d == "may") { gr = (sql.GetAll_may_Data().Where(p => p.ID.Contains(e)).Select(p => p.ID).Count().ToString());  }
            if (d == "jun") { gr = (sql.GetAll_jun_Data().Where(p => p.ID.Contains(e)).Select(p => p.ID).Count().ToString());  }
            if (d == "jul") { gr = (sql.GetAll_jul_Data().Where(p => p.ID.Contains(e)).Select(p => p.ID).Count().ToString());  }
            if (d == "aug") { gr = (sql.GetAll_aug_Data().Where(p => p.ID.Contains(e)).Select(p => p.ID).Count().ToString());  }
            if (d == "sep") { gr = (sql.GetAll_sep_Data().Where(p => p.ID.Contains(e)).Select(p => p.ID).Count().ToString());  }
            if (d == "oct") { gr = (sql.GetAll_oct_Data().Where(p => p.ID.Contains(e)).Select(p => p.ID).Count().ToString());  }
            if (d == "nov") { gr = (sql.GetAll_nov_Data().Where(p => p.ID.Contains(e)).Select(p => p.ID).Count().ToString());  }
            if (d == "dec") { gr = (sql.GetAll_dec_Data().Where(p => p.ID.Contains(e)).Select(p => p.ID).Count().ToString());  }
            return gr;
        }
        private string getsqlmonthtotenumbers(string d)
        {
            string  se = "";

            if (d == "jan") { se = (sql.GetAll_jan_Data().Where(p => p.ID.Contains("e")).Select(p => p.ID).Count().ToString());}
            if (d == "feb") { se = (sql.GetAll_feb_Data().Where(p => p.ID.Contains("e")).Select(p => p.ID).Count().ToString());}
            if (d == "march") { se = (sql.GetAll_march_Data().Where(p => p.ID.Contains("e")).Select(p => p.ID).Count().ToString());}
            if (d == "apr") { se = (sql.GetAll_apr_Data().Where(p => p.ID.Contains("e")).Select(p => p.ID).Count().ToString());}
            if (d == "may") { se = (sql.GetAll_may_Data().Where(p => p.ID.Contains("e")).Select(p => p.ID).Count().ToString());}
            if (d == "jun") { se = (sql.GetAll_jun_Data().Where(p => p.ID.Contains("e")).Select(p => p.ID).Count().ToString());}
            if (d == "jul") { se = (sql.GetAll_jul_Data().Where(p => p.ID.Contains("e")).Select(p => p.ID).Count().ToString()); }
            if (d == "aug") { se = (sql.GetAll_aug_Data().Where(p => p.ID.Contains("e")).Select(p => p.ID).Count().ToString()); }
            if (d == "sep") { se = (sql.GetAll_sep_Data().Where(p => p.ID.Contains("e")).Select(p => p.ID).Count().ToString()); }
            if (d == "oct") { se = (sql.GetAll_oct_Data().Where(p => p.ID.Contains("e")).Select(p => p.ID).Count().ToString()); }
            if (d == "nov") { se = (sql.GetAll_nov_Data().Where(p => p.ID.Contains("e")).Select(p => p.ID).Count().ToString()); }
            if (d == "dec") { se = (sql.GetAll_dec_Data().Where(p => p.ID.Contains("e")).Select(p => p.ID).Count().ToString());;}
            return se;
        }
        private string getsqlmonthtotanumbers(string d)
        {
            string  sa = "";

            if (d == "jan") { sa = (sql.GetAll_jan_Data().Where(p => p.ID.Contains("a")).Select(p => p.ID).Count().ToString()); }
            if (d == "feb") { sa = (sql.GetAll_feb_Data().Where(p => p.ID.Contains("a")).Select(p => p.ID).Count().ToString()); }
            if (d == "march"){sa = (sql.GetAll_march_Data().Where(p => p.ID.Contains("a")).Select(p => p.ID).Count().ToString()); }
            if (d == "apr") { sa = (sql.GetAll_apr_Data().Where(p => p.ID.Contains("a")).Select(p => p.ID).Count().ToString()); }
            if (d == "may") { sa = (sql.GetAll_may_Data().Where(p => p.ID.Contains("a")).Select(p => p.ID).Count().ToString()); }
            if (d == "jun") { sa = (sql.GetAll_jun_Data().Where(p => p.ID.Contains("a")).Select(p => p.ID).Count().ToString()); }
            if (d == "jul") { sa = (sql.GetAll_jul_Data().Where(p => p.ID.Contains("a")).Select(p => p.ID).Count().ToString()); }
            if (d == "aug") { sa = (sql.GetAll_aug_Data().Where(p => p.ID.Contains("a")).Select(p => p.ID).Count().ToString()); }
            if (d == "sep") { sa = (sql.GetAll_sep_Data().Where(p => p.ID.Contains("a")).Select(p => p.ID).Count().ToString()); }
            if (d == "oct") { sa = (sql.GetAll_oct_Data().Where(p => p.ID.Contains("a")).Select(p => p.ID).Count().ToString()); }
            if (d == "nov") { sa = (sql.GetAll_nov_Data().Where(p => p.ID.Contains("a")).Select(p => p.ID).Count().ToString()); }
            if (d == "dec") { sa = (sql.GetAll_dec_Data().Where(p => p.ID.Contains("a")).Select(p => p.ID).Count().ToString()); }
            return sa;
        }
        private string getsqlmonthgradenumbers(string d, string e)
        {
            string se = "";

            if (d == "jan") { se = (sql.GetAll_jan_Data().Where(p => p.ID.Contains("e") && p.ID.Contains(e)).Select(p => p.ID).Count().ToString()); }
            if (d == "feb") { se = (sql.GetAll_feb_Data().Where(p => p.ID.Contains("e") && p.ID.Contains(e)).Select(p => p.ID).Count().ToString()); }
            if (d == "march") { se = (sql.GetAll_march_Data().Where(p => p.ID.Contains("e") && p.ID.Contains(e)).Select(p => p.ID).Count().ToString()); }
            if (d == "apr") { se = (sql.GetAll_apr_Data().Where(p => p.ID.Contains("e") && p.ID.Contains(e)).Select(p => p.ID).Count().ToString()); }
            if (d == "may") { se = (sql.GetAll_may_Data().Where(p => p.ID.Contains("e") && p.ID.Contains(e)).Select(p => p.ID).Count().ToString()); }
            if (d == "jun") { se = (sql.GetAll_jun_Data().Where(p => p.ID.Contains("e") && p.ID.Contains(e)).Select(p => p.ID).Count().ToString()); }
            if (d == "jul") { se = (sql.GetAll_jul_Data().Where(p => p.ID.Contains("e") && p.ID.Contains(e)).Select(p => p.ID).Count().ToString()); }
            if (d == "aug") { se = (sql.GetAll_aug_Data().Where(p => p.ID.Contains("e") && p.ID.Contains(e)).Select(p => p.ID).Count().ToString()); }
            if (d == "sep") { se = (sql.GetAll_sep_Data().Where(p => p.ID.Contains("e") && p.ID.Contains(e)).Select(p => p.ID).Count().ToString()); }
            if (d == "oct") { se = (sql.GetAll_oct_Data().Where(p => p.ID.Contains("e") && p.ID.Contains(e)).Select(p => p.ID).Count().ToString()); }
            if (d == "nov") { se = (sql.GetAll_nov_Data().Where(p => p.ID.Contains("e") && p.ID.Contains(e)).Select(p => p.ID).Count().ToString()); }
            if (d == "dec") { se = (sql.GetAll_dec_Data().Where(p => p.ID.Contains("e") && p.ID.Contains(e)).Select(p => p.ID).Count().ToString()); ;}
            return se;
        }
        private string getsqlmonthgradanumbers(string d , string e)
        {
            string sa = "";

            if (d == "jan") { sa = (sql.GetAll_jan_Data().Where(p => p.ID.Contains("a") && p.ID.Contains(e)).Select(p => p.ID).Count().ToString()); }
            if (d == "feb") { sa = (sql.GetAll_feb_Data().Where(p => p.ID.Contains("a") && p.ID.Contains(e)).Select(p => p.ID).Count().ToString()); }
            if (d == "march") { sa = (sql.GetAll_march_Data().Where(p => p.ID.Contains("a") && p.ID.Contains(e)).Select(p => p.ID).Count().ToString()); }
            if (d == "apr") { sa = (sql.GetAll_apr_Data().Where(p => p.ID.Contains("a") && p.ID.Contains(e)).Select(p => p.ID).Count().ToString()); }
            if (d == "may") { sa = (sql.GetAll_may_Data().Where(p => p.ID.Contains("a") && p.ID.Contains (e)).Select(p => p.ID).Count().ToString()); }
            if (d == "jun") { sa = (sql.GetAll_jun_Data().Where(p => p.ID.Contains("a") && p.ID.Contains(e)).Select(p => p.ID).Count().ToString()); }
            if (d == "jul") { sa = (sql.GetAll_jul_Data().Where(p => p.ID.Contains("a") && p.ID.Contains(e)).Select(p => p.ID).Count().ToString()); }
            if (d == "aug") { sa = (sql.GetAll_aug_Data().Where(p => p.ID.Contains("a") && p.ID.Contains(e)).Select(p => p.ID).Count().ToString()); }
            if (d == "sep") { sa = (sql.GetAll_sep_Data().Where(p => p.ID.Contains("a") && p.ID.Contains(e)).Select(p => p.ID).Count().ToString()); }
            if (d == "oct") { sa = (sql.GetAll_oct_Data().Where(p => p.ID.Contains("a") && p.ID.Contains(e)).Select(p => p.ID).Count().ToString()); }
            if (d == "nov") { sa = (sql.GetAll_nov_Data().Where(p => p.ID.Contains("a") && p.ID.Contains(e)).Select(p => p.ID).Count().ToString()); }
            if (d == "dec") { sa = (sql.GetAll_dec_Data().Where(p => p.ID.Contains("a") && p.ID.Contains(e)).Select(p => p.ID).Count().ToString()); }
            return sa;
        }
        private string getsqlmonthtotefees(string d, string e)
        {
            string se = "";

            if (d == "jan") { se = (sql.GetAll_jan_Data().Where(p => p.ID.Contains("e") && p.ID.Contains(e) && p.mony == "Y").Select(p => p.ID).Count().ToString()); }
            if (d == "feb") { se = (sql.GetAll_feb_Data().Where(p => p.ID.Contains("e") && p.ID.Contains(e) && p.mony == "Y").Select(p => p.ID).Count().ToString()); }
            if (d == "march") { se = (sql.GetAll_march_Data().Where(p => p.ID.Contains("e") && p.ID.Contains(e) && p.mony == "Y").Select(p => p.ID).Count().ToString()); }
            if (d == "apr") { se = (sql.GetAll_apr_Data().Where(p => p.ID.Contains("e") && p.ID.Contains(e) && p.mony == "Y").Select(p => p.ID).Count().ToString()); }
            if (d == "may") { se = (sql.GetAll_may_Data().Where(p => p.ID.Contains("e") && p.ID.Contains(e) && p.mony == "Y").Select(p => p.ID).Count().ToString()); }
            if (d == "jun") { se = (sql.GetAll_jun_Data().Where(p => p.ID.Contains("e") && p.ID.Contains(e) && p.mony == "Y").Select(p => p.ID).Count().ToString()); }
            if (d == "jul") { se = (sql.GetAll_jul_Data().Where(p => p.ID.Contains("e") && p.ID.Contains(e) && p.mony == "Y").Select(p => p.ID).Count().ToString()); }
            if (d == "aug") { se = (sql.GetAll_aug_Data().Where(p => p.ID.Contains("e") && p.ID.Contains(e) && p.mony == "Y").Select(p => p.ID).Count().ToString()); }
            if (d == "sep") { se = (sql.GetAll_sep_Data().Where(p => p.ID.Contains("e") && p.ID.Contains(e) && p.mony == "Y").Select(p => p.ID).Count().ToString()); }
            if (d == "oct") { se = (sql.GetAll_oct_Data().Where(p => p.ID.Contains("e") && p.ID.Contains(e) && p.mony == "Y").Select(p => p.ID).Count().ToString()); }
            if (d == "nov") { se = (sql.GetAll_nov_Data().Where(p => p.ID.Contains("e") && p.ID.Contains(e) && p.mony == "Y").Select(p => p.ID).Count().ToString()); }
            if (d == "dec") { se = (sql.GetAll_dec_Data().Where(p => p.ID.Contains("e") && p.ID.Contains(e) && p.mony == "Y").Select(p => p.ID).Count().ToString()); ;}
            return se;
        }
        private string getsqlmonthtotafees(string d ,string e)
        {
            string sa = "";

            if (d == "jan") { sa = (sql.GetAll_jan_Data().Where(p => p.ID.Contains("a") && p.ID.Contains(e) && p.mony == "Y").Select(p => p.ID).Count().ToString()); }
            if (d == "feb") { sa = (sql.GetAll_feb_Data().Where(p => p.ID.Contains("a") && p.ID.Contains(e) && p.mony == "Y").Select(p => p.ID).Count().ToString()); }
            if (d == "march") { sa = (sql.GetAll_march_Data().Where(p => p.ID.Contains("a") && p.ID.Contains(e) && p.mony == "Y").Select(p => p.ID).Count().ToString()); }
            if (d == "apr") { sa = (sql.GetAll_apr_Data().Where(p => p.ID.Contains("a") && p.ID.Contains(e) && p.mony == "Y").Select(p => p.ID).Count().ToString()); }
            if (d == "may") { sa = (sql.GetAll_may_Data().Where(p => p.ID.Contains("a") && p.ID.Contains(e) && p.mony == "Y").Select(p => p.ID).Count().ToString()); }
            if (d == "jun") { sa = (sql.GetAll_jun_Data().Where(p => p.ID.Contains("a") && p.ID.Contains(e) && p.mony == "Y").Select(p => p.ID).Count().ToString()); }
            if (d == "jul") { sa = (sql.GetAll_jul_Data().Where(p => p.ID.Contains("a") && p.ID.Contains(e) && p.mony == "Y").Select(p => p.ID).Count().ToString()); }
            if (d == "aug") { sa = (sql.GetAll_aug_Data().Where(p => p.ID.Contains("a") && p.ID.Contains(e) && p.mony == "Y").Select(p => p.ID).Count().ToString()); }
            if (d == "sep") { sa = (sql.GetAll_sep_Data().Where(p => p.ID.Contains("a") && p.ID.Contains(e) && p.mony == "Y").Select(p => p.ID).Count().ToString()); }
            if (d == "oct") { sa = (sql.GetAll_oct_Data().Where(p => p.ID.Contains("a") && p.ID.Contains(e) && p.mony == "Y").Select(p => p.ID).Count().ToString()); }
            if (d == "nov") { sa = (sql.GetAll_nov_Data().Where(p => p.ID.Contains("a") && p.ID.Contains(e) && p.mony == "Y").Select(p => p.ID).Count().ToString()); }
            if (d == "dec") { sa = (sql.GetAll_dec_Data().Where(p => p.ID.Contains("a") && p.ID.Contains(e) && p.mony == "Y").Select(p => p.ID).Count().ToString()); }
            return sa;
        }
        private ListBox getsqlmonthgrpupfees(string d, string e)
        {

            ListBox x = new ListBox();
            x.Items.Clear();
            x.Items.GetEnumerator();
            if (d == "jan") { var gr = (sql.GetAll_jan_Data().Where(p => p.ID.Contains(e)).Select(p => p.ID).Distinct().ToList()); foreach (var q in gr) { x.Items.Add(q); } }
            if (d == "feb") { var gr = (sql.GetAll_feb_Data().Where(p => p.ID.Contains(e)).Select(p => p.ID).Distinct().ToList()); foreach (var q in gr) { x.Items.Add(q); } }
            if (d == "march") { var gr = (sql.GetAll_march_Data().Where(p => p.ID.Contains(e)).Select(p => p.ID).Distinct().ToList()); foreach (var q in gr) { x.Items.Add(q); } }
            if (d == "apr") { var gr = (sql.GetAll_apr_Data().Where(p => p.ID.Contains(e)).Select(p => p.ID).Distinct().ToList()); foreach (var q in gr) { x.Items.Add(q); } }
            if (d == "may") { var gr = (sql.GetAll_may_Data().Where(p => p.ID.Contains(e)).Select(p => p.ID).Distinct().ToList()); foreach (var q in gr) { x.Items.Add(q); } }
            if (d == "jun") { var gr = (sql.GetAll_jun_Data().Where(p => p.ID.Contains(e)).Select(p => p.ID).Distinct().ToList()); foreach (var q in gr) { x.Items.Add(q); } }
            if (d == "jul") { var gr = (sql.GetAll_jul_Data().Where(p => p.ID.Contains(e)).Select(p => p.ID).Distinct().ToList()); foreach (var q in gr) { x.Items.Add(q); } }
            if (d == "aug") { var gr = (sql.GetAll_aug_Data().Where(p => p.ID.Contains(e)).Select(p => p.ID).Distinct().ToList()); foreach (var q in gr) { x.Items.Add(q); } }
            if (d == "sep") { var gr = (sql.GetAll_sep_Data().Where(p => p.ID.Contains(e)).Select(p => p.ID).Distinct().ToList()); foreach (var q in gr) { x.Items.Add(q); } }
            if (d == "oct") { var gr = (sql.GetAll_oct_Data().Where(p => p.ID.Contains(e)).Select(p => p.ID).Distinct().ToList()); foreach (var q in gr) { x.Items.Add(q); } }
            if (d == "nov") { var gr = (sql.GetAll_nov_Data().Where(p => p.ID.Contains(e)).Select(p => p.ID).Distinct().ToList()); foreach (var q in gr) { x.Items.Add(q); } }
            if (d == "dec") { var gr = (sql.GetAll_dec_Data().Where(p => p.ID.Contains(e)).Select(p => p.ID).Distinct().ToList()); foreach (var q in gr) { x.Items.Add(q); } }          
            return x;
        }
        private ListBox getsqlmonthtotefees(string d)
        {
            ListBox x = new ListBox();
            x.Items.Clear();
            if (d == "jan") { var se = (sql.GetAll_jan_Data().Where(p => p.ID.Contains("e")).Select(p => p.ID).Distinct().ToList()); foreach (var q in se) { x.Items.Add(q); } }
            if (d == "feb") { var se = (sql.GetAll_feb_Data().Where(p => p.ID.Contains("e")).Select(p => p.ID).Distinct().ToList()); foreach (var q in se) { x.Items.Add(q); } }
            if (d == "march") { var se = (sql.GetAll_march_Data().Where(p => p.ID.Contains("e")).Select(p => p.ID).Distinct().ToList()); foreach (var q in se) { x.Items.Add(q); } }
            if (d == "apr") { var se = (sql.GetAll_apr_Data().Where(p => p.ID.Contains("e")).Select(p => p.ID).Distinct().ToList()); foreach (var q in se) { x.Items.Add(q); } }
            if (d == "may") { var se = (sql.GetAll_may_Data().Where(p => p.ID.Contains("e")).Select(p => p.ID).Distinct().ToList()); foreach (var q in se) { x.Items.Add(q); } }
            if (d == "jun") { var se = (sql.GetAll_jun_Data().Where(p => p.ID.Contains("e")).Select(p => p.ID).Distinct().ToList()); foreach (var q in se) { x.Items.Add(q); } }
            if (d == "jul") { var se = (sql.GetAll_jul_Data().Where(p => p.ID.Contains("e")).Select(p => p.ID).Distinct().ToList()); foreach (var q in se) { x.Items.Add(q); } }
            if (d == "aug") { var se = (sql.GetAll_aug_Data().Where(p => p.ID.Contains("e")).Select(p => p.ID).Distinct().ToList()); foreach (var q in se) { x.Items.Add(q); } }
            if (d == "sep") { var se = (sql.GetAll_sep_Data().Where(p => p.ID.Contains("e")).Select(p => p.ID).Distinct().ToList()); foreach (var q in se) { x.Items.Add(q); } }
            if (d == "oct") { var se = (sql.GetAll_oct_Data().Where(p => p.ID.Contains("e")).Select(p => p.ID).Distinct().ToList()); foreach (var q in se) { x.Items.Add(q); } }
            if (d == "nov") { var se = (sql.GetAll_nov_Data().Where(p => p.ID.Contains("e")).Select(p => p.ID).Distinct().ToList()); foreach (var q in se) { x.Items.Add(q); } }
            if (d == "dec") { var se = (sql.GetAll_dec_Data().Where(p => p.ID.Contains("e")).Select(p => p.ID).Distinct().ToList()); foreach (var q in se) { x.Items.Add(q); } }
            return x;
        }
        private ListBox getsqlmonthtotafees(string d)
        {
            ListBox x = new ListBox();
            x.Items.Clear();
            if (d == "jan") { var se = (sql.GetAll_jan_Data().Where(p => p.ID.Contains("a")).Select(p => p.ID).Distinct().ToList()); foreach (var q in se) { x.Items.Add(q); } }
            if (d == "feb") { var se = (sql.GetAll_feb_Data().Where(p => p.ID.Contains("a")).Select(p => p.ID).Distinct().ToList()); foreach (var q in se) { x.Items.Add(q); } }
            if (d == "march") { var se = (sql.GetAll_march_Data().Where(p => p.ID.Contains("a")).Select(p => p.ID).Distinct().ToList()); foreach (var q in se) { x.Items.Add(q); } }
            if (d == "apr") { var se = (sql.GetAll_apr_Data().Where(p => p.ID.Contains("a")).Select(p => p.ID).Distinct().ToList()); foreach (var q in se) { x.Items.Add(q); } }
            if (d == "may") { var se = (sql.GetAll_may_Data().Where(p => p.ID.Contains("a")).Select(p => p.ID).Distinct().ToList()); foreach (var q in se) { x.Items.Add(q); } }
            if (d == "jun") { var se = (sql.GetAll_jun_Data().Where(p => p.ID.Contains("a")).Select(p => p.ID).Distinct().ToList()); foreach (var q in se) { x.Items.Add(q); } }
            if (d == "jul") { var se = (sql.GetAll_jul_Data().Where(p => p.ID.Contains("a")).Select(p => p.ID).Distinct().ToList()); foreach (var q in se) { x.Items.Add(q); } }
            if (d == "aug") { var se = (sql.GetAll_aug_Data().Where(p => p.ID.Contains("a")).Select(p => p.ID).Distinct().ToList()); foreach (var q in se) { x.Items.Add(q); } }
            if (d == "sep") { var se = (sql.GetAll_sep_Data().Where(p => p.ID.Contains("a")).Select(p => p.ID).Distinct().ToList()); foreach (var q in se) { x.Items.Add(q); } }
            if (d == "oct") { var se = (sql.GetAll_oct_Data().Where(p => p.ID.Contains("a")).Select(p => p.ID).Distinct().ToList()); foreach (var q in se) { x.Items.Add(q); } }
            if (d == "nov") { var se = (sql.GetAll_nov_Data().Where(p => p.ID.Contains("a")).Select(p => p.ID).Distinct().ToList()); foreach (var q in se) { x.Items.Add(q); } }
            if (d == "dec") { var se = (sql.GetAll_dec_Data().Where(p => p.ID.Contains("a")).Select(p => p.ID).Distinct().ToList()); foreach (var q in se) { x.Items.Add(q); } }
            return x;
        }
        private void actual_numbers()
        {
            DataTable tabl = new DataTable();
            tabl.Columns.Add("st");
            tabl.Columns.Add("pay");
            tabl.Columns.Add("wait");
            tabl.Columns.Add("total");
            var q = sql.GetAll_ST_Data().Select(p => p.Grade).Distinct().ToList();
            foreach (var m in q)
            {
                var a = sql.GetAll_ST_Data().Where(p => p.Grade == m).Select(p => p.Leval).Distinct().ToList();
                foreach (var i in a)
                {
                    string saa = "";
                    saa = getgroup(i);
                        var d = sql.GetAll_ST_Data().Where(p => p.Leval == i && p.Type == "لغات").Select(p => p.ID).Count().ToString();
                        var f = sql.GetAll_ST_Data().Where(p => p.Leval == i && p.Type == "عربي").Select(p => p.ID).Count().ToString();
                        DataRow row = tabl.NewRow();
                        row["st"] = saa ;
                        row["pay"] = d;
                        row["wait"] = f;
                        row["total"] = (double.Parse(d) + double.Parse(f)).ToString();
                        tabl.Rows.Add(row);
                   
                }
                var g = sql.GetAll_ST_Data().Where(p => p.Grade == m && p.Type == "لغات").Select(p => p.ID).Count().ToString();
                var h = sql.GetAll_ST_Data().Where(p => p.Grade == m && p.Type == "عربي").Select(p => p.ID).Count().ToString();
                if (m == "ابتدائي")
                {
                    DataRow raw = tabl.NewRow();
                    raw["st"] = "Primary";
                    raw["pay"] = g;
                    raw["wait"] = h;
                    raw["total"] = (double.Parse(g) + double.Parse(h)).ToString();
                    tabl.Rows.Add(raw);      
                }
                if (m == "اعدادي")
                {
                    DataRow rw = tabl.NewRow();
                    rw["st"] = "Prepratory";
                    rw["pay"] = g;
                    rw["wait"] = h;
                    rw["total"] = (double.Parse(g) + double.Parse(h)).ToString();
                    tabl.Rows.Add(rw);
                }
                if (m == "ثانوي")
                {
                    DataRow rwq = tabl.NewRow();
                    rwq["st"] = "Secondary";
                    rwq["pay"] = g;
                    rwq["wait"] = h;
                    rwq["total"] = (double.Parse(g) + double.Parse(h)).ToString();
                    tabl.Rows.Add(rwq);
                }
            }
            DataRow mn = tabl.NewRow();
            var j = sql.GetAll_ST_Data().Where(p => p.Type == "لغات").Select(p => p.ID).Count().ToString();
            var k = sql.GetAll_ST_Data().Where(p => p.Type == "عربي").Select(p => p.ID).Count().ToString();
            mn["st"] = "Total";
            mn["pay"] = j;
            mn["wait"] = k;
            mn["total"] = (double.Parse(j) + double.Parse(k)).ToString();
            tabl.Rows.Add(mn);
            GridView12.DataSource = tabl;
            GridView12.DataBind();
            GridView12.Rows[3].BackColor = green;
            GridView12.Rows[7].BackColor = green;
            GridView12.Rows[13].BackColor = green;
            GridView12.Rows[14].BackColor = green;
            GridView12.Rows[3].ForeColor = red;
            GridView12.Rows[7].ForeColor = red;
            GridView12.Rows[13].ForeColor = red;
            GridView12.Rows[14].ForeColor = red;
            GridView12.Visible = true;
        }
        private void actual_income()
        {
            DataTable tabl = new DataTable();
            tabl.Columns.Add("st");
            tabl.Columns.Add("pay");
            tabl.Columns.Add("wait");
            tabl.Columns.Add("total");
            double ea = 0, ae = 0;
            var a = sql.GetAll_ST_Data().Select(p => p.Grade).Distinct().ToList();
            foreach (var q in a)
            {
                double he = 0, ha = 0;
                var s = sql.GetAll_ST_Data().Where(p => p.Grade == q).Select(p => p.Leval).Distinct().ToList();
                foreach (var i in s)
                {
                    double fe = 0, fa = 0;
                    string saa = "", z = "", x = "";
                    saa = getgroup(i);
                    var d = sql.GetAll_ST_Data().Where(p => p.Leval == i && p.Type == "لغات").Select(p => p.ID).ToList();

                    foreach (var w in d)
                    {
                        var g = sql.GetAll_free_spcial_fee().Where(p => p.ID == w).Select(p => p.feevalue).ToList();
                        string ge = "";
                        foreach (var e in g)
                        {
                            fe += e;
                            z = fe.ToString();
                            ge = e.ToString();
                        }
                        if (ge == "")
                        {
                            var j = sql.GetAll_FeesValue().Where(p => p.Grade == saa + "e").Select(p => p.Value).ToList();
                            foreach (var r in j)
                            {
                                fe += r;
                                z = fe.ToString();
                            }
                        }
                        else { ge = ""; }
                    }
                    var f = sql.GetAll_ST_Data().Where(p => p.Leval == i && p.Type == "عربي").Select(p => p.ID).ToList();
                    foreach (var u in f)
                    {
                        var h = sql.GetAll_free_spcial_fee().Where(p => p.ID == u).Select(p => p.feevalue).ToList();
                        string ga = "";
                        foreach (var r in h)
                        {

                            fa += r;
                            x = fa.ToString();
                            ga = r.ToString();
                        }
                        if (ga == "")
                        {
                            var k = sql.GetAll_FeesValue().Where(p => p.Grade == saa + "a").Select(p => p.Value).ToList();
                            foreach (var t in k)
                            {
                                fa += t;
                                x = fa.ToString();
                            }
                        }
                        else { ga = ""; }
                    }
                    if (z == "") { z = "0"; }
                    if (x == "") { x = "0"; }
                    DataRow row = tabl.NewRow();
                    row["st"] = saa;
                    row["pay"] = z;
                    row["wait"] = x;
                    row["total"] = (double.Parse(z) + double.Parse(x)).ToString();
                    he += double.Parse(z);
                    ha += double.Parse(x);
                    tabl.Rows.Add(row);

                }
                DataRow qe = tabl.NewRow();
                if (q == "ابتدائي") { qe["st"] = "Primary"; }
                if (q == "اعدادي") { qe["st"] = "Prepratory"; }
                if (q == "ثانوي") { qe["st"] = "Secondary"; }
                qe["pay"] = he.ToString();
                qe["wait"] = ha.ToString();
                qe["total"] = (he + ha).ToString();
                ae += ha;
                ea += he;
                tabl.Rows.Add(qe);

            }
            DataRow wr = tabl.NewRow();
            wr["st"] = "Total";
            wr["pay"] = ea.ToString();
            wr["wait"] = ae.ToString();
            wr["total"] = (ae + ea).ToString();
            tabl.Rows.Add(wr);
                GridView13.DataSource = tabl;
                GridView13.DataBind();
                GridView13.Rows[3].BackColor = green;
                GridView13.Rows[7].BackColor = green;
                GridView13.Rows[13].BackColor = green;
                GridView13.Rows[14].BackColor = green;
                GridView13.Rows[3].ForeColor = red;
                GridView13.Rows[7].ForeColor = red;
                GridView13.Rows[13].ForeColor = red;
                GridView13.Rows[14].ForeColor = red;
                GridView13.Visible = true;
            
        }
        private void actual_groupshare()
        {
            DataTable tabl = new DataTable();
            tabl.Columns.Add("st");
            tabl.Columns.Add("pay");
            tabl.Columns.Add("wait");
            tabl.Columns.Add("total");
            var a = sql.GetAll_ST_Data().Select(p => p.Type).Distinct().ToList();
            string tp = ""; double he = 0; 
            foreach (var s in a)
            {
                double haa = 0;
                var k = sql.GetAll_ST_Data().Where(p=>p.Type==s). Select(p => p.Grade).Distinct().ToList();
                foreach (var e in k)
                {
                    tp = gettype(s); double ha = 0;
                    var l = sql.GetAll_ST_Data().Where(p => p.Type == s && p.Grade==e).Select(p => p.Leval).Distinct().ToList();
                    string saa = "";
                    foreach (var i in l)
                    {
                        saa = getgroup(i);
                        var d = sql.GetAll_ST_Data().Where(p => p.Type == s && p.Leval == i).Select(p => p.Class).Distinct().ToList();
                        foreach (var u in d)
                        {
                            double fe = 0, fa = 0;
                            var f = sql.GetAll_ST_Data().Where(p => p.Type == s && p.Leval == i && p.Class == u).Select(p => p.ID).Distinct().ToList();
                            foreach (var y in f)
                            {
                                var g = sql.GetAll_free_spcial_fee().Where(p => p.ID == y).Select(p => p.feevalue).ToList();
                                string ga = "";
                                foreach (var t in g)
                                {

                                    fa += t;
                                    ga = t.ToString();
                                }
                                if (ga == "")
                                {
                                    var h = sql.GetAll_FeesValue().Where(p => p.Grade == saa + tp).Select(p => p.Value).ToList();
                                    foreach (var r in h)
                                    {
                                        fa += r;
                                    }
                                }
                                else { ga = ""; }
                            }
                            DataRow row = tabl.NewRow();
                            row["st"] = saa + tp + u;
                            row["pay"] = Math.Round((fa * 0.35), 0).ToString();
                            row["wait"] = Math.Round((fa * 0.15), 0).ToString();
                            row["total"] = Math.Round((fa * 0.5), 0).ToString();
                            ha += fa;
                            tabl.Rows.Add(row);
                        }
                    }
                    DataRow rw = tabl.NewRow();
                    if (e == "ابتدائي") { rw["st"] = "Primary"; }
                    if (e == "اعدادي") { rw["st"] = "Prepratory"; }
                    if (e == "ثانوي") { rw["st"] = "Secondary"; }
                    rw["pay"] = Math.Round((ha * 0.35), 0).ToString();
                    rw["wait"] = Math.Round((ha * 0.15), 0).ToString();
                    rw["total"] = Math.Round((ha * 0.5), 0).ToString();
                    he += ha;
                    haa += ha;
                    tabl.Rows.Add(rw);
                }
                DataRow qwe = tabl.NewRow();
                qwe["st"] = s;
                qwe["pay"] = Math.Round((haa * 0.35), 0).ToString();
                qwe["wait"] = Math.Round((haa * 0.15), 0).ToString();
                qwe["total"] = Math.Round((haa * 0.5), 0).ToString();
                tabl.Rows.Add(qwe);
            }
              DataRow aw = tabl.NewRow();
                    aw["st"] = "Total"; 
                    aw["pay"] = Math.Round((he * 0.35), 0).ToString();
                    aw["wait"] = Math.Round((he * 0.15), 0).ToString();
                    aw["total"] = Math.Round((he * 0.5), 0).ToString();
                    tabl.Rows.Add(aw);
                    GridView14.DataSource = tabl;
                    GridView14.DataBind();
                    for (int i = 0; i < GridView14.Rows.Count; i++)
                    {
                        if (GridView14.Rows[i].Cells[0].Text == "Primary") { GridView14.Rows[i].BackColor = green; GridView14.Rows[i].ForeColor = red; }
                        if (GridView14.Rows[i].Cells[0].Text == "Prepratory") { GridView14.Rows[i].BackColor = green; GridView14.Rows[i].ForeColor = red; }
                        if (GridView14.Rows[i].Cells[0].Text == "Secondary") { GridView14.Rows[i].BackColor = green; GridView14.Rows[i].ForeColor = red; }
                        if (GridView14.Rows[i].Cells[0].Text == "لغات") { GridView14.Rows[i].BackColor = green; GridView14.Rows[i].ForeColor = red; }
                        if (GridView14.Rows[i].Cells[0].Text == "عربي") { GridView14.Rows[i].BackColor = green; GridView14.Rows[i].ForeColor = red; }
                        if (GridView14.Rows[i].Cells[0].Text == "Total") { GridView14.Rows[i].BackColor = green; GridView14.Rows[i].ForeColor = red; }
                    }
                GridView14.Visible = true;
        }
        private void actual_guideshare()
        {
            DataTable tabl = new DataTable();
            tabl.Columns.Add("st");
            tabl.Columns.Add("pay");
            tabl.Columns.Add("wait");
            tabl.Columns.Add("total");
            var a = sql.GetAll_Admins().Where(p => p.ID.Contains("GD")).Select(p => p.ID).Distinct().ToList();
            foreach (var q in a)
            {
                double fa = 0, fe = 0;
                var s = sql.GetAll_Groups_table_dates().Where(p => p.Guidid == q).Select(p => p.GroupName).Distinct().ToList();
                foreach (var w in s)
                {
                    if (w == "") { }
                    else
                    {
                        string[] z = Split(w); string x = z[0] + z[1], c = z[2], v = z[3], b = z[0] + z[1] + z[2];
                        string n = getlevel(x), m = getstype(c);
                        var d = sql.GetAll_ST_Data().Where(p => p.Leval == n && p.Type == m && p.Class == v).Select(p => p.ID).Distinct().ToList();
                        foreach (var e in d)
                        {
                            var f = sql.GetAll_free_spcial_fee().Where(p => p.ID == e).Select(p => p.feevalue).ToList();
                            string ga = "";
                            foreach (var r in f)
                            {

                                fa += r;
                                ga = r.ToString();
                            }
                            if (ga == "")
                            {
                                var g = sql.GetAll_FeesValue().Where(p => p.Grade == b).Select(p => p.Value).ToList();
                                foreach (var t in g)
                                {
                                    fa += t;
                                }
                            }
                            else { ga = ""; }
                        }
                    }
                }

                var h = sql.GetAll_Groups_table_dates().Where(p => p.evalid == q).Select(p => p.GroupName).Distinct().ToList();
                foreach (var y in h)
                {
                    if (y == "") { }
                    else
                    {
                        string[] z = Split(y); string x = z[0] + z[1], c = z[2], v = z[3], b = z[0] + z[1] + z[2];
                        string n = getlevel(x), m = getstype(c);
                        var j = sql.GetAll_ST_Data().Where(p => p.Leval == n && p.Type == m && p.Class == v).Select(p => p.ID).Distinct().ToList();
                        foreach (var u in j)
                        {
                            var k = sql.GetAll_free_spcial_fee().Where(p => p.ID == u).Select(p => p.feevalue).ToList();
                            string ga = "";
                            foreach (var i in k)
                            {

                                fe += i;
                                ga = i.ToString();
                            }
                            if (ga == "")
                            {
                                var l = sql.GetAll_FeesValue().Where(p => p.Grade == b).Select(p => p.Value).ToList();
                                foreach (var o in l)
                                {
                                    fe += o;
                                }
                            }
                            else { ga = ""; }
                        }
                    }
                }
                //
                if (fa == 0 && fe == 0) { }
                else
                {
                    DataRow aw = tabl.NewRow();
                    aw["st"] = q;
                    aw["pay"] = Math.Round((fa * 0.35), 0).ToString();
                    aw["wait"] = Math.Round((fe * 0.15), 0).ToString();
                    aw["total"] = Math.Round((fe * 0.15) + (fa * 0.35), 0).ToString();
                    tabl.Rows.Add(aw);
                }
            }
            var ta = sql.GetAll_Admins().Where(p => p.ID.Contains("AD") || p.ID.Contains("GM") || p.ID.Contains("TM")).Select(p => p.ID).ToList();
            foreach (var tq in ta)
            {
                string[] lk = Split(tq); string z = lk[0] + lk[1];
                double he = 0, ha = 0;
                var tj = sql.GetAll_ST_Data().Select(p => p.ID).Distinct().ToList();
                foreach (var u in tj)
                {
                    string[] q = Split(u); string b = q[0] + q[1] + q[2];
                    var k = sql.GetAll_free_spcial_fee().Where(p => p.ID == u).Select(p => p.feevalue).ToList();
                    string ga = "";
                    foreach (var i in k)
                    {

                        he += i;
                        ga = i.ToString();
                    }
                    if (ga == "")
                    {
                        var l = sql.GetAll_FeesValue().Where(p => p.Grade == b).Select(p => p.Value).ToList();
                        foreach (var o in l)
                        {
                            he += o;
                        }
                    }
                    else { ga = ""; }
                }

                DataRow raw = tabl.NewRow();
                raw["st"] = tq;
                raw["pay"] = "";
                raw["wait"] ="";
                if (z == "TM")
                {
                    raw["total"] = Math.Round((he * 0.24) , 0).ToString();
                }
                if (z == "GM")
                {
                    raw["total"] = Math.Round((he * 0.1), 0).ToString();
                }
                if (z == "AD")
                {
                    raw["total"] = Math.Round((he * 0.06), 0).ToString();
                }
                tabl.Rows.Add(raw);
                GridView15.DataSource = tabl;
                GridView15.DataBind();
                for (int i = 0; i < GridView15.Rows.Count; i++)
                {
                    if (GridView15.Rows[i].Cells[1].Text == "" || GridView15.Rows[i].Cells[2].Text == "") { GridView15.Rows[i].BackColor = green; GridView15.Rows[i].ForeColor = red; }
                }
                GridView15.Visible = true;
            }
        }
        private void monthly_numbers()
        {
            DataTable tabl = new DataTable();
            tabl.Columns.Add("st");
            tabl.Columns.Add("pay");
            tabl.Columns.Add("wait");
            tabl.Columns.Add("total");
            string d = DropDownList36.SelectedItem.Text;
            var a = sql.GetAll_ST_Data().Select(p => p.Grade).Distinct().ToList();
            foreach (var q in a)
            {
                double fe = 0, fa = 0; 
                var s = sql.GetAll_ST_Data().Where(p => p.Grade == q).Select(p => p.Leval).Distinct().ToList();
                foreach (var w in s)
                {
                    string z = getgroup(w);
                    DataRow row = tabl.NewRow();
                    row["st"] = z; double v = 0, b = 0;
                    var da = sql.GetAll_FeesValue().Where(p => p.Grade.Contains(z)).Select(p => p.Grade).Distinct().ToList();
                    foreach (var e in da)
                    {
                        string  c=""; 
                        string gr = getsqlmonthgrpupnumbers(d, e);
                        if (gr == "") { gr = "0"; }
                        string [] x = Split(e);
                        c = x[2];
                        if (c == "e") { v = double.Parse(gr); row["pay"] = v; }
                        if (c == "a") { b = double.Parse(gr); row["wait"] = b; }
                        fe += v; fa += b;
                    }       
                     row["total"] = (v +b).ToString();
                     tabl.Rows.Add(row);                   
                }
                DataRow ow = tabl.NewRow();
                if (q == "ابتدائي") { ow["st"] = "Primary"; }
                if (q == "اعدادي") { ow["st"] = "Prepratory"; }
                if (q == "ثانوي") { ow["st"] = "Secondary"; }
                ow["pay"] = fe;
                ow["wait"] = fa;
                ow["total"] = (fe + fa).ToString();
                tabl.Rows.Add(ow);
            }
            string g = getsqlmonthtotenumbers(d); if (g == "") { g = "0"; }
            string h = getsqlmonthtotanumbers(d); if (h == "") { h = "0"; }
            DataRow oww = tabl.NewRow();
            oww["st"] = "Total";
            oww["pay"] = g;
            oww["wait"] = h;
            oww["total"] = (double.Parse(g) + double.Parse(h)).ToString();
            tabl.Rows.Add(oww);
            GridView12.DataSource = tabl;
            GridView12.DataBind();
            for (int i = 0; i < GridView12.Rows.Count; i++)
            {
                if (GridView12.Rows[i].Cells[0].Text == "Primary" || GridView12.Rows[i].Cells[0].Text == "Prepratory" || GridView12.Rows[i].Cells[0].Text == "Secondary" || GridView12.Rows[i].Cells[0].Text == "Total")
                {
                    GridView12.Rows[i].BackColor = green;
                    GridView12.Rows[i].ForeColor = red;
                }
            }
            GridView12.Visible = true;  
        }
        private void monthly_grade_fees_percent()
        {
            DataTable tabl = new DataTable();
            tabl.Columns.Add("st");
            tabl.Columns.Add("pay");
            tabl.Columns.Add("wait");
            tabl.Columns.Add("total");
            string d = DropDownList36.SelectedItem.Text; double j = 0, k = 0 ,l=0 ,m=0;
            var a = sql.GetAll_ST_Data().Select(p => p.Grade).Distinct().ToList();
            foreach (var q in a)
            {
                double he = 0, ha = 0 , te = 0 , ta=0;
                var s = sql.GetAll_ST_Data().Where(p => p.Grade == q).Select(p => p.Leval).Distinct().ToList();
                foreach (var w in s)
                {            
                    string z = getgroup(w); string c = "";
                    DataRow oww = tabl.NewRow();
                    oww["st"] = z;
                    double gr = 0, gt = 0, ar = 0, at = 0;
                    var da = sql.GetAll_FeesValue().Where(p => p.Grade.Contains(z)).Select(p => p.Grade).Distinct().ToList();
                    foreach (var e in da)
                    {
                       
                        string[] x = Split(e);
                        c = x[2];
                        if (c == "e")
                        {
                            gr = double.Parse(getsqlmonthgradenumbers(d, e)); if (getsqlmonthgradenumbers(d, e) == "0") { gr = 1; }
                            gt = double.Parse(getsqlmonthtotefees(d, e)); if (getsqlmonthtotefees(d, e) == "0") { gr = 0; }
                            oww["pay"] = Math.Round(gt * 100 / gr, 1).ToString() + "%";
                        }
                        if (c == "a") 
                        {
                            ar = double.Parse(getsqlmonthgradanumbers(d, e)); if (getsqlmonthgradanumbers(d, e) == "0") { ar = 1; }
                            at = double.Parse(getsqlmonthtotafees(d, e)); if (getsqlmonthtotafees(d, e) == "0") { at = 0; }
                             oww["wait"] = Math.Round(at * 100 / ar, 1).ToString() + "%";
                        }   
                    }
                    oww["total"] = Math.Round(((at + gt) * 100) / (ar + gr), 1).ToString() + "%";
                    he += gt; ha += at; te += gr; ta += ar;
                    tabl.Rows.Add(oww);
                }
                DataRow row = tabl.NewRow();
                if (q == "ابتدائي") { row["st"] = "Primary"; }
                if (q == "اعدادي") { row["st"] = "Prepratory"; }
                if (q == "ثانوي") { row["st"] = "Secondary"; }
                row["pay"] = Math.Round(he * 100 / te, 1).ToString() + "%";
                row["wait"] = Math.Round(ha * 100 / ta, 1).ToString() + "%";
                row["total"] = Math.Round(((he + ha) * 100) / (te + ta), 1).ToString() + "%";
                tabl.Rows.Add(row);
                j += he; k += ha; l += te; m += ta;
            }
            DataRow ow = tabl.NewRow();
            ow["st"] = "Total";
            ow["pay"] = Math.Round(j * 100 / l, 1).ToString() + "%";
            ow["wait"] = Math.Round(k * 100 / m, 1).ToString() + "%";
            ow["total"] = Math.Round(((j + k) * 100) / (l + m), 1).ToString() + "%";
            tabl.Rows.Add(ow);
            GridView13.DataSource = tabl;
            GridView13.DataBind();
            for (int i = 0; i < GridView13.Rows.Count; i++)
            {
                if (GridView13.Rows[i].Cells[0].Text == "Primary" || GridView13.Rows[i].Cells[0].Text == "Prepratory" || GridView13.Rows[i].Cells[0].Text == "Secondary" || GridView13.Rows[i].Cells[0].Text == "Total")
                {
                    GridView13.Rows[i].BackColor = green;
                    GridView13.Rows[i].ForeColor = red;
                }
            }
            GridView13.Visible = true;  
        }
        protected void Button16_Click(object sender, EventArgs e)
        {
            Button16.Visible=false;
             if ( TextBox15.Text== "لا حول ولا قوه الا بالله")
                {

                    DropDownList24.Visible = true;
                    DropDownList36.Visible = true;
                    TextBox15.Visible = false;
                }
                else { TextBox15.Text = "no data defined"; }
            
        }
        protected void DropDownList24_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridView12.Visible = false;
            GridView13.Visible = false;
            GridView14.Visible = false;
            GridView15.Visible = false;
            if (DropDownList24.SelectedItem.Text == "Categories")
            {
                GridView12.Visible = false;
                GridView13.Visible = false;
                GridView14.Visible = false;
                GridView15.Visible = false;
            }
            if (DropDownList24.SelectedItem.Text == "Numbers")
            {
                actual_numbers();
                GridView13.Visible = false;
                GridView14.Visible = false;
                GridView15.Visible = false;
            }
            if (DropDownList24.SelectedItem.Text == "Income")
            {
                actual_income();
                GridView14.Visible = false;
                GridView15.Visible = false;
            }
            if (DropDownList24.SelectedItem.Text == "Groups share")
            {
                actual_groupshare();
                GridView15.Visible = false;
            }
            if (DropDownList24.SelectedItem.Text == "Guides share")
            {
                actual_guideshare();
            }
        }
        protected void DropDownList36_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridView12.Visible = false;
            GridView13.Visible = false;
            GridView14.Visible = false;
            GridView15.Visible = false;
                monthly_numbers();
                monthly_grade_fees_percent();

        }
        #endregion

        # region Senario
        private void numbers()
        {
            ListBox xc = new ListBox(), cx = new ListBox();
            Open_sql();
            cmd = new SqlCommand("select distinct(level) from wstdataa", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                xc.Items.Add(dr.GetValue(0).ToString());
            }
            Close_sql();
            DataTable tabl = new DataTable();
            tabl.Columns.Add("st");
            tabl.Columns.Add("pay");
            tabl.Columns.Add("wait");
            tabl.Columns.Add("total");

            for (int i = 0; i < xc.Items.Count; i++)
            {
                DataRow row = tabl.NewRow();
                if (xc.Items[i].Text == "Ready") { cx.Items.Add("3h"); }
                if (xc.Items[i].Text == "1st") { cx.Items.Add("2h"); }
                if (xc.Items[i].Text == "2nd") { cx.Items.Add("1h"); }
                if (xc.Items[i].Text == "3rd") { cx.Items.Add("3g"); }
                if (xc.Items[i].Text == "4Th") { cx.Items.Add("2g"); }
                if (xc.Items[i].Text == "5Th") { cx.Items.Add("1g"); }
                if (xc.Items[i].Text == "6Th") { cx.Items.Add("6f"); }
                if (xc.Items[i].Text == "7Th") { cx.Items.Add("5f"); }
                if (xc.Items[i].Text == "8Th") { cx.Items.Add("4f"); }
                if (xc.Items[i].Text == "9Th") { cx.Items.Add("3f"); }
                if (xc.Items[i].Text == "10Th") { cx.Items.Add("2f"); }
                row["st"] = cx.Items[i].Text;
                cmd = new SqlCommand("select count (name) from wstdataa where level='" + xc.Items[i].Text + "' and type =N'لغات'", sqlconn);
                Open_sql();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    row["pay"] = dr.GetValue(0).ToString();
                }
                Close_sql();
                cmd = new SqlCommand("select count (name) from wstdataa where level='" + xc.Items[i].Text + "' and type =N'عربي'", sqlconn);
                Open_sql();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    row["wait"] = dr.GetValue(0).ToString();
                }
                Close_sql();
                cmd = new SqlCommand("select count (name) from wstdataa where level='" + xc.Items[i].Text + "'", sqlconn);
                Open_sql();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    row["total"] = dr.GetValue(0).ToString();
                }
                Close_sql();
                tabl.Rows.Add(row);
            }
            DataRow rows = tabl.NewRow();
            rows["st"] = "Secondary";
            cmd = new SqlCommand("select count (name) from wstdataa where grade=N'ثانوي' and type =N'لغات'", sqlconn);
            Open_sql();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                rows["pay"] = dr.GetValue(0).ToString();
            }
            Close_sql();
            cmd = new SqlCommand("select count (name) from wstdataa where grade=N'ثانوي' and type =N'عربي'", sqlconn);
            Open_sql();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                rows["wait"] = dr.GetValue(0).ToString();
            }
            Close_sql();
            cmd = new SqlCommand("select count (name) from wstdataa where grade=N'ثانوي'", sqlconn);
            Open_sql();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                rows["total"] = dr.GetValue(0).ToString();
            }
            Close_sql();
            tabl.Rows.Add(rows);
            DataRow rws = tabl.NewRow();
            rws["st"] = "Prepratory";
            cmd = new SqlCommand("select count (name) from wstdataa where grade=N'اعدادي' and type =N'لغات'", sqlconn);
            Open_sql();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                rws["pay"] = dr.GetValue(0).ToString();
            }
            Close_sql();
            cmd = new SqlCommand("select count (name) from wstdataa where grade=N'اعدادي' and type =N'عربي'", sqlconn);
            Open_sql();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                rws["wait"] = dr.GetValue(0).ToString();
            }
            Close_sql();
            cmd = new SqlCommand("select count (name) from wstdataa where grade=N'اعدادي'", sqlconn);
            Open_sql();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                rws["total"] = dr.GetValue(0).ToString();
            }
            Close_sql();
            tabl.Rows.Add(rws);
            DataRow rw = tabl.NewRow();
            rw["st"] = "Primary";
            cmd = new SqlCommand("select count (name) from wstdataa where grade=N'ابتدائي' and type =N'لغات'", sqlconn);
            Open_sql();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                rw["pay"] = dr.GetValue(0).ToString();
            }
            Close_sql();
            cmd = new SqlCommand("select count (name) from wstdataa where grade=N'ابتدائي' and type =N'عربي'", sqlconn);
            Open_sql();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                rw["wait"] = dr.GetValue(0).ToString();
            }
            Close_sql();
            cmd = new SqlCommand("select count (name) from wstdataa where grade=N'ابتدائي'", sqlconn);
            Open_sql();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                rw["total"] = dr.GetValue(0).ToString();
            }
            Close_sql();
            tabl.Rows.Add(rw);
            DataRow raw = tabl.NewRow();
            raw["st"] = "Sum";
            cmd = new SqlCommand("select count (name) from wstdataa where  type =N'لغات'", sqlconn);
            Open_sql();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                raw["pay"] = dr.GetValue(0).ToString();
            }
            Close_sql();
            cmd = new SqlCommand("select count (name) from wstdataa where type =N'عربي'", sqlconn);
            Open_sql();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                raw["wait"] = dr.GetValue(0).ToString();
            }
            Close_sql();
            cmd = new SqlCommand("select count (name) from wstdataa  ", sqlconn);
            Open_sql();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                raw["total"] = dr.GetValue(0).ToString();
            }
            Close_sql();
            tabl.Rows.Add(raw);
            GridView8.DataSource = tabl;
            GridView8.DataBind();
            GridView8.Visible = true;

        }
        private void guideshare()
        {
            
            string tp = "", lv = "";
            int c = 0, pr = 0;
            double sge = 0;
             DataTable tabl = new DataTable();
                tabl.Columns.Add("st");
                tabl.Columns.Add("pay");
                tabl.Columns.Add("wait");
                tabl.Columns.Add("total");
              
            var a = sql.GetAll_Admins().Select(p => p.ID).ToList();
            foreach (var qp in a)
            {
                ListBox mn = new ListBox(), nm = new ListBox(), bn = new ListBox(), nb = new ListBox(), nnm = new ListBox();
                double ge = 0, ev = 0, sev = 0, ts = 0;
                    DataRow row = tabl.NewRow();
                    row["st"] = qp; ge = 0; ev = 0;
                    cmd = new SqlCommand("select distinct(gid) from sugdates where guide='" + qp + "' ", sqlconn);
                    Open_sql();
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        nm.Items.Add(dr.GetValue(0).ToString());
                    }
                    Close_sql();

                    for (int j = 0; j < nm.Items.Count; j++)
                    {
                        string[] q = Split(nm.Items[j].Text);
                        string grade = q[0] + q[1] + q[2];
                        string clas = q[3];
                        string p = q[0] + q[1];
                        if (q[2] == "e") { tp = "لغات"; }
                        if (q[2] == "a") { tp = "عربي"; }
                        if (p == "2f") { lv = "10Th"; }
                        if (p == "3f") { lv = "9Th"; }
                        if (p == "4f") { lv = "8Th"; }
                        if (p == "5f") { lv = "7Th"; }
                        if (p == "6f") { lv = "6Th"; }
                        if (p == "1g") { lv = "5Th"; }
                        if (p == "2g") { lv = "4Th"; }
                        if (p == "3g") { lv = "3rd"; }
                        if (p == "1h") { lv = "2nd"; }
                        if (p == "2h") { lv = "1st"; }
                        if (p == "3h") { lv = "Ready"; }
                        Open_sql();
                        cmd = new SqlCommand("select count(name) from wstdataa where level='" + lv + "'and class='" + clas + "' and type =N'" + tp + "'", sqlconn);
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            c = Convert.ToInt16(dr.GetValue(0).ToString());
                        }
                        Close_sql();
                        Open_sql();
                        cmd = new SqlCommand("select value from FeesValue where grade='" + grade + "' ", sqlconn);
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            pr = Convert.ToInt16(dr.GetValue(0).ToString());
                        }
                        Close_sql();
                        sge += c * pr * 0.9;
                        ge += c * pr * 0.9 * 0.35;

                    }
                    row["pay"] = Convert.ToString(Math.Round(ge,2));
                    cmd = new SqlCommand("select distinct(gid) from sugdates where eval='" + qp + "' ", sqlconn);
                    Open_sql();
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        bn.Items.Add(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                    for (int j = 0; j < bn.Items.Count; j++)
                    {
                        string[] q = Split(bn.Items[j].Text);
                        string grade = q[0] + q[1] + q[2];
                        string clas = q[3];
                        string p = q[0] + q[1];
                        if (q[2] == "e") { tp = "لغات"; }
                        if (q[2] == "a") { tp = "عربي"; }
                        if (p == "2f") { lv = "10Th"; }
                        if (p == "3f") { lv = "9Th"; }
                        if (p == "4f") { lv = "8Th"; }
                        if (p == "5f") { lv = "7Th"; }
                        if (p == "6f") { lv = "6Th"; }
                        if (p == "1g") { lv = "5Th"; }
                        if (p == "2g") { lv = "4Th"; }
                        if (p == "3g") { lv = "3rd"; }
                        if (p == "1h") { lv = "2nd"; }
                        if (p == "2h") { lv = "1st"; }
                        if (p == "3h") { lv = "Ready"; }
                        Open_sql();
                        cmd = new SqlCommand("select count(name) from wstdataa where level='" + lv + "'and class='" + clas + "' and type =N'" + tp + "'", sqlconn);
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            c = Convert.ToInt16(dr.GetValue(0).ToString());
                        }
                        Close_sql();
                        Open_sql();
                        cmd = new SqlCommand("select value from FeesValue where grade='" + grade + "' ", sqlconn);
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            pr = Convert.ToInt16(dr.GetValue(0).ToString());
                        }
                        Close_sql();
                        ev += c * pr * 0.9 * 0.15;
                    }
                        row["wait"] = Convert.ToString(Math.Round(ev,2));
                        row["total"] = Convert.ToString(Math.Round((ge + ev),2));
                        tabl.Rows.Add(row);
                    
                }
                DataRow rw = tabl.NewRow();
                rw["st"] = "Admin";
                rw["pay"] = "";
                rw["wait"] = "";
                rw["total"] = Convert.ToString((sge) * 0.06);
                tabl.Rows.Add(rw);
                DataRow raw = tabl.NewRow();
                raw["st"] = "Manager";
                raw["pay"] = "";
                raw["wait"] = "";
                raw["total"] = Convert.ToString((sge) * 0.1);
                tabl.Rows.Add(raw);
                DataRow rws = tabl.NewRow();
                rws["st"] = "T.M.";
                rws["total"] = Convert.ToString((sge) * 0.24);
                tabl.Rows.Add(rws);
                GridView11.DataSource = tabl;
                GridView11.DataBind();
                GridView11.Visible = true;
        }
        private void Classshare()
        {
            string saa = "", tp = "", a = "";
            ListBox sa = new ListBox();
            DataTable tabl = new DataTable();
            tabl.Columns.Add("st");
            tabl.Columns.Add("pay");
            tabl.Columns.Add("wait");
            tabl.Columns.Add("total");
            var wstdataa = sql.GetAll_wstdataa().Select(p => p.level).Distinct().ToList();
            foreach (var i in wstdataa)
            {

                if (i == "Ready") { saa = ("3h"); }
                if (i == "1st") { saa = ("2h"); }
                if (i == "2nd") { saa = ("1h"); }
                if (i == "3rd") { saa = ("3g"); }
                if (i == "4Th") { saa = ("2g"); }
                if (i == "5Th") { saa = ("1g"); }
                if (i == "6Th") { saa = ("6f"); }
                if (i == "7Th") { saa = ("5f"); }
                if (i == "8Th") { saa = ("4f"); }
                if (i == "9Th") { saa = ("3f"); }
                if (i == "10Th") { saa = ("2f"); }
                var d = sql.GetAll_wstdataa().Where(p => p.level == i).Select(p => p.type).Distinct().ToList();
                foreach (var s in d)
                {

                    if (s == "لغات") { tp = "e"; }
                    if (s == "عربي") { tp = "a"; }
                    var z = sql.GetAll_wstdataa().Where(p => p.level == i && p.type == s).Select(p => p.clasS).Distinct().ToList();
                    foreach (var x in z)
                    {
                        a = x;
                        DataRow row = tabl.NewRow();
                        row["st"] = saa + tp + a;
                        string xz = saa + tp;
                        var v = sql.GetAll_wstdataa().Where(p => p.level == i && p.type == s && p.clasS == x).Select(p => p.name).Count().ToString();
                        var b = sql.GetAll_FeesValue().Where(p => p.Grade == xz).Select(p => p.Value).ToList();
                        foreach (var m in b)
                        {
                            string o = m.ToString();
                            row["pay"] = Convert.ToString(double.Parse(v) * 0.9 * double.Parse(o) * 0.35);
                            row["wait"] = (double.Parse(v) * 0.9 * double.Parse(o) * 0.15).ToString();
                            row["total"] = (double.Parse(v) * 0.9 * double.Parse(o) * 0.50).ToString();
                            tabl.Rows.Add(row);
                        }
                    }
                }
                GridView10.DataSource = tabl;
                GridView10.DataBind();
                GridView10.Visible = true;
            }

            //DataRow row = tabl.NewRow();
            //row["st"] = Convert.ToString(ge);
            //row["pay"] = Convert.ToString(ge);
            //row["wait"] = Convert.ToString(ev);
            //row["total"] = Convert.ToString(ge + ev);
            //tabl.Rows.Add(row);
            //GridView11.DataSource = tabl;
            //GridView11.DataBind();
            //GridView11.Visible = true;


        }
        protected void DropDownList23_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (DropDownList23.SelectedItem.Text == "Select .........")
            {
                GridView10.Visible = false;
                GridView9.Visible = false;
                numbers();
            }
            if (DropDownList23.SelectedItem.Text == "Group distribution ")
            {
                GridView10.Visible = false;
                ListBox xc = new ListBox(), cx = new ListBox(); double aq = 0, fg = 0, gf = 0, gg = 0;
                Open_sql();
                cmd = new SqlCommand("select distinct(level) from wstdataa", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    xc.Items.Add(dr.GetValue(0).ToString());
                }
                Close_sql();
                DataTable tabl = new DataTable();
                tabl.Columns.Add("st");
                tabl.Columns.Add("pay");
                tabl.Columns.Add("wait");
                tabl.Columns.Add("total");
                for (int i = 0; i < xc.Items.Count; i++)
                {
                    DataRow row = tabl.NewRow();
                    if (xc.Items[i].Text == "Ready") { cx.Items.Add("3h"); }
                    if (xc.Items[i].Text == "1st") { cx.Items.Add("2h"); }
                    if (xc.Items[i].Text == "2nd") { cx.Items.Add("1h"); }
                    if (xc.Items[i].Text == "3rd") { cx.Items.Add("3g"); }
                    if (xc.Items[i].Text == "4Th") { cx.Items.Add("2g"); }
                    if (xc.Items[i].Text == "5Th") { cx.Items.Add("1g"); }
                    if (xc.Items[i].Text == "6Th") { cx.Items.Add("6f"); }
                    if (xc.Items[i].Text == "7Th") { cx.Items.Add("5f"); }
                    if (xc.Items[i].Text == "8Th") { cx.Items.Add("4f"); }
                    if (xc.Items[i].Text == "9Th") { cx.Items.Add("3f"); }
                    if (xc.Items[i].Text == "10Th") { cx.Items.Add("2f"); }
                    row["st"] = cx.Items[i].Text;
                    int asa = 0, Saa = 0, ada = 0, daa = 0;
                    cmd = new SqlCommand("select count (name) from wstdataa where level='" + xc.Items[i].Text + "' and type =N'لغات'", sqlconn);
                    Open_sql();
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        asa = Convert.ToInt16(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                    cmd = new SqlCommand("select value from FeesValue where grade='" + cx.Items[i].Text + "e'", sqlconn);
                    Open_sql();
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        Saa = Convert.ToInt16(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                    row["pay"] = Convert.ToString(asa * Saa * 0.9);
                    fg += (asa * Saa * 0.9);
                    cmd = new SqlCommand("select count (name) from wstdataa where level='" + xc.Items[i].Text + "' and type =N'عربي'", sqlconn);
                    Open_sql();
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        ada = Convert.ToInt16(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                    cmd = new SqlCommand("select value from FeesValue where grade='" + cx.Items[i].Text + "a'", sqlconn);
                    Open_sql();
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        daa = Convert.ToInt16(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                    row["wait"] = Convert.ToString(ada * daa * 0.9);
                    gf += (ada * daa * 0.9);
                    aq = (asa * Saa * 0.9) + (ada * daa * 0.9);
                    gg += (asa * Saa * 0.9) + (ada * daa * 0.9);
                    row["total"] = Convert.ToString(aq);
                    tabl.Rows.Add(row);
                }
                DataRow raw = tabl.NewRow();
                raw["st"] = "Sum";
                raw["pay"] = Convert.ToString(fg);
                raw["wait"] = Convert.ToString(gf);
                raw["total"] = Convert.ToString(gg);
                tabl.Rows.Add(raw);
                GridView9.DataSource = tabl;
                GridView9.DataBind();
                GridView9.Visible = true;
            }
            if (DropDownList23.SelectedItem.Text == "Guide share")
            {
                guideshare();
            }
            if (DropDownList23.SelectedItem.Text == "Class share")
            {
                Classshare();
            }
        }

        #endregion

        protected void ASPxPageControl1_ActiveTabChanged(object source, DevExpress.Web.TabControlEventArgs e)
        {
            if (ASPxPageControl1.ActiveTabPage.Name == "T1")
            {

            }
            else if (ASPxPageControl1.ActiveTabPage.Name == "T2")
            {
                lsstudentinspection.Items.Clear();
                cmd = new SqlCommand("SELECT distinct([GroupName]) FROM [dbo].[Groups_table_dates]", sqlconn);
                Open_sql();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lsstudentinspection.Items.Add(dr.GetValue(0).ToString());
                }
                Close_sql();
            }
            else if (ASPxPageControl1.ActiveTabPage.Name == "T3")
            {
                lgid.Items.Clear();
                cmd = new SqlCommand("SELECT distinct([GroupName]) FROM [dbo].[Groups_table_dates]", sqlconn);
                Open_sql();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lgid.Items.Add(dr.GetValue(0).ToString());
                }
                Close_sql();
            }
            else if (ASPxPageControl1.ActiveTabPage.Name == "T4")
            {
                rmlsgid.Items.Clear();
                cmd = new SqlCommand("SELECT distinct([GroupName]) FROM [dbo].[Groups_table_dates]", sqlconn);
                Open_sql();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    rmlsgid.Items.Add(dr.GetValue(0).ToString());
                }
                Close_sql();
            }
            else if (ASPxPageControl1.ActiveTabPage.Name == "T4")
            {
                CheckBox1.Checked = false;
                CheckBox2.Checked = false;
            }
            if (ASPxPageControl1.ActiveTabPage.Name == "T6")
            {
                DropDownList8.Visible = false;
                Calendar1.Visible = false;
                gdscp.Visible = false;
                Button3.Visible = false;
                CheckBox7.Checked = false;
                CheckBox8.Checked = false;
                CheckBox9.Checked = false;
            }
            if (ASPxPageControl1.ActiveTabPage.Name == "T7")
            {
                Response.Redirect("adminprofile.aspx");
            }
            if (ASPxPageControl1.ActiveTabPage.Name == "T8")
            {
                string[] vbn = Split(lblid.Text);
                string zx = vbn[0] + vbn[1];
                if (zx != "SP")
                {
                    ASPxPageControl1.ActiveTabPage.Visible = false;
                }
                else if (zx == "SP")
                {
                    ASPxPageControl1.ActiveTabPage.Visible = true;
                }
            }
            if (ASPxPageControl1.ActiveTabPage.Name == "T10")
            {
                
            }
            if (ASPxPageControl1.ActiveTabPage.Name == "T11")
            {
                numbers();

            }
            if (ASPxPageControl1.ActiveTabPage.Name == "T13")
            {
                Button15.Visible = true;
                TextBox15.Text = "";

            }
        }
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
            if (TextBox6.Text == pass)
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
        }
        protected void lsstudentinspection_SelectedIndexChanged(object sender, EventArgs e)
        {
            string[] gid = Split(lsstudentinspection.SelectedItem.ToString());
            Close_sql();
            DataTable table = new DataTable();
            table.Columns.Add("ID");
            table.Columns.Add("Name");
            table.Columns.Add("C1 sum");
            table.Columns.Add("C2 sum");
            table.Columns.Add("C3 sum");
            table.Columns.Add("C4 sum");
            table.Columns.Add("C5 sum");
            table.Columns.Add("C6 sum");
            table.Columns.Add("C7 sum");
            table.Columns.Add("C8 sum");
            table.Columns.Add("C9 sum");
            table.Columns.Add("C10 sum");
            cmd = new SqlCommand("SELECT dbo.inspection_st.ID" +
                ",dbo.inspection_st.G1_sum,dbo.inspection_st.G2_sum,dbo.inspection_st.G3_sum,dbo.inspection_st.G4_sum" +
                ",dbo.inspection_st.G5_sum,dbo.inspection_st.G6_sum,dbo.inspection_st.G7_sum,dbo.inspection_st.G8_sum" +
                ",dbo.inspection_st.G9_sum,dbo.inspection_st.G10_sum,dbo.ST_Data.Name" +
                " FROM dbo.inspection_st INNER JOIN dbo.ST_Data ON dbo.inspection_st.ID = dbo.ST_Data.ID" +
                " WHERE dbo.ST_Data.ID LIKE N'" + gid[0] + gid[1] + gid[2] + "%' AND dbo.inspection_st.month='" + monthb.Text + "' AND dbo.ST_Data.Class = N'" + gid[3] + "'", sqlconn);
            cmd.Parameters.AddWithValue("@id", lsstudentinspection.SelectedItem.ToString());
            Open_sql();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                DataRow row = table.NewRow();
                row["ID"] = dr.GetValue(0).ToString();
                row["Name"] = dr.GetValue(11).ToString();
                row["C1 sum"] = dr.GetValue(1).ToString();
                row["C2 sum"] = dr.GetValue(2).ToString();
                row["C3 sum"] = dr.GetValue(3).ToString();
                row["C4 sum"] = dr.GetValue(4).ToString();
                row["C5 sum"] = dr.GetValue(5).ToString();
                row["C6 sum"] = dr.GetValue(6).ToString();
                row["C7 sum"] = dr.GetValue(7).ToString();
                row["C8 sum"] = dr.GetValue(8).ToString();
                row["C9 sum"] = dr.GetValue(9).ToString();
                row["C10 sum"] = dr.GetValue(10).ToString();
                table.Rows.Add(row);
            }
            Close_sql();
            gvstudentinspection.DataSource = table;
            gvstudentinspection.DataBind();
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
        protected void tvddclassnum_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string comnd;
                string QN = tvddclassnum.SelectedItem.ToString();
                string lblmonth = tvddmonth.SelectedItem.ToString();
                string[,] tb = new string[lgid.Items.Count, 5];
                DataTable table = new DataTable();
                table.Columns.Add("Group ID");
                table.Columns.Add("Avg HW");
                table.Columns.Add("Less than Avg HW");
                table.Columns.Add("Avg Class");
                table.Columns.Add("Less than Avg Class");
                for (int i = 0; i < lgid.Items.Count; i++)
                {
                    listmid.Items.Clear();
                    string[] idgroup = new string[4];
                    idgroup = Split(lgid.Items[i].ToString());
                    string goupname = idgroup[0] + idgroup[1] + idgroup[2];
                    string classnum = idgroup[3];
                    comnd = "SELECT " + lblmonth + "_Data.HW" + QN + " FROM dbo.ST_Data INNER JOIN dbo." + lblmonth + "_Data ON dbo.ST_Data.ID = dbo." + lblmonth + "_Data.ID WHERE " + lblmonth + "_Data.ID LIKE '" + goupname + "%' AND ST_Data.Class = '" + classnum + "'";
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
                        tb[i, 0] = lgid.Items[i].ToString();
                        tb[i, 1] = res().ToString();
                        tb[i, 2] = ress().ToString();
                    }
                    //////////////////////////
                    listmid.Items.Clear();
                    comnd = "SELECT " + lblmonth + "_Data.CL" + QN + " FROM dbo.ST_Data INNER JOIN dbo." + lblmonth + "_Data ON dbo.ST_Data.ID = dbo." + lblmonth + "_Data.ID WHERE " + lblmonth + "_Data.ID LIKE '" + goupname + "%' AND ST_Data.Class = '" + classnum + "'";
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
                        tb[i, 3] = res().ToString();
                        tb[i, 4] = ress().ToString();
                    }
                    DataRow row = table.NewRow();
                    row["Group ID"] = tb[i, 0];
                    row["Avg HW"] = tb[i, 1];
                    row["Less than Avg HW"] = tb[i, 2];
                    row["Avg Class"] = tb[i, 3];
                    row["Less than Avg Class"] = tb[i, 4];
                    table.Rows.Add(row);
                }
                tvgvav.DataSource = table;
                tvgvav.DataBind();
            }
            catch { }
        }
        protected void rmlsgid_SelectedIndexChanged(object sender, EventArgs e)
        {
            string lblmonth = rmddmonth.Text;
            string QN = rmddclassnum.Text;
            string[] idgroup = Split(rmlsgid.SelectedItem.ToString());
            string goupname = idgroup[0].ToString() + idgroup[1] + idgroup[2] + "";
            string classnum = idgroup[3] + "";
            listmid.Items.Clear();
            string comnd = "SELECT " + lblmonth + "_Data.HW" + QN + " FROM dbo.ST_Data INNER JOIN dbo." + lblmonth + "_Data ON dbo.ST_Data.ID = dbo." + lblmonth + "_Data.ID WHERE " + lblmonth + "_Data.ID LIKE '" + goupname + "%' AND ST_Data.Class = '" + classnum + "'";
            Open_sql();
            cmd = new SqlCommand(comnd, sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                listmid.Items.Add(dr.GetValue(0).ToString());
            }
            Close_sql();
            DataTable table = new DataTable();
            table.Columns.Add("ID");
            table.Columns.Add("Name");
            table.Columns.Add("Guide Note HW");
            table.Columns.Add("Admin Note HW");
            table.Columns.Add("HW Result");
            table.Columns.Add("Guide Note Class");
            table.Columns.Add("Admin Note Class");
            table.Columns.Add("Class Result");
            /////////////////////////////////////
            if (listmid.Items.Count > 0)
            {
                string[,] tb = new string[listmid.Items.Count, 8];
                int i = 0;
                comnd = "SELECT " + lblmonth + "_Data.ID , " + lblmonth + "_Data.NH" + QN + " , " + lblmonth + "_Data.NHH" + QN + " , " + lblmonth + "_Data.HW" + QN + ",dbo.ST_Data.Name FROM dbo.ST_Data INNER JOIN dbo." + lblmonth + "_Data ON dbo.ST_Data.ID = dbo." + lblmonth + "_Data.ID WHERE " + lblmonth + "_Data.ID LIKE '" + goupname + "%' AND ST_Data.Class = '" + classnum + "'";
                Open_sql();
                cmd = new SqlCommand(comnd, sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    tb[i, 0] = dr.GetValue(0).ToString();
                    tb[i, 1] = dr.GetValue(1).ToString();
                    tb[i, 2] = dr.GetValue(2).ToString();
                    tb[i, 3] = dr.GetValue(3).ToString();
                    tb[i, 7] = dr.GetValue(4).ToString();
                    i++;
                }
                Close_sql();
                ///////////////////////////////////////////
                comnd = "SELECT " + lblmonth + "_Data.NC" + QN + " , " + lblmonth + "_Data.NCC" + QN + " , " + lblmonth + "_Data.CL" + QN + " FROM dbo.ST_Data INNER JOIN dbo." + lblmonth + "_Data ON dbo.ST_Data.ID = dbo." + lblmonth + "_Data.ID WHERE " + lblmonth + "_Data.ID LIKE '" + goupname + "%' AND ST_Data.Class = '" + classnum + "'";
                Open_sql();
                cmd = new SqlCommand(comnd, sqlconn);
                dr = cmd.ExecuteReader();
                i = 0;
                while (dr.Read())
                {
                    tb[i, 4] = dr.GetValue(0).ToString();
                    tb[i, 5] = dr.GetValue(1).ToString();
                    tb[i, 6] = dr.GetValue(2).ToString();
                    i++;
                }
                Close_sql();
                for (int j = 0; j < listmid.Items.Count; j++)
                {
                    DataRow row = table.NewRow();
                    row["ID"] = tb[j, 0];
                    row["Name"] = tb[j, 7];
                    row["Guide Note HW"] = tb[j, 1];
                    row["Admin Note HW"] = tb[j, 2];
                    row["HW Result"] = tb[j, 3];
                    row["Guide Note Class"] = tb[j, 4];
                    row["Admin Note Class"] = tb[j, 5];
                    row["Class Result"] = tb[j, 6];
                    table.Rows.Add(row);
                }
                rmgvav.DataSource = table;
                rmgvav.DataBind();
            }
            else
            {
                rmgvav.DataSource = null;
                rmgvav.DataBind();
            }

        }



        #region Exam Dashbord
        protected void btnFinshExam_Click(object sender, EventArgs e)
        {
            lblFinshExamError.Visible = false;
            var ExamData = sql.GetAll_New_Exams_Data();
            var FilterdExamData = ExamData;
            if (txtGroupStudentId.Text.ToLower() != "all")
                FilterdExamData = ExamData.Where(d => d.ID.Contains(txtGroupStudentId.Text.ToLower())).ToList();
            foreach (var item in FilterdExamData)
            {
                int sum = 0;
                for (int i = 0; i < item .answers.Length; i++)
                {
                    if (item.answers[i] == item.ST_answers[i])
                        sum++;
                }
                if (sql.Update_New_Exams_Data(new New_Exams_Data()
                {
                    ID = item.ID,
                    department = item.department,
                    Date = item.Date,
                    result = sum,
                    finshed = true,
                    ST_answers = item.ST_answers,
                    Last_index = item.Last_index
                }) <= 0)
                {
                    lblFinshExamError.Text += item.ID + " , ";
                }
            }
            if (lblFinshExamError.Text.Length > 12)
                lblFinshExamError.Visible = true;
        }

        protected void btnUpdateDateTime_Click(object sender, EventArgs e)
        {
            lblUpdateDateTimeError.Visible = false;
            var ExamData = sql.GetAll_New_Exams_Data();
            var FilterdExamData = ExamData;
            if (txtGroupStudentId.Text.ToLower() != "all")
                FilterdExamData = ExamData.Where(d => d.ID.Contains(txtGroupStudentId.Text.ToLower())).ToList();
            foreach (var item in FilterdExamData)
            {
                string timein = item.Timein_out.Split('/')[0];
                string timeout = item.Timein_out.Split('/')[1];
                string Timein_out = null;
                string date = null;
                int month = 0;
                if (txtUpdateDate.Text.Length > 0)
                {
                    try
                    {
                        date = sql.DefultDateTimeFormat(DateTime.Parse(txtUpdateDate.Text));
                        month = DateTime.Parse(txtUpdateDate.Text).Month;
                    }
                    catch { }
                }
                if (txtUpdateTimein.Text.Length > 0)
                {
                    timein = txtUpdateTimein.Text;
                }
                if (txtUpdateTimeout.Text.Length > 0)
                {
                    timeout = txtUpdateTimeout.Text;
                }
                Timein_out = timein + "/" + timeout;
                if (sql.Update_New_Exams_Data_DateTime(new New_Exams_Data()
                {
                    ID = item.ID,
                    department = item.department,
                    Date = date,
                    month = month,
                    Timein_out = Timein_out
                }) <= 0)
                {
                    lblUpdateDateTimeError.Text += item.ID + " , ";
                }
            }
            if (lblUpdateDateTimeError.Text.Length > 12)
                lblUpdateDateTimeError.Visible = true;
        }

        protected void Button9_Click(object sender, EventArgs e)
        {
            var wststudent = sql.GetAll_wstdataa();
            var studentdata = sql.GetAll_ST_Data();
            foreach (var item in wststudent)
            {
                var student = studentdata.FirstOrDefault(p => p.Name.Contains(item.name));
                if (student == null)
                {
                    sql.Update_wstdataa(new wstdataa()
                    {
                        name = item.name,
                        guid_note = "",
                        admin_note = "",
                        periodic_exam = 0
                    });
                }
                else
                {
                    sql.Update_wstdataa(new wstdataa()
                    {
                        name = item.name,
                        guid_note = student.end_guid_note,
                        admin_note = student.end_admin_note,
                        periodic_exam = student.end_periodic_exam
                    });
                }
            }
        }


        #endregion







  


























    }
}

    