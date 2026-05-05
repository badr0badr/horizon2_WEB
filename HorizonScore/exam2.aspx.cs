using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using iTextSharp;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Web.UI.Adapters;
using System.Web.UI.HtmlControls;
using operation;

namespace HorizonScore
{
    public partial class exam2 : System.Web.UI.Page
    {
        private static string con = ConfigurationManager.ConnectionStrings["sqlcont"].ConnectionString;
        private static SqlConnection sqlconn = new SqlConnection(con);
        SqlCommand cmd;
        SqlDataReader dr;
        Opp op = new Opp();
        private void Open_sql()
        {
            try
            {
                sqlconn.Open();
            }
            catch { }
        }
        private void Close_sql()
        {
            try
            {
                sqlconn.Close();
            }
            catch { }
        }
        private void Finsh()
        {
            Timerr.Enabled = false;
            Timer_update.Enabled = false;
            Panelhaed.Visible = false;
            double res = (double.Parse(lblsum.Text) * 100) / int.Parse(lblHQN.Text);
            Panel4.Visible = true;
            cmd = new SqlCommand("UPDATE [dbo].[exam_result] set [result] =@ca ,[totalresult] =@nm ,[note]=@ti where ID=@id and extype=@ty", sqlconn);
            cmd.Parameters.AddWithValue("@id", txtcheckid.Text);
            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
            cmd.Parameters.AddWithValue("@ca", lblsum.Text);
            cmd.Parameters.AddWithValue("@nm", Math.Round(res, 2));
            cmd.Parameters.AddWithValue("@ti", Ltime.Text);
            Open_sql();
            cmd.ExecuteNonQuery();
            Close_sql();
            btndown.Visible = true;
            txtresult.Text += "Result : " + lblsum.Text + "\n";
            Panelq1.Visible = false;
            txtresult.Visible = true;
            Uptlabl.Visible = false;
            Open_sql();
            cmd = new SqlCommand("UPDATE [dbo].[ST_IDs] SET [reguster] ='F' WHERE ID=@st", sqlconn);
            cmd.Parameters.AddWithValue("@st", txtcheckid.Text);
            cmd.ExecuteNonQuery();
            Close_sql();
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                string s = Session["idstud"].ToString();
                txtcheckid.Text=s;
                txtcheckid.Enabled=false;
            }
            catch
            {
                txtcheckid.Enabled = true;
            }
       
        }
        protected void Btncheckid_Click(object sender, EventArgs e)
        {
            string deff = "", idd = "null", Regaster = "null", examtype = "";
            int lbltimein = 0;
            Open_sql();
            cmd = new SqlCommand("SELECT [Name],[reguster] FROM [dbo].[ST_IDs] WHERE ID=@st", sqlconn);
            cmd.Parameters.AddWithValue("@st", txtcheckid.Text);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                idd = dr.GetValue(0).ToString();
                Regaster = dr.GetValue(1).ToString();
            }
            Close_sql();
            if (idd == "null")
                Label6.Text = "enter your correct ID";
            else
            {
                string[] spid = op.Splits(txtcheckid.Text);
                string sid = spid[0] + spid[1] + spid[2];
                string fir = spid[0] + spid[1];
                Open_sql();
                cmd = new SqlCommand("SELECT [timein],[HQN],[diff],[type],[timeout],[examtype] FROM [dbo].[groupsetting] where groupid=@st", sqlconn);
                cmd.Parameters.AddWithValue("@st", sid);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lbltimein = int.Parse(dr.GetValue(0).ToString());
                    lbltimeout.Text = dr.GetValue(4).ToString();
                    lblHQN.Text = dr.GetValue(1).ToString();
                    deff = dr.GetValue(2).ToString();
                    lblsttype.Text = dr.GetValue(3).ToString();
                    examtype = dr.GetValue(5).ToString();
                }
                Close_sql();
                if (fir == "3h" && examtype == "final")
                    lblHQN.Text = "25";
                lbltimeout.Text = DateTime.Now.AddMinutes(lbltimein).ToShortTimeString();
                if (Regaster == "F" || Regaster == "f")
                {
                    Panel5.Visible = true;
                    Panelcheack.Visible = false;
                }
                else
                {
                    string show = "N";
                    lblentercheak.Text = "null";
                    lblprestart.Text = "1";
                    cmd = new SqlCommand("SELECT [ID] FROM [dbo].[exam_result] where ID=@st and extype=@ty", sqlconn);
                    cmd.Parameters.AddWithValue("@st", txtcheckid.Text);
                    cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                    Open_sql();
                    try
                    {
                        lblentercheak.Text = cmd.ExecuteScalar().ToString();
                    }
                    catch { }
                    Close_sql();
                    if (lblentercheak.Text == "null")
                    {
                        ListBox listQ = new ListBox();
                        string frsid = spid[0] + spid[1];
                        if (frsid == "3h" || frsid == "3b")
                        {
                            if (examtype == "final")
                            {
                                ListBox Qnm = new ListBox();
                                ListBox unts = new ListBox();
                                Open_sql();
                                cmd = new SqlCommand("DELETE FROM [dbo].[randomexam] where id='" + txtcheckid.Text + "'", sqlconn);
                                cmd.ExecuteNonQuery();
                                Close_sql();
                                Open_sql();
                                cmd = new SqlCommand("SELECT [HQN],[units] FROM [dbo].[exam_setting] where [grade]='3h' and [department]='" + lblsttype.Text + "'", sqlconn);
                                dr = cmd.ExecuteReader();
                                while (dr.Read())
                                {
                                    Qnm.Items.Add(dr.GetValue(0).ToString());
                                    unts.Items.Add(dr.GetValue(1).ToString());
                                }
                                Close_sql();
                                //////////// get questions /////////////
                                if (spid[2].ToString() == "e")
                                {
                                    for (int i = 0; i < Qnm.Items.Count; i++)
                                    {
                                        Open_sql();
                                        cmd = new SqlCommand("SELECT TOP " + Qnm.Items[i].ToString() + " [Q_path] FROM [dbo].[Third_sec_eng_data] where department='" + lblsttype.Text + "' and Q_unit=10.1 and Q_diffeculte <=" + deff + " and [units]='" + unts.Items[i].ToString() + "' order by NEWID()", sqlconn);
                                        dr = cmd.ExecuteReader();
                                        while (dr.Read())
                                        {
                                            listQ.Items.Add(dr.GetValue(0).ToString());
                                        }
                                        Close_sql();
                                    }
                                }
                                else
                                {
                                    for (int i = 0; i < Qnm.Items.Count; i++)
                                    {
                                        Open_sql();
                                        cmd = new SqlCommand("SELECT TOP " + Qnm.Items[i].ToString() + " [Q_path] FROM [dbo].[Third_sec_ar_data] where department='" + lblsttype.Text + "' and Q_unit=10.1 and Q_diffeculte <=" + deff + " and [units]='" + unts.Items[i].ToString() + "' order by NEWID()", sqlconn);
                                        dr = cmd.ExecuteReader();
                                        while (dr.Read())
                                        {
                                            listQ.Items.Add(dr.GetValue(0).ToString());
                                        }
                                        Close_sql();
                                    }
                                }
                                ////////////////////////////////////////
                                for (int i = 0; i < listQ.Items.Count; i++)
                                {
                                    Open_sql();
                                    cmd = new SqlCommand("INSERT INTO [dbo].[randomexam]([exam],[id])VALUES('" + listQ.Items[i].ToString() + "' , '" + txtcheckid.Text + "')", sqlconn);
                                    cmd.ExecuteNonQuery();
                                    Close_sql();
                                }
                                Open_sql();
                                cmd = new SqlCommand("SELECT [exam] FROM [dbo].[randomexam] where id='" + txtcheckid.Text + "' order by NEWID()", sqlconn);
                                dr = cmd.ExecuteReader();
                                while (dr.Read())
                                {
                                    lbxQ.Items.Add(dr.GetValue(0).ToString());
                                }
                                Close_sql();
                                Open_sql();
                                cmd = new SqlCommand("DELETE FROM [dbo].[randomexam] where id='" + txtcheckid.Text + "'", sqlconn);
                                cmd.ExecuteNonQuery();
                                Close_sql();
                            }
                            else if (examtype == "class")
                            {

                            }
                            show = "Y";
                        }
                        else if (frsid == "2h" || frsid == "2b")
                        {
                            if (spid[2].ToString() == "e")
                            {
                                if (lblsttype.Text == "pure")
                                {
                                    Open_sql();
                                    cmd = new SqlCommand("SELECT TOP " + lblHQN.Text + " [Q_path] FROM [dbo].[Second_sec_eng_data] where department='CL' and Q_diffeculte <=" + deff + " order by NEWID()", sqlconn);
                                    dr = cmd.ExecuteReader();
                                    while (dr.Read())
                                    {
                                        lbxQ.Items.Add(dr.GetValue(0).ToString());
                                    }
                                    Close_sql();
                                }
                                else
                                {
                                    Open_sql();
                                    cmd = new SqlCommand("SELECT TOP " + lblHQN.Text + " [Q_path] FROM [dbo].[Second_sec_eng_data] where department='DI' and Q_diffeculte <=" + deff + " order by NEWID()", sqlconn);
                                    dr = cmd.ExecuteReader();
                                    while (dr.Read())
                                    {
                                        lbxQ.Items.Add(dr.GetValue(0).ToString());
                                    }
                                    Close_sql();
                                }
                            }
                            else
                            {
                                if (lblsttype.Text == "pure")
                                {
                                    Open_sql();
                                    cmd = new SqlCommand("SELECT TOP " + lblHQN.Text + " [Q_path] FROM [dbo].[Second_sec_ar_data] where department='CL' and Q_diffeculte <=" + deff + " order by NEWID()", sqlconn);
                                    dr = cmd.ExecuteReader();
                                    while (dr.Read())
                                    {
                                        lbxQ.Items.Add(dr.GetValue(0).ToString());
                                    }
                                    Close_sql();
                                }
                                else
                                {
                                    Open_sql();
                                    cmd = new SqlCommand("SELECT TOP " + lblHQN.Text + " [Q_path] FROM [dbo].[Second_sec_ar_data] where department='DI' and Q_diffeculte <=" + deff + " order by NEWID()", sqlconn);
                                    dr = cmd.ExecuteReader();
                                    while (dr.Read())
                                    {
                                        lbxQ.Items.Add(dr.GetValue(0).ToString());
                                    }
                                    Close_sql();
                                }
                            }
                            show = "Y";
                        }
                        else if (frsid == "1h" || frsid == "1b")
                        {
                            if (spid[2].ToString() == "e")
                            {
                                if (lblsttype.Text == "AL")
                                {
                                    Open_sql();
                                    cmd = new SqlCommand("SELECT TOP " + lblHQN.Text + " [Q_path] FROM [dbo].[First_sec_eng_data] where department='AL' and Q_diffeculte <=" + deff + " order by NEWID()", sqlconn);
                                    dr = cmd.ExecuteReader();
                                    while (dr.Read())
                                    {
                                        lbxQ.Items.Add(dr.GetValue(0).ToString());
                                    }
                                    Close_sql();
                                }
                                else if (lblsttype.Text == "GEO")
                                {
                                    Open_sql();
                                    cmd = new SqlCommand("SELECT TOP " + lblHQN.Text + " [Q_path] FROM [dbo].[First_sec_eng_data] where department='GEO' and Q_diffeculte <=" + deff + " order by NEWID()", sqlconn);
                                    dr = cmd.ExecuteReader();
                                    while (dr.Read())
                                    {
                                        lbxQ.Items.Add(dr.GetValue(0).ToString());
                                    }
                                    Close_sql();
                                }
                                else
                                {
                                    Open_sql();
                                    cmd = new SqlCommand("SELECT TOP " + Math.Ceiling(double.Parse(lblHQN.Text) / 2) + " [Q_path] FROM [dbo].[First_sec_eng_data] where department='AL' and Q_diffeculte <=" + deff + " order by NEWID()", sqlconn);
                                    dr = cmd.ExecuteReader();
                                    while (dr.Read())
                                    {
                                        lbxQ.Items.Add(dr.GetValue(0).ToString());
                                    }
                                    Close_sql();
                                    Open_sql();
                                    cmd = new SqlCommand("SELECT TOP " + Math.Floor(double.Parse(lblHQN.Text) / 2) + " [Q_path] FROM [dbo].[First_sec_eng_data] where department='GEO' and Q_diffeculte <=" + deff + " order by NEWID()", sqlconn);
                                    dr = cmd.ExecuteReader();
                                    while (dr.Read())
                                    {
                                        lbxQ.Items.Add(dr.GetValue(0).ToString());
                                    }
                                    Close_sql();
                                }
                            }
                            else
                            {
                                if (lblsttype.Text == "AL")
                                {
                                    Open_sql();
                                    cmd = new SqlCommand("SELECT TOP " + lblHQN.Text + " [Q_path] FROM [dbo].[First_sec_ar_data] where department='AL' and Q_diffeculte <=" + deff + " order by NEWID()", sqlconn);
                                    dr = cmd.ExecuteReader();
                                    while (dr.Read())
                                    {
                                        lbxQ.Items.Add(dr.GetValue(0).ToString());
                                    }
                                    Close_sql();
                                }
                                else if (lblsttype.Text == "GEO")
                                {
                                    Open_sql();
                                    cmd = new SqlCommand("SELECT TOP " + lblHQN.Text + " [Q_path] FROM [dbo].[First_sec_ar_data] where department='GEO' and Q_diffeculte <=" + deff + " order by NEWID()", sqlconn);
                                    dr = cmd.ExecuteReader();
                                    while (dr.Read())
                                    {
                                        lbxQ.Items.Add(dr.GetValue(0).ToString());
                                    }
                                    Close_sql();
                                }
                                else
                                {
                                    Open_sql();
                                    cmd = new SqlCommand("SELECT TOP " + Math.Ceiling(double.Parse(lblHQN.Text) / 2) + " [Q_path] FROM [dbo].[First_sec_ar_data] where department='AL' and Q_diffeculte <=" + deff + " order by NEWID()", sqlconn);
                                    dr = cmd.ExecuteReader();
                                    while (dr.Read())
                                    {
                                        lbxQ.Items.Add(dr.GetValue(0).ToString());
                                    }
                                    Close_sql();
                                    Open_sql();
                                    cmd = new SqlCommand("SELECT TOP " + Math.Floor(double.Parse(lblHQN.Text) / 2) + " [Q_path] FROM [dbo].[First_sec_ar_data] where department='GEO' and Q_diffeculte <=" + deff + " order by NEWID()", sqlconn);
                                    dr = cmd.ExecuteReader();
                                    while (dr.Read())
                                    {
                                        lbxQ.Items.Add(dr.GetValue(0).ToString());
                                    }
                                    Close_sql();
                                }
                            }
                            show = "Y";
                        }
                        else if (frsid == "3g" || frsid == "4b")
                        {
                            if (spid[2].ToString() == "e")
                            {
                                if (lblsttype.Text == "AL")
                                {
                                    Open_sql();
                                    cmd = new SqlCommand("SELECT TOP " + lblHQN.Text + " [Q_path] FROM [dbo].[Third_pre_eng_data] where department='AL' and Q_diffeculte <=" + deff + " order by NEWID()", sqlconn);
                                    dr = cmd.ExecuteReader();
                                    while (dr.Read())
                                    {
                                        lbxQ.Items.Add(dr.GetValue(0).ToString());
                                    }
                                    Close_sql();
                                }
                                else if (lblsttype.Text == "GEO")
                                {
                                    Open_sql();
                                    cmd = new SqlCommand("SELECT TOP " + lblHQN.Text + " [Q_path] FROM [dbo].[Third_pre_eng_data] where department='GEO' and Q_diffeculte <=" + deff + " order by NEWID()", sqlconn);
                                    dr = cmd.ExecuteReader();
                                    while (dr.Read())
                                    {
                                        lbxQ.Items.Add(dr.GetValue(0).ToString());
                                    }
                                    Close_sql();
                                }
                                else
                                {
                                    Open_sql();
                                    cmd = new SqlCommand("SELECT TOP " + Math.Ceiling(double.Parse(lblHQN.Text) / 2) + " [Q_path] FROM [dbo].[Third_pre_eng_data] where department='AL' and Q_diffeculte <=" + deff + " order by NEWID()", sqlconn);
                                    dr = cmd.ExecuteReader();
                                    while (dr.Read())
                                    {
                                        lbxQ.Items.Add(dr.GetValue(0).ToString());
                                    }
                                    Close_sql();
                                    Open_sql();
                                    cmd = new SqlCommand("SELECT TOP " + Math.Floor(double.Parse(lblHQN.Text) / 2) + " [Q_path] FROM [dbo].[Third_pre_eng_data] where department='GEO' and Q_diffeculte <=" + deff + " order by NEWID()", sqlconn);
                                    dr = cmd.ExecuteReader();
                                    while (dr.Read())
                                    {
                                        lbxQ.Items.Add(dr.GetValue(0).ToString());
                                    }
                                    Close_sql();
                                }
                            }
                            else
                            {
                                if (lblsttype.Text == "AL")
                                {
                                    Open_sql();
                                    cmd = new SqlCommand("SELECT TOP " + lblHQN.Text + " [Q_path] FROM [dbo].[Third_pre_ar_data] where department='AL' and Q_diffeculte <=" + deff + " order by NEWID()", sqlconn);
                                    dr = cmd.ExecuteReader();
                                    while (dr.Read())
                                    {
                                        lbxQ.Items.Add(dr.GetValue(0).ToString());
                                    }
                                    Close_sql();
                                }
                                else if (lblsttype.Text == "GEO")
                                {
                                    Open_sql();
                                    cmd = new SqlCommand("SELECT TOP " + lblHQN.Text + " [Q_path] FROM [dbo].[Third_pre_ar_data] where department='GEO' and Q_diffeculte <=" + deff + " order by NEWID()", sqlconn);
                                    dr = cmd.ExecuteReader();
                                    while (dr.Read())
                                    {
                                        lbxQ.Items.Add(dr.GetValue(0).ToString());
                                    }
                                    Close_sql();
                                }
                                else
                                {
                                    Open_sql();
                                    cmd = new SqlCommand("SELECT TOP " + Math.Ceiling(double.Parse(lblHQN.Text) / 2) + " [Q_path] FROM [dbo].[Third_pre_ar_data] where department='AL' and Q_diffeculte <=" + deff + " order by NEWID()", sqlconn);
                                    dr = cmd.ExecuteReader();
                                    while (dr.Read())
                                    {
                                        lbxQ.Items.Add(dr.GetValue(0).ToString());
                                    }
                                    Close_sql();
                                    Open_sql();
                                    cmd = new SqlCommand("SELECT TOP " + Math.Floor(double.Parse(lblHQN.Text) / 2) + " [Q_path] FROM [dbo].[Third_pre_ar_data] where department='GEO' and Q_diffeculte <=" + deff + " order by NEWID()", sqlconn);
                                    dr = cmd.ExecuteReader();
                                    while (dr.Read())
                                    {
                                        lbxQ.Items.Add(dr.GetValue(0).ToString());
                                    }
                                    Close_sql();
                                }
                            }
                            show = "Y";
                        }
                    }
                    else
                    {
                        cmd = new SqlCommand("SELECT [timeinout],[Qnumber],[corrctans],[HQN] FROM [dbo].[exam_result] where ID=@st and extype=@ty", sqlconn);
                        cmd.Parameters.AddWithValue("@st", txtcheckid.Text);
                        cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                        Open_sql();
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            lbltimeout.Text = dr.GetValue(0).ToString();
                            lblprestart.Text = dr.GetValue(1).ToString();
                            lblsum.Text = dr.GetValue(2).ToString();
                            lblHQN.Text = dr.GetValue(3).ToString();
                        }
                        Close_sql();
                        for (int i = 1; i <= int.Parse(lblHQN.Text); i++)
                        {
                            cmd = new SqlCommand("SELECT [Qtext" + i + "] FROM [dbo].[exam_result] where ID=@st and extype=@ty", sqlconn);
                            cmd.Parameters.AddWithValue("@st", txtcheckid.Text);
                            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                            Open_sql();
                            lbxQ.Items.Add(cmd.ExecuteScalar().ToString());
                            Close_sql();
                        }
                        for (int i = 1; i <= int.Parse(lblprestart.Text); i++)
                        {
                            cmd = new SqlCommand("SELECT [Q" + i + "] FROM [dbo].[exam_result] where ID=@st and extype=@ty", sqlconn);
                            cmd.Parameters.AddWithValue("@st", txtcheckid.Text);
                            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                            Open_sql();
                            txtresult.Text += cmd.ExecuteScalar().ToString();
                            Close_sql();
                        }
                        show = "Y";
                    }
                    ////////////////////////////////////
                    if (show == "Y")
                    {
                        if (spid[1] != "b")
                            Label4.Text = txtcheckid.Text;
                        if (lblentercheak.Text == "null")
                        {
                            cmd = new SqlCommand("INSERT INTO [dbo].[exam_result] ([ID],[timeinout],[extype],[HQN]) values (@id,@tm,@ty,@qn)", sqlconn);
                            cmd.Parameters.AddWithValue("@id", txtcheckid.Text);
                            cmd.Parameters.AddWithValue("@tm", lbltimeout.Text);
                            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                            cmd.Parameters.AddWithValue("@qn", lblHQN.Text);
                            Open_sql();
                            cmd.ExecuteNonQuery();
                            Close_sql();
                            for (int i = 0; i < int.Parse(lblHQN.Text); i++)
                            {
                                cmd = new SqlCommand("UPDATE [dbo].[exam_result] set [Qtext" + (i + 1) + "] = @qt where ID=@id and extype=@ty", sqlconn);
                                cmd.Parameters.AddWithValue("@id", txtcheckid.Text);
                                cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                                cmd.Parameters.AddWithValue("@qt", lbxQ.Items[i].ToString());
                                Open_sql();
                                cmd.ExecuteNonQuery();
                                Close_sql();
                            }
                            op.createpdf(txtcheckid.Text, lblsttype.Text, int.Parse(lblHQN.Text), lbxQ, DateTime.Now.Month.ToString(), DateTime.Now.Day.ToString(), Server.MapPath("~\\datay\\ll.png"), File.ReadAllText(Server.MapPath("~\\datay\\disklocatin.txt")));
                        }
                        
                        Label3.Text = idd;
                        Timerr.Enabled = true;
                        Timer_update.Enabled = true;
                        Uptlabl.Visible = true;
                        Panelcheack.Visible = false;
                        Panelhaed.Visible = true;
                        txtcheckid.Visible = false;
                        if (lblentercheak.Text == "null")
                        {
                            lblstartQ.Text = "1";
                            Imq1.ImageUrl = @lbxQ.Items[0].ToString();
                        }
                        else
                        {
                            lblstartQ.Text = lblprestart.Text;
                            Imq1.ImageUrl = @lbxQ.Items[int.Parse(lblprestart.Text) - 1].ToString();
                        }
                        Panelq1.Visible = true;
                        if (spid[1] != "b")
                        {

                        }
                    }
                    else
                    {
                        lbltime.Text = lbltimein.ToString();
                        Panelcheack.Visible = false;
                        Panelhaed.Visible = true;
                        Timerr.Enabled = true;
                        Timer_update.Enabled = true;
                    }
                }
            }
        }
        protected void Timer_Tick(object sender, EventArgs e)
        {
            if (DateTime.Compare(DateTime.Parse(lbltimeout.Text), DateTime.Now) > 0)
            {
                Ltime.Text = "time left :" + ((Int32)DateTime.Parse(lbltimeout.Text).Subtract(DateTime.Now).TotalHours).ToString() +
                    " : " + (((Int32)DateTime.Parse(lbltimeout.Text).Subtract(DateTime.Now).TotalMinutes) % 60).ToString() +
                    " : " + (((Int32)DateTime.Parse(lbltimeout.Text).Subtract(DateTime.Now).TotalSeconds) % 60).ToString();
            }
            else
            {
                Ltime.Text = "time out";
                UpQustions.Update();
                Finsh();
            }
        }
        protected void Bq1_Click(object sender, EventArgs e)
        {
            string ans = op.Splits(lbxQ.Items[int.Parse(lblstartQ.Text) - 1].ToString())[lbxQ.Items[int.Parse(lblstartQ.Text) - 1].ToString().Length - 6];
            string res = op.Wrong(RadioButton1, RadioButton2, RadioButton3, RadioButton4, ans, int.Parse(lblstartQ.Text));
            txtresult.Text += res;
            op.Fs(txtcheckid.Text, int.Parse(lblstartQ.Text), res, lblsttype.Text);
            lblsum.Text = (int.Parse(lblsum.Text) + op.Check_ans(RadioButton1, RadioButton2, RadioButton3, RadioButton4, ans)).ToString();
            Opp.EXPathsave(txtcheckid.Text, lblsttype.Text, lblsum.Text, int.Parse(lblstartQ.Text)+1);
            Bq1.Visible = false;
            RadioButton1.Checked = false;
            RadioButton2.Checked = false;
            RadioButton3.Checked = false;
            RadioButton4.Checked = false;
            lbltimeout.Text = op.new_time(txtcheckid.Text,lblsttype.Text);
            string Regaster = op.ban(txtcheckid.Text);
            if (Regaster == "F" || Regaster == "f")
            {
                Finsh();
                Panel5.Visible = true;
            }
            else if (int.Parse(lblHQN.Text) < int.Parse(lblstartQ.Text)+1)
                Finsh();
            else
            {
                Imq1.ImageUrl = @lbxQ.Items[int.Parse(lblstartQ.Text)].ToString();
                lblstartQ.Text = (int.Parse(lblstartQ.Text) + 1).ToString();
            }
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
        protected void btndown_Click(object sender, EventArgs e)
        {
            try
            {
                Response.Clear();
                Response.ContentType = "application/octect-stream";
                Response.AppendHeader("content-disposition", "filename=" + txtcheckid.Text + "_" + lblsttype.Text + "_" + DateTime.Now.Month + "_" + DateTime.Now.Day + ".pdf");
                Response.TransmitFile(File.ReadAllText(Server.MapPath("~\\datay\\disklocatin.txt"))[1] + @":\4o8l\exam pdf\classes\" + txtcheckid.Text + "_" + lblsttype.Text + "_" + DateTime.Now.Month + "_" + DateTime.Now.Day + ".pdf");
                Response.End();
            }
            catch
            {
                Response.Clear();
                Response.End();
            }
        }
        protected void Timer2_Tick(object sender, EventArgs e)
        {
                lbltimeout.Text = op.new_time(txtcheckid.Text, lblsttype.Text);
                string Regaster = op.ban(txtcheckid.Text);
                if (Regaster == "F" || Regaster == "f")
                {
                    Finsh();
                    Panel5.Visible = true;
                    UpQustions.Update();
                }
        }
    }
}