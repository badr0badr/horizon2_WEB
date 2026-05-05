using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Drawing;
using System.Globalization;


namespace HorizonScore
{
    public partial class studentprofile : System.Web.UI.Page
    {
        #region Main fn
        private static string con = ConfigurationManager.ConnectionStrings["sqlcon"].ConnectionString;
        private static SqlConnection sqlconn = new SqlConnection(con);
        private static SqlCommand cmd;
        private static SqlDataReader dr;
        private Color green = Color.Green;
        private Color yellow = Color.Yellow;
        private Color red = Color.FromArgb(255, 51, 0);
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
        private void tbtdhide()
        {
            tdabout.Visible = false;
            tdhome.Visible = false;
            tdprofile.Visible = false;
            tdrevision.Visible = false;
            tdrecovery.Visible = false;
        }
        private string monthy(int i)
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
        private int Monthy_vers(int i)
        {
            int x = 0;
            switch (i)
            {
                case 6:
                    x = 1;
                    break;
                case 7:
                    x = 2;
                    break;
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
            }
            return x;
        }
        private string monthyf(int i)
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
        private string subjectname(string sub)
        {
            string x = "";
            switch (sub)
            {
                case "ST":
                    x = "Statics";
                    break;
                case "DI":
                    x = "Dinamics";
                    break;
                case "AL":
                    x = "Algebra";
                    break;
                case "SO":
                    x = "Solid Geometry";
                    break;
                case "CL":
                    x = "Calculus";
                    break;
                case "APP":
                    x = "Application";
                    break;
                case "TRG":
                    x = "Trignomitry";
                    break;
                case "GEO":
                    x = "Geometry";
                    break;
            }
            return x;
        }
        private void load_class_imge_to_btns()
        {
            lblresultcorect.Text = "";
            lblresultrwong.Text = "";
            string mot = datemon();
            lbluts.Text = "";
            string lastnum = "";
            for (int i = 0; i < 100; i++)
            {
                form1.FindControl("btnQ" + (i + 1)).Visible = false;
                (form1.FindControl("btnQ" + (i + 1)) as Button).BackColor = red;
            }
            Open_sql();
            cmd = new SqlCommand("SELECT [Last_index],[NQ] ,[paths] FROM [dbo].[New_Exams_Data] where [id]=@st and [Etype]='"+DropDownList4.SelectedItem.Text+"'", sqlconn);
            cmd.Parameters.AddWithValue("@st", Label4.Text);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lastnum = dr.GetValue(0).ToString();
                lbluts.Text = dr.GetValue(1).ToString();
                Lbeqs.Text = dr.GetValue(2).ToString();
            }
            Close_sql();

            if (DropDownList4.SelectedItem.Text == "Monthly exam")
            {
                string asd = "";double nq = 0;
                lqpath.Items.Clear();
                Open_sql();
                cmd = new SqlCommand("select [paths],[NQ] from [New_Exams_Data] where [ID]='" + Label4.Text + "' and [Etype]='Monthly exam'and [month]='"+lblmon.Text+"' and [department]='"+lbltyp.Text+"'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    asd=(dr.GetValue(0).ToString());
                    nq = double.Parse (dr.GetValue(1).ToString());
                }
                Close_sql();
                string [] nm= asd.Split('*');
                for (int i = 0; i < nq ; i++)
                {
                    lqpath.Items.Add(nm[i]);
                }
                Label1.Text ="'"+ monthyf(int.Parse(lblmon.Text))+"'"+"  Monthly exam " ;
                tpyrv.Text = "ex";
            }
           
