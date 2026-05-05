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
    public partial class Puple_sheet : System.Web.UI.Page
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
        private void tble(int i)
        {
            (FindControl("q" + i) as Table).ToolTip.ToString();
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            Label106.Text = "";
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Label106.Text = "";
            string[] spid = Split(TextBox1.Text);
            string fid = spid[0] + spid[1] + spid[2];
            if (int.Parse(spid[3] + spid[4]) <= 20)
                fid += "A";
            else if (int.Parse(spid[3] + spid[4]) <= 60)
                fid += "B";
            else if (int.Parse(spid[3] + spid[4]) <= 100)
                fid += "C";
            lblfid.Text = fid;
            Open_sql();
            cmd = new SqlCommand("select distinct [main_Rec] from st_increment where [groupid] =@id", sqlconn);
            cmd.Parameters.AddWithValue("@id", lblfid.Text);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lblentclass.Text = dr.GetValue(0).ToString();
            }
            Close_sql();
            if (lblentclass.Text == "R")
            {
                string od = "";
                Open_sql();
                cmd = new SqlCommand("select [correct] from [revison_hw_answers] where [ID]='" + TextBox1.Text + "' and [hwnum]='" + TextBox3.Text + "'and  [month]='" + TextBox2.Text + "'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    od = dr.GetValue(0).ToString();
                }
                Close_sql();
                if (od == "")
                {
                    Open_sql();
                    cmd = new SqlCommand("select [hwanswer],[type] from  [revison_hw_data]  where [groupid]=@id and [month]=@mn and [hwnum]=@nr ", sqlconn);
                    cmd.Parameters.AddWithValue("@id", lblfid.Text);
                    cmd.Parameters.AddWithValue("@mn", TextBox2.Text);
                    cmd.Parameters.AddWithValue("@nr", TextBox3.Text);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        lbloldhwans.Text = dr.GetValue(0).ToString();
                        lblsttype.Text = dr.GetValue(1).ToString();
                    }
                    Close_sql();
                    lblnewans.Text = "";
                    for (int i = 0; i < (lbloldhwans.Text.Length); i++)
                    {
                        if (lbloldhwans.Text[i].ToString() == "F")
                        {
                            i++;
                            int num = int.Parse(lbloldhwans.Text[i].ToString());
                            i += num;
                            lblnewans.Text += lbloldhwans.Text[i].ToString();
                        }
                        else
                            lblnewans.Text += lbloldhwans.Text[i].ToString();
                    }
                    //  int qr = lbloldhwans.Text.Length; 

                    for (int i = 1; i <= lblnewans.Text.Length; i++)
                    {
                        (form1.FindControl("q" + i)).Visible = true;
                    }
                    TextBox1.Enabled = false;
                    TextBox2.Enabled = false;
                    TextBox3.Enabled = false;
                    go.Visible = true;
                }
                else
                {
                    Label106.Text = "!لقد تم رفع الواجب مسبقا";
                }
            }
            if (lblentclass.Text == "N" || lblentclass.Text == "S")
            {
                string ld = "";
                Open_sql();
                cmd = new SqlCommand("select [correct] from [st_HW_data] where [ID]='" + TextBox1.Text + "' and [hwnum]='" + TextBox3.Text + "'and  [month]='" + TextBox2.Text + "'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    ld = dr.GetValue(0).ToString();
                }
                Close_sql();
                if (ld == "")
                {
                    Open_sql();
                    cmd = new SqlCommand("select [hwanswer],[type] from  [hw_data]  where [groupid]=@id and [month]=@mn and [hwnum]=@nr ", sqlconn);
                    cmd.Parameters.AddWithValue("@id", lblfid.Text);
                    cmd.Parameters.AddWithValue("@mn", TextBox2.Text);
                    cmd.Parameters.AddWithValue("@nr", TextBox3.Text);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        lbloldhwans.Text = dr.GetValue(0).ToString();
                        lblsttype.Text = dr.GetValue(1).ToString();
                    }
                    Close_sql();
                    lblnewans.Text = "";
                    for (int i = 0; i < (lbloldhwans.Text.Length); i++)
                    {
                        if (lbloldhwans.Text[i].ToString() == "F")
                        {
                            i++;
                            int num = int.Parse(lbloldhwans.Text[i].ToString());
                            i += num;
                            lblnewans.Text += lbloldhwans.Text[i].ToString();
                        }
                        else
                            lblnewans.Text += lbloldhwans.Text[i].ToString();
                    }
                    //  int qr = lbloldhwans.Text.Length; 

                    for (int i = 1; i <= lblnewans.Text.Length; i++)
                    {
                        (form1.FindControl("q" + i)).Visible = true;
                    }
                    TextBox1.Enabled = false;
                    TextBox2.Enabled = false;
                    TextBox3.Enabled = false;
                    go.Visible = true;
                    Button1.Visible = false;
                }
                if (ld != "")
                {
                    Label106.Text = "!لقد تم رفع الواجب مسبقا";
                }
            }
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            Response.Redirect("Puple sheet.aspx");
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            if (lblentclass.Text == "N" || lblentclass.Text == "S")
            {

                string answers = lblnewans.Text;
                string[] splans = Split(answers);
                ListBox lQpath = new ListBox();
                for (int i = 1; i <= lblnewans.Text.Length; i++)
                {
                    Open_sql();
                    cmd = new SqlCommand("SELECT [Q" + i + "] FROM [dbo].[hw_data] where [month]=@mn and [hwnum]=@hwnum and [groupid]=@st", sqlconn);
                    cmd.Parameters.AddWithValue("@st", lblfid.Text);
                    cmd.Parameters.AddWithValue("@hwnum", TextBox3.Text);
                    cmd.Parameters.AddWithValue("@mn", TextBox2.Text);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        if (dr.GetValue(0).ToString() != "N")
                            lQpath.Items.Add(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                }
                /////////////////correct hw

                ////////////////////////////////////
                string ST_ans = "";
                for (int i = 0; i < lblnewans.Text.Length; i++)
                {
                    if ((form1.FindControl("RadioButton" + (4 * i)) as RadioButton).Checked)
                        ST_ans += "A";
                    else if ((form1.FindControl("RadioButton" + (4 * i + 1)) as RadioButton).Checked)
                        ST_ans += "B";
                    else if ((form1.FindControl("RadioButton" + (4 * i + 2)) as RadioButton).Checked)
                        ST_ans += "C";
                    else if ((form1.FindControl("RadioButton" + (4 * i + 3)) as RadioButton).Checked)
                        ST_ans += "D";
                    else
                        ST_ans += "N";
                }
                int sum = 0;
                /*    for (int i = 0; i < lblnewans.Text.Length; i++)
                    {
                        if (lblnewans.Text[i] == ST_ans[i])
                            sum++;
                    }*/
                string wrongres = "";
                string correctres = "";
                string qpath = "";
                int wrong = 0;
                int step = 0;
                int wq = 0;
                string[] hwans = Split(ST_ans);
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
                double result = Math.Round(((double)sum / lblnewans.Text.Length) * 10, 2);
                cmd = new SqlCommand("INSERT INTO [dbo].[st_HW_data] ([ID],[hwnum],[month],[result],[correct],[wrong],[wrong_path],[wrongresult],[type],[groupid]) VALUES (@id,@hn,@hm,@rs,@cr,@wr,@ph,@ans,@ty,@gp)", sqlconn);
                cmd.Parameters.AddWithValue("@id", TextBox1.Text);
                cmd.Parameters.AddWithValue("@hn", TextBox3.Text);
                cmd.Parameters.AddWithValue("@hm", TextBox2.Text);
                cmd.Parameters.AddWithValue("@rs", Convert.ToDecimal(result));
                cmd.Parameters.AddWithValue("@ans", Convert.ToString(sum));
                cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                cmd.Parameters.AddWithValue("@gp", lblfid.Text);
                cmd.Parameters.AddWithValue("@ph", qpath);
                cmd.Parameters.AddWithValue("@cr", correctres);
                cmd.Parameters.AddWithValue("@wr", wrongres);
                Open_sql();
                cmd.ExecuteNonQuery();
                Close_sql();
                /*    if (int.Parse(TextBox3.Text) >= 1 && int.Parse(TextBox3.Text) <= 10)
                    {
                        Open_sql();
                        cmd = new SqlCommand("UPDATE [dbo].[" + monthyf(int.Parse(TextBox2.Text)) + "_Data] SET [HW" + (int.Parse(TextBox3.Text)) + "] =@rs WHERE [ID]=@st", sqlconn);
                        cmd.Parameters.AddWithValue("@st", TextBox1.Text);
                        cmd.Parameters.AddWithValue("@rs", result);
                        cmd.ExecuteNonQue   
                    }*/
                string monthy = datemon();
                if (int.Parse(TextBox3.Text) >= 1 && int.Parse(TextBox3.Text) <= 10)
                {
                    Open_sql();
                    cmd = new SqlCommand("UPDATE [dbo].[" + monthyf(int.Parse(monthy)) + "_Data] SET [HW" + int.Parse(TextBox3.Text) + "] =@rs WHERE [ID]=@st", sqlconn);
                    cmd.Parameters.AddWithValue("@st", TextBox1.Text);
                    cmd.Parameters.AddWithValue("@rs", Math.Round(result, 2));
                    cmd.ExecuteNonQuery();

                    Close_sql();
                    Response.Redirect("Log_in.Aspx");
                }
            }
            if (lblentclass.Text == "R")
            {
                string answers = lbloldhwans.Text; string path ="";
                string[] splans = Split(answers);
                ListBox lQpath = new ListBox();

                    Open_sql();
                    cmd = new SqlCommand("SELECT [Qpath] FROM [dbo].[revison_hw_data] where [month]=@mn and [hwnum]=@hwnum and [groupid]=@st ", sqlconn);
                    cmd.Parameters.AddWithValue("@st", lblfid.Text);
                    cmd.Parameters.AddWithValue("@hwnum", TextBox3.Text);
                    cmd.Parameters.AddWithValue("@mn", TextBox2.Text);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        if (dr.GetValue(0).ToString() != "N")
                            // lQpath.Items.Add(dr.GetValue(0).ToString());
                            path = dr.GetValue(0).ToString();
                        }
                    Close_sql();

                /////////////////correct hw

                ////////////////////////////////////
                string ST_ans = "";
                for (int i = 0; i < lblnewans.Text.Length; i++)
                {
                    if ((form1.FindControl("RadioButton" + (4 * i)) as RadioButton).Checked)
                        ST_ans += "A";
                    else if ((form1.FindControl("RadioButton" + (4 * i + 1)) as RadioButton).Checked)
                        ST_ans += "B";
                    else if ((form1.FindControl("RadioButton" + (4 * i + 2)) as RadioButton).Checked)
                        ST_ans += "C";
                    else if ((form1.FindControl("RadioButton" + (4 * i + 3)) as RadioButton).Checked)
                        ST_ans += "D";
                    else
                        ST_ans = "N";
                }
                int sum = 0;
               /* for (int i = 0; i < lblnewans.Text.Length; i++)
                {
                    if (lblnewans.Text[i] == ST_ans[i])
                        sum++;
                }*/
                string wrongres = "";
                string correctres = "";
                string qpath = "";
                int wrong = 0;
                int step = 0;
                int wq = 0;
                string[] hwans = Split(ST_ans);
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
                            qpath += path[wq] + "*";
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
                        qpath += path[wq] + "*";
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
                        qpath += path[wq] + "*";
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
                            qpath += path[wq] + "*";
                            wrongres += (wq + 1) + "-" + allhw + "*";
                            correctres += allans + "*";
                        }
                        wq++;
                    }
                }
                double result = Math.Round(((double)sum / lblnewans.Text.Length)*10, 2);
                cmd = new SqlCommand("INSERT INTO [dbo].[revison_hw_answers] ([ID],[hwnum],[month],[result],[correct],[wrong],[wrong_path],[wrongresult],[type],[groupid]) VALUES (@id,@hn,@hm,@rs,@cr,@wr,@ph,@ans,@ty,@gp)", sqlconn);
                cmd.Parameters.AddWithValue("@id", TextBox1.Text);
                cmd.Parameters.AddWithValue("@hn", TextBox3.Text);
                cmd.Parameters.AddWithValue("@hm", TextBox2.Text);
                cmd.Parameters.AddWithValue("@rs",  result);
                cmd.Parameters.AddWithValue("@ans", ST_ans);
                cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                cmd.Parameters.AddWithValue("@gp", lblfid.Text);
                cmd.Parameters.AddWithValue("@ph", path);
                cmd.Parameters.AddWithValue("@cr", correctres);
                cmd.Parameters.AddWithValue("@wr", wrongres);
                Open_sql();
                cmd.ExecuteNonQuery();
                Close_sql();
                string monthy = datemon();
                if (int.Parse(TextBox3.Text) >= 1 && int.Parse(TextBox3.Text) <= 10)
                {
                    Open_sql();
                    cmd = new SqlCommand("UPDATE [dbo].[" + monthyf(int.Parse(monthy)) + "_Data] SET [HW" + int.Parse(TextBox3.Text) + "] =@rs WHERE [ID]=@st", sqlconn);
                    cmd.Parameters.AddWithValue("@st", TextBox1.Text);
                    cmd.Parameters.AddWithValue("@rs", Math.Round(result, 2));
                    cmd.ExecuteNonQuery();

                    Close_sql();
                    Response.Redirect("Log_in.Aspx");
                }
            }
        }

    }
}