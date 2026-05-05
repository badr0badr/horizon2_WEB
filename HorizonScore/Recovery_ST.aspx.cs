using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Data;
using System.Drawing;
using System.Data.SqlClient;
using System.Configuration;
using operation;

namespace HorizonScore
{
    public partial class Recovery_ST : System.Web.UI.Page
    {
        private static string con = ConfigurationManager.ConnectionStrings["sqlcon"].ConnectionString;
        SqlConnection sqlconn = new SqlConnection(con);
        SqlCommand cmd;
        SqlDataReader dr;
        private Color green = Color.Green;
        private Color yellow = Color.Yellow;
        private Color red = Color.FromArgb(255, 51, 0);
        Opp op = new Opp();
        private void hidetb()
        {
            //tblnewhw.Visible = false;
            tbloldhw.Visible = false;
            tblfollow.Visible = false;
            tblclassexam.Visible = false;
            tbldownload.Visible = false;
            tbsammary.Visible = false;
        }
        private void Open_sql()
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
        private void Close_sql()
        {
            try
            {
                sqlconn.Close();
            }
            catch { }
        }
        private void load_class_imge_to_btns()
        {
            int Qn = 20;
            if (lblid.Text[0].ToString() + lblid.Text[1].ToString() == "3h")
                Qn = 20;
            else if (lblid.Text[0].ToString() + lblid.Text[1].ToString() == "2h")
                Qn = 20;
            else if (lblid.Text[0].ToString() + lblid.Text[1].ToString() == "1h")
                Qn = 20;
        bk:
            int examnum = 0;
            string dateenter = "N";
            Open_sql();
            cmd = new SqlCommand("SELECT [examnumber],[dayenter] FROM [dbo].[revison_exam_index] where [groupid]=@st and [type]=@ty", sqlconn);
            cmd.Parameters.AddWithValue("@st", lblfid.Text);
            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                examnum = int.Parse(dr.GetValue(0).ToString());
                dateenter = dr.GetValue(1).ToString();
            }
            Close_sql();
            lblexamnumber.Text = examnum.ToString();
            if (dateenter == "N")
            {
                Open_sql();
                cmd = new SqlCommand("INSERT INTO [dbo].[revison_exam_index] ([groupid],[examnumber],[dayenter],[type]) VALUES (@st,'1',@dt,@ty)", sqlconn);
                cmd.Parameters.AddWithValue("@st", lblfid.Text);
                cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                cmd.Parameters.AddWithValue("@dt", DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year);
                cmd.ExecuteNonQuery();
                Close_sql();
                examnum = 1;
                goto bk;
            }
            else if (dateenter != DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year)
            {
                examnum++;
                Open_sql();
                cmd = new SqlCommand("UPDATE [dbo].[revison_exam_index] SET [examnumber] = @nm,[dayenter] = @dt WHERE [groupid]=@st and [type]=@ty", sqlconn);
                cmd.Parameters.AddWithValue("@st", lblfid.Text);
                cmd.Parameters.AddWithValue("@nm", examnum);
                cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                cmd.Parameters.AddWithValue("@dt", DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year);
                cmd.ExecuteNonQuery();
                Close_sql();
                goto bk;
            }
            else if (examnum <= Qn && dateenter == DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year)
            {
                string noteq = "not like 'T'";
                if (lblid.Text[0].ToString() + lblid.Text[1].ToString() + lblid.Text[2].ToString() == "2he")
                {
                    if (lblsttype.Text == "APP")
                        noteq = "like 'APP'";
                    else
                        noteq = "not like 'APP'";
                }
                if (lblid.Text[0].ToString() + lblid.Text[1].ToString() + lblid.Text[2].ToString() == "3he")
                {
                    noteq = "= N'" + lblsttype.Text + "'";
                }
                Open_sql();
                cmd = new SqlCommand("SELECT TOP 50 [Q_path] FROM [dbo].[" + lblid.Text[0].ToString() + lblid.Text[1].ToString() + lblid.Text[2].ToString() + "_examination_Q_data] where ([Q_path] like '%M" + examnum + " %' or [Q_path] like '%M" + examnum + ".%') and ([Q_path] not like '%F%') and ([department] " + noteq + ")", sqlconn);
                //cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lsclassQ.Items.Add(dr.GetValue(0).ToString());
                }
                Close_sql();
                ////////////////////////////////////////
                string cheak = "N";
                int allQn = lsclassQ.Items.Count, lastQn = 1;
                Open_sql();
                cmd = new SqlCommand("SELECT [id],[allq],[last_number] FROM [dbo].[revison_exam_result] where [id]=@st and [examnumber]=@nm and [type]=@ty", sqlconn);
                cmd.Parameters.AddWithValue("@st", lblid.Text);
                cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                cmd.Parameters.AddWithValue("@nm", examnum);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    cheak = dr.GetValue(0).ToString();
                    allQn = int.Parse(dr.GetValue(1).ToString());
                    lastQn = int.Parse(dr.GetValue(2).ToString());

                }
                Close_sql();
                lblHQN.Text = allQn.ToString();
                if (cheak == "N")
                {
                    Open_sql();
                    cmd = new SqlCommand("INSERT INTO [dbo].[revison_exam_result] ([id],[examnumber],[type],[allq]) VALUES (@st,@mn,@ty,@aq)", sqlconn);
                    cmd.Parameters.AddWithValue("@st", lblid.Text);
                    cmd.Parameters.AddWithValue("@mn", examnum);
                    cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                    cmd.Parameters.AddWithValue("@aq", lsclassQ.Items.Count);
                    cmd.ExecuteNonQuery();
                    Close_sql();
                    for (int i = 1; i <= lsclassQ.Items.Count; i++)
                    {
                        Open_sql();
                        cmd = new SqlCommand("UPDATE [dbo].[revison_exam_result] SET [qp" + i + "] =@aq WHERE [id]=@st and [examnumber]=@cl and [type]=@ty", sqlconn);
                        cmd.Parameters.AddWithValue("@st", lblid.Text);
                        cmd.Parameters.AddWithValue("@cl", examnum);
                        cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                        cmd.Parameters.AddWithValue("@aq", lsclassQ.Items[i - 1].ToString());
                        cmd.ExecuteNonQuery();
                        Close_sql();
                    }
                    Imq1.ImageUrl = lsclassQ.Items[0].ToString();
                    lblstartQ.Text = "1";
                    tblclassexam.Visible = true;
                }
                else
                {
                    lsclassQ.Items.Clear();
                    for (int i = 1; i <= allQn; i++)
                    {
                        Open_sql();
                        cmd = new SqlCommand("SELECT [qp" + i + "] FROM [dbo].[revison_exam_result] where [id]=@st and [examnumber]=@cl and [type]=@ty", sqlconn);
                        cmd.Parameters.AddWithValue("@st", lblid.Text);
                        cmd.Parameters.AddWithValue("@cl", examnum);
                        cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            lsclassQ.Items.Add(dr.GetValue(0).ToString());
                        }
                        Close_sql();
                    }
                    if (lastQn > allQn)
                    {
                        Finsh();
                    }
                    else
                    {
                        Imq1.ImageUrl = lsclassQ.Items[lastQn - 1].ToString();
                        lblstartQ.Text = lastQn.ToString();
                        tblclassexam.Visible = true;
                    }
                }
            }
            ///////end all models
            else if (examnum > Qn && dateenter == DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year)
            {

            }
        }
        private void load_sammary_imge_to_btns()
        {
            hidetb();
            string[] spid = op.Splits(lblid.Text);
            string fid = spid[0] + spid[1] + spid[2];
            if (int.Parse(spid[3] + spid[4]) <= 20)
                fid += "A";
            else if (int.Parse(spid[3] + spid[4]) <= 60)
                fid += "B";
            else if (int.Parse(spid[3] + spid[4]) <= 100)
                fid += "C";
            string classunit = "";
            Open_sql();
            cmd = new SqlCommand("SELECT [units] FROM [dbo].[hw_data] where [groupid]=@st and [hwnum]=@hn and [type]=@ty and [month]=@mn", sqlconn);
            cmd.Parameters.AddWithValue("@st", fid);
            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
            cmd.Parameters.AddWithValue("@mn", DateTime.Now.Month);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                classunit = dr.GetValue(0).ToString();
            }
            Close_sql();
            classunit = classunit.Remove(classunit.Length - 1);
            for (int i = 0; i < classunit.Split('*').Length; i++)
            {
                Open_sql();
                cmd = new SqlCommand("SELECT [L_name] FROM [dbo].[lesson_name] where [classid]=@st and [unit]=@qu and [type]=@ty", sqlconn);
                cmd.Parameters.AddWithValue("@st", spid[0] + spid[1] + spid[2]);
                cmd.Parameters.AddWithValue("@qu", classunit.Split('*')[i].ToString());
                cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lbllessonnames.Text += dr.GetValue(0).ToString() + ",";
                }
                Close_sql();
            }
            lbllessonnames.Text = lbllessonnames.Text.Remove(lbllessonnames.Text.Length - 1);
            /////////////////////// get sammary img
            ListBox lsam = new ListBox();
            double max = 0, min = 100;
            for (int i = 0; i < classunit.Split('*').Length; i++)
            {
                if (double.Parse(classunit.Split('*')[i].ToString()) > max)
                    max = double.Parse(classunit.Split('*')[i].ToString());
                if (double.Parse(classunit.Split('*')[i].ToString()) < min)
                    min = double.Parse(classunit.Split('*')[i].ToString());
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
            ///////////////////////get example img
            Open_sql();
            cmd = new SqlCommand("SELECT top 1 [Q_path] FROM [dbo].[" + spid[0] + spid[1] + spid[2] + "_examples_Q_data] where [department]=@ty and [Q_unit]<=@mx and [Q_unit]>=@mn order by [indx]", sqlconn);
            cmd.Parameters.AddWithValue("@mx", max);
            cmd.Parameters.AddWithValue("@mn", min);
            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                imgexm.ImageUrl = dr.GetValue(0).ToString();
            }
            tbsammary.Visible = true;
        }
        protected void Timersammary_Tick(object sender, EventArgs e)
        {
            string cheak = imgexm.ImageUrl;
            Open_sql();
            cmd = new SqlCommand("SELECT [Qpath] FROM [dbo].[exampels_GD_ST_increment] where [groupid]=@st", sqlconn);
            cmd.Parameters.AddWithValue("@st", lblfid.Text);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                if (cheak != "N" && cheak != dr.GetValue(0).ToString())
                {
                    cheak = dr.GetValue(0).ToString();
                    imgexm.ImageUrl = dr.GetValue(0).ToString();
                    Button5.Enabled = true;
                    UpdatePanel6.Update();
                }
            }
            Close_sql();
            string outpage = "n";
            Open_sql();
            cmd = new SqlCommand("SELECT [stage] FROM [dbo].[st_stages_increment] where [stid]=@st", sqlconn);
            cmd.Parameters.AddWithValue("@st", lblid.Text);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                outpage = dr.GetValue(0).ToString();
            }
            Close_sql();
            if (int.Parse(outpage) == 4)
            {
                Session["gobackst"] = "Y";
                Response.Redirect("Log_in.aspx");
            }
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
        public string datemon()
        {
            cmd = new SqlCommand("select DATEPART(MM,GETDATE())", sqlconn);
            Open_sql();
            string x = cmd.ExecuteScalar().ToString();
            Close_sql();
            return x;
        }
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
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                //string stage = "-1";
                //try
                //{
             //Session["idstud"] = "1he68";
                lblid.Text = Session["idstud"].ToString();
                Open_sql();
                cmd = new SqlCommand("SELECT [ID],[Name] FROM [dbo].[student_data] WHERE ID=@st", sqlconn);
                cmd.Parameters.AddWithValue("@st", lblid.Text);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lblname.Text = dr.GetValue(1).ToString();
                }
                Close_sql();
                string[] spid = op.Splits(lblid.Text);
                string fid = spid[0] + spid[1] + spid[2];
                if (int.Parse(spid[3] + spid[4]) <= 20)
                    fid += "A";
                else if (int.Parse(spid[3] + spid[4]) <= 60)
                    fid += "B";
                else if (int.Parse(spid[3] + spid[4]) <= 100)
                    fid += "C";
                lblfid.Text = fid;
                //////////////
                Open_sql();
                cmd = new SqlCommand("SELECT TOP 1 [type] FROM [dbo].[revison_hw_data] where [groupid]=@st ORDER BY [year] DESC,[month] DESC, [hwnum] desc", sqlconn);
                cmd.Parameters.AddWithValue("@st", lblfid.Text);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lblsttype.Text = dr.GetValue(0).ToString();
                }
                Close_sql();
                int classinc = 0;
                string classls = "N";
                Open_sql();
                cmd = new SqlCommand("SELECT [inc_cheak],[classlessons] FROM [dbo].[st_increment] where [groupid]=@st and [classtype]=@dt", sqlconn);
                cmd.Parameters.AddWithValue("@st", fid);
                cmd.Parameters.AddWithValue("@dt", lblsttype.Text);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    classinc = int.Parse(dr.GetValue(0).ToString());
                    classls = dr.GetValue(1).ToString();
                }
                Close_sql();
                if (classls != "N")
                {
                    lblclassnum.Text = "Session ( " + classinc + " )";
                    lblentclass.Text = classinc.ToString();
                  
                }
                ////////////////
              if (classinc == 1)
                {
                    string prmn = DateTime.Now.AddMonths(-1).Month.ToString().ToLower(); int clss = 0;
                    Open_sql();
                    cmd = new SqlCommand("select top 1(hwnum) from [revison_HW_data] where [month]='"+prmn+"' and [groupid]='"+lblfid.Text+"'order by [hwnum] desc", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        clss = int.Parse(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                    int qa = clss; string et = ""; string er = Convert.ToString(qa); string mn = datemon();
                    Open_sql();
                    cmd = new SqlCommand("select type from revison_hw_answers where [ID]='" + lblid.Text + "' and [hwnum]='" + er + "' and [month]= '" + prmn + "' ", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        et = dr.GetValue(0).ToString();
                    }
                    Close_sql();
                    if (et == "")
                    {
                        Response.Redirect("Puple sheet.aspx");
                    }
                    else if (et != "") { goto h; }
                }
                else if (classinc != 1)
                {
                    int qa = classinc - 1; string et = ""; string er = Convert.ToString(qa); string mn = datemon();
                    Open_sql();
                    cmd = new SqlCommand("select type from revison_hw_answers where [ID]='"+lblid.Text+"' and [hwnum]='"+er+"' and [month]= '"+mn+"' ", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        et = dr.GetValue(0).ToString();
                    }
                    Close_sql();
                    if (et == "")
                    {
                        Response.Redirect("Puple sheet.aspx");
                    }
                    else if (et != "") { goto h; }

                }
            ////////////////
            h:
                int class1 = 0, class2 = 0, month = 0;
                Open_sql();
                cmd = new SqlCommand("SELECT [admincheakHW] FROM [dbo].[HW_CLASS_cheak_increment] WHERE [groupid]=@st", sqlconn);
                cmd.Parameters.AddWithValue("@st", fid);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    class1 = int.Parse(dr.GetValue(0).ToString())+1;
                }
                Close_sql();
                Open_sql();
                cmd = new SqlCommand("SELECT [incr],[month] FROM [dbo].[class_exam_sitting] WHERE [groupid]=@st", sqlconn);
                cmd.Parameters.AddWithValue("@st", fid);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    class2 = int.Parse(dr.GetValue(0).ToString());
                    month = int.Parse(dr.GetValue(1).ToString());
                }
                Close_sql();
                if (month == 0)
                {
                    Open_sql();
                    cmd = new SqlCommand("INSERT INTO [dbo].[class_exam_sitting] ([groupid],[incr],[month]) VALUES(@st,@inc,@mn)", sqlconn);
                    cmd.Parameters.AddWithValue("@st", fid);
                    cmd.Parameters.AddWithValue("@inc", 1);
                    cmd.Parameters.AddWithValue("@mn", DateTime.Now.Month);
                    cmd.ExecuteNonQuery();
                    Close_sql();
                    goto h;
                }
                if (class1 != 0 && class1-1 < 10)
                {
                    lblclassnum.Text = "Session ( " + class1 + " )";
                    lblentclass.Text = class1.ToString();
                    Open_sql();
                    cmd = new SqlCommand("UPDATE [dbo].[class_exam_sitting] SET [incr] =@inc,[month]=@mn WHERE [groupid]=@st", sqlconn);
                    cmd.Parameters.AddWithValue("@st", fid);
                    cmd.Parameters.AddWithValue("@mn", DateTime.Now.Month);
                    cmd.Parameters.AddWithValue("@inc", class1 + 1);
                    cmd.ExecuteNonQuery();
                    Close_sql();
                    
                }
                else if ((class1-1) == 10 && class2 == 10 && month == DateTime.Now.Month)
                {
                    lblclassnum.Text = "Session ( " + class1 + " )";
                    lblentclass.Text = class1.ToString();
                    Open_sql();
                    cmd = new SqlCommand("UPDATE [dbo].[class_exam_sitting] SET [incr] =@inc,[month]=@mn WHERE [groupid]=@st", sqlconn);
                    cmd.Parameters.AddWithValue("@st", fid);
                    cmd.Parameters.AddWithValue("@mn", DateTime.Now.Month);
                    cmd.Parameters.AddWithValue("@inc", classinc );
                    cmd.ExecuteNonQuery();
                    Close_sql();
                  
                }
                else if ((class1-1 == 10) && class2 > 10 && month == DateTime.Now.Month)
                {
                    lblclassnum.Text = "Session ( " + class2 + " )";
                    lblentclass.Text = class2.ToString();
                    Open_sql();
                    cmd = new SqlCommand("UPDATE [dbo].[class_exam_sitting] SET [incr] =@inc,[month]=@mn WHERE [groupid]=@st", sqlconn);
                    cmd.Parameters.AddWithValue("@st", fid);
                    cmd.Parameters.AddWithValue("@mn", DateTime.Now.Month);
                    cmd.Parameters.AddWithValue("@inc", classinc + 1);
                    cmd.ExecuteNonQuery();
                    Close_sql();
                  
                }
                else if (month != DateTime.Now.Month)
                {
                    Open_sql();
                    cmd = new SqlCommand("UPDATE [dbo].[class_exam_sitting] SET [incr] =@inc ,[month]=@mn WHERE [groupid]=@st", sqlconn);
                    cmd.Parameters.AddWithValue("@st", fid);
                    cmd.Parameters.AddWithValue("@inc", classinc + 1);
                    cmd.Parameters.AddWithValue("@mn", DateTime.Now.Month);
                    cmd.ExecuteNonQuery();
                    Close_sql();
                    goto h;
                }
                else
                {
                    Open_sql();
                    cmd = new SqlCommand("INSERT INTO [dbo].[class_exam_sitting] ([groupid],[incr],[month]) VALUES(@st,@inc,@mn)", sqlconn);
                    cmd.Parameters.AddWithValue("@st", fid);
                    cmd.Parameters.AddWithValue("@inc", 1);
                    cmd.Parameters.AddWithValue("@mn", DateTime.Now.Month);
                    cmd.ExecuteNonQuery();
                    Close_sql();
                    goto h;
                }
            Out:
                hidetb();
                string stage = "0";
                Open_sql();
                cmd = new SqlCommand("SELECT [stage] FROM [dbo].[st_stages_increment] where [stid]=@st", sqlconn);
                cmd.Parameters.AddWithValue("@st", lblid.Text);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    stage = dr.GetValue(0).ToString();
                }
                Close_sql();
                if (int.Parse(stage) == 0)
                {
                    Load_hw_tobtns();
                }
                else if (int.Parse(stage) == 1)
                {
                    Load_hw_tobtns();
                }
                else if (int.Parse(stage) == 2)
                {
                    load_class_imge_to_btns();
                }
                else if (int.Parse(stage) == 3)
                {
                    load_sammary_imge_to_btns();
                }
                else if (int.Parse(stage) == 4)
                {
                    tbldownload.Visible = true;
                }
                //}
                //catch
                //{
                //    Response.Redirect("Log_in.aspx");
                //}

            }
        }
        private void btn_run(int num)
        {
            Image1.ImageUrl = lQpath.Items[num - 1].ToString();
            lblQnum.Text = num.ToString();
            if (lbloldhwans.Text[num - 1] == lblsthw.Text[num - 1])
            {
                lblresultcorect.Text = "Your Answer is Correct";
                lblresultrwong.Text = "Answer is " + lbloldhwans.Text[num - 1].ToString();
            }
            else
            {
                lblresultcorect.Text = "Your Answer (" + lblsthw.Text[num - 1].ToString() + ") is Wronge";
                lblresultrwong.Text = "Answer is " + lbloldhwans.Text[num - 1].ToString();
            }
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
        private void btn_run_class(int num)
        {
            Imq1.ImageUrl = lsclassQ.Items[int.Parse((form1.FindControl("btnQC" + num) as Button).Text.Split(' ')[1].ToString()) - 1].ToString();
            lblstartQ.Text = num.ToString();
            Label1.Text = lsclasscorrect.Items[int.Parse((form1.FindControl("btnQC" + num) as Button).Text.Split(' ')[1].ToString()) - 1].ToString();
            Label2.Text = lsclasswrong.Items[int.Parse((form1.FindControl("btnQC" + num) as Button).Text.Split(' ')[1].ToString()) - 1].ToString();
        }
        #region btnQC
        protected void btnQC1_Click(object sender, EventArgs e)
        {
            btn_run_class(1);
        }
        protected void btnQC2_Click(object sender, EventArgs e)
        {
            btn_run_class(2);
        }
        protected void btnQC3_Click(object sender, EventArgs e)
        {
            btn_run_class(3);
        }
        protected void btnQC4_Click(object sender, EventArgs e)
        {
            btn_run_class(4);
        }
        protected void btnQC5_Click(object sender, EventArgs e)
        {
            btn_run_class(5);
        }
        protected void btnQC6_Click(object sender, EventArgs e)
        {
            btn_run_class(6);
        }
        protected void btnQC7_Click(object sender, EventArgs e)
        {
            btn_run_class(7);
        }
        protected void btnQC8_Click(object sender, EventArgs e)
        {
            btn_run_class(8);
        }
        protected void btnQC9_Click(object sender, EventArgs e)
        {
            btn_run_class(9);
        }
        protected void btnQC10_Click(object sender, EventArgs e)
        {
            btn_run_class(10);
        }
        protected void btnQC11_Click(object sender, EventArgs e)
        {
            btn_run_class(11);
        }
        protected void btnQC12_Click(object sender, EventArgs e)
        {
            btn_run_class(12);
        }
        protected void btnQC13_Click(object sender, EventArgs e)
        {
            btn_run_class(13);
        }
        protected void btnQC14_Click(object sender, EventArgs e)
        {
            btn_run_class(14);
        }
        protected void btnQC15_Click(object sender, EventArgs e)
        {
            btn_run_class(15);
        }
        protected void btnQC16_Click(object sender, EventArgs e)
        {
            btn_run_class(16);
        }
        protected void btnQC17_Click(object sender, EventArgs e)
        {
            btn_run_class(17);
        }
        protected void btnQC18_Click(object sender, EventArgs e)
        {
            btn_run_class(18);
        }
        protected void btnQC19_Click(object sender, EventArgs e)
        {
            btn_run_class(19);
        }
        protected void btnQC20_Click(object sender, EventArgs e)
        {
            btn_run_class(20);
        }
        protected void btnQC21_Click(object sender, EventArgs e)
        {
            btn_run_class(21);
        }
        protected void btnQC22_Click(object sender, EventArgs e)
        {
            btn_run_class(22);
        }
        protected void btnQC23_Click(object sender, EventArgs e)
        {
            btn_run_class(23);
        }
        protected void btnQC24_Click(object sender, EventArgs e)
        {
            btn_run_class(24);
        }
        protected void btnQC25_Click(object sender, EventArgs e)
        {
            btn_run_class(25);
        }
        protected void btnQC26_Click(object sender, EventArgs e)
        {
            btn_run_class(26);
        }
        protected void btnQC27_Click(object sender, EventArgs e)
        {
            btn_run_class(27);
        }
        protected void btnQC28_Click(object sender, EventArgs e)
        {
            btn_run_class(28);
        }
        protected void btnQC29_Click(object sender, EventArgs e)
        {
            btn_run_class(29);
        }
        protected void btnQC30_Click(object sender, EventArgs e)
        {
            btn_run_class(30);
        }
        protected void btnQC31_Click(object sender, EventArgs e)
        {
            btn_run_class(31);
        }
        protected void btnQC32_Click(object sender, EventArgs e)
        {
            btn_run_class(32);
        }
        protected void btnQC33_Click(object sender, EventArgs e)
        {
            btn_run_class(33);
        }
        protected void btnQC34_Click(object sender, EventArgs e)
        {
            btn_run_class(34);
        }
        protected void btnQC35_Click(object sender, EventArgs e)
        {
            btn_run_class(35);
        }
        protected void btnQC36_Click(object sender, EventArgs e)
        {
            btn_run_class(36);
        }
        protected void btnQC37_Click(object sender, EventArgs e)
        {
            btn_run_class(37);
        }
        protected void btnQC38_Click(object sender, EventArgs e)
        {
            btn_run_class(38);
        }
        protected void btnQC39_Click(object sender, EventArgs e)
        {
            btn_run_class(39);
        }
        protected void btnQC40_Click(object sender, EventArgs e)
        {
            btn_run_class(40);
        }
        protected void btnQC41_Click(object sender, EventArgs e)
        {
            btn_run_class(41);
        }
        protected void btnQC42_Click(object sender, EventArgs e)
        {
            btn_run_class(42);
        }
        protected void btnQC43_Click(object sender, EventArgs e)
        {
            btn_run_class(43);
        }
        protected void btnQC44_Click(object sender, EventArgs e)
        {
            btn_run_class(44);
        }
        protected void btnQC45_Click(object sender, EventArgs e)
        {
            btn_run_class(45);
        }
        protected void btnQC46_Click(object sender, EventArgs e)
        {
            btn_run_class(46);
        }
        protected void btnQC47_Click(object sender, EventArgs e)
        {
            btn_run_class(47);
        }
        protected void btnQC48_Click(object sender, EventArgs e)
        {
            btn_run_class(48);
        }
        protected void btnQC49_Click(object sender, EventArgs e)
        {
            btn_run_class(49);
        }
        protected void btnQC50_Click(object sender, EventArgs e)
        {
            btn_run_class(50);
        }
        #endregion
        private void Finsh()
        {
            int sum = 0;
            double totalsum;
            for (int i = 1; i <= int.Parse(lblHQN.Text); i++)
            {
                Open_sql();
                cmd = new SqlCommand("SELECT [qans" + i + "] FROM [dbo].[revison_exam_result] where [id]=@st and [examnumber]=@cl and [type]=@ty", sqlconn);
                cmd.Parameters.AddWithValue("@st", lblid.Text);
                cmd.Parameters.AddWithValue("@cl", lblexamnumber.Text);
                cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    if (dr.GetValue(0).ToString() == "N")
                    {
                        lsclasscorrect.Items.Add("");
                        lsclasswrong.Items.Add("");
                    }
                    else if (dr.GetValue(0).ToString()[0].ToString() == "N")
                    {
                        lsclasscorrect.Items.Add("No answer");
                        lsclasswrong.Items.Add("correct answer is : " + dr.GetValue(0).ToString()[1].ToString());
                        form1.FindControl("btnQC" + i).Visible = true;
                    }
                    else
                    {
                        if (dr.GetValue(0).ToString()[0].ToString() == dr.GetValue(0).ToString()[1].ToString())
                        {
                            lsclasscorrect.Items.Add("Your answer is correct");
                            lsclasswrong.Items.Add("The answer is : " + dr.GetValue(0).ToString()[1].ToString());
                            form1.FindControl("btnQC" + i).Visible = true;
                            (form1.FindControl("btnQC" + i) as Button).BackColor = green;
                            sum++;
                        }
                        else
                        {
                            lsclasscorrect.Items.Add("Your answer ( " + dr.GetValue(0).ToString()[0].ToString() + " ) is wrong");
                            lsclasswrong.Items.Add("The correct answer is : " + dr.GetValue(0).ToString()[1].ToString());
                            form1.FindControl("btnQC" + i).Visible = true;
                        }
                    }
                }
                Close_sql();
            }
            totalsum = (sum * 10 / double.Parse(lblHQN.Text));
            Open_sql();
            cmd = new SqlCommand("UPDATE [dbo].[revison_exam_result] SET [result] =@aq WHERE [id]=@st and [examnumber]=@cl and [type]=@ty", sqlconn);
            cmd.Parameters.AddWithValue("@st", lblid.Text);
            cmd.Parameters.AddWithValue("@cl", lblexamnumber.Text);
            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
            cmd.Parameters.AddWithValue("@aq", Math.Round(totalsum, 2));
            cmd.ExecuteNonQuery();
            Close_sql();
           string monthy = datemon();
           if (int.Parse(lblentclass.Text) >= 1 && int.Parse(lblentclass.Text) <= 10)
           {
               Open_sql();
               cmd = new SqlCommand("UPDATE [dbo].[" + monthyf(int.Parse(monthy)) + "_Data] SET [CL" + int.Parse(lblentclass.Text) + "] =@rs WHERE [ID]=@st", sqlconn);
               cmd.Parameters.AddWithValue("@st", lblid.Text);
               cmd.Parameters.AddWithValue("@rs", Math.Round(totalsum, 2));
               cmd.ExecuteNonQuery();
               Close_sql();
           }
            Bq1.Visible = false;
            Bq1.Enabled = false;
            Open_sql();
            cmd = new SqlCommand("SELECT [result] FROM [dbo].[revison_exam_result] where [id]=@st and [examnumber]=@cl and [type]=@ty", sqlconn);
            cmd.Parameters.AddWithValue("@st", lblid.Text);
            cmd.Parameters.AddWithValue("@cl", lblexamnumber.Text);
            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Lresult.Text = dr.GetValue(0).ToString();
            }
            Close_sql();
            if (double.Parse(Lresult.Text) * 10 >= 95)
            {
                Lresult.BackColor = Color.Green;
            }
            else if (double.Parse(Lresult.Text) * 10 >= 80)
            {
                Lresult.BackColor = Color.FromName("#28afdc");
            }
            else if (double.Parse(Lresult.Text) * 10 >= 65)
            {
                Lresult.BackColor = Color.Yellow;
            }
            else if (double.Parse(Lresult.Text) * 10 >= 50)
            {
                Lresult.BackColor = Color.Red;
            }
            else
            {
                Lresult.BackColor = Color.FromName("#6A0000");
            }
            Lresult.Visible = true;
            tblclassexam.Visible = true;
            tdclassbtn.Visible = true;
            UpdatePanel2.Update();
            //Bq2.Visible = true;

        }
        private void Load_hw_tobtns()
        {
            string pathes = "N";
            int Qnm = 0;
            Open_sql();
            cmd = new SqlCommand("SELECT TOP 2 [hwnum],[month],[type],[units],[hwanswer],[QPath],[Qnumber] FROM [dbo].[revison_hw_data] where [groupid]=@st ORDER BY [year] DESC,[month] DESC, [hwnum] desc", sqlconn);
            cmd.Parameters.AddWithValue("@st", lblfid.Text);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lbloldhwnum.Text = dr.GetValue(0).ToString();
                lbloldhwmonth.Text = dr.GetValue(1).ToString();
                lbloldhwtype.Text = dr.GetValue(2).ToString();
                lbloldhwunit.Text = dr.GetValue(3).ToString();
                lbloldhwans.Text = dr.GetValue(4).ToString();
                pathes = dr.GetValue(5).ToString();
                Qnm = int.Parse(dr.GetValue(6).ToString());
            }
            Close_sql();
            ////////////////get correct hw answer
            for (int i = 0; i < Qnm; i++)
            {
                lQpath.Items.Add(pathes.Split('*')[i].ToString());
            }
            /////////////////correcting hw
            //SQL QUARY
            Open_sql();
            cmd = new SqlCommand("SELECT [result],[wrongresult] FROM [dbo].[revison_hw_answers] where [ID]=@id and [hwnum]=@nm and [month]=@mt", sqlconn);
            cmd.Parameters.AddWithValue("@id", lblid.Text);
            cmd.Parameters.AddWithValue("@nm", lbloldhwnum.Text);
            cmd.Parameters.AddWithValue("@mt", lbloldhwmonth.Text);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lblsthw.Text = dr.GetValue(1).ToString();
                lblresultnote.Text = dr.GetValue(0).ToString();
            }
            Close_sql();
            for (int i = 0; i < lbloldhwans.Text.Length; i++)
            {
                if (lbloldhwans.Text[i] == lblsthw.Text[i])
                {
                    form1.FindControl("btnQ" + (i + 1)).Visible = true;
                    (form1.FindControl("btnQ" + (i + 1)) as Button).BackColor = Color.Green;
                }
                else
                {
                    form1.FindControl("btnQ" + (i + 1)).Visible = true;
                }
            }
            ListBox listdepartment = new ListBox();
            string[] splid = Split(lblid.Text);
            string gid = splid[0] + splid[1] + splid[2];
            double shw = 0, shwen = 0;
            lblsubje2.Text = subjectname(lblsttype.Text);
            lblsubje5.Text = subjectname(lblsttype.Text);
            lblsubje1.Text = "Subject ";
            lblsubje4.Text = "Subject ";
            lblsubjeper1.Text = "Achieved";
            lblsubjeper4.Text = "Level monitoring";
            Open_sql();
            cmd = new SqlCommand("select sum(result) , count (type) from [revison_hw_answers] where ID=@st and [type]=@ty", sqlconn);
            cmd.Parameters.AddWithValue("@st", lblid.Text);
            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                if (dr.GetValue(0).ToString() == "" || dr.GetValue(1).ToString() == "")
                    shw = 0;
                else
                    shw = double.Parse(dr.GetValue(0).ToString());
                shwen = double.Parse(dr.GetValue(1).ToString());
            }
            Close_sql();
            int sumn = 0;
            Open_sql();
            cmd = new SqlCommand("select [HQNhw] from [revison_hw_last_index] where [groupid]= @st and [type]=@ty", sqlconn);
            cmd.Parameters.AddWithValue("@st", lblfid.Text);
            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                if (dr.GetValue(0).ToString() == "")
                    sumn = 1;
                else
                    sumn = int.Parse(dr.GetValue(0).ToString());
            }
            Close_sql();
            double allq = 1;
            Open_sql();
            cmd = new SqlCommand("select count (type) from [revison_hw_data] where groupid=@st and type=@ty", sqlconn);
            cmd.Parameters.AddWithValue("@st", lblfid.Text);
            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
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
            cmd = new SqlCommand("select count (Q_path) from [" + gid + "_examination_Q_data]where department=@ty", sqlconn);
            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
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
            double per = Math.Round((allq * sumn) / (allqe)*100, 2);
            if (per < 100)
                lblsubjeper2.Text = Math.Round(per, 1).ToString() + " %";
            else
                lblsubjeper2.Text = "99.8 %";
            double pera = Math.Round(((shw * sumn / 10) / (sumn * (allq - 1))) * 100, 2);
            if (pera < 100)
                lblsubjeper5.Text = Math.Round(pera, 1).ToString() + " %";
            else
                lblsubjeper5.Text = "99.8 %";
            tbloldhw.Visible = true;
            tblfollow.Visible = true;
        }

        protected void Bq1_Click(object sender, EventArgs e)
        {
            string data = "";
            if (RadioButton1.Checked == true)
                data += "A";
            else if (RadioButton2.Checked == true)
                data += "B";
            else if (RadioButton3.Checked == true)
                data += "C";
            else if (RadioButton4.Checked == true)
                data += "D";
            data += lsclassQ.Items[int.Parse(lblstartQ.Text) - 1].ToString()[lsclassQ.Items[int.Parse(lblstartQ.Text) - 1].ToString().Length - 6].ToString();
            Open_sql();
            cmd = new SqlCommand("UPDATE [dbo].[revison_exam_result] SET [qans" + lblstartQ.Text + "] =@aq,[last_number]=@ln WHERE [id]=@st and [examnumber]=@cl and [type]=@ty", sqlconn);
            cmd.Parameters.AddWithValue("@st", lblid.Text);
            cmd.Parameters.AddWithValue("@cl", lblexamnumber.Text);
            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
            cmd.Parameters.AddWithValue("@ln", int.Parse(lblstartQ.Text) + 1);
            cmd.Parameters.AddWithValue("@aq", data);
            cmd.ExecuteNonQuery();
            Close_sql();
            Bq1.Visible = false;
            RadioButton1.Checked = false;
            RadioButton2.Checked = false;
            RadioButton3.Checked = false;
            RadioButton4.Checked = false;
            if (int.Parse(lblHQN.Text) < int.Parse(lblstartQ.Text) + 1)
                Finsh();
            else
            {
                Imq1.ImageUrl = lsclassQ.Items[int.Parse(lblstartQ.Text)].ToString();
                lblstartQ.Text = (int.Parse(lblstartQ.Text) + 1).ToString();
            }
        }
        protected void Button3_Click(object sender, EventArgs e)
        {
            if ((form1.FindControl("btnQ" + int.Parse(lblQnum.Text)) as Button).BackColor == red && (form1.FindControl("btnQ" + int.Parse(lblQnum.Text)) as Button).BackColor != yellow)
            {
                (form1.FindControl("btnQ" + int.Parse(lblQnum.Text)) as Button).BackColor = green;
            }
        }
        protected void Button2_Click(object sender, EventArgs e)
        {
            if (form1.FindControl("btnQ" + lblQnum.Text).Visible == true && (form1.FindControl("btnQ" + lblQnum.Text) as Button).BackColor == red)
            {
                (form1.FindControl("btnQ" + int.Parse(lblQnum.Text)) as Button).BackColor = yellow;
            }
        }
        private void download(string path)
        {
            string[] spid = op.Splits(lblid.Text);
            string fid = spid[0] + spid[1] + spid[2];
            if (int.Parse(spid[3] + spid[4]) <= 20)
                fid += "A";
            else if (int.Parse(spid[3] + spid[4]) <= 60)
                fid += "B";
            else if (int.Parse(spid[3] + spid[4]) <= 100)
                fid += "C";
            string pin = spid[0] + spid[1] + "\\" + fid + "\\";
            string pout = fid + "_" + lblentclass.Text + "_" + DateTime.Now.Month + ".pdf";
            ////////////
            if (!Directory.Exists(Server.MapPath("~\\PDF\\" + path + "\\recovery\\" + spid[0] + spid[1] + "\\" + fid + "\\")))
                Directory.CreateDirectory(Server.MapPath("~\\PDF\\" + path + "\\recovery\\" + spid[0] + spid[1] + "\\" + fid + "\\"));
            Response.Clear();
            Response.ContentType = "application/octect-stream";
            Response.AppendHeader("content-disposition", "attachment;filename=" + path + "_" + pout);
            Response.TransmitFile(Server.MapPath("~\\PDF\\" + path + "\\recovery\\" + pin) + path + "_" + pout);
            Response.End();
        }
        protected void btndownloadSM_Click(object sender, EventArgs e)
        {
            // Sammary    HW    Examples
            download("Sammary");
        }
        protected void btndownloadHW_Click(object sender, EventArgs e)
        {
            download("HW");
        }
        protected void btndownloadEX_Click(object sender, EventArgs e)
        {
            download("Examples");
        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            Response.Redirect("Puple sheet.aspx");
        }
        protected void RadioButton1_CheckedChanged(object sender, EventArgs e)
        {
            Bq1.Visible = true;
        }
        protected void RadioButton2_CheckedChanged(object sender, EventArgs e)
        {
            Bq1.Visible = true;
        }
        protected void RadioButton3_CheckedChanged(object sender, EventArgs e)
        {
            Bq1.Visible = true;
        }
        protected void RadioButton4_CheckedChanged(object sender, EventArgs e)
        {
            Bq1.Visible = true;
        }


    }
}