            if (lqpath.Items.Count == int.Parse(lastnum) - 1)
            {
                Finsh();
            }
            else
            {
                Image1.ImageUrl = lqpath.Items[int.Parse(lastnum) - 1].ToString();
                lblQnum.Text = lastnum;
                tpyrv.Text = "ex";
                Button3.Text = "Next";
                Button4.Visible = false;
                Button3.Visible = false;
                tbloldhw.Visible = true;
                RadioButton1.Visible = true;
                RadioButton2.Visible = true;
                RadioButton3.Visible = true;
                RadioButton4.Visible = true;
            }
        }
        private void load_hw_imge_to_btns()
        {
            lblresultnote.Text = "";
            tpyrv.Text = "";
            tdclassbtn.Visible = false;
            for (int i = 0; i < 100; i++)
            {
                form1.FindControl("btnQ" + (i + 1)).Visible = false;
                (form1.FindControl("btnQ" + (i + 1)) as Button).BackColor = red;
            }
            if (rec.Text == "v")
            {
                lpath.Items.Clear();
                Label101.Text = "";
                double reslt = 0; string anser = "";
                string correctdat = "", wrongdat = "", pathdat = "N";
                string wee = DropDownList3.SelectedItem.Text;
                string[] eww = wee.Split('_');
                string qww = eww[0]; string zxx = eww[1];
                Open_sql();
                cmd = new SqlCommand("SELECT  [hwanswer] FROM [dbo].[hw_data] where [groupid]=@st and [type]=@ty and [hwnum]=@ohw and [month]=@omn ", sqlconn);
                cmd.Parameters.AddWithValue("@st", lblfid.Text);
                cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                cmd.Parameters.AddWithValue("@ohw", qww);
                cmd.Parameters.AddWithValue("@omn", zxx);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    anser = dr.GetValue(0).ToString();
                }
                Close_sql();
                for (int i = 1; i <= anser.Length; i++)
                {
                    Open_sql();
                    cmd = new SqlCommand("SELECT  [Q" + i + "] FROM [dbo].[hw_data] where [groupid]=@st and [type]=@ty and [hwnum]=@ohw and [month]=@omn  ", sqlconn);
                    cmd.Parameters.AddWithValue("@st", lblfid.Text);
                    cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                    cmd.Parameters.AddWithValue("@ohw", qww);
                    cmd.Parameters.AddWithValue("@omn", zxx);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        lpath.Items.Add(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                }
                Open_sql();
                cmd = new SqlCommand("SELECT TOP 1 [result],[correct],[wrong],[wrong_path] FROM [dbo].[st_HW_data] where [ID]=@st and [type]=@ty and [hwnum]=@ohw and [month]=@omn", sqlconn);
                cmd.Parameters.AddWithValue("@st", Label4.Text);
                cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                cmd.Parameters.AddWithValue("@ohw", qww);
                cmd.Parameters.AddWithValue("@omn", zxx);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    reslt = Math.Round((double.Parse(dr.GetValue(0).ToString())), 2);
                    correctdat = dr.GetValue(1).ToString();
                    wrongdat = dr.GetValue(2).ToString();
                    pathdat = dr.GetValue(3).ToString();
                    lwrong.Items.Clear();
                    lcrorect.Items.Clear();
                    string[] ass = pathdat.Split('*');
                    for (int i = 0; i < ass.Length - 1; i++)
                    {
                        lwrong.Items.Add(ass[i]);
                    }
                    for (int i = 0; i < lpath.Items.Count; i++)
                    {
                        lcrorect.Items.Add(lpath.Items[i].Text);
                    }
                    for (int i = 0; i < lcrorect.Items.Count; i++)
                    {
                        for (int j = 0; j < lwrong.Items.Count; j++)
                        {
                            if (lcrorect.Items[i].Text == lwrong.Items[j].Text)

                                lcrorect.Items.Remove(lwrong.Items[j].Text);
                        }
                    }
                }
                Close_sql();
                if (correctdat == "")
                {
                    Label101.Text = "لم يتم رفع الواجب بعد";
                }
                else if (correctdat != "")
                {
                    string nn = "";
                    string[] correct = correctdat.Split('*');
                    lshwcorrect.Items.Clear();
                    lshwwrong.Items.Clear();
                    string[] anwer = Split(anser);
                    string[] wrn = wrongdat.Split('*');

                    for (int i = 0; i < anwer.Length; i++)
                    {
                        if (anwer[i] != "")
                            nn += "N";
                    }
                    string[] vc = Split(nn);
                    for (int i = 0; i < wrn.Length - 1; i++)
                    {
                        if (wrn[i].Length > 1)
                        {
                            string[] aqw = wrn[i].Split('-');
                            {
                                vc[(Convert.ToInt32(aqw[0])) - 1] = aqw[1];
                            }
                        }
                    }
                    for (int i = 0; i < vc.Length; i++)
                    {
                        if (vc[i] == "N")
                        {
                            vc[i] = anwer[i];
                        }
                    }
                    for (int i = 0; i < anwer.Length; i++)
                    {
                        if (vc[i] == anwer[i])
                        {
                            lshwcorrect.Items.Add("Your answer is correct");
                            lshwwrong.Items.Add("The answer is : " + anwer[i]);
                            form1.FindControl("btnQ" + (i + 1)).Visible = true;
                            (form1.FindControl("btnQ" + (i + 1)) as Button).BackColor = green;
                        }
                        else
                        {
                            form1.FindControl("btnQ" + (i + 1)).Visible = true;
                            (form1.FindControl("btnQ" + (i + 1)) as Button).ToolTip = i.ToString();
                            lshwcorrect.Items.Add("Your answer ( " + vc[i] + " ) is wrong");
                            lshwwrong.Items.Add("The correct answer is : " + anwer[i]);
                        }

                    }

                    tbloldhw.Visible = true;
                    Image1.ImageUrl = "";
                    tdclassbtn.Visible = true;
                    RadioButton1.Visible = false;
                    RadioButton2.Visible = false;
                    RadioButton3.Visible = false;
                    RadioButton4.Visible = false;
                    lblresultnote.Text = Convert.ToString(reslt);
                }
            }
            if (rec.Text == "c" && tpyrv.Text != "ex")
            {
                Label101.Text = "";
                double result = 0; string ansr = ""; string paths = "";
                string correctdata = "", wrongdata = "", pathdata = "N";
                string we = DropDownList3.SelectedItem.Text;
                string[] ew = we.Split('_');
                string qw = ew[0]; string zx = ew[1];
                Open_sql();
                cmd = new SqlCommand("SELECT  [hwanswer],[QPath] FROM [dbo].[revison_hw_data] where [groupid]=@st and [type]=@ty and [hwnum]=@ohw and [month]=@omn ", sqlconn);
                cmd.Parameters.AddWithValue("@st", lblfid.Text);
                cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                cmd.Parameters.AddWithValue("@ohw", qw);
                cmd.Parameters.AddWithValue("@omn", zx);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    ansr = dr.GetValue(0).ToString();
                    paths = dr.GetValue(1).ToString();

                }
                Close_sql();
                Open_sql();
                cmd = new SqlCommand("SELECT TOP 1 [result],[correct],[wrong],[wrongresult] FROM [dbo].[revison_hw_answers] where [ID]=@st and [type]=@ty and [hwnum]=@ohw and [month]=@omn", sqlconn);
                cmd.Parameters.AddWithValue("@st", Label4.Text);
                cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                cmd.Parameters.AddWithValue("@ohw", qw);
                cmd.Parameters.AddWithValue("@omn", zx);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    result = Math.Round((double.Parse(dr.GetValue(0).ToString())), 2);
                    correctdata = dr.GetValue(1).ToString();
                    wrongdata = dr.GetValue(2).ToString();
                    pathdata = dr.GetValue(3).ToString();
                }
                Close_sql();
                if (correctdata == "")
                {
                    Label101.Text = "لم يتم رفع الواجب بعد";
                }
                else
                {

                    lpath.Items.Clear();
                    for (int i = 0; i < ansr.Length; i++)
                    {
                        lpath.Items.Add(paths.Split('*')[i].ToString());
                    }
                    for (int i = 0; i < ansr.Length; i++)
                    {
                        lcrorect.Items.Add(Split(ansr)[i].ToString());
                    }
                    for (int i = 0; i < ansr.Length; i++)
                    {
                        lwrong.Items.Add(Split(pathdata)[i].ToString());
                    }
                    string[] hwanw = Split(ansr);
                    string[] splanss = Split(pathdata);
                    string pthe = paths.Split('*').ToString();
                    string wrongress = "";
                    string correcteres = "";
                    string qpaths = "";
                    double sums = 0;
                    double wronges = 0;
                    lshwcorrect.Items.Clear();
                    lshwwrong.Items.Clear();

                    for (int i = 0; i < splanss.Length; i++)
                    {
                        if (splanss[i] == hwanw[i])
                        {
                            lshwcorrect.Items.Add("Your answer is correct");
                            lshwwrong.Items.Add("The answer is : " + hwanw[i]);
                            form1.FindControl("btnQ" + (i + 1)).Visible = true;
                            (form1.FindControl("btnQ" + (i + 1)) as Button).BackColor = green;
                            sums++;
                            sums++;
                        }
                        else
                        {
                            lshwcorrect.Items.Add("Your answer ( " + hwanw[i] + " ) is wrong");
                            lshwwrong.Items.Add("The correct answer is : " + splanss[i]);
                            form1.FindControl("btnQ" + (i + 1)).Visible = true;
                            wrongress += (i + 1) + "-" + hwanw[i] + "*";
                            correcteres += splanss[i] + "*";
                            qpaths += lpath.Items[i] + "*";
                            wronges++;
                        }
                        tbloldhw.Visible = true;
                        Image1.ImageUrl = "";
                        tdclassbtn.Visible = true;
                        RadioButton1.Visible = false;
                        RadioButton2.Visible = false;
                        RadioButton3.Visible = false;
                        RadioButton4.Visible = false;
                        lblresultnote.Text = Convert.ToString(result);
                    }
                }
            }
        }
        private void Finsh()
        {
            tdclassbtn.Visible = false;
            string mot = datemon(), stans = "", coans = "", rew = "", pthew = "" , qwer="";
            int sum = 0;
            double totalsum;

            Open_sql();
            cmd = new SqlCommand("select [ST_answers], [answers], [paths] from [New_Exams_Data]  where [ID]=@st and [Etype]='" + DropDownList4.SelectedItem.Text + "'", sqlconn);
            cmd.Parameters.AddWithValue("@st", Label4.Text);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                stans = dr.GetValue(0).ToString();
                coans = dr.GetValue(1).ToString();
                pthew = dr.GetValue(2).ToString();

            }
            Close_sql();
            if (stans.Length < coans.Length)
            {
                for (int i = stans.Length + 1; i <= coans.Length; i++)
                {
                    stans += "N";
                }
            }
            string[] ans = Split(stans);
            string[] cor = Split(coans);
            string [] pathss= pthew.Split('*');
            for (int i = 0; i < coans.Length; i++)
            {
                if (ans[i] == cor[i])
                {
                    rew += ans[i];
                }
            }
            if (lqpath.Items.Count == 0)
            {
                for (int i = 0; i < pathss.Length-1; i++)
                {
                    lqpath.Items.Add(pathss[i]);
                }
            }
            double aq = ((Convert.ToDouble(rew.Length)) / (Convert.ToDouble(coans.Length)));
            totalsum = Math.Round((aq * 100), 2);
            Open_sql();
            cmd = new SqlCommand("UPDATE [dbo].[New_Exams_Data] SET [result] =@aq WHERE [id]=@st and [Etype]='"+DropDownList4.SelectedItem.Text+"'", sqlconn);
            cmd.Parameters.AddWithValue("@st", Label4.Text);
            cmd.Parameters.AddWithValue("@aq", Math.Round(totalsum, 2));
            cmd.ExecuteNonQuery();
            Close_sql();
            //--------------------
            if (DropDownList4.SelectedItem.Text == "Monthly exam")
            {
                Open_sql();
                cmd = new SqlCommand("UPDATE [dbo].[" + monthyf(int.Parse(lblmon.Text)) + "_Data] SET [Exam] =@rs WHERE [ID]=@st", sqlconn);
                cmd.Parameters.AddWithValue("@st", Label4.Text);
                cmd.Parameters.AddWithValue("@rs", Math.Round(totalsum, 2));
                cmd.ExecuteNonQuery();

                Close_sql();
            }

            Button3.Visible = false;
            Button4.Enabled = false;
            {
                Open_sql();
                cmd = new SqlCommand("SELECT [result] FROM [dbo].[New_Exams_Data] WHERE [id]=@st  and [Etype]='"+DropDownList4.SelectedItem.Text+"'", sqlconn);
                cmd.Parameters.AddWithValue("@st", Label4.Text);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lblresultnote.Text = dr.GetValue(0).ToString();
                }
                Close_sql();
            }
            lshwcorrect.Items.Clear();
            lshwwrong.Items.Clear();
            string[] hwanw = Split(stans);
            string[] splanss = Split(coans);
            string pthe = pthew.Split('*').ToString();
            string wrongress = "";
            string correcteres = "";
            string qpaths = "";
            double sums = 0;
            double wronges = 0;

            for (int i = 0; i < splanss.Length; i++)
            {
                if (splanss[i] == hwanw[i])
                {
                    lshwcorrect.Items.Add("Your answer is correct");
                    lshwwrong.Items.Add("The answer is : " + hwanw[i]);
                    form1.FindControl("btnQ" + (i + 1)).Visible = true;
                    (form1.FindControl("btnQ" + (i + 1)) as Button).BackColor = green;
                    sums++;
                    sums++;
                }
                else
                {
                    lshwcorrect.Items.Add("Your answer ( " + hwanw[i] + " ) is wrong");
                    lshwwrong.Items.Add("The correct answer is : " + splanss[i]);
                    form1.FindControl("btnQ" + (i + 1)).Visible = true;
                    wrongress += (i + 1) + "-" + hwanw[i] + "*";
                    correcteres += splanss[i] + "*";

                        qpaths += lqpath.Items[i] + "*";
                        wronges++;
                }
                tbloldhw.Visible = true;
                Image1.ImageUrl = "";
            }
            lblresultnote.Visible = true;
            tbloldhw.Visible = true;
            tdclassbtn.Visible = true;
            tpyrv.Text = "ex";
            RadioButton1.Visible = false;
            RadioButton2.Visible = false;
            RadioButton3.Visible = false;
            RadioButton4.Visible = false;
            lblresultnote.Visible = true;
            if (DropDownList4.SelectedItem.Text == "Test your self")
            {
                Button6.Text = "Another exam";
                Button6.Visible = true;
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                try
                {
                   // Session["idstud"] = "3he24";
                    Label4.Text = Session["idstud"].ToString();
                    string[] spid = Split(Label4.Text);
                    string fid = spid[0] + spid[1] + spid[2];
                    if (int.Parse(spid[3] + spid[4]) <= 20)
                        fid += "A";
                    else if (int.Parse(spid[3] + spid[4]) <= 60)
                        fid += "B";
                    else if (int.Parse(spid[3] + spid[4]) <= 100)
                        fid += "C";
                    lblfid.Text = fid;
                    lblhmgroup.Text = fid[3].ToString();
                    //
                    Open_sql();
                    cmd = new SqlCommand("SELECT [Name] FROM [dbo].[ST_Data] where ID=@id", sqlconn);
                    cmd.Parameters.AddWithValue("@id", Label4.Text);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        Label3.Text = dr.GetValue(0).ToString();
                    }
                    Close_sql();
                    DataTable table = new DataTable();
                    table.Columns.Add("year");
                    table.Columns.Add("name");
                    table.Columns.Add("class");
                    table.Columns.Add("type");
                    Open_sql();
                    cmd = new SqlCommand("SELECT [name],[year],[department],[type] FROM [dbo].[graduated] where preveiw='1' order by [year],[type]", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        DataRow row = table.NewRow();
                        row["name"] = dr[0];
                        row["year"] = dr[1];
                        row["class"] = dr[2];
                        row["type"] = dr[3];
                        table.Rows.Add(row);
                    }
                    Close_sql();
                    GridView2.DataSource = table;
                    GridView2.DataBind();
                }
                catch
                {
                    Response.Redirect("Log_in.aspx");
                }
            }
        }
        private void btn_run(int num)
        {
            if (rec.Text == "c" && tpyrv.Text != "ex")
            {
                Image1.ImageUrl = lpath.Items[num - 1].ToString();
                lblQnum.Text = num.ToString();

                {
                    lblresultcorect.Text =  lshwcorrect.Items[num - 1].Value;
                    lblresultrwong.Text =  lshwwrong.Items[num - 1].Value;
                }
            }
            if (tpyrv.Text == "ex")
            {
                Image1.ImageUrl = lqpath.Items[num - 1].ToString();
                lblQnum.Text = num.ToString();

                {
                    lblresultcorect.Text = lshwcorrect.Items[num - 1].Value;
                    lblresultrwong.Text = lshwwrong.Items[num - 1].Value;
                }
            }
            if (rec.Text == "v")
            {
                Image1.ImageUrl = lpath.Items[num - 1].ToString();
                lblQnum.Text = num.ToString();

                {
                    lblresultcorect.Text = lshwcorrect.Items[num - 1].Value;
                    lblresultrwong.Text = lshwwrong.Items[num - 1].Value;
                }
            }
        }
        #endregion

        #region Profile
        protected void btn_profile_Click(object sender, EventArgs e)
        {
            tbtdhide();
            //---------------------- feeeeeees --------------------------
            ListBox liststfecheak = new ListBox();
            ListBox liststfeday = new ListBox();
            string startprog = "", stdateent = "";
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
            Open_sql();
            cmd = new SqlCommand("SELECT [Date] FROM [dbo].[ST_Data] WHERE ID=@st", sqlconn);
            cmd.Parameters.AddWithValue("@st", Label4.Text);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                stdateent = dr.GetValue(0).ToString();
            }
            Close_sql();
            if (DateTime.Compare(DateTime.Parse(DateTime.Parse(stdateent).ToShortDateString()), DateTime.Parse(startprog)) <= 0)
                stdateent = startprog;
            for (int i = Monthy(DateTime.Parse(stdateent).Month); i < Monthy(DateTime.Now.Month) + 1; i++)
            {
                Open_sql();
                cmd = new SqlCommand("SELECT [mony],[dayleft] FROM [dbo].[" + monthy(i) + "_Data] WHERE ID=@st", sqlconn);
                cmd.Parameters.AddWithValue("@st", Label4.Text);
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
                monthes = Monthy_vers(index[0]).ToString();
            for (int i = 1; i < ind; i++)
                monthes = monthes + " , " + Monthy_vers(index[i]);
            {
                /////////////////////
                /*if (liststfecheak.Items.Count > 1)
                {
                    string[] splid = Split(Label4.Text);
                    string gid = splid[0] + splid[1] + splid[2];
                    double feevalue = 0, allfees = 0;
                    double spicial_val = -1;
                    Open_sql();
                    cmd = new SqlCommand("SELECT [feevalue] FROM [dbo].[free_spcial_fee] where ID=@st and del='N'", sqlconn);
                    cmd.Parameters.AddWithValue("@st", Label4.Text);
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
                    row["month"] = monthes;
                    row["fees"] = allfees; 
                }*/
            }
            if (monthes != "")
                lblhmfees.Text = "لم يتم تسديد اشتراك شهر " + monthes;
            else
                lblhmfees.Text = "تم تسديد الاشتراك";
            //------------------------  progress  --------------------
            ListBox listdepartment = new ListBox();
            string[] splid = Split(Label4.Text);
            string gid = splid[0] + splid[1] + splid[2];
            Open_sql();
            cmd = new SqlCommand("SELECT distinct([department]) FROM [dbo].[" + gid + "_hw_Q_data]", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                listdepartment.Items.Add(dr.GetValue(0).ToString());
            }
            Close_sql();
            for (int i = 0; i < listdepartment.Items.Count; i++)
            {
                 double shw = 0, shwen = 0;
                (tdprofile.FindControl("lblsubj" + (i + 1)) as Label).Text = subjectname(listdepartment.Items[i].ToString());
                (tdprofile.FindControl("lblsubje" + (i + 1)) as Label).Text = subjectname(listdepartment.Items[i].ToString());
                Open_sql();
                cmd = new SqlCommand("select sum(result) , count (type)  from [st_HW_data] where ID=@st and [type]=@ty", sqlconn);
                cmd.Parameters.AddWithValue("@st", Label4.Text);
                cmd.Parameters.AddWithValue("@ty", listdepartment.Items[i].ToString());
                dr = cmd.ExecuteReader();
                while (dr.Read())
                    {
                        if (dr.GetValue(0).ToString() == "" || dr.GetValue(1).ToString() == "")
                            shw = 0;
                        else
                        shw =double.Parse (dr.GetValue(0).ToString());
                        shwen=double.Parse (dr.GetValue(1).ToString());
                    }
                Close_sql();         
                int sum = 0;
                Open_sql();
                cmd= new SqlCommand("select [num] from [group_hw_number] where classid=@st and type=@ty",sqlconn);
                cmd.Parameters.AddWithValue("@st", gid);
                cmd.Parameters.AddWithValue("@ty", listdepartment.Items[i].ToString());
                dr= cmd.ExecuteReader();
                while (dr.Read())
                {
                    if (dr.GetValue(0).ToString() == "")
                        sum = 1;
                    else
                    sum =int.Parse (dr.GetValue(0).ToString());
                }
                Close_sql();
                  double  allq = 1;
                   Open_sql();
                   cmd = new SqlCommand("select count (type) from [hw_data] where groupid=@st and type=@ty", sqlconn);
                   cmd.Parameters.AddWithValue("@st", lblfid.Text);
                   cmd.Parameters.AddWithValue("@ty", listdepartment.Items[i].ToString());
                   dr = cmd.ExecuteReader();
                   while (dr.Read())
                   {
                       if (dr.GetValue(0).ToString() == "0")
                           allq = 1;
                       else
                       allq = int.Parse(dr.GetValue(0).ToString());
                   }
                   Close_sql();
                   int allqe = 1;
                   Open_sql();
                   cmd = new SqlCommand("select count (Q_path) from ["+gid+"_hw_Q_data]where department=@ty", sqlconn);
                   cmd.Parameters.AddWithValue("@ty", listdepartment.Items[i].ToString());
                   dr = cmd.ExecuteReader();
                   while (dr.Read())
                   {
                       if (dr.GetValue(0).ToString() == "0")
                           allqe = 1;
                       else
                           allqe = int.Parse(dr.GetValue(0).ToString());
                   }
                   Close_sql();
            
            /*  catch { sum = 0; }
                }
                Close_sql();
                Open_sql();
                cmd = new SqlCommand("SELECT count([Q_path]) FROM [dbo].[2he_hw_Q_data] where [department]=@ty", sqlconn);
                cmd.Parameters.AddWithValue("@ty", listdepartment.Items[i].ToString());
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    allq = int.Parse(dr.GetValue(0).ToString());
                }
                Close_sql();*/
                   double per = Math.Round((allq*sum)/(allqe) ,2);
                if (per < 100)
                    (tdprofile.FindControl("lblsubjper" + (i + 1)) as Label).Text = Math.Round(per, 1).ToString() + " %";
                else
                    (tdprofile.FindControl("lblsubjper" + (i + 1)) as Label).Text = "99.8 %";
                double pera = Math.Round(((shw * sum / 10) / (sum * allq)) * 100, 2);
                if (pera < 100)
                    (tdprofile.FindControl("lblsubjeper" + (i + 1)) as Label).Text = Math.Round(pera, 1).ToString() + " %";
                else
                    (tdprofile.FindControl("lblsubjeper" + (i + 1)) as Label).Text = "99.8 %";
            }
            tdprofile.Visible = true;
        } 
        #endregion

        #region revision
        protected void btn_revision_Click(object sender, EventArgs e)
        {
            DropDownList3.Visible = false;
            DropDownList2.Visible = false;
            Label101.Text = "";
            string[] spid = Split(Label4.Text);
            string fid = spid[0] + spid[1] + spid[2];
            if (int.Parse(spid[3] + spid[4]) <= 20)
                fid += "A";
            else if (int.Parse(spid[3] + spid[4]) <= 60)
                fid += "B";
            else if (int.Parse(spid[3] + spid[4]) <= 100)
                fid += "C";
            lblfid.Text = fid;
            DropDownList1.Items.Clear();
            DropDownList1.Items.Add("Select type");
            Open_sql();
            cmd = new SqlCommand("select distinct ([type]) from [hw_data] where [groupid]='" + lblfid.Text + "'", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                DropDownList1.Items.Add(dr.GetValue(0).ToString());
            }
            Close_sql();
            tbtdhide();
            tdrevision.Visible = true;
            CheckBox1.Visible = false;
            rec.Text = "v";
            Label1.Text = "H.W. revision";
        }
        #endregion

        #region Recovery
        protected void btn_recovery_Click(object sender, EventArgs e)
        {
            DropDownList3.Visible = false;
            DropDownList2.Visible = false;
            tbloldhw.Visible = false;
            CheckBox2.Visible = false;
            CheckBoxList1.Visible = false;
            Label101.Text = "";
            string[] spid = Split(Label4.Text);
            string fid = spid[0] + spid[1] + spid[2];
            if (int.Parse(spid[3] + spid[4]) <= 20)
                fid += "A";
            else if (int.Parse(spid[3] + spid[4]) <= 60)
                fid += "B";
            else if (int.Parse(spid[3] + spid[4]) <= 100)
                fid += "C";
            lblfid.Text = fid;
            DropDownList1.Items.Clear();
            DropDownList1.Items.Add("Select type");
            Open_sql();
            cmd = new SqlCommand("select distinct [type] from [revison_hw_data] where [groupid]='" + lblfid.Text + "'", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                DropDownList1.Items.Add(dr.GetValue(0).ToString());
            }
            Close_sql();
           
            Close_sql();
            tbtdhide();
            CheckBox1.Visible = true;
            tdrevision.Visible = true;
            tdrecovery.Visible = true;
            rec.Text = "c";
           
        }
        protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
        {
            tdrecovery.Visible = true;
            tbloldhw.Visible = false;
            DropDownList2.Items.Clear();
            DropDownList3.Items.Clear();
            DropDownList2.Visible = false;
            DropDownList3.Visible = false;
            CheckBox2.Checked = false;
            CheckBox2.Visible = false;
            CheckBoxList1.Visible = false;
            CheckBoxList1.Items.Clear();
            if (rec.Text == "v")
            {

                lblsttype.Text = DropDownList1.SelectedItem.Text;
                if (DropDownList1.SelectedItem.Text == "Select type")
                {
                    Label101.Text = "You must select type!";
                }
                if (DropDownList1.SelectedItem.Text != "Select type")
                {
                    Open_sql();
                    cmd = new SqlCommand("select distinct ([units]) from [hw_data] where [groupid]='" + lblfid.Text + "' and [type]='"+DropDownList1.SelectedItem.Text+"'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        lunits.Items.Add(dr.GetValue(0).ToString());

                    }
                    Close_sql();
                    ListBox ltsn = new ListBox();
                    for (int i = 0; i < lunits.Items.Count; i++)
                    {
                        for (int j = 0; j < lunits.Items[i].Value.Split('*').Length; j++)
                        {
                            ltsn.Items.Add(lunits.Items[i].Value.Split('*')[j].ToString());
                        }
                    }
                        for (int l = 0; l < ltsn.Items.Count; l++)
                        {
                            ltsn.Items.Remove("");
                        }


                    string[] spid = Split(Label4.Text);
                    string fid = spid[0] + spid[1] + spid[2];
                    DropDownList2.Items.Clear();
                    DropDownList2.Visible = true;
                    DropDownList2.Items.Add("Select lesson");
                    for (int i = 0; i < ltsn.Items.Count; i++)
                    {
                        Open_sql();
                        cmd = new SqlCommand("select [L_name] from [lesson_name] where [classid]='" + fid + "'  and [unit]='" + ltsn.Items[i].Value + "' and [type]='" + DropDownList1.SelectedItem.Text + "'", sqlconn);
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            DropDownList2.Items.Add(dr.GetValue(0).ToString());
                        }
                        Close_sql();
                    }
                }
            }
            else if (rec.Text == "c" && CheckBox1.Checked== false)
            {
                lblsttype.Text = DropDownList1.SelectedItem.Text;
                if (DropDownList1.SelectedItem.Text == "Select type")
                {
                    Label101.Text = "You must select type!";
                }
                if (DropDownList1.SelectedItem.Text != "Select type")
                {
                    Open_sql();
                    cmd = new SqlCommand("select distinct [units] from [revison_hw_data] where [groupid]='" + lblfid.Text + "' and [type]='" + DropDownList1.SelectedItem.Text + "'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        lunits.Items.Add(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                    ListBox ltsn = new ListBox();
                    for (int i = 0; i < lunits.Items.Count; i++)
                    {
                        for (int j = 0; j < lunits.Items[i].Value.Split('*').Length; j++)
                        {
                            ltsn.Items.Add(lunits.Items[i].Value.Split('*')[j].ToString());
                        }
                    }
                    for (int l = 0; l < ltsn.Items.Count; l++)
                    {
                        ltsn.Items.Remove("");
                    }
                    string[] spid = Split(Label4.Text);
                    string fid = spid[0] + spid[1] + spid[2];
                    DropDownList2.Items.Clear();
                    DropDownList2.Visible = true;
                    DropDownList2.Items.Add("Select lesson");
                    for (int i = 0; i < ltsn.Items.Count; i++)
                    {
                        Open_sql();
                        cmd = new SqlCommand("select [L_name] from [lesson_name] where [classid]='" + fid + "'  and [unit]='" + ltsn.Items[i].Value + "' and [type]='" + DropDownList1.SelectedItem.Text + "'", sqlconn);
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            DropDownList2.Items.Add(dr.GetValue(0).ToString());
                        }
                        Close_sql();
                    }
                }
            }
            else if (rec.Text == "c" && CheckBox1.Checked == true)
            {
                if (DropDownList1.SelectedItem.Text == "Select exam type")
                {
                    Label101.Text = "you must select type";
                    DropDownList2.Visible = false;
                    CheckBox2.Visible = false;
                    CheckBoxList1.Visible = false;
                    Button1.Visible = false;
                }
                if (DropDownList1.SelectedItem.Text == "syllabus")
                {
                    DropDownList2.Visible = false;
                    Button1.Visible = true;
                    CheckBox2.Visible = false;
                }
                if (DropDownList1.SelectedItem.Text != "you must select type" && DropDownList1.SelectedItem.Text != "syllabus")
                {
                    Button1.Visible = true;
                    DropDownList2.Items.Clear();
                    DropDownList2.Items.Add("select unit");
                    DropDownList2.Items.Add("Unit one");
                    DropDownList2.Items.Add("Unit two");
                    DropDownList2.Items.Add("Unit three");
                    DropDownList2.Items.Add("Unit four");
                    DropDownList2.Visible = true;
                 
                }
            }
        }
        protected void DropDownList2_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList3.Items.Clear();
            DropDownList3.Visible = false;
            tbloldhw.Visible = false;
            CheckBox2.Checked = false;
            CheckBox2.Visible = false;
            CheckBoxList1.Visible = false;
            CheckBoxList1.Items.Clear();
            if (rec.Text == "v" && CheckBox1.Checked== false)
            {
                string[] spid = Split(Label4.Text);
                string fid = spid[0] + spid[1] + spid[2];
                ListBox er = new ListBox(), re = new ListBox(); string ew = "";
                DropDownList3.Items.Clear();
                DropDownList3.Visible = true;
                DropDownList3.Items.Add("Select H.W");
                Open_sql();
                cmd = new SqlCommand("select [unit] from [lesson_name] where [classid]='" + fid + "'  and [L_name]='" + DropDownList2.SelectedItem.Text + "' ", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lbluts.Text = dr.GetValue(0).ToString();
                }
                Close_sql();
                Open_sql();
                cmd = new SqlCommand("select distinct [hwnum],[month] from [hw_data] where [groupid]='" + lblfid.Text + "'and [type]='"+DropDownList1.SelectedItem.Text+"' and( [units]  like  N'" + lbluts.Text + "%' or [units] like N'%" + lbluts.Text + "'or [units] like N'%" + lbluts.Text + "%') ", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DropDownList3.Items.Add(dr.GetValue(0).ToString() + "_" + dr.GetValue(1).ToString());
                }
                Close_sql();
                tdrecovery.Visible = true;
            }
            if(rec.Text=="c" &&  CheckBox1.Checked == false)
            {
                string[] spid = Split(Label4.Text);
                string fid = spid[0] + spid[1] + spid[2];
                ListBox er = new ListBox(), re = new ListBox(); string ew = "";
                DropDownList3.Items.Clear();
                DropDownList3.Visible = true;
                DropDownList3.Items.Add("Select H.W");
                Open_sql();
                cmd = new SqlCommand("select [unit] from [lesson_name] where [classid]='" + fid + "'  and [L_name]='" + DropDownList2.SelectedItem.Text + "' ", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lbluts.Text = dr.GetValue(0).ToString();
                }
                Close_sql();
                Open_sql();
                cmd = new SqlCommand("select distinct [hwnum],[month] from [revison_hw_data] where [groupid]='" + lblfid.Text + "'and [type]='" + DropDownList1.SelectedItem.Text + "' and( [units]  like  N'" + lbluts.Text + "%' or [units] like N'%" + lbluts.Text + "'or [units] like N'%" + lbluts.Text + "%') ", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DropDownList3.Items.Add(dr.GetValue(0).ToString() + "_" + dr.GetValue(1).ToString());
                }
                Close_sql();
                tdrecovery.Visible = false;
            }
            if (rec.Text == "c" && CheckBox1.Checked == true)
            {
                CheckBox2.Visible = true;
                Button1.Visible = true;
                if (DropDownList2.SelectedItem.Text == "select unit")
                    CheckBox2.Visible = false;
                tdrecovery.Visible = false;
            }
        }
        protected void DropDownList3_SelectedIndexChanged(object sender, EventArgs e)
        {    
            
            
            if (CheckBox1.Checked==false)
            {
                if (DropDownList2.SelectedItem.Text == "Select lesson")
                {
                    Label101.Text = "You must Select lesson";
                    CheckBox2.Checked = false;
                    CheckBox2.Visible = false;
                }
                else
                    load_hw_imge_to_btns();
                tdrecovery.Visible = false;
            }
           
        }
        protected void CheckBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox1.Checked == false)
            {
                Button1.Visible = false;
                DropDownList3.Visible = false;
                DropDownList2.Visible = false;
                DropDownList4.Visible = false;
                DropDownList1.Visible = true;
                tbloldhw.Visible = false;
                DropDownList1.Items.Clear();
                DropDownList1.Items.Add("Select type");
                tpyrv.Text = "";
                Open_sql();
                cmd = new SqlCommand("select distinct [type] from [revison_hw_data] where [groupid]='" + lblfid.Text + "'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DropDownList1.Items.Add(dr.GetValue(0).ToString());
                }
                Close_sql();
                Label1.Text = "H.W. recovery";
            }
            else if (CheckBox1.Checked == true)
            {
                DropDownList4.Visible = true;
                DropDownList3.Visible = false;
                DropDownList2.Visible = false;
                DropDownList1.Visible = false;
                tbloldhw.Visible = false;
                tdrecovery.Visible = true;
                tpyrv.Text = "ex";
                Label1.Text = "Test your self";
            }
          
        }
        protected void DropDownList4_SelectedIndexChanged(object sender, EventArgs e)
        {
            Label101.Text = "";
            Label1.Text = "";
            DropDownList1.Items.Clear();
            DropDownList2.Items.Clear();
            DropDownList3.Items.Clear();
            DropDownList1.Visible = false;
            DropDownList2.Visible = false;
            DropDownList3.Visible = false;
            CheckBox2.Checked = false;
            CheckBox2.Visible = false;
            CheckBoxList1.Visible = false;
            tbloldhw.Visible = false;
            CheckBoxList1.Items.Clear();
            if (DropDownList4.SelectedItem.Text == "Test your self")
            {
                DropDownList1.Items.Clear();
                DropDownList1.Items.Add("Select exam type");
                DropDownList1.Items.Add("syllabus");
                Open_sql();
                cmd = new SqlCommand("select distinct [type] from [hw_data] where [groupid]='" + lblfid.Text + "'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DropDownList1.Items.Add(dr.GetValue(0).ToString());
                }
                Close_sql();
                DropDownList1.Visible = true;
                tdrecovery.Visible = true;
                tbloldhw.Visible = false;
                DropDownList4.Enabled = false;
            }
            if (DropDownList4.SelectedItem.Text == "Monthly exam")
            {
                string day = dateday();
                string mon = datemon();
                string yea = dateyear();
                string date = day + "/" + mon + "/" + yea;
                Open_sql();
                cmd = new SqlCommand("select [date] ,[Timein_out],[department],[month] from [New_Exams_Data] where [ID]='"+Label4.Text+"' and [Etype]='Monthly exam'and [date]='"+date+"'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lbldte.Text=dr.GetValue(0).ToString();
                    lbltme.Text= dr.GetValue(1).ToString();
                    lbltyp.Text=dr.GetValue(2).ToString();
                    lblmon.Text = dr.GetValue(3).ToString();   
                }
                Close_sql();
                if (lbldte.Text != "N")
                {
                    string[] tmn = lbltme.Text.Split('/');
                    string inn = tmn[0];
                    string ouut = tmn[1];
                    if (DateTime.Compare(DateTime.Parse(DateTime.Now.ToShortTimeString()), DateTime.Parse(inn, new CultureInfo("en-GB"))) > 0 && DateTime.Compare(DateTime.Parse(DateTime.Now.ToShortTimeString()), DateTime.Parse(ouut, new CultureInfo("en-GB"))) < 0)
                    {
                        load_class_imge_to_btns();
                        DropDownList4.Enabled = false;
                    }
                    else if (DateTime.Compare(DateTime.Parse(DateTime.Now.ToShortTimeString()), DateTime.Parse(inn, new CultureInfo("en-GB"))) < 0)
                    {
                        string[] aswe = Convert.ToString(DateTime.Parse(inn, new CultureInfo("en-GB")).Subtract(DateTime.Now)).ToString().Split(':');
                        Label101.Text = "Exam begin after :  " + aswe[0] + ":" + aswe[1];
                    }
                    else if (DateTime.Compare(DateTime.Parse(DateTime.Now.ToShortTimeString()), DateTime.Parse(ouut, new CultureInfo("en-GB"))) > 0)
                    {
                        Label101.Text = "Now you can recover your answers";
                       Finsh();
                        
                    }
                }

                else
                {
                    Label101.Text = "No 'Monthly exam' for you today";
                }
            }
            if (DropDownList4.SelectedItem.Text == "Periodic exam")
                {
                    string day = dateday();
                    string mon = datemon();
                    string yea = dateyear();
                    string date = day + "/" + mon + "/" + yea;
                    Open_sql();
                    cmd = new SqlCommand("select [date] ,[Timein_out],[department],[month] from [New_Exams_Data] where [ID]='" + Label4.Text + "' and [Etype]='Periodic exam'and [date]='" + date + "'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        lbldte.Text = dr.GetValue(0).ToString();
                        lbltme.Text = dr.GetValue(1).ToString();
                        lbltyp.Text = dr.GetValue(2).ToString();
                        lblmon.Text = dr.GetValue(3).ToString();
                    }
                    Close_sql();
                    if (lbldte.Text != "N")
                    {
                        string[] tmn = lbltme.Text.Split('/');
                        string inn = tmn[0];
                        string ouut = tmn[1];
                        if (DateTime.Compare(DateTime.Parse(DateTime.Now.ToShortTimeString()), DateTime.Parse(inn, new CultureInfo("en-GB"))) > 0 && DateTime.Compare(DateTime.Parse(DateTime.Now.ToShortTimeString()), DateTime.Parse(ouut, new CultureInfo("en-GB"))) < 0)
                        {
                            Response.Redirect("periodic_exam.Aspx");
                        }
                        else if (DateTime.Compare(DateTime.Parse(DateTime.Now.ToShortTimeString()), DateTime.Parse(inn, new CultureInfo("en-GB"))) < 0)
                        {
                            string[] aswe = Convert.ToString(DateTime.Parse(inn, new CultureInfo("en-GB")).Subtract(DateTime.Now)).ToString().Split(':');
                            Label101.Text = "Exam begin after :  " + aswe[0] + ":" + aswe[1];
                        }
                        else if (DateTime.Compare(DateTime.Parse(DateTime.Now.ToShortTimeString()), DateTime.Parse(ouut, new CultureInfo("en-GB"))) > 0)
                        {
                            Label101.Text = "Your time is terminated !! hope you do not need more time.. ";
                            

                        }
                    }

                    else
                    {
                        Label101.Text = "No 'Monthly exam' for you today";
                    }
                }
        }
        protected void CheckBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox2.Checked == false)
            {
                CheckBoxList1.Visible = false;
                DropDownList2.Items.Clear();
                DropDownList2.Items.Add("select unit");
                DropDownList2.Items.Add("Unit one");
                DropDownList2.Items.Add("Unit two");
                DropDownList2.Items.Add("Unit three");
                DropDownList2.Items.Add("Unit four");
                DropDownList2.Visible = true;
            }
            if (CheckBox2.Checked == true)
            {   
                ListBox ds = new ListBox();
                CheckBoxList1.Items.Clear();
                string[] spid = Split(Label4.Text);
                string fid = spid[0] + spid[1] + spid[2];
                if (DropDownList2.SelectedItem.Text == "Unit one")
                {
                    Open_sql();
                    cmd = new SqlCommand("select  distinct [Q_unit] from [" + fid + "_examination_Q_data] where [department]= '" + DropDownList1.SelectedItem.Text + "'and [Q_unit] like N'1.%'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        CheckBoxList1.Items.Add(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                }
               else if (DropDownList2.SelectedItem.Text == "Unit two")
                {
                    Open_sql();
                    cmd = new SqlCommand("select  distinct [Q_unit] from [" + fid + "_examination_Q_data] where [department]= '" + DropDownList1.SelectedItem.Text + "'and [Q_unit] like N'2.%'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        CheckBoxList1.Items.Add(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                }
                else if (DropDownList2.SelectedItem.Text == "Unit three")
                {
                    Open_sql();
                    cmd = new SqlCommand("select  distinct [Q_unit] from [" + fid + "_examination_Q_data] where [department]= '" + DropDownList1.SelectedItem.Text + "'and [Q_unit] like N'3.%'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        CheckBoxList1.Items.Add(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                }
                else if (DropDownList2.SelectedItem.Text == "Unit four")
                {
                    Open_sql();
                    cmd = new SqlCommand("select  distinct [Q_unit] from [" + fid + "_examination_Q_data] where [department]= '" + DropDownList1.SelectedItem.Text + "'and [Q_unit] like N'4.%'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        CheckBoxList1.Items.Add(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                }
                Label101.Text="";
                if (CheckBoxList1.Items.Count == 0)
                    Label101.Text = "No lessons";
                if (CheckBoxList1.Items.Count != 0)
                CheckBoxList1.Visible = true;
            }
        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            lpath.Items.Clear();
            Label101.Text = "";
            string pathss = ""; int num = 0;
            string[] spid = Split(Label4.Text);
            string fid = spid[0] + spid[1] + spid[2];
        n:
            string cas = "";
            Open_sql();
            cmd = new SqlCommand("select [finshed] from [New_Exams_Data] where [ID]='" + Label4.Text + "' and [Etype]='Test your self'", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                cas = dr.GetValue(0).ToString();
            }
            Close_sql();
            if (cas == "True")
            {
                Label101.Text = "Recover your last exam ";
                Open_sql();
                cmd = new SqlCommand("select [paths],[NQ] from [New_Exams_Data] where [ID]='" + Label4.Text + "'and [Etype]='Test your self'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    pathss = dr.GetValue(0).ToString();
                    num = Convert.ToInt32(dr.GetValue(1).ToString());
                }
                Close_sql();
                string[] pthew = pathss.Split('*');
                for (int i = 0; i < num; i++)
                {
                    lqpath.Items.Add(pthew[i]);
                }
                Finsh();
                Button1.Visible = false;
            }
            if (cas == "False")
            {
                Label101.Text = "Exam does not finished yet ";
                Open_sql();
                cmd = new SqlCommand("select [paths],[NQ] from [New_Exams_Data] where [ID]='" + Label4.Text + "'and [Etype]='Test your self'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    pathss = dr.GetValue(0).ToString();
                    num = Convert.ToInt32(dr.GetValue(1).ToString());
                }
                Close_sql();
                string[] pthew = pathss.Split('*');
                for (int i = 0; i < num; i++)
                {
                    lqpath.Items.Add(pthew[i]);
                }
                Button6.Visible = false;
                Button1.Visible = false;
                load_class_imge_to_btns();

            }
            if (cas == "")
            {
                Button12.Text = "Edit exam";
                Button12.Visible = true;
                Button1.Visible = false;
            }
         
          
    }
        protected void RadioButton1_CheckedChanged(object sender, EventArgs e)
        {
            Button3.Visible = true;
           
        }
        protected void RadioButton2_CheckedChanged(object sender, EventArgs e)
        {
            Button3.Visible = true;
        }
        protected void RadioButton3_CheckedChanged(object sender, EventArgs e)
        {
            Button3.Visible = true;
        }
        protected void RadioButton4_CheckedChanged(object sender, EventArgs e)
        {
            Button3.Visible = true;
        }
       protected void Button12_Click(object sender, EventArgs e)
       {
  Label101.Text="";
            string pathss = ""; int num=0;
            string[] spid = Split(Label4.Text);
            string fid = spid[0] + spid[1] + spid[2];
            lqpath.Items.Clear();
            n:
            string cas= "";


                if (DropDownList1.SelectedItem.Text == "syllabus")
                {
                    ListBox ew = new ListBox();
                    Open_sql();
                    cmd = new SqlCommand("select  distinct [lesson] from [" + fid + "_examination_Q_data] where [exam]= 'AL' order by [Q_unit] asc", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        ew.Items.Add(dr.GetValue(0).ToString());
                    }
                    Close_sql();

                    for (int i = 0; i < ew.Items.Count; i++)
                    {
                        cmd = new SqlCommand("select top 2 (Q_path) from [" + fid + "_examination_Q_data] where [exam]= 'AL' and [Q_unit] = '" + ew.Items[i].Text + "' and [Q_path] not like N'%F%'order by NEWID()", sqlconn);
                        Open_sql();
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            lqpath.Items.Add(dr.GetValue(0).ToString());
                        }
                        Close_sql();
                    }
                }

                else if (DropDownList1.SelectedIndex.ToString() != "syllabus" && DropDownList2.SelectedItem.Text == "select unit")
                {
                    ListBox ew = new ListBox();
                    Open_sql();
                    cmd = new SqlCommand("select  distinct [Q_unit] from [" + fid + "_examination_Q_data] where [department]= '" + DropDownList1.SelectedItem.Text + "'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        ew.Items.Add(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                    for (int i = 0; i < ew.Items.Count; i++)
                    {
                        cmd = new SqlCommand("select top 4 (Q_path) from [" + fid + "_examination_Q_data] where [department]= '" + DropDownList1.SelectedItem.Text + "'and [Q_unit] like '" + ew.Items[i].Text + "'  and [Q_path] not like N'%F%'order by NEWID()", sqlconn);
                        Open_sql();
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            lqpath.Items.Add(dr.GetValue(0).ToString());
                        }
                        Close_sql();
                    }
                }

                else if (DropDownList1.SelectedIndex.ToString() != "syllabus" && DropDownList2.SelectedItem.Text != "select unit" && CheckBox2.Checked == false)
                {
                    ListBox ew = new ListBox();
                    Open_sql();
                    cmd = new SqlCommand("select  distinct [Q_unit] from [" + fid + "_examination_Q_data] where [department]= '" + DropDownList1.SelectedItem.Text + "'and [Q_unit] like N'" + DropDownList2.SelectedIndex.ToString() + "%'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        ew.Items.Add(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                    for (int i = 0; i < ew.Items.Count; i++)
                    {
                        cmd = new SqlCommand("select top 5 (Q_path) from [" + fid + "_examination_Q_data] where [department]= '" + DropDownList1.SelectedItem.Text + "'and [Q_unit] = '" + ew.Items[i].Text + "' and [Q_path] not like N'%F%'order by NEWID() ", sqlconn);
                        Open_sql();
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            lqpath.Items.Add(dr.GetValue(0).ToString());
                        }
                        Close_sql();
                    }
                }
                else if (DropDownList1.SelectedIndex.ToString() != "syllabus" && DropDownList2.SelectedItem.Text != "select unit" && CheckBox2.Checked == true)
                {
                    ListBox ew = new ListBox();
                    for (int i = 0; i < CheckBoxList1.Items.Count; i++)
                    {
                        ew.Items.Add(CheckBoxList1.SelectedItem.Text);
                    }
                    for (int i = 0; i < CheckBoxList1.Items.Count; i++)
                    {
                        if (CheckBoxList1.Items[i].Selected)
                        {
                            cmd = new SqlCommand("select top 6  (Q_path) from [" + fid + "_examination_Q_data] where [department]= '" + DropDownList1.SelectedItem.Text + "'and [Q_unit] ='" + CheckBoxList1.Items[i].Text + "' and [Q_path] not like N'%F%'order by NEWID() ", sqlconn);
                            Open_sql();
                            dr = cmd.ExecuteReader();
                            while (dr.Read())
                            {
                                lqpath.Items.Add(dr.GetValue(0).ToString());
                            }
                            Close_sql();
                        }
                    }
                }
                    string answers = "";
                    for (int i = 0; i < lqpath.Items.Count; i++)
                    {
                        string ans = Split(lqpath.Items[i].ToString())[lqpath.Items[i].ToString().Length - 6];
                        pathss += (lqpath.Items[i].ToString()) + "*";
                        if (ans.ToUpper() == "F")
                        {
                            answers += ans.ToUpper();
                            answers += Split(lqpath.Items[i].ToString())[lqpath.Items[i].ToString().Length - 7];
                            for (int j = 0; j < int.Parse(Split(lqpath.Items[i].ToString())[lqpath.Items[i].ToString().Length - 7]); j++)
                            {
                                answers += Split(lqpath.Items[i].ToString())[lqpath.Items[i].ToString().Length - 8 - j];
                            }
                        }
                        else
                        {
                            answers += ans.ToUpper();
                        }
                    }
                    Open_sql();
                    cmd = new SqlCommand("INSERT INTO [dbo].[New_Exams_Data] ([ID] ,[month],[Etype],[department],[Timein_out],[Date],[result],[Last_index],[NQ],[qanswer],[ST_answers],[answers],[paths],[finshed]) VALUES ('" + Label4.Text + "','1','Test your self','AL','','','0','1','" + lqpath.Items.Count + "','','','" + answers + "','" + pathss + "','0')", sqlconn);
                    cmd.ExecuteNonQuery();
                    Close_sql();

                tpyrv.Text = "ex";
                Button1.Text = "Go to Exam";
                Button1.Visible = true;
                Button12.Visible = false;

           
       }
       protected void Button3_Click(object sender, EventArgs e)
       {
           string mot = datemon();
           lbluts.Text = "";
           string lastnum = "", answ = "", inouutt = ""; int nb = 0, nq = 0; string newans = "", answe = "";
           Open_sql();
           cmd = new SqlCommand("SELECT [Last_index],[ST_answers],[NQ], [Timein_out]  FROM [dbo].[New_Exams_Data] where [id]=@st and [Etype]='" + DropDownList4.SelectedItem.Text + "'", sqlconn);
           cmd.Parameters.AddWithValue("@st", Label4.Text);

           dr = cmd.ExecuteReader();
           while (dr.Read())
           {
               lastnum = dr.GetValue(0).ToString();
               answe = dr.GetValue(1).ToString();
               nq = Convert.ToInt32(dr.GetValue(2).ToString());
               inouutt = dr.GetValue(3).ToString();
           }
           Close_sql();
          
           if (tpyrv.Text != "ex")
           {
               if (form1.FindControl("btnQ" + lblQnum.Text).Visible == true && (form1.FindControl("btnQ" + lblQnum.Text) as Button).BackColor == red)
               {
                   Open_sql();
                   cmd = new SqlCommand("INSERT INTO [dbo].[st_hw_data_rev] ([ID],[month],[hwnum],[be_stady],[Qnum],[type]) VALUES (@st,@mn,@inc,@cr,@qn,@ty)", sqlconn);
                   cmd.Parameters.AddWithValue("@st", Label4.Text);
                   cmd.Parameters.AddWithValue("@inc", lbloldhwnum.Text);
                   cmd.Parameters.AddWithValue("@cr", lpath.Items[int.Parse(lblQnum.Text) - 1]);
                   cmd.Parameters.AddWithValue("@qn", lblQnum.Text);
                   cmd.Parameters.AddWithValue("@mn", lbloldhwmonth.Text);
                   cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                   try
                   {
                       cmd.ExecuteNonQuery();
                   }
                   catch { }
                   Close_sql();
               }
               string outhw = "y";
               for (int i = 1; i <= 100; i++)
               {
                   if (form1.FindControl("btnQ" + i).Visible == true && (form1.FindControl("btnQ" + i) as Button).BackColor == red)
                   {
                       outhw = "N";
                       break;
                   }
               }
               if (outhw != "N")
               {
                   Button6.Visible = true;
               }
           }
           else if (tpyrv.Text == "ex")
           {  

               

              
               if (DropDownList4.SelectedItem.Text != "Test your self")
               {
                   Button3.Visible = false;
                   string[] qwe = inouutt.Split('/'); string po = ""; string op = ""; double oop = 0;
                   lblout.Text = qwe[1];
                   op = Convert.ToString(DateTime.Parse(lblout.Text, new CultureInfo("en-GB")).Subtract(DateTime.Now).Hours).ToString();
                   po = Convert.ToString(DateTime.Parse(lblout.Text, new CultureInfo("en-GB")).Subtract(DateTime.Now).Minutes).ToString();
                   Label2.Text = op + ":" + po;
                   oop = double.Parse(op) * 60 + double.Parse(po);
                   if (oop > 0)
                   {
                       nb = Convert.ToInt32(lastnum) + 1;
                       string newlastnum = Convert.ToString(nb);
                       if (RadioButton1.Checked)
                           newans= "A";
                       else if (RadioButton2.Checked)
                           newans = "B";
                       else if (RadioButton3.Checked)
                           newans = "C";
                       else if (RadioButton4.Checked)
                           newans = "D";
                       answ = answe + newans;
                       Open_sql();
                       cmd = new SqlCommand("update [New_Exams_Data] set [Last_index]='" + newlastnum + "' , [ST_answers]='" + answ + "' where [ID]='" + Label4.Text + "' and [Etype]= '" + DropDownList4.SelectedItem.Text + "'", sqlconn);
                       cmd.ExecuteNonQuery();
                       Close_sql();
                       if (nq >= Convert.ToInt32(newlastnum))
                       {
                           Image1.ImageUrl = lqpath.Items[int.Parse(newlastnum) - 1].ToString();
                           lblQnum.Text = newlastnum;
                           RadioButton1.Checked = false;
                           RadioButton2.Checked = false;
                           RadioButton3.Checked = false;
                           RadioButton4.Checked = false;
                           Button3.Visible = false;
                       }
                       if (nq < (nb))
                       {
                           Open_sql();
                           cmd = new SqlCommand("update [New_Exams_Data] set [finshed]='F'  where [ID]='" + Label4.Text + "' and [Etype]= '" + DropDownList4.SelectedItem.Text + "'", sqlconn);
                           cmd.ExecuteNonQuery();
                           Close_sql();
                           Finsh();
                       }
                   }
               }
               else if (DropDownList4.SelectedItem.Text == "Test your self")
               {
                   Button3.Visible = false;
                      nb = Convert.ToInt32(lastnum) + 1;
                       string newlastnum = Convert.ToString(nb);
                       if (RadioButton1.Checked)
                           answe += "A";
                       else if (RadioButton2.Checked)
                           answe += "B";
                       else if (RadioButton3.Checked)
                           answe += "C";
                       else if (RadioButton4.Checked)
                           answe += "D";
                       Open_sql();
                       cmd = new SqlCommand("update [New_Exams_Data] set [Last_index]='" + newlastnum + "' , [ST_answers]='" + answe + "' where [ID]='" + Label4.Text + "' and [Etype]= '" + DropDownList4.SelectedItem.Text + "'", sqlconn);
                       cmd.ExecuteNonQuery();
                       Close_sql();
                       if (nq >= Convert.ToInt32(newlastnum))
                       {
                           Image1.ImageUrl = lqpath.Items[int.Parse(newlastnum) - 1].ToString();
                           lblQnum.Text = newlastnum;
                           RadioButton1.Checked = false;
                           RadioButton2.Checked = false;
                           RadioButton3.Checked = false;
                           RadioButton4.Checked = false;
                           Button3.Visible = false;
                       }
                       if (nq < (nb))
                       {
                           Open_sql();
                           cmd = new SqlCommand("update [New_Exams_Data] set [finshed]='1'  where [ID]='" + Label4.Text + "' and [Etype]= '" + DropDownList4.SelectedItem.Text + "'", sqlconn);
                           cmd.ExecuteNonQuery();
                           Close_sql();
                           Finsh();
                       }

               }
               else
               {
                   Finsh();
               }
           }
       }
       protected void Button6_Click(object sender, EventArgs e)
       {
           if (tpyrv.Text != "ex")
           {
               string[] spid = Split(Label4.Text);
               string fid = spid[0] + spid[1] + spid[2];
               if (int.Parse(spid[3] + spid[4]) <= 20)
                   fid += "A";
               else if (int.Parse(spid[3] + spid[4]) <= 60)
                   fid += "B";
               else if (int.Parse(spid[3] + spid[4]) <= 100)
                   fid += "C";
               ///////////// get sammary
               ListBox lsam = new ListBox();
               double max = 0, min = 100;
               for (int i = 0; i < lblunits.Text.Split('*').Length; i++)
               {
                   if (double.Parse(lblunits.Text.Split('*')[i].ToString()) > max)
                       max = double.Parse(lblunits.Text.Split('*')[i].ToString());
                   if (double.Parse(lblunits.Text.Split('*')[i].ToString()) < min)
                       min = double.Parse(lblunits.Text.Split('*')[i].ToString());
               }
               Open_sql();
               cmd = new SqlCommand("SELECT [Q_path] FROM [dbo].[" + spid[0] + spid[1] + spid[2] + "_sammary_Q_data] where [department]=@ty and [Q_unit]<=@mx and [Q_unit]>=@mn order by [indx]", sqlconn);
               cmd.Parameters.AddWithValue("@mx", max);
               cmd.Parameters.AddWithValue("@mn", min);
               cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
               dr = cmd.ExecuteReader();
               while (dr.Read())
               {
                   lsam.Items.Add(dr.GetValue(0).ToString());
               }
               Close_sql();
               for (int i = 0; i < lsam.Items.Count; i++)
               {
                   (form1.FindControl("imgs" + (i + 1)) as System.Web.UI.WebControls.Image).ImageUrl = lsam.Items[i].ToString();
                   form1.FindControl("imgs" + (i + 1)).Visible = true;
               }
               ////////////// get examples
               string[] fil = File.ReadAllLines(@"D:\horizon web publish\PDF\Examples\txt\" + spid[0] + spid[1] + "\\" + fid + "\\" + "examples_txt_" + fid + "_" + lblclassentr.Text + "_" + lblclassmonentr.Text + ".txt");
               for (int i = 0; i < fil.Length; i++)
               {
                   (form1.FindControl("imgex" + (i + 1)) as System.Web.UI.WebControls.Image).ImageUrl = fil[i].ToString();
                   form1.FindControl("ex" + (i + 1)).Visible = true;
               }
               tbloldhw.Visible = false;
               tbsammary.Visible = true;
           }
           else if (tpyrv.Text == "ex")
           {
               Open_sql();
               cmd = new SqlCommand("delete [dbo].[New_Exams_Data]  WHERE [id]='" + Label4.Text + "' and [Etype]='Test your self'", sqlconn);
               cmd.ExecuteNonQuery();
               Close_sql();
               CheckBox1.Checked = true;
               DropDownList4.Visible = true;
               DropDownList3.Visible = false;
               DropDownList2.Visible = false;
               DropDownList1.Visible = false;
               tbloldhw.Visible = false;
               CheckBox2.Visible = false;
               CheckBoxList1.Visible = false;
               tpyrv.Text = "ex";
               DropDownList4.SelectedIndex = 0;
               tdrecovery.Visible = true;
               DropDownList4.Enabled = true;
           }
       }
        #endregion

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int classnum = 0;
            string[] spid = Split(Label4.Text);
            string fid = spid[0] + spid[1] + spid[2];
            if (int.Parse(spid[3] + spid[4]) <= 20)
                fid += "A";
            else if (int.Parse(spid[3] + spid[4]) <= 60)
                fid += "B";
            else if (int.Parse(spid[3] + spid[4]) <= 100)
                fid += "C";
            if (e.CommandName == "btnenter")
            {
                classnum = int.Parse(e.CommandArgument.ToString());
                lblclassentr.Text = classnum.ToString();
                string units = "";
                Open_sql();
                cmd = new SqlCommand("SELECT [units],[type] FROM [dbo].[hw_data] where [groupid]=@st and [month]=@nm and [hwnum]=@nb", sqlconn);
                cmd.Parameters.AddWithValue("@nm", lblclassmonentr.Text);
                cmd.Parameters.AddWithValue("@nb", classnum);
                cmd.Parameters.AddWithValue("@st", fid);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    units = dr.GetValue(0).ToString();
                    lblsttype.Text = dr.GetValue(1).ToString();
                }
                Close_sql();
                if (units.Length > 0)
                    units = units.Remove(units.Length - 1);
                lblunits.Text = units;
                string correctdata = "", wrongdata = "", pathdata = "N";
                double result = 0;
                int mont = int.Parse(DropDownList1.SelectedItem.ToString()), cmont = mont, dmont = mont - 1, inc = classnum;
                string cheak = "Y";
                while (mont == cmont || mont == dmont)
                {
                    Open_sql();
                    cmd = new SqlCommand("SELECT [result] FROM [dbo].[st_HW_data] where [ID]=@st and [month]=@mn and [hwnum]=@hn and [type]=@ty", sqlconn);
                    cmd.Parameters.AddWithValue("@st", Label4.Text);
                    cmd.Parameters.AddWithValue("@mn", mont);
                    cmd.Parameters.AddWithValue("@hn", inc);
                    cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        cheak = dr.GetValue(0).ToString();
                    }
                    Close_sql();
                    if (cheak == "Y")
                    {
                        inc--;
                        if (inc == 0)
                        {
                            mont--;
                            inc = 15;
                        }
                    }
                    else
                        break;
                }
                lbloldhwmonth.Text = mont.ToString();
                lbloldhwnum.Text = inc.ToString();
                if (inc == 15 && mont == dmont - 1)
                {
                    tbloldhw.Visible = false;
                    ///////////// get sammary
                    ListBox lsam = new ListBox();
                    double max = 0, min = 100;
                    for (int i = 0; i < lblunits.Text.Split('*').Length; i++)
                    {
                        if (double.Parse(lblunits.Text.Split('*')[i].ToString()) > max)
                            max = double.Parse(lblunits.Text.Split('*')[i].ToString());
                        if (double.Parse(lblunits.Text.Split('*')[i].ToString()) < min)
                            min = double.Parse(lblunits.Text.Split('*')[i].ToString());
                    }
                    Open_sql();
                    cmd = new SqlCommand("SELECT [Q_path] FROM [dbo].[" + spid[0] + spid[1] + spid[2] + "_sammary_Q_data] where [department]=@ty and [Q_unit]<=@mx and [Q_unit]>=@mn order by [indx]", sqlconn);
                    cmd.Parameters.AddWithValue("@mx", max);
                    cmd.Parameters.AddWithValue("@mn", min);
                    cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        lsam.Items.Add(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                    for (int i = 0; i < lsam.Items.Count; i++)
                    {
                        (form1.FindControl("imgs" + (i + 1)) as System.Web.UI.WebControls.Image).ImageUrl = lsam.Items[i].ToString();
                        form1.FindControl("imgs" + (i + 1)).Visible = true;
                    }
                    ////////////// get examples
                    string[] fil = File.ReadAllLines(@"D:\horizon web publish\PDF\Examples\txt\" + spid[0] + spid[1] + "\\" + fid + "\\" + "examples_txt_" + fid + "_" + lblclassentr.Text + "_" + lblclassmonentr.Text + ".txt");
                    for (int i = 0; i < fil.Length; i++)
                    {
                        (form1.FindControl("imgex" + (i + 1)) as System.Web.UI.WebControls.Image).ImageUrl = fil[i].ToString();
                        form1.FindControl("ex" + (i + 1)).Visible = true;
                    }
                }
                else
                {
                    Open_sql();
                    cmd = new SqlCommand("SELECT [result],[correct],[wrong],[wrong_path],[wrongresult] FROM [dbo].[st_HW_data] where ID=@st and hwnum=@inc and month=@mn and type=@ty", sqlconn);
                    cmd.Parameters.AddWithValue("@st", Label4.Text);
                    cmd.Parameters.AddWithValue("@inc", lbloldhwnum.Text);
                    cmd.Parameters.AddWithValue("@mn", lbloldhwmonth.Text);
                    cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        result = Math.Round((double.Parse(dr.GetValue(0).ToString()) / (double.Parse(dr.GetValue(0).ToString()) + double.Parse(dr.GetValue(4).ToString()))), 2);
                        correctdata = dr.GetValue(1).ToString();
                        wrongdata = dr.GetValue(2).ToString();
                        pathdata = dr.GetValue(3).ToString();
                    }
                    Close_sql();
                    lblresultnote.Text = "Your result : " + result.ToString();
                    if (correctdata.Length > 0)
                        correctdata = correctdata.Remove(correctdata.Length - 1);
                    if (wrongdata.Length > 0)
                        wrongdata = wrongdata.Remove(wrongdata.Length - 1);
                    if (pathdata.Length > 0)
                        pathdata = pathdata.Remove(pathdata.Length - 1);
                    else
                    {
                        string[] correct = correctdata.Split('*');
                        string[] wrong = wrongdata.Split('*');
                        string[] path = pathdata.Split('*');
                        for (int i = 0; i < wrong.Length - 1; i++)
                        {
                            if (wrong[i].Length > 1)
                            {
                                string[] qsp = wrong[i].Split('-');
                                form1.FindControl("btnQ" + qsp[0]).Visible = true;
                                lcrorect.Items.Add(correct[i]);
                                lwrong.Items.Add(qsp[1]);
                                lpath.Items.Add(path[i]);
                            }
                        }
                        tbloldhw.Visible = true;
                    }
                }
                lbllessonnames.Text = GridView1.Rows[classnum - 1].Cells[1].Text;
            }
            else if (e.CommandName == "dhw")
            {
                classnum = int.Parse(e.CommandArgument.ToString());
                if (!Directory.Exists(Server.MapPath("~\\PDF\\HW\\" + spid[0] + spid[1] + "\\" + fid + "\\")))
                    Directory.CreateDirectory(Server.MapPath("~\\PDF\\HW\\" + spid[0] + spid[1] + "\\" + fid + "\\"));
                string pin = spid[0] + spid[1] + "\\" + fid + "\\";
                string pout = fid + "_" + classnum + "_" + lblclassmonentr.Text + ".pdf";
                Response.Clear();
                Response.ContentType = "application/octect-stream";
                Response.AppendHeader("content-disposition", "attachment;filename=HW_" + pout);
                Response.TransmitFile(Server.MapPath("~\\PDF\\HW\\" + pin) + "HW_" + pout);
                Response.End();
            }
            else if (e.CommandName == "dsam")
            {
                classnum = int.Parse(e.CommandArgument.ToString());
                if (!Directory.Exists(Server.MapPath("~\\PDF\\Sammary\\" + spid[0] + spid[1] + "\\" + fid + "\\")))
                    Directory.CreateDirectory(Server.MapPath("~\\PDF\\Sammary\\" + spid[0] + spid[1] + "\\" + fid + "\\"));
                string pin = spid[0] + spid[1] + "\\" + fid + "\\";
                string pout = fid + "_" + classnum + "_" + lblclassmonentr.Text + ".pdf";
                Response.Clear();
                Response.ContentType = "application/octect-stream";
                Response.AppendHeader("content-disposition", "attachment;filename=Summary_" + pout);
                Response.TransmitFile(Server.MapPath("~\\PDF\\Sammary\\" + pin) + "Summary_" + pout);
                Response.End();
            }
            else if (e.CommandName == "dex")
            {
                classnum = int.Parse(e.CommandArgument.ToString());
                if (!Directory.Exists(Server.MapPath("~\\PDF\\Examples\\" + spid[0] + spid[1] + "\\" + fid + "\\")))
                    Directory.CreateDirectory(Server.MapPath("~\\PDF\\Examples\\" + spid[0] + spid[1] + "\\" + fid + "\\"));
                string pin = spid[0] + spid[1] + "\\" + fid + "\\";
                string pout = fid + "_" + classnum + "_" + lblclassmonentr.Text + ".pdf";
                Response.Clear();
                Response.ContentType = "application/octect-stream";
                Response.AppendHeader("content-disposition", "attachment;filename=examples_" + pout);
                Response.TransmitFile(Server.MapPath("~\\PDF\\Examples\\" + pin) + "examples_" + pout);
                Response.End();
            }
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            ListBox lnum = new ListBox();
            ListBox lunits = new ListBox();
            ListBox ltype = new ListBox();
            DataTable table = new DataTable();
            lblclassmonentr.Text = DropDownList1.SelectedItem.Text;
            table.Columns.Add("cnum");
            table.Columns.Add("ctitle");
            Open_sql();
            cmd = new SqlCommand("SELECT [hwnum],[units],[type] FROM [dbo].[hw_data] where [groupid]=@st and [month]=@nm order by [hwnum]", sqlconn);
            cmd.Parameters.AddWithValue("@nm", lblclassmonentr.Text);
            cmd.Parameters.AddWithValue("@st", lblfid.Text);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lnum.Items.Add(dr.GetValue(0).ToString());
                lunits.Items.Add(dr.GetValue(1).ToString());
                ltype.Items.Add(dr.GetValue(2).ToString());
            }
            Close_sql();
            for (int ii = 0; ii < lunits.Items.Count; ii++)
            {
                string unt = lunits.Items[ii].ToString();
                unt = unt.Remove(unt.Length - 1);
                string[] spunit = unt.Split('*');
                string unitname = "";
                for (int i = 0; i < spunit.Length; i++)
                {
                    Open_sql();
                    cmd = new SqlCommand("SELECT [L_name] FROM [dbo].[lesson_name] where [classid]=@id and [unit]=@un and [type]=@ty", sqlconn);
                    cmd.Parameters.AddWithValue("@id", Split(Label4.Text)[0] + Split(Label4.Text)[1] + Split(Label4.Text)[2]);
                    cmd.Parameters.AddWithValue("@un", spunit[i]);
                    cmd.Parameters.AddWithValue("@ty", ltype.Items[ii].ToString());
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        unitname += dr.GetValue(0).ToString() + " ,";
                    }
                    Close_sql();
                }
                unitname = unitname.Remove(unitname.Length - 1);
                DataRow row = table.NewRow();
                row["cnum"] = lnum.Items[ii].ToString();
                row["ctitle"] = unitname;
                table.Rows.Add(row);
            }
            GridView1.DataSource = table;
            GridView1.DataBind();
        }

        #region btnQs
        protected void btnQ1_Click(object sender, EventArgs e)
        {
            btn_run(1);
        }
        protected void btnQ2_Click(object sender, EventArgs e)
        {
            btn_run(2);
        }
        protected void btnQ3_Click(object sender, EventArgs e)
        {
            btn_run(3);
        }
        protected void btnQ4_Click(object sender, EventArgs e)
        {
            btn_run(4);
        }
        protected void btnQ5_Click(object sender, EventArgs e)
        {
            btn_run(5);
        }
        protected void btnQ6_Click(object sender, EventArgs e)
        {
            btn_run(6);
        }
        protected void btnQ7_Click(object sender, EventArgs e)
        {
            btn_run(7);
        }
        protected void btnQ8_Click(object sender, EventArgs e)
        {
            btn_run(8);
        }
        protected void btnQ9_Click(object sender, EventArgs e)
        {
            btn_run(9);
        }
        protected void btnQ10_Click(object sender, EventArgs e)
        {
            btn_run(10);
        }
        protected void btnQ11_Click(object sender, EventArgs e)
        {
            btn_run(11);
        }
        protected void btnQ12_Click(object sender, EventArgs e)
        {
            btn_run(12);
        }
        protected void btnQ13_Click(object sender, EventArgs e)
        {
            btn_run(13);
        }
        protected void btnQ14_Click(object sender, EventArgs e)
        {
            btn_run(14);
        }
        protected void btnQ15_Click(object sender, EventArgs e)
        {
            btn_run(15);
        }
        protected void btnQ16_Click(object sender, EventArgs e)
        {
            btn_run(16);
        }
        protected void btnQ17_Click(object sender, EventArgs e)
        {
            btn_run(17);
        }
        protected void btnQ18_Click(object sender, EventArgs e)
        {
            btn_run(18);
        }
        protected void btnQ19_Click(object sender, EventArgs e)
        {
            btn_run(19);
        }
        protected void btnQ20_Click(object sender, EventArgs e)
        {
            btn_run(20);
        }
        protected void btnQ21_Click(object sender, EventArgs e)
        {
            btn_run(21);
        }
        protected void btnQ22_Click(object sender, EventArgs e)
        {
            btn_run(22);
        }
        protected void btnQ23_Click(object sender, EventArgs e)
        {
            btn_run(23);
        }
        protected void btnQ24_Click(object sender, EventArgs e)
        {
            btn_run(24);
        }
        protected void btnQ25_Click(object sender, EventArgs e)
        {
            btn_run(25);
        }
        protected void btnQ26_Click(object sender, EventArgs e)
        {
            btn_run(26);
        }
        protected void btnQ27_Click(object sender, EventArgs e)
        {
            btn_run(27);
        }
        protected void btnQ28_Click(object sender, EventArgs e)
        {
            btn_run(28);
        }
        protected void btnQ29_Click(object sender, EventArgs e)
        {
            btn_run(29);
        }
        protected void btnQ30_Click(object sender, EventArgs e)
        {
            btn_run(30);
        }
        protected void btnQ31_Click(object sender, EventArgs e)
        {
            btn_run(31);
        }
        protected void btnQ32_Click(object sender, EventArgs e)
        {
            btn_run(32);
        }
        protected void btnQ33_Click(object sender, EventArgs e)
        {
            btn_run(33);
        }
        protected void btnQ34_Click(object sender, EventArgs e)
        {
            btn_run(34);
        }
        protected void btnQ35_Click(object sender, EventArgs e)
        {
            btn_run(35);
        }
        protected void btnQ36_Click(object sender, EventArgs e)
        {
            btn_run(36);
        }
        protected void btnQ37_Click(object sender, EventArgs e)
        {
            btn_run(37);
        }
        protected void btnQ38_Click(object sender, EventArgs e)
        {
            btn_run(38);
        }
        protected void btnQ39_Click(object sender, EventArgs e)
        {
            btn_run(39);
        }
        protected void btnQ40_Click(object sender, EventArgs e)
        {
            btn_run(40);
        }
        protected void btnQ41_Click(object sender, EventArgs e)
        {
            btn_run(41);
        }
        protected void btnQ42_Click(object sender, EventArgs e)
        {
            btn_run(42);
        }
        protected void btnQ43_Click(object sender, EventArgs e)
        {
            btn_run(43);
        }
        protected void btnQ44_Click(object sender, EventArgs e)
        {
            btn_run(44);
        }
        protected void btnQ45_Click(object sender, EventArgs e)
        {
            btn_run(45);
        }
        protected void btnQ46_Click(object sender, EventArgs e)
        {
            btn_run(46);
        }
        protected void btnQ47_Click(object sender, EventArgs e)
        {
            btn_run(47);
        }
        protected void btnQ48_Click(object sender, EventArgs e)
        {
            btn_run(48);
        }
        protected void btnQ49_Click(object sender, EventArgs e)
        {
            btn_run(49);
        }
        protected void btnQ50_Click(object sender, EventArgs e)
        {
            btn_run(50);
        }
        protected void btnQ51_Click(object sender, EventArgs e)
        {
            btn_run(51);
        }
        protected void btnQ52_Click(object sender, EventArgs e)
        {
            btn_run(52);
        }
        protected void btnQ53_Click(object sender, EventArgs e)
        {
            btn_run(53);
        }
        protected void btnQ54_Click(object sender, EventArgs e)
        {
            btn_run(54);
        }
        protected void btnQ55_Click(object sender, EventArgs e)
        {
            btn_run(55);
        }
        protected void btnQ56_Click(object sender, EventArgs e)
        {
            btn_run(56);
        }
        protected void btnQ57_Click(object sender, EventArgs e)
        {
            btn_run(57);
        }
        protected void btnQ58_Click(object sender, EventArgs e)
        {
            btn_run(58);
        }
        protected void btnQ59_Click(object sender, EventArgs e)
        {
            btn_run(59);
        }
        protected void btnQ60_Click(object sender, EventArgs e)
        {
            btn_run(60);
        }
        protected void btnQ61_Click(object sender, EventArgs e)
        {
            btn_run(61);
        }
        protected void btnQ62_Click(object sender, EventArgs e)
        {
            btn_run(62);
        }
        protected void btnQ63_Click(object sender, EventArgs e)
        {
            btn_run(63);
        }
        protected void btnQ64_Click(object sender, EventArgs e)
        {
            btn_run(64);
        }
        protected void btnQ65_Click(object sender, EventArgs e)
        {
            btn_run(65);
        }
        protected void btnQ66_Click(object sender, EventArgs e)
        {
            btn_run(66);
        }
        protected void btnQ67_Click(object sender, EventArgs e)
        {
            btn_run(67);
        }
        protected void btnQ68_Click(object sender, EventArgs e)
        {
            btn_run(68);
        }
        protected void btnQ69_Click(object sender, EventArgs e)
        {
            btn_run(69);
        }
        protected void btnQ70_Click(object sender, EventArgs e)
        {
            btn_run(70);
        }
        protected void btnQ71_Click(object sender, EventArgs e)
        {
            btn_run(71);
        }
        protected void btnQ72_Click(object sender, EventArgs e)
        {
            btn_run(72);
        }
        protected void btnQ73_Click(object sender, EventArgs e)
        {
            btn_run(73);
        }
        protected void btnQ74_Click(object sender, EventArgs e)
        {
            btn_run(74);
        }
        protected void btnQ75_Click(object sender, EventArgs e)
        {
            btn_run(75);
        }
        protected void btnQ76_Click(object sender, EventArgs e)
        {
            btn_run(76);
        }
        protected void btnQ77_Click(object sender, EventArgs e)
        {
            btn_run(77);
        }
        protected void btnQ78_Click(object sender, EventArgs e)
        {
            btn_run(78);
        }
        protected void btnQ79_Click(object sender, EventArgs e)
        {
            btn_run(79);
        }
        protected void btnQ80_Click(object sender, EventArgs e)
        {
            btn_run(80);
        }
        protected void btnQ81_Click(object sender, EventArgs e)
        {
            btn_run(81);
        }
        protected void btnQ82_Click(object sender, EventArgs e)
        {
            btn_run(82);
        }
        protected void btnQ83_Click(object sender, EventArgs e)
        {
            btn_run(83);
        }
        protected void btnQ84_Click(object sender, EventArgs e)
        {
            btn_run(84);
        }
        protected void btnQ85_Click(object sender, EventArgs e)
        {
            btn_run(85);
        }
        protected void btnQ86_Click(object sender, EventArgs e)
        {
            btn_run(86);
        }
        protected void btnQ87_Click(object sender, EventArgs e)
        {
            btn_run(87);
        }
        protected void btnQ88_Click(object sender, EventArgs e)
        {
            btn_run(88);
        }
        protected void btnQ89_Click(object sender, EventArgs e)
        {
            btn_run(89);
        }
        protected void btnQ90_Click(object sender, EventArgs e)
        {
            btn_run(90);
        }
        protected void btnQ91_Click(object sender, EventArgs e)
        {
            btn_run(91);
        }
        protected void btnQ92_Click(object sender, EventArgs e)
        {
            btn_run(92);
        }
        protected void btnQ93_Click(object sender, EventArgs e)
        {
            btn_run(93);
        }
        protected void btnQ94_Click(object sender, EventArgs e)
        {
            btn_run(94);
        }
        protected void btnQ95_Click(object sender, EventArgs e)
        {
            btn_run(95);
        }
        protected void btnQ96_Click(object sender, EventArgs e)
        {
            btn_run(96);
        }
        protected void btnQ97_Click(object sender, EventArgs e)
        {
            btn_run(97);
        }
        protected void btnQ98_Click(object sender, EventArgs e)
        {
            btn_run(98);
        }
        protected void btnQ99_Click(object sender, EventArgs e)
        {
            btn_run(99);
        }
        protected void btnQ100_Click(object sender, EventArgs e)
        {
            btn_run(100);
        }
        #endregion

        protected void Button4_Click(object sender, EventArgs e)
        {
            if ((form1.FindControl("btnQ" + int.Parse(lblQnum.Text)) as Button).BackColor == red && (form1.FindControl("btnQ" + int.Parse(lblQnum.Text)) as Button).BackColor != yellow)
            {
                Open_sql();
                cmd = new SqlCommand("INSERT INTO [dbo].[st_hw_data_rev] ([ID],[month],[hwnum],[be_correct],[Qnum],[type]) VALUES (@st,@mn,@inc,@cr,@qn,@ty)", sqlconn);
                cmd.Parameters.AddWithValue("@st", Label4.Text);
                cmd.Parameters.AddWithValue("@inc", lbloldhwnum.Text);
                cmd.Parameters.AddWithValue("@cr", lpath.Items[int.Parse(lblQnum.Text) - 1]);
                cmd.Parameters.AddWithValue("@qn", lblQnum.Text);
                cmd.Parameters.AddWithValue("@mn", lbloldhwmonth.Text);
                cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                try
                {
                    cmd.ExecuteNonQuery();
                }
                catch { }
                Close_sql();
                (form1.FindControl("btnQ" + int.Parse(lblQnum.Text)) as Button).BackColor = green;
            }
            string outhw = "y";
            for (int i = 1; i <= 100; i++)
            {
                if (form1.FindControl("btnQ" + i).Visible == true && (form1.FindControl("btnQ" + i) as Button).BackColor == red)
                {
                    outhw = "N";
                    break;
                }
            }
            if (outhw != "N")
            {
                Button6.Visible = true;
            }
        }

        protected void btn_home_Click(object sender, EventArgs e)
        {
            tbtdhide();
            tdhome.Visible = true;
        }

        protected void btn_about_Click(object sender, EventArgs e)
        {
            tbtdhide();
            tdabout.Visible = true;
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            DataTable table = new DataTable();
            table.Columns.Add("year");
            table.Columns.Add("name");
            table.Columns.Add("class");
            table.Columns.Add("type");
            if (lbllinklessmore.Text == "l")
            {
                Open_sql();
                cmd = new SqlCommand("SELECT [name],[year],[department],[type] FROM [dbo].[graduated] where preveiw='1' order by [year],[type]", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DataRow row = table.NewRow();
                    row["name"] = dr[0];
                    row["year"] = dr[1];
                    row["class"] = dr[2];
                    row["type"] = dr[3];
                    table.Rows.Add(row);
                }
                Close_sql();
                lbllinklessmore.Text = "m";
                LinkButton1.Text = "عرض اقل..";
            }
            else
            {
                Open_sql();
                cmd = new SqlCommand("SELECT [name],[year],[department],[type] FROM [dbo].[graduated] order by [year],[type]", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DataRow row = table.NewRow();
                    row["name"] = dr[0];
                    row["year"] = dr[1];
                    row["class"] = dr[2];
                    row["type"] = dr[3];
                    table.Rows.Add(row);
                }
                Close_sql();
                lbllinklessmore.Text = "l";
                LinkButton1.Text = "عرض الكل..";
            }
            GridView2.DataSource = table;
            GridView2.DataBind();
        }

        protected void Button1_Click1(object sender, EventArgs e)
        {
            Response.Redirect("periodic.aspx");
        }



























    }
}