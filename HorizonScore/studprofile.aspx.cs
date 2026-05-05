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
using iTextSharp;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Web.UI.Adapters;
using System.Web.UI.HtmlControls;
using operation;

namespace HorizonScore
{
    public partial class studprofile : System.Web.UI.Page
    {
        private static string con = ConfigurationManager.ConnectionStrings["sqlcon"].ConnectionString;
        SqlConnection sqlconn = new SqlConnection(con);
        SqlCommand cmd;
        SqlDataReader dr;
        Opp op = new Opp();
        private Color green = Color.Green;
        private Color yellow = Color.Yellow;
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
        public string getdatetime()
        {
            cmd = new SqlCommand("select GETDATE()", sqlconn);
            Open_sql();
            string x = cmd.ExecuteScalar().ToString();
            Close_sql();
            string[] ti = Split(x);
            string tim = ti[11] + ti[12] + ti[13] + ti[14] + ti[15];
            return tim;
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
       
        public string codeid(string charid)
        {
            string code;
            switch (charid)
            {
                case "0000":
                    code = "0";
                    break;
                case "0001":
                    code = "1";
                    break;
                case "0010":
                    code = "2";
                    break;
                case "0100":
                    code = "3";
                    break;
                case "1000":
                    code = "4";
                    break;
                case "1001":
                    code = "5";
                    break;
                case "1010":
                    code = "6";
                    break;
                case "1100":
                    code = "7";
                    break;
                case "1101":
                    code = "8";
                    break;
                case "1110":
                    code = "9";
                    break;
                case "0002":
                    code = "A";
                    break;
                case "0020":
                    code = "B";
                    break;
                case "0200":
                    code = "C";
                    break;
                case "2000":
                    code = "D";
                    break;
                case "2002":
                    code = "f";
                    break;
                case "2020":
                    code = "g";
                    break;
                case "2200":
                    code = "h";
                    break;
                case "2202":
                    code = "a";
                    break;
                case "2220":
                    code = "e";
                    break;
                case "2222":
                    code = "N";
                    break;
                case "0012":
                    code = "F";
                    break;
                case "0102":
                    code = "AL";
                    break;
                case "1002":
                    code = "CL";
                    break;
                case "0120":
                    code = "ST";
                    break;
                case "1020":
                    code = "DI";
                    break;
                case "1200":
                    code = "SO";
                    break;
                case "0021":
                    code = "APP";
                    break;
                case "0201":
                    code = "GEO";
                    break;
                case "2001":
                    code = "TRG";
                    break;
                case "0210":
                    code = ".";
                    break;
                default:
                    code = "N";
                    break;
            }
            return code;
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
        private void hidetb()
        {
            tblnewhw.Visible = false;
            tbloldhw.Visible = false;
            tblfollow.Visible = false;
            tblclassexam.Visible = false;
            tbldownload.Visible = false;
            tbsammary.Visible = false;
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
                string stage = "-1";
                //try
                //{
             //  Session["idstud"] = "3he29";
                string s = Session["idstud"].ToString();
                string dayy = dateday();
                string monthy = datemon();
                Open_sql();
                cmd = new SqlCommand("SELECT [ID],[Name] FROM [dbo].[student_data] WHERE ID=@st", sqlconn);
                cmd.Parameters.AddWithValue("@st", s);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Label4.Text = dr.GetValue(0).ToString();

                    Label3.Text = dr.GetValue(1).ToString();
                }
                Close_sql();
                string[] spid = Split(s);
                string fid = spid[0] + spid[1] + spid[2];
                if (int.Parse(spid[3] + spid[4]) <= 20)
                    fid += "A";
                else if (int.Parse(spid[3] + spid[4]) <= 60)
                    fid += "B";
                else if (int.Parse(spid[3] + spid[4]) <= 100)
                    fid += "C";
                lblfid.Text = fid;
                Open_sql();
                cmd = new SqlCommand("SELECT classtype FROM [dbo].[class_index_inc] where [groupid]=@st and indx='0'", sqlconn);
                cmd.Parameters.AddWithValue("@st", fid);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lblsttype.Text = dr.GetValue(0).ToString();
                }
                Close_sql();
                Open_sql();
                string asd = "";
                cmd = new SqlCommand("select [main_Rec] ,[oldhwnum],[oldhwmonth] from [st_increment] where [groupid]=@st and [classtype] = @tp", sqlconn);
                cmd.Parameters.AddWithValue("@st", fid);
                cmd.Parameters.AddWithValue("@tp", lblsttype.Text);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    asd = dr.GetValue(0).ToString();
                    lblohwnr.Text = dr.GetValue(1).ToString();
                    lblohwmn.Text = dr.GetValue(2).ToString();
                }
                Close_sql();
                if (asd =="R")
                {
                    Response.Redirect("Recovery_ST.aspx");
                }
                Open_sql();
                cmd = new SqlCommand("SELECT [stage] FROM [dbo].[st_stages_increment] where [stid]=@st", sqlconn);
                cmd.Parameters.AddWithValue("@st", Label4.Text);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    stage = dr.GetValue(0).ToString();
                }
                Close_sql();
                int classinc = 0;
                string classls = "N";
                string mr = "N";
                Open_sql();
                cmd = new SqlCommand("SELECT [inc_cheak],[classlessons],[main_Rec] FROM [dbo].[st_increment] where [groupid]=@st and [classtype]=@dt", sqlconn);
                cmd.Parameters.AddWithValue("@st", fid);
                cmd.Parameters.AddWithValue("@dt", lblsttype.Text);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    classinc = int.Parse(dr.GetValue(0).ToString());
                    classls = dr.GetValue(1).ToString();
                    mr = dr.GetValue(2).ToString();
                }
                Close_sql();
                if (mr != "N" || mr != "R") { goto h; }
                else
                {
                ///////////////// load puple sheet////////////////////////////
                ////////////////
                if (classinc == 1)
                {
                    string prmn = DateTime.Now.AddMonths(-1).Month.ToString().ToLower(); int clss = 0;
                /*    Open_sql();
                    cmd = new SqlCommand("select top 1(hwnum) from [HW_data] where [month]='" + prmn + "' and [groupid]='" + lblfid.Text + "'order by [hwnum] desc", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        clss = int.Parse(dr.GetValue(0).ToString());
                    }
                    Close_sql();*/
                    int qa = clss; string et = ""; string er = Convert.ToString(qa); string mn = DateTime.Now.AddMonths(-1).Month.ToString();
                   
                    Open_sql();
                    cmd = new SqlCommand("select type from [st_HW_data] where [ID]='" + Label4.Text + "' and [hwnum]='" + lblohwnr.Text + "' and [month]= '" + lblohwmn.Text + "' ", sqlconn);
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
                    cmd = new SqlCommand("select type from [st_HW_data] where [ID]='" + Label4.Text + "' and [hwnum]='" + lblohwnr.Text + "' and [month]= '" + lblohwmn.Text + "' ", sqlconn);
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
                if (mr != "N")
                {
                    Response.Redirect("Recovery_ST.aspx");
                }
                if (classls != "N")
                {
                    lblclassnum.Text = "Session ( " + classinc + " )";
                    lblentclass.Text = classinc.ToString();
                    if (stage == "4")
                        goto Out4;
                    else
                        goto h;
                }
                }
                ///////////////////////////////////
            h:
              /*  int class1 = 0, class2 = 0,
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
                Close_sql();*/
                int month = Convert.ToInt16(lblohwmn.Text);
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
            if (classinc != 0 )
                {
                    lblclassnum.Text = "Session ( " + classinc + " )";
                    lblentclass.Text = classinc.ToString();
                    Open_sql();
                    cmd = new SqlCommand("UPDATE [dbo].[class_exam_sitting] SET [incr] =@inc    WHERE [groupid]=@st", sqlconn);
                    cmd.Parameters.AddWithValue("@st", fid);
                    cmd.Parameters.AddWithValue("@inc", classinc );
                    cmd.ExecuteNonQuery();
                    Close_sql();
                  
                }

                else if (month != DateTime.Now.Month)
                {
                    Open_sql();
                    cmd = new SqlCommand("UPDATE [dbo].[class_exam_sitting] SET [incr] =@inc  WHERE [groupid]=@st", sqlconn);
                    cmd.Parameters.AddWithValue("@st", fid);
                    cmd.Parameters.AddWithValue("@inc", classinc );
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
            /////////////////////////
            Out:

                //////////////////////////
                int incr = 1;
                Open_sql();
                cmd = new SqlCommand("SELECT TOP 2 [hwnum],[month],[type],[units],[hwanswer] FROM [dbo].[hw_data] where [groupid]=@st ORDER BY [year] DESC,[month] DESC, [hwnum] desc", sqlconn);
                cmd.Parameters.AddWithValue("@st", fid);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    if (incr == 2)
                    {
                        lbloldhwnum.Text = dr.GetValue(0).ToString();
                        lbloldhwmonth.Text = dr.GetValue(1).ToString();
                        lbloldhwtype.Text = dr.GetValue(2).ToString();
                        lbloldhwunit.Text = dr.GetValue(3).ToString();
                        lbloldhwans.Text = dr.GetValue(4).ToString();
                    }
                    else
                        incr++;
                }
                Close_sql();
            //}
            //catch
            //{
            //    Response.Redirect("Log_in.aspx");
            //}
            Out4:
                hidetb();
                if (int.Parse(stage) < 0)
                {
                    Open_sql();
                    cmd = new SqlCommand("INSERT INTO [dbo].[st_stages_increment] ([stid],[groupid]) VALUES (@id,@st)", sqlconn);
                    cmd.Parameters.AddWithValue("@id", Label4.Text);
                    cmd.Parameters.AddWithValue("@st", lblfid.Text);
                    try
                    {
                        cmd.ExecuteNonQuery();
                    }
                    catch { }
                    Close_sql();
                    load_sammary_imge_to_btns();
                }
                else if (int.Parse(stage) == 0)
                {
                    tblnewhw.Visible = true;
                }
                else if (int.Parse(stage) == 1)
                {
                    load_hw_imge_to_btns();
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
            }
        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            string dayy = dateday();
            string monthy = datemon();
            lblerrornewhw0.Visible = false;
            //string stid = Session["idstud"].ToString();
            string[] spid = Split(Label4.Text);
            string fid = spid[0] + spid[1] + spid[2];
            if (int.Parse(spid[3] + spid[4]) <= 20)
                fid += "A";
            else if (int.Parse(spid[3] + spid[4]) <= 60)
                fid += "B";
            else if (int.Parse(spid[3] + spid[4]) <= 100)
                fid += "C";
            //(form1.FindControl("btnQ" + qsp[0]) as Button).ToolTip = i.ToString();
            /////////////////////////////add text to server
            /*if (FileUpload1.HasFile)
            {
                /*string[] name = FileUpload1.PostedFile.FileName.Split('.');
                string fe = Path.GetExtension(FileUpload1.PostedFile.FileName);
                if (fe.ToLower() == ".xmlt")
                {
                    if (!Directory.Exists(Server.MapPath("~\\HWdata")))
                        Directory.CreateDirectory(Server.MapPath("~\\HWdata"));
                    FileUpload1.PostedFile.SaveAs(Server.MapPath("~\\HWdata\\") + Label4.Text + "_HW" + fe);
                }
                else
                    lblerrornewhw.Visible = true;
                //////////////////////convert code to text
                string x = Server.MapPath("~\\HWdata\\") + Label4.Text + "_HW" + fe;
                string fr = File.ReadAllText(x);
                string s = "", hwuncode = "";
                int j = 1;
                string[] splithwcode = Split(fr);
                for (int i = 0; i < splithwcode.Length; i++)
                {
                    s += splithwcode[i];
                    if (j == 4)
                    {
                        hwuncode += codeid(s);
                        s = "";
                        j = 0;
                    }
                    j++;
                }
                string[] h1 = hwuncode.Split('.');
                string[] hwans = Split(h1[0]);
                string cheakid = Split(h1[1])[0] + Split(h1[1])[1] + Split(h1[1])[2] + Split(h1[1])[3] + Split(h1[1])[4];
                if (cheakid != Label4.Text)
                {
                    lblerrornewhw.Visible = false;
                    goto Outbtn;
                }*/
            string answersradio = "";
            for (int i = 1; i < 101; i++)
            {
                if ((radiobody.FindControl("hwa" + i) as RadioButton).Checked)
                    answersradio += "A";
                else if ((radiobody.FindControl("hwb" + i) as RadioButton).Checked)
                    answersradio += "B";
                else if ((radiobody.FindControl("hwc" + i) as RadioButton).Checked)
                    answersradio += "C";
                else if ((radiobody.FindControl("hwd" + i) as RadioButton).Checked)
                    answersradio += "D";
                else
                    answersradio += "N";
            }
            answersradio += "NNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNN";
            string[] hwans = Split(answersradio);
            /////////////////correct hw
            string answers = lbloldhwans.Text;
            string[] splans = Split(answers);
            ListBox lQpath = new ListBox();
            for (int i = 1; i <= 100; i++)
            {
                Open_sql();
                cmd = new SqlCommand("SELECT [Q" + i + "] FROM [dbo].[hw_data] where [month]=@mn and [hwnum]=@hwnum and [groupid]=@st and [type]=@ty", sqlconn);
                cmd.Parameters.AddWithValue("@st", fid);
                cmd.Parameters.AddWithValue("@hwnum", lbloldhwnum.Text);
                cmd.Parameters.AddWithValue("@mn", lbloldhwmonth.Text);
                cmd.Parameters.AddWithValue("@ty", lbloldhwtype.Text);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    if (dr.GetValue(0).ToString() != "N")
                        lQpath.Items.Add(dr.GetValue(0).ToString());
                }
                Close_sql();
            }
            /////////////////correct hw
            string wrongres = "";
            string correctres = "";
            string qpath = "";
            int sum = 0;
            int wrong = 0;
            int step = 0;
            int wq = 0;
            for (int i = 0; i < splans.Length; i++)
            {
                if (step >= hwans.Length)
                    break;
                if (splans[i] != "F" && hwans[step] != "F")
                {
                    if (splans[i] == hwans[step])
                    {
                        sum++;
                    }
                    else
                    {
                        wrongres += (wq + 1) + "-" + hwans[step] + "*";
                        correctres += splans[i] + "*";
                        qpath += lQpath.Items[wq] + "*";
                        wrong++;
                    }
                    wq++;
                    step++;
                }
                else if (splans[i] != "F" && hwans[step] == "F")
                {
                    i++;
                    step += int.Parse(hwans[step + 1]) + 1;
                    wrong++;
                    qpath += lQpath.Items[wq] + "*";
                    wrongres += (wq + 1) + "-N*";
                    correctres += splans[i] + "*";
                    wq++;
                }
                else if (splans[i] == "F" && hwans[step] != "F")
                {
                    step++;
                    wrong++;
                    wrongres += (wq + 1) + "-";
                    i++;
                    int inc = 0;
                    for (int l = 0; l < int.Parse(splans[i]); l++)
                    {
                        inc++;
                        wrongres += "N";
                        correctres += splans[i + inc];
                    }
                    i += inc;
                    wrongres += "*";
                    correctres += "*";
                    qpath += lQpath.Items[wq] + "*";
                    wq++;
                }
                else if (splans[i] == "F" && hwans[step] == "F")
                {
                    i = +2;
                    step = +2;
                    int newwrong = 0;
                    string allhw = "";
                    string allans = "";
                    for (int newi = 0; newi < int.Parse(splans[i - 1]); newi++)
                    {
                        if (splans[i] == hwans[step])
                        {
                            sum++;
                        }
                        else
                        {
                            wrong++;
                            newwrong++;
                        }
                        allans += splans[i];
                        allhw += hwans[step];
                        step++; i++;
                    }
                    if (newwrong > 0)
                    {
                        qpath += lQpath.Items[wq] + "*";
                        wrongres += (wq + 1) + "-" + allhw + "*";
                        correctres += allans + "*";
                    }
                    wq++;
                }
            }
            double res = Math.Round((double)(sum * 10) / (sum + wrong), 2);
            /////////////////save data
            try
            {
                Open_sql();
                cmd = new SqlCommand("INSERT INTO [dbo].[st_HW_data] ([ID],[hwnum],[month],[result],[correct],[wrong],[wrong_path],[wrongresult],[type],[groupid]) VALUES (@st,@inc,@mn,@res,@cr,@wr,@path,@wrres,@ty,@id)", sqlconn);
                cmd.Parameters.AddWithValue("@st", Label4.Text);
                cmd.Parameters.AddWithValue("@id", lblfid.Text);
                cmd.Parameters.AddWithValue("@inc", lbloldhwnum.Text);
                cmd.Parameters.AddWithValue("@mn", lbloldhwmonth.Text);
                cmd.Parameters.AddWithValue("@res", res.ToString());
                cmd.Parameters.AddWithValue("@cr", correctres);
                cmd.Parameters.AddWithValue("@wr", wrongres);
                cmd.Parameters.AddWithValue("@path", qpath);
                cmd.Parameters.AddWithValue("@wrres", wrong);
                cmd.Parameters.AddWithValue("@ty", lbloldhwtype.Text);
                cmd.ExecuteNonQuery();
                Close_sql();
            }
            catch
            {
                Open_sql();
                cmd = new SqlCommand("UPDATE [dbo].[st_HW_data] SET [result] =@res,[correct] =@cr,[wrong] =@wr,[wrong_path] =@path,[wrongresult] =@wrres WHERE [ID] =@st and [hwnum] =@inc and [month] =@mn and [type] =@ty and [groupid] =@id", sqlconn);
                cmd.Parameters.AddWithValue("@st", Label4.Text);
                cmd.Parameters.AddWithValue("@id", lblfid.Text);
                cmd.Parameters.AddWithValue("@inc", lbloldhwnum.Text);
                cmd.Parameters.AddWithValue("@mn", lbloldhwmonth.Text);
                cmd.Parameters.AddWithValue("@res", res.ToString());
                cmd.Parameters.AddWithValue("@cr", correctres);
                cmd.Parameters.AddWithValue("@wr", wrongres);
                cmd.Parameters.AddWithValue("@path", qpath);
                cmd.Parameters.AddWithValue("@wrres", wrong);
                cmd.Parameters.AddWithValue("@ty", lbloldhwtype.Text);
                cmd.ExecuteNonQuery();
                Close_sql();
            }
            
            //----------------
            if (int.Parse(lblentclass.Text) >= 1 && int.Parse(lblentclass.Text) <= 10)
            {
                Open_sql();
                cmd = new SqlCommand("UPDATE [dbo].[" + monthyf(int.Parse(monthy)) + "_Data] SET [HW" + (int.Parse(lblentclass.Text)) + "] =@rs WHERE [ID]=@st", sqlconn);
                cmd.Parameters.AddWithValue("@st", Label4.Text);
                cmd.Parameters.AddWithValue("@rs", res.ToString());
                cmd.ExecuteNonQuery();
                Close_sql();
            }
            /////////////////delete file
            //File.Delete(Server.MapPath("~\\HWdata\\") + Label4.Text + "_HW" + "_" + fe);
            ///////////////////next form
            for (int i = 1; i < 101; i++)
            {
                (radiobody.FindControl("hwa" + i) as RadioButton).Checked = false;
                (radiobody.FindControl("hwb" + i) as RadioButton).Checked = false;
                (radiobody.FindControl("hwc" + i) as RadioButton).Checked = false;
                (radiobody.FindControl("hwd" + i) as RadioButton).Checked = false;
            }
            lblerrornewhw1.Visible = true;
            tblnewhw.Visible = false;
        Outbtn:
            { }
        }
        private void load_class_imge_to_btns()
        {
            Open_sql(); string mot = "";
            cmd = new SqlCommand("select [month] from [class_exam_sitting] where [groupid]='" + lblfid.Text + "'", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                mot = dr.GetValue(0).ToString();
            }
            Close_sql();
            hidetb();
            string[] spid = Split(Label4.Text);
            string fid = spid[0] + spid[1] + spid[2];
            if (int.Parse(spid[3] + spid[4]) <= 20)
                fid += "A";
            else if (int.Parse(spid[3] + spid[4]) <= 60)
                fid += "B";
            else if (int.Parse(spid[3] + spid[4]) <= 100)
                fid += "C";
            string cheak = "N", lastnum = "";
            /////////////
            Open_sql();
            cmd = new SqlCommand("SELECT [oldhwnum],[oldhwmonth] FROM [dbo].[st_increment] WHERE [groupid]=@st and [classtype]=@dt", sqlconn);
            cmd.Parameters.AddWithValue("@st", lblfid.Text);
            cmd.Parameters.AddWithValue("@dt", lblsttype.Text);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lbloldhwrevnum.Text = dr.GetValue(0).ToString();
                lbloldhwrevmonth.Text = dr.GetValue(1).ToString();
            }
            ///////////////////////////
            Open_sql();
            cmd = new SqlCommand("SELECT [last_number],[allq] FROM [dbo].[class_data_result] where [id]=@st and [num]=@cl and [month]=@mn and [type]=@ty", sqlconn);
            cmd.Parameters.AddWithValue("@st", Label4.Text);
            cmd.Parameters.AddWithValue("@cl", lblentclass.Text);
            cmd.Parameters.AddWithValue("@mn", mot);
            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                cheak = dr.GetValue(0).ToString();
                lastnum = dr.GetValue(0).ToString();
                lblHQN.Text = dr.GetValue(1).ToString();
            }
            Close_sql();
            if (cheak == "N")
            {
                /////////////////
                string classunit = "";
                Open_sql();
                cmd = new SqlCommand("SELECT [units] FROM [dbo].[hw_data] where [groupid]=@st and [hwnum]=@hn and [type]=@ty and [month]=@mn", sqlconn);
                cmd.Parameters.AddWithValue("@st", fid);
                cmd.Parameters.AddWithValue("@hn", lbloldhwrevnum.Text);
                cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                cmd.Parameters.AddWithValue("@mn", lbloldhwrevmonth.Text);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    classunit = dr.GetValue(0).ToString();
                }
                Close_sql();
                if (classunit == "") 
                {
                    Open_sql();
                    cmd = new SqlCommand("SELECT top 2[hwnum], [units] FROM [dbo].[hw_data] where [groupid]=@st and [type]=@ty order by month desc ,  hwnum  desc", sqlconn);
                    cmd.Parameters.AddWithValue("@st", fid);
                    cmd.Parameters.AddWithValue("@hn", lbloldhwrevnum.Text);
                    cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                    cmd.Parameters.AddWithValue("@mn", lbloldhwrevmonth.Text);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        classunit = dr.GetValue(1).ToString();
                    }
                    Close_sql();
                }
                
                
                    classunit = classunit.Remove(classunit.Length - 1);
                    for (int i = 0; i < classunit.Split('*').Length; i++)
                    {
                        listclassunits.Items.Add(classunit.Split('*')[i]);
                    }
                    //////////////////////////////////
                    string commnd = "SELECT TOP 12 [Q_path] FROM [dbo].[" + spid[0] + spid[1] + spid[2] + "_class_Q_data] where [department]=@dp and ( ";
                    ListBox lnew = new ListBox();
                    for (int i = 0; i < listclassunits.Items.Count; i++)
                    {
                        double unt = 0;
                        Open_sql();
                        cmd = new SqlCommand("SELECT [persent] FROM [dbo].[lesson_progress] where [groupid]=@st and [unit]=@qu and [type]=@ty", sqlconn);
                        cmd.Parameters.AddWithValue("@st", fid);
                        cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                        cmd.Parameters.AddWithValue("@qu", listclassunits.Items[i].ToString());
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            unt = double.Parse(dr.GetValue(0).ToString());
                        }
                        Close_sql();
                        if (unt >= 60)
                        {
                            lnew.Items.Add(listclassunits.Items[i].ToString());
                        }
                    }
                    if (lnew.Items.Count == 0)
                    {
                        commnd += "[Q_unit]<'" + classunit.Split('*')[0] + "' ) order by newid()";
                    }
                    else if (lnew.Items.Count == 1)
                    {
                        commnd += "[Q_unit]='" + lnew.Items[0].ToString() + "' ) order by newid()";
                    }
                    else if (lnew.Items.Count == 2)
                    {
                        commnd += "[Q_unit]= '" + lnew.Items[0].ToString() + "' or [Q_unit]= '" + lnew.Items[1].ToString() + "' ) order by newid()";
                    }
                    else if (lnew.Items.Count == 3)
                    {
                        commnd += "[Q_unit]= '" + lnew.Items[0].ToString() + "' or [Q_unit]= '" + lnew.Items[1].ToString() + "' or [Q_unit]= '" + lnew.Items[2].ToString() + "' ) order by newid()";
                    }
                    else if (lnew.Items.Count == 4)
                    {
                        commnd += "[Q_unit]= '" + lnew.Items[0].ToString() + "' or [Q_unit]= '" + lnew.Items[1].ToString() + "' or [Q_unit]= '" + lnew.Items[2].ToString() + "' or [Q_unit]= '" + lnew.Items[3].ToString() + "' ) order by newid()";
                    }
                    Open_sql();
                    cmd = new SqlCommand(commnd, sqlconn);
                    cmd.Parameters.AddWithValue("@dp", lblsttype.Text);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        lclasspath.Items.Add(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                    //////////////////////////////// add to sql
                    Open_sql();
                    cmd = new SqlCommand("INSERT INTO [dbo].[class_data_result] ([id],[num],[month],[type],[allq],[timer]) VALUES (@st,@cl,@mn,@ty,@aq,@ti)", sqlconn);
                    cmd.Parameters.AddWithValue("@st", Label4.Text);
                    cmd.Parameters.AddWithValue("@cl", lblentclass.Text);
                    cmd.Parameters.AddWithValue("@mn", mot);
                    cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                    cmd.Parameters.AddWithValue("@aq", lclasspath.Items.Count);
                    cmd.Parameters.AddWithValue("@ti", "N");
                    cmd.ExecuteNonQuery();
                    Close_sql();
                    for (int i = 1; i <= lclasspath.Items.Count; i++)
                    {
                        Open_sql();
                        cmd = new SqlCommand("UPDATE [dbo].[class_data_result] SET [qpath" + i + "] =@aq WHERE [id]=@st and [num]=@cl and [month]=@mn and [type]=@ty", sqlconn);
                        cmd.Parameters.AddWithValue("@st", Label4.Text);
                        cmd.Parameters.AddWithValue("@cl", lblentclass.Text);
                        cmd.Parameters.AddWithValue("@mn", mot);
                        cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                        cmd.Parameters.AddWithValue("@aq", lclasspath.Items[i - 1].ToString());
                        cmd.ExecuteNonQuery();
                        Close_sql();
                    }
                    lblHQN.Text = lclasspath.Items.Count.ToString();
                    Imq1.ImageUrl = lclasspath.Items[0].ToString();
                    lblstartQ.Text = "1";
                    // Timerr.Enabled = true;
                    tblclassexam.Visible = true;
                }
           
            else
            {
                lclasspath.Items.Clear();
                for (int i = 1; i <= int.Parse(lblHQN.Text); i++)
                {
                    Open_sql();
                    cmd = new SqlCommand("SELECT [qpath" + i + "] FROM [dbo].[class_data_result] where [id]=@st and [num]=@cl and [month]=@mn and [type]=@ty", sqlconn);
                    cmd.Parameters.AddWithValue("@st", Label4.Text);
                    cmd.Parameters.AddWithValue("@cl", lblentclass.Text);
                    cmd.Parameters.AddWithValue("@mn", mot);
                    cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        lclasspath.Items.Add(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                }
                if (int.Parse(lastnum) > int.Parse(lblHQN.Text))
                {
                    Finsh();
                    Bq2.Visible = true;
                }
                else
                {
                    Imq1.ImageUrl = lclasspath.Items[int.Parse(lastnum) - 1].ToString();
                    lblstartQ.Text = lastnum;
                    //Timerr.Enabled = true;
                    hidetb();
                    tblclassexam.Visible = true;
                    UpdatePanel2.Update();
                }
            }
        }
        private void load_hw_imge_to_btns()
        { 
            hidetb();
        backhwview:
            double result = 0;
            string correctdata = "", wrongdata = "", pathdata = "N";
            Open_sql();
            cmd = new SqlCommand("SELECT [oldhwnum],[oldhwmonth] FROM [dbo].[st_increment] where [groupid]=@st and [classtype]=@ty", sqlconn);
            cmd.Parameters.AddWithValue("@st", lblfid.Text);
            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lbloldhwrevnum.Text = dr.GetValue(0).ToString();
                lbloldhwrevmonth.Text = dr.GetValue(1).ToString();
            }
            Close_sql();
            Open_sql();
            cmd = new SqlCommand("SELECT TOP 1 [result],[correct],[wrong],[wrong_path],[wrongresult] FROM [dbo].[st_HW_data] where [ID]=@st and [type]=@ty and [hwnum]=@ohw and [month]=@omn ORDER BY [year] DESC,[month] DESC, [hwnum] DESC", sqlconn);
            cmd.Parameters.AddWithValue("@st", Label4.Text);
            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
            cmd.Parameters.AddWithValue("@ohw", lbloldhwrevnum.Text);
            cmd.Parameters.AddWithValue("@omn", lbloldhwrevmonth.Text);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                result = Math.Round((double.Parse(dr.GetValue(0).ToString()) / (double.Parse(dr.GetValue(0).ToString()) + double.Parse(dr.GetValue(4).ToString()))), 2);
                correctdata = dr.GetValue(1).ToString();
                wrongdata = dr.GetValue(2).ToString();
                pathdata = dr.GetValue(3).ToString();
            }
            Close_sql();
            if (correctdata == "")
            {
                string ans2 = "";
                ListBox lQpath = new ListBox();
                for (int i = 1; i <= 100; i++)
                {
                    Open_sql();
                    cmd = new SqlCommand("SELECT [Q" + i + "] FROM [dbo].[hw_data] where [month]=@mn and [hwnum]=@hwnum and [groupid]=@st and [type]=@ty", sqlconn);
                    cmd.Parameters.AddWithValue("@st", lblfid.Text);
                    cmd.Parameters.AddWithValue("@hwnum", lbloldhwrevnum.Text);
                    cmd.Parameters.AddWithValue("@mn", lbloldhwrevmonth.Text);
                    cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        if (dr.GetValue(0).ToString() != "N")
                            lQpath.Items.Add(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                }
                Open_sql();
                cmd = new SqlCommand("SELECT [hwanswer] FROM [dbo].[hw_data] where [month]=@mn and [hwnum]=@hwnum and [groupid]=@st and [type]=@ty", sqlconn);
                cmd.Parameters.AddWithValue("@st", lblfid.Text);
                cmd.Parameters.AddWithValue("@hwnum", lbloldhwrevnum.Text);
                cmd.Parameters.AddWithValue("@mn", lbloldhwrevmonth.Text);
                cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    ans2 = dr.GetValue(0).ToString();
                }
                Close_sql();
                string[] splans = Split(ans2);
                string wrongres = "";
                string correctres = "";
                string qpath = "";
                int sum = 0;
                int wrong = 0;
                int step = 0;
                int wq = 0;
                string hwans2 = "NNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNN";
                string[] hwans = Split(hwans2);
                for (int i = 0; i < splans.Length; i++)
                {
                    if (step >= hwans.Length)
                        break;
                    if (splans[i] != "F" && hwans[step] != "F")
                    {
                        if (splans[i] == hwans[step])
                        {
                            sum++;
                        }
                        else
                        {
                            wrongres += (wq + 1) + "-" + hwans[step] + "*";
                            correctres += splans[i] + "*";
                            qpath += lQpath.Items[wq] + "*";
                            wrong++;
                        }
                        wq++;
                        step++;
                    }
                    else if (splans[i] != "F" && hwans[step] == "F")
                    {
                        i++;
                        step += int.Parse(hwans[step + 1]) + 1;
                        wrong++;
                        qpath += lQpath.Items[wq] + "*";
                        wrongres += (wq + 1) + "-N*";
                        correctres += splans[i] + "*";
                        wq++;
                    }
                    else if (splans[i] == "F" && hwans[step] != "F")
                    {
                        step++;
                        wrong++;
                        wrongres += (wq + 1) + "-";
                        i++;
                        int inc = 0;
                        for (int l = 0; l < int.Parse(splans[i]); l++)
                        {
                            inc++;
                            wrongres += "N";
                            correctres += splans[i + inc];
                        }
                        i += inc;
                        wrongres += "*";
                        correctres += "*";
                        qpath += lQpath.Items[wq] + "*";
                        wq++;
                    }
                    else if (splans[i] == "F" && hwans[step] == "F")
                    {
                        i = +2;
                        step = +2;
                        int newwrong = 0;
                        string allhw = "";
                        string allans = "";
                        for (int newi = 0; newi < int.Parse(splans[i - 1]); newi++)
                        {
                            if (splans[i] == hwans[step])
                            {
                                sum++;
                            }
                            else
                            {
                                wrong++;
                                newwrong++;
                            }
                            allans += splans[i];
                            allhw += hwans[step];
                            step++; i++;
                        }
                        if (newwrong > 0)
                        {
                            qpath += lQpath.Items[wq] + "*";
                            wrongres += (wq + 1) + "-" + allhw + "*";
                            correctres += allans + "*";
                        }
                        wq++;
                    }
                }
                double res = Math.Round((double)(sum * 10) / (sum + wrong), 2);
                /////////////////save data
                Open_sql();
                cmd = new SqlCommand("INSERT INTO [dbo].[st_HW_data] ([ID],[hwnum],[month],[result],[correct],[wrong],[wrong_path],[wrongresult],[type],[groupid]) VALUES (@st,@inc,@mn,@res,@cr,@wr,@path,@wrres,@ty,@id)", sqlconn);
                cmd.Parameters.AddWithValue("@st", Label4.Text);
                cmd.Parameters.AddWithValue("@id", lblfid.Text);
                cmd.Parameters.AddWithValue("@inc", lbloldhwrevnum.Text);
                cmd.Parameters.AddWithValue("@mn", lbloldhwrevmonth.Text);
                cmd.Parameters.AddWithValue("@res", res.ToString());
                cmd.Parameters.AddWithValue("@cr", correctres);
                cmd.Parameters.AddWithValue("@wr", wrongres);
                cmd.Parameters.AddWithValue("@path", qpath);
                cmd.Parameters.AddWithValue("@wrres", wrong);
                cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                cmd.ExecuteNonQuery();
                Close_sql();
                goto backhwview;
            }
            else
            {
                if (correctdata.Length > 0)
                    correctdata = correctdata.Remove(correctdata.Length - 1);
                if (wrongdata.Length > 0)
                    wrongdata = wrongdata.Remove(wrongdata.Length - 1);
                if (pathdata.Length > 0)
                    pathdata = pathdata.Remove(pathdata.Length - 1);
                if (pathdata == "N" || pathdata == "")
                    load_class_imge_to_btns();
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
                            (form1.FindControl("btnQ" + qsp[0]) as Button).ToolTip = i.ToString();
                            lcrorect.Items.Add(correct[i]);
                            lwrong.Items.Add(qsp[1]);
                            lpath.Items.Add(path[i]);
                        }
                    }
                    tbloldhw.Visible = true;
                    tblfollow.Visible = true;
                }
            }
            ListBox listdepartment = new ListBox();
            string[] splid = Split(Label4.Text);
            string gid = splid[0] + splid[1] + splid[2];
                 double shw = 0, shwen = 0;
                lblsubje2.Text = subjectname(lblsttype.Text);
                lblsubje5.Text = subjectname(lblsttype.Text);
                lblsubje1.Text = "Subject "; 
                lblsubje4.Text = "Subject ";
               lblsubjeper1.Text="Achieved";
                lblsubjeper4.Text="Level monitoring";
                Open_sql();
                cmd = new SqlCommand("select sum(result) , count (type)  from [st_HW_data] where ID=@st and [type]=@ty", sqlconn);
                cmd.Parameters.AddWithValue("@st", Label4.Text);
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
                cmd = new SqlCommand("select [num] from [group_hw_number] where classid=@st and type=@ty", sqlconn);
                cmd.Parameters.AddWithValue("@st", gid);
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
                cmd = new SqlCommand("select count (type) from [hw_data] where groupid=@st and type=@ty", sqlconn);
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
                cmd = new SqlCommand("select count (Q_path) from [" + gid + "_hw_Q_data]where department=@ty", sqlconn);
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
                double pera = Math.Round(((shw * sumn / 10) / (sumn * (allq-1))) * 100, 2);
                if (pera < 100)
                    lblsubjeper5.Text = Math.Round(pera, 1).ToString() + " %";
                else
                    lblsubjeper5.Text = "99.8 %";

        }
        private void load_sammary_imge_to_btns()
        {
            hidetb();
            string[] spid = Split(Label4.Text);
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
            cmd.Parameters.AddWithValue("@hn", lblentclass.Text);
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
            Timersammary.Enabled = true;
        }
        private void btn_run(int num)
        {
            Image1.ImageUrl = lpath.Items[int.Parse((form1.FindControl("btnQ" + num) as Button).ToolTip)].ToString();
            lblQnum.Text = num.ToString();
            if (lcrorect.Items[int.Parse((form1.FindControl("btnQ" + num) as Button).ToolTip)].ToString().Length == 1)
            {
                lblresultcorect.Text = "Correct answer is " + lcrorect.Items[int.Parse((form1.FindControl("btnQ" + num) as Button).ToolTip)].ToString();
                lblresultrwong.Text = "Your answer is " + lwrong.Items[int.Parse((form1.FindControl("btnQ" + num) as Button).ToolTip)].ToString();
            }
            else if (lcrorect.Items[int.Parse((form1.FindControl("btnQ" + num) as Button).ToolTip)].ToString().Length > 1)
            {
                lblresultcorect.Text = "Correct answer is \n";
                lblresultrwong.Text = "Your answer is \n";
                int i = 1;
                while (i <= lcrorect.Items[int.Parse((form1.FindControl("btnQ" + num) as Button).ToolTip)].ToString().Length)
                {
                    lblresultcorect.Text = i + " : " + lcrorect.Items[int.Parse((form1.FindControl("btnQ" + num) as Button).ToolTip)].ToString()[i - 1];
                    lblresultrwong.Text = i + " : " + lwrong.Items[int.Parse((form1.FindControl("btnQ" + num) as Button).ToolTip)].ToString()[i - 1];
                    i++;
                    if (i <= lcrorect.Items[int.Parse((form1.FindControl("btnQ" + num) as Button).ToolTip)].ToString().Length)
                    {
                        lblresultcorect.Text = " , ";
                        lblresultrwong.Text = " , ";
                    }
                }
            }
        }
        protected void Button3_Click(object sender, EventArgs e)
        {
            if ((form1.FindControl("btnQ" + int.Parse(lblQnum.Text)) as Button).BackColor == red && (form1.FindControl("btnQ" + int.Parse(lblQnum.Text)) as Button).BackColor != yellow)
            {
                Open_sql();
                cmd = new SqlCommand("INSERT INTO [dbo].[st_hw_data_rev] ([ID],[month],[hwnum],[be_correct],[Qnum],[type]) VALUES (@st,@mn,@inc,@cr,@qn,@ty)", sqlconn);
                cmd.Parameters.AddWithValue("@st", Label4.Text);
                cmd.Parameters.AddWithValue("@inc", lbloldhwrevnum.Text);
                cmd.Parameters.AddWithValue("@cr", lpath.Items[int.Parse((form1.FindControl("btnQ" + int.Parse(lblQnum.Text)) as Button).ToolTip)].ToString());
                cmd.Parameters.AddWithValue("@qn", lblQnum.Text);
                cmd.Parameters.AddWithValue("@mn", lbloldhwrevmonth.Text);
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
        protected void Button2_Click(object sender, EventArgs e)
        {

            if (form1.FindControl("btnQ" + lblQnum.Text).Visible == true && (form1.FindControl("btnQ" + lblQnum.Text) as Button).BackColor == red)
            {
                Open_sql();
                cmd = new SqlCommand("INSERT INTO [dbo].[st_hw_data_rev] ([ID],[month],[hwnum],[be_stady],[Qnum],[type]) VALUES (@st,@mn,@inc,@cr,@qn,@ty)", sqlconn);
                cmd.Parameters.AddWithValue("@st", Label4.Text);
                cmd.Parameters.AddWithValue("@inc", lbloldhwrevnum.Text);
                cmd.Parameters.AddWithValue("@cr", lpath.Items[int.Parse((form1.FindControl("btnQ" + int.Parse(lblQnum.Text)) as Button).ToolTip)].ToString());
                cmd.Parameters.AddWithValue("@qn", lblQnum.Text);
                cmd.Parameters.AddWithValue("@mn", lbloldhwrevmonth.Text);
                cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                try
                {
                    cmd.ExecuteNonQuery();
                }
                catch { }
                Close_sql();
                (form1.FindControl("btnQ" + int.Parse(lblQnum.Text)) as Button).BackColor = yellow;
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
        protected void btndownload_Click(object sender, EventArgs e)
        {
            Open_sql(); string mot = "";
            cmd = new SqlCommand("select [month] from [class_exam_sitting] where [groupid]='" + lblfid.Text + "'", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                mot = dr.GetValue(0).ToString();
            }
            Close_sql();
            Open_sql();
            cmd = new SqlCommand("UPDATE [dbo].[st_stages_increment] SET [stage] ='4' WHERE [stid]=@st", sqlconn);
            cmd.Parameters.AddWithValue("@st", Label4.Text);
            cmd.ExecuteNonQuery();
            Close_sql();
            string[] spid = Split(Label4.Text);
            string fid = spid[0] + spid[1] + spid[2];
            if (int.Parse(spid[3] + spid[4]) <= 20)
                fid += "A";
            else if (int.Parse(spid[3] + spid[4]) <= 60)
                fid += "B";
            else if (int.Parse(spid[3] + spid[4]) <= 100)
                fid += "C";
            if (!Directory.Exists(Server.MapPath("~\\PDF\\HW\\" + spid[0] + spid[1] + "\\" + fid + "\\")))
                Directory.CreateDirectory(Server.MapPath("~\\PDF\\HW\\" + spid[0] + spid[1] + "\\" + fid + "\\"));
            string pin = spid[0] + spid[1] + "\\" + fid + "\\";
            string pout = fid + "_" + lblentclass.Text + "_" + mot + ".pdf";
            Response.Clear();
            Response.ContentType = "application/octect-stream";
            Response.AppendHeader("content-disposition", "attachment;filename=HW_" + pout);
            Response.TransmitFile(Server.MapPath("~\\PDF\\HW\\" + pin) + "HW_" + pout);
            Response.End();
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
        protected void Bq1_Click(object sender, EventArgs e)
        {
            Open_sql(); string mot = "";
            cmd = new SqlCommand("select [month] from [class_exam_sitting] where [groupid]='" + lblfid.Text + "'", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                mot = dr.GetValue(0).ToString();
            }
            Close_sql();
            string data = "";
            if (RadioButton1.Checked == true)
                data += "A";
            else if (RadioButton2.Checked == true)
                data += "B";
            else if (RadioButton3.Checked == true)
                data += "C";
            else if (RadioButton4.Checked == true)
                data += "D";
            data += lclasspath.Items[int.Parse(lblstartQ.Text) - 1].ToString()[lclasspath.Items[int.Parse(lblstartQ.Text) - 1].ToString().Length - 6].ToString();
            Open_sql();
            cmd = new SqlCommand("UPDATE [dbo].[class_data_result] SET [qres" + lblstartQ.Text + "] =@aq,[last_number]=@ln WHERE [id]=@st and [num]=@cl and [month]=@mn and [type]=@ty", sqlconn);
            cmd.Parameters.AddWithValue("@st", Label4.Text);
            cmd.Parameters.AddWithValue("@cl", lblentclass.Text);
            cmd.Parameters.AddWithValue("@mn", mot);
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
                Imq1.ImageUrl = lclasspath.Items[int.Parse(lblstartQ.Text)].ToString();
                lblstartQ.Text = (int.Parse(lblstartQ.Text) + 1).ToString();
            }
        }
        private void Finsh()
        {
            Open_sql(); string mot = "";
            cmd = new SqlCommand("select [month] from [class_exam_sitting] where [groupid]='" + lblfid.Text + "'", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                mot = dr.GetValue(0).ToString();
            }
            Close_sql();
            int sum = 0;
            double totalsum;
            /*for (int i = int.Parse(lblstartQ.Text); i <= int.Parse(lblHQN.Text); i++)
            {
                string data = "N";
                data += lclasspath.Items[int.Parse(lblstartQ.Text) - 1].ToString()[lclasspath.Items[int.Parse(lblstartQ.Text) - 1].ToString().Length - 6].ToString();
                Open_sql();
                cmd = new SqlCommand("UPDATE [dbo].[class_data_result] SET [qres" + lblstartQ.Text + "] =@aq,[last_number]=@ln WHERE [id]=@st and [num]=@cl and [month]=@mn and [type]=@ty", sqlconn);
                cmd.Parameters.AddWithValue("@st", Label4.Text);
                cmd.Parameters.AddWithValue("@cl", lblentclass);
                cmd.Parameters.AddWithValue("@mn", mot);
                cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                cmd.Parameters.AddWithValue("@ln", int.Parse(lblstartQ.Text) + 1);
                cmd.Parameters.AddWithValue("@aq", data);
                cmd.ExecuteNonQuery();
                Close_sql();
            }*/
            for (int i = 1; i <= int.Parse(lblHQN.Text); i++)
            {
                Open_sql();
                cmd = new SqlCommand("SELECT [qres" + i + "] FROM [dbo].[class_data_result] where [id]=@st and [num]=@cl and [month]=@mn and [type]=@ty", sqlconn);
                cmd.Parameters.AddWithValue("@st", Label4.Text);
                cmd.Parameters.AddWithValue("@cl", lblentclass.Text);
                cmd.Parameters.AddWithValue("@mn", mot);
                cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    if (dr.GetValue(0).ToString() == "N")
                    {
                        lclasscorrect.Items.Add("");
                        lclasswrong.Items.Add("");
                    }
                    else if (dr.GetValue(0).ToString()[0].ToString() == "N")
                    {
                        lclasscorrect.Items.Add("No answer");
                        lclasswrong.Items.Add("correct answer is : " + dr.GetValue(0).ToString()[1].ToString());
                        form1.FindControl("btnQC" + i).Visible = true;
                    }
                    else
                    {
                        if (dr.GetValue(0).ToString()[0].ToString() == dr.GetValue(0).ToString()[1].ToString())
                        {
                            lclasscorrect.Items.Add("Your answer is correct");
                            lclasswrong.Items.Add("The answer is : " + dr.GetValue(0).ToString()[1].ToString());
                            form1.FindControl("btnQC" + i).Visible = true;
                            (form1.FindControl("btnQC" + i) as Button).BackColor = green;
                            sum++;
                        }
                        else
                        {
                            lclasscorrect.Items.Add("Your answer ( " + dr.GetValue(0).ToString()[0].ToString() + " ) is wrong");
                            lclasswrong.Items.Add("The correct answer is : " + dr.GetValue(0).ToString()[1].ToString());
                            form1.FindControl("btnQC" + i).Visible = true;
                        }
                    }
                }
                Close_sql();
            }
            totalsum = (sum * 10 / int.Parse(lblHQN.Text));
            Open_sql();
            cmd = new SqlCommand("UPDATE [dbo].[class_data_result] SET [result] =@aq WHERE [id]=@st and [num]=@cl and [month]=@mn and [type]=@ty", sqlconn);
            cmd.Parameters.AddWithValue("@st", Label4.Text);
            cmd.Parameters.AddWithValue("@cl", lblentclass.Text);
            cmd.Parameters.AddWithValue("@mn", mot);
            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
            cmd.Parameters.AddWithValue("@aq", Math.Round(totalsum, 2));
            cmd.ExecuteNonQuery();
            Close_sql();
            //--------------------
            string monthy = mot;
            if (int.Parse(lblentclass.Text) >= 1 && int.Parse(lblentclass.Text) <= 10)
            {
                Open_sql();
                cmd = new SqlCommand("UPDATE [dbo].[" + monthyf(int.Parse(monthy)) + "_Data] SET [CL" + int.Parse(lblentclass.Text) + "] =@rs WHERE [ID]=@st", sqlconn);
                cmd.Parameters.AddWithValue("@st", Label4.Text);
                cmd.Parameters.AddWithValue("@rs", Math.Round(totalsum, 2));
                cmd.ExecuteNonQuery();

                Close_sql();

                Bq1.Visible = false;
                Bq1.Enabled = false;
                {
                    Open_sql();
                    cmd = new SqlCommand("SELECT [result] FROM [dbo].[class_data_result] where [id]=@st and [num]=@cl and [month]=@mn and [type]=@ty", sqlconn);
                    cmd.Parameters.AddWithValue("@st", Label4.Text);
                    cmd.Parameters.AddWithValue("@cl", lblentclass.Text);
                    cmd.Parameters.AddWithValue("@mn", mot);
                    cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        Lresult.Text = dr.GetValue(0).ToString();
                    }
                    Close_sql();
                }

                Lresult.Visible = true;
                tblclassexam.Visible = true;
                tdclassbtn.Visible = true;
                UpdatePanel2.Update();
                Bq2.Visible = true;
            }
        }
        protected void bq2_Click(object sender, EventArgs e)
        {
            load_sammary_imge_to_btns();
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
        private void btn_run_class(int num)
        {
            Imq1.ImageUrl = lclasspath.Items[int.Parse((form1.FindControl("btnQC" + num) as Button).ToolTip)].ToString();
            lblstartQ.Text = num.ToString();
            Label1.Text = lclasscorrect.Items[int.Parse((form1.FindControl("btnQC" + num) as Button).ToolTip)].ToString();
            Label2.Text = lclasswrong.Items[int.Parse((form1.FindControl("btnQC" + num) as Button).ToolTip)].ToString();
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
        #endregion
        protected void Button6_Click(object sender, EventArgs e)
        {
            load_class_imge_to_btns();
        }
        protected void Button5_Click(object sender, EventArgs e)
        {
            int num = 0;
            Open_sql();
            cmd = new SqlCommand("SELECT [stnum] FROM [dbo].[class_student_count] where [groupid]=@st", sqlconn);
            cmd.Parameters.AddWithValue("@st", lblfid.Text);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                num = int.Parse(dr.GetValue(0).ToString());
            }
            Close_sql();
            Open_sql();
            cmd = new SqlCommand("UPDATE [dbo].[class_student_count] SET [stnum] =@nm WHERE [groupid]=@st", sqlconn);
            cmd.Parameters.AddWithValue("@st", lblfid.Text);
            cmd.Parameters.AddWithValue("@nm", num + 1);
            cmd.ExecuteNonQuery();
            Close_sql();
            Button5.Enabled = false;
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
            cmd.Parameters.AddWithValue("@st", Label4.Text);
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
        protected void btndownload0_Click(object sender, EventArgs e)
        {
            Open_sql(); string mot = "";
            cmd = new SqlCommand("select [month] from [class_exam_sitting] where [groupid]='" + lblfid.Text + "'", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                mot = dr.GetValue(0).ToString();
            }
                Close_sql();
           
            Open_sql();
            cmd = new SqlCommand("UPDATE [dbo].[st_stages_increment] SET [stage] ='4' WHERE [stid]=@st", sqlconn);
            cmd.Parameters.AddWithValue("@st", Label4.Text);
            cmd.ExecuteNonQuery();
            Close_sql();
            string[] spid = Split(Label4.Text);
            string fid = spid[0] + spid[1] + spid[2];
            if (int.Parse(spid[3] + spid[4]) <= 20)
                fid += "A";
            else if (int.Parse(spid[3] + spid[4]) <= 60)
                fid += "B";
            else if (int.Parse(spid[3] + spid[4]) <= 100)
                fid += "C";
            if (!Directory.Exists(Server.MapPath("~\\PDF\\Sammary\\" + spid[0] + spid[1] + "\\" + fid + "\\")))
                Directory.CreateDirectory(Server.MapPath("~\\PDF\\Sammary\\" + spid[0] + spid[1] + "\\" + fid + "\\"));
            string pin = spid[0] + spid[1] + "\\" + fid + "\\";
            string pout = fid + "_" + lblentclass.Text + "_" + mot + ".pdf";
            Response.Clear();
            Response.ContentType = "application/octect-stream";
            Response.AppendHeader("content-disposition", "attachment;filename=Summary_" + pout);
            Response.TransmitFile(Server.MapPath("~\\PDF\\Sammary\\" + pin) + "Summary_" + pout);
            Response.End();
        }
        protected void btnclearradio_Click(object sender, EventArgs e)
        {
            for (int i = 1; i < 101; i++)
            {
                (radiobody.FindControl("hwa" + i) as RadioButton).Checked = false;
                (radiobody.FindControl("hwb" + i) as RadioButton).Checked = false;
                (radiobody.FindControl("hwc" + i) as RadioButton).Checked = false;
                (radiobody.FindControl("hwd" + i) as RadioButton).Checked = false;
            }
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            Response.Redirect("Puple sheet.aspx");
        }

        protected void Button7_Click(object sender, EventArgs e)
        {
            Response.Redirect("studentprofile.aspx");
            
        }

        protected void btndownload00_Click(object sender, EventArgs e)
        {
            Open_sql(); string mot = "";
            cmd = new SqlCommand("select [month] from [class_exam_sitting] where [groupid]='" + lblfid.Text + "'", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                mot = dr.GetValue(0).ToString();
            }
            Close_sql();
            Open_sql();
            cmd = new SqlCommand("UPDATE [dbo].[st_stages_increment] SET [stage] ='4' WHERE [stid]=@st", sqlconn);
            cmd.Parameters.AddWithValue("@st", Label4.Text);
            cmd.ExecuteNonQuery();
            Close_sql();
            string[] spid = Split(Label4.Text);
            string fid = spid[0] + spid[1] + spid[2];
            if (int.Parse(spid[3] + spid[4]) <= 20)
                fid += "A";
            else if (int.Parse(spid[3] + spid[4]) <= 60)
                fid += "B";
            else if (int.Parse(spid[3] + spid[4]) <= 100)
                fid += "C";
             if (!Directory.Exists(Server.MapPath("~\\PDF\\Examples\\" + spid[0] + spid[1] + "\\" + fid + "\\")))
                Directory.CreateDirectory(Server.MapPath("~\\PDF\\Examples\\" + spid[0] + spid[1] + "\\" + fid + "\\"));
            string pi = spid[0] + spid[1] + "\\" + fid + "\\";
            string po = fid + "_" + lblentclass.Text + "_" + mot + ".pdf";
            Response.Clear();
            Response.ContentType = "application/octect-stream";
            Response.AppendHeader("content-disposition", "attachment;filename=Examples_" + po);
            Response.TransmitFile(Server.MapPath("~\\PDF\\Examples\\" + pi) + "Examples_" + po);
            Response.End();
        }


    }
}