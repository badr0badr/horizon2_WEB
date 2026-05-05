using iTextSharp;
using iTextSharp.text;
using iTextSharp.text.pdf;
using operation;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.Adapters;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace HorizonScore
{
    public partial class exam : System.Web.UI.Page
    {
        private static string con = ConfigurationManager.ConnectionStrings["sqlcon"].ConnectionString;
        private static SqlConnection sqlconn = new SqlConnection(con);
        SqlCommand cmd;
        SqlDataReader dr;
        private string[] qres = new string[41];
        private string[] z = new string[41];
        Opp op = new Opp();
        public string datefull()
        {
            cmd = new SqlCommand("declare @HH nvarchar(2),@MN nvarchar(2),@date nvarchar(20) set @HH= DATEPART(HH,GETDATE()) set @MN= DATEPART(MI,GETDATE()) set @date=@HH+':'+@MN select @date", sqlconn);
            Open_sql();
            string x = cmd.ExecuteScalar().ToString();
            Close_sql();
            return x;
        }
        private void Open_sql()
        {
            try
            {
                sqlconn.Open();
            }
            catch
            {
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
        private void btnrun(int i)
        {
            string ans = op.Split(lbxQ.Items[i - 1].ToString())[lbxQ.Items[i - 1].ToString().Length - 6].ToString();
            string res = op.Wrong(UpQustions.FindControl("RadioButton" + (4 * i - 3)) as RadioButton, UpQustions.FindControl("RadioButton" + (4 * i - 2)) as RadioButton, UpQustions.FindControl("RadioButton" + (4 * i - 1)) as RadioButton, UpQustions.FindControl("RadioButton" + (4 * i)) as RadioButton, ans, i);
            UpQustions.FindControl("Panelq" + i).Visible = false;
            txtresult.Text += res;
            UpQustions.FindControl("qm" + i).Visible = false;
            op.Fs(txtcheckid.Text, i, res, lblsttype.Text);
            lblsum.Text = (int.Parse(lblsum.Text) + op.Check_ans(UpQustions.FindControl("RadioButton" + (4 * i - 3)) as RadioButton, UpQustions.FindControl("RadioButton" + (4 * i - 2)) as RadioButton, UpQustions.FindControl("RadioButton" + (4 * i - 1)) as RadioButton, UpQustions.FindControl("RadioButton" + (4 * i)) as RadioButton, ans)).ToString();
            Opp.EXPathsave(txtcheckid.Text, lblsttype.Text, lblsum.Text, i);
            string Regaster = op.ban(txtcheckid.Text);
            if (Regaster == "F" || Regaster == "f")
            {
                Finsh();
                Panel5.Visible = true;
            }
            else if (int.Parse(lblHQN.Text) == i)
                Finsh();
            else
                UpQustions.FindControl("Panelq" + (i + 1)).Visible = true;
        }
        private void Finsh()
        {
            Timerr.Enabled = false;
            Panelhaed.Visible = false;
            double res = (double.Parse(lblsum.Text) * 100) / int.Parse(lblHQN.Text);
            Panel4.Visible = true;
            cmd = new SqlCommand("UPDATE [dbo].[exam_result] set [result] =@ca ,[totalresult] =@nm ,[note]=@ti where ID=@id and extype=@ty", sqlconn);
            cmd.Parameters.AddWithValue("@id", txtcheckid.Text);
            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
            cmd.Parameters.AddWithValue("@ca", lblsum.Text);
            cmd.Parameters.AddWithValue("@nm", Math.Round(res, 2));
            cmd.Parameters.AddWithValue("@ti", Label1.Text + "  " + lblhh.Text + ":" + lblmm.Text + ":" + lblss.Text);
            Open_sql();
            cmd.ExecuteNonQuery();
            Close_sql();
            string Regaster = op.ban(txtcheckid.Text);
            if (Regaster == "F" || Regaster == "f")
                btndown.Visible = false;
            txtresult.Text += "Result : " + lblsum.Text + "\n";
            char[] spid = op.Split(txtcheckid.Text);
            string sid = spid[0].ToString() + spid[1].ToString() + spid[2].ToString();
            string extype = "n";
            Open_sql();
            cmd = new SqlCommand("SELECT [examtype] FROM [dbo].[groupsetting] where groupid=@st", sqlconn);
            cmd.Parameters.AddWithValue("@st", sid);
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                extype = dr.GetValue(0).ToString();
            }
            Close_sql();
            /*for (int i = 1; i <= int.Parse(lblHQN.Text); i++)
                UpQustions.FindControl("Panelq" + i).Visible = true;
            txtresult.Visible = true;*/
            Uptlabl.Visible = false;
            btndown.Visible = false;
            if (spid[1].ToString() != "b")
            {
                Open_sql();
                cmd = new SqlCommand("UPDATE [dbo].[ST_IDs] SET [reguster] ='F' WHERE ID=@st", sqlconn);
                cmd.Parameters.AddWithValue("@st", txtcheckid.Text);
                cmd.ExecuteNonQuery();
                Close_sql();
            }
        }
        private void pstart(int num)
        {
            switch (num)
            {
                case 1:
                    Panelq1.Visible = true;
                    break;
                case 2:
                    Panelq2.Visible = true;
                    break;
                case 3:
                    Panelq3.Visible = true;
                    break;
                case 4:
                    Panelq4.Visible = true;
                    break;
                case 5:
                    Panelq5.Visible = true;
                    break;
                case 6:
                    Panelq6.Visible = true;
                    break;
                case 7:
                    Panelq7.Visible = true;
                    break;
                case 8:
                    Panelq8.Visible = true;
                    break;
                case 9:
                    Panelq9.Visible = true;
                    break;
                case 10:
                    Panelq10.Visible = true;
                    break;
                case 11:
                    Panelq11.Visible = true;
                    break;
                case 12:
                    Panelq12.Visible = true;
                    break;
                case 13:
                    Panelq13.Visible = true;
                    break;
                case 14:
                    Panelq14.Visible = true;
                    break;
                case 15:
                    Panelq15.Visible = true;
                    break;
                case 16:
                    Panelq16.Visible = true;
                    break;
                case 17:
                    Panelq17.Visible = true;
                    break;
                case 18:
                    Panelq18.Visible = true;
                    break;
                case 19:
                    Panelq19.Visible = true;
                    break;
                case 20:
                    Panelq20.Visible = true;
                    break;
                case 21:
                    Panelq21.Visible = true;
                    break;
                case 22:
                    Panelq22.Visible = true;
                    break;
                case 23:
                    Panelq23.Visible = true;
                    break;
                case 24:
                    Panelq24.Visible = true;
                    break;
                case 25:
                    Panelq25.Visible = true;
                    break;
                case 26:
                    Panelq26.Visible = true;
                    break;
                case 27:
                    Panelq27.Visible = true;
                    break;
                case 28:
                    Panelq28.Visible = true;
                    break;
                case 29:
                    Panelq29.Visible = true;
                    break;
                case 30:
                    Panelq30.Visible = true;
                    break;
                case 31:
                    Panelq31.Visible = true;
                    break;
                case 32:
                    Panelq32.Visible = true;
                    break;
                case 33:
                    Panelq33.Visible = true;
                    break;
                case 34:
                    Panelq34.Visible = true;
                    break;
                case 35:
                    Panelq35.Visible = true;
                    break;
                case 36:
                    Panelq36.Visible = true;
                    break;
                case 37:
                    Panelq37.Visible = true;
                    break;
                case 38:
                    Panelq38.Visible = true;
                    break;
                case 39:
                    Panelq39.Visible = true;
                    break;
                case 40:
                    Panelq40.Visible = true;
                    break;
            }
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
            string idd = "null";
            Open_sql();
            cmd = new SqlCommand("SELECT [Name] FROM [dbo].[ST_Data] WHERE ID=@st", sqlconn);
            cmd.Parameters.AddWithValue("@st", txtcheckid.Text);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                idd = dr.GetValue(0).ToString();
            }
            Close_sql();
            if (idd == "null")
                Label6.Text = "enter your correct ID";
            else
            {
                char[] spid = op.Split(txtcheckid.Text);
                string sid = spid[0].ToString() + spid[1].ToString() + spid[2].ToString();
                string fir = spid[0].ToString() + spid[1].ToString();
                Open_sql();
                string tim = "";
                cmd = new SqlCommand("SELECT [timein],[HQN],[type],[month] FROM [dbo].[groupsetting] where groupid=@st", sqlconn);
                cmd.Parameters.AddWithValue("@st", sid);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    tim = dr.GetValue(0).ToString();
                    lbltimein.Text = dr.GetValue(0).ToString();
                    lblHQN.Text = dr.GetValue(1).ToString();
                    lblsttype.Text = dr.GetValue(2).ToString();
                    lblmonth.Text = dr.GetValue(3).ToString();
                }
                Close_sql();
                //lblsttype.Text = "C_Exam";
                lbltimeout.Text = DateTime.Now.AddMinutes(int.Parse(lbltimein.Text)).ToShortTimeString();
                lbltimein.Text = DateTime.Now.ToShortTimeString();
                string Regaster = "null";
                Open_sql();
                cmd = new SqlCommand("SELECT [reguster] FROM [dbo].[ST_IDs] WHERE ID=@st", sqlconn);
                cmd.Parameters.AddWithValue("@st", txtcheckid.Text);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Regaster = dr.GetValue(0).ToString();
                }
                Close_sql();
                if (Regaster == "F" || Regaster == "f")
                {
                    Panel5.Visible = true;
                    Panelcheack.Visible = false;
                }
                else
                {
                    string show = "N";
                    if (show == "") { }
                    lblentercheak.Text = "null";
                    lblprestart.Text = "1";
                    cmd = new SqlCommand("SELECT [ID] FROM [dbo].[exam_result] where ID=@st and extype=@ty", sqlconn);
                    cmd.Parameters.AddWithValue("@st", txtcheckid.Text);
                    cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                    try
                    {
                        Open_sql();
                        lblentercheak.Text = cmd.ExecuteScalar().ToString();
                        Close_sql();
                    }
                    catch { }
                    if (lblentercheak.Text == "null")
                    {
                        string frsid = spid[0].ToString() + spid[1].ToString() + spid[2].ToString();


                       /* Open_sql();
                       cmd = new SqlCommand("SELECT [Q_path] FROM [dbo].[Randomexam] where [groupid]='"+ frsid + "'", sqlconn);
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            string x = dr.GetValue(0).ToString();
                            lbxQ.Items.Add(dr.GetValue(0).ToString());
                        }
                        Close_sql();*/


                       
                        ////new edit
                        ListBox lstype = new ListBox();
                        ListBox lslesson = new ListBox();
                        ListBox lsnq = new ListBox();
                        Open_sql();
                        cmd = new SqlCommand("SELECT [type],[lesson],[nq] FROM [dbo].[group_exam_setting] where [groupid]=@id and [maintype]=@mt", sqlconn);
                        cmd.Parameters.AddWithValue("@id", frsid);
                        cmd.Parameters.AddWithValue("@mt", lblsttype.Text);
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            lstype.Items.Add(dr.GetValue(0).ToString());
                            lslesson.Items.Add(dr.GetValue(1).ToString());
                            lsnq.Items.Add(dr.GetValue(2).ToString());
                        }
                        Close_sql();
                        for (int i = 0; i < lstype.Items.Count; i++)
                        {
                            Open_sql();
                            cmd = new SqlCommand("SELECT TOP " + lsnq.Items[i].Text + " [Q_path] FROM [dbo].[" + frsid + "_examination_Q_data] where department=@dp and [Q_unit]=@qu and Q_path not like '%F%'  order by NEWID()", sqlconn);
                            cmd.Parameters.AddWithValue("@dp", lstype.Items[i].Text);
                            cmd.Parameters.AddWithValue("@qu", lslesson.Items[i].Text);
                            dr = cmd.ExecuteReader();
                            while (dr.Read())
                            {
                                lbxQ.Items.Add(dr.GetValue(0).ToString());
                            }
                            Close_sql();
                        }
                       
                        ////////////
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
                            string[] time = dr.GetValue(0).ToString().Split('/');
                            lbltimein.Text = time[0];
                            lbltimeout.Text = time[1];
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
                        for (int i = 1; i < int.Parse(lblprestart.Text); i++)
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
                    // if (show == "Y")
                    {
                        for (int i = 0; i < int.Parse(lblHQN.Text); i++)
                        {
                            (UpQustions.FindControl("Imq" + (i+1)) as System.Web.UI.WebControls.Image).ImageUrl = @lbxQ.Items[i].ToString();
                        }
                        if (spid[1].ToString() != "b")
                            Label4.Text = txtcheckid.Text;
                        if (lblentercheak.Text == "null")
                        {
                            cmd = new SqlCommand("INSERT INTO [dbo].[exam_result] ([ID],[timeinout],[extype],[HQN],[month]) values (@id,@tm,@ty,@qn,@mt)", sqlconn);
                            cmd.Parameters.AddWithValue("@id", txtcheckid.Text);
                            cmd.Parameters.AddWithValue("@tm", lbltimein.Text + "/" + lbltimeout.Text);
                            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                            cmd.Parameters.AddWithValue("@qn", lblHQN.Text);
                            cmd.Parameters.AddWithValue("@mt", lblmonth.Text);
                            Open_sql();
                            cmd.ExecuteNonQuery();
                            Close_sql();
                            /////////////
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
                        }
                        Label3.Text = idd;
                        if (DateTime.Compare(DateTime.Parse(lbltimein.Text), DateTime.Parse(datefull())) <= 0 && DateTime.Compare(DateTime.Parse(lbltimeout.Text), DateTime.Parse(datefull())) >= 0)
                        {
                            lbltimelogin.Text = lbltimein.Text;
                            if (DateTime.Compare(DateTime.Parse(lbltimein.Text), DateTime.Parse(datefull())) <= 0)
                                lbltimelogin.Text = datefull();
                            string[] tm;
                            if (lblentercheak.Text != "null")
                                tm = DateTime.Parse(lbltimeout.Text).Subtract(DateTime.Parse(datefull())).ToString().Split(':');
                            else
                                tm = DateTime.Parse(lbltimeout.Text).Subtract(DateTime.Parse(lbltimelogin.Text)).ToString().Split(':');
                            lblhh.Text = tm[0];
                            lblmm.Text = tm[1];
                            lblss.Text = "0";
                            Timerr.Enabled = true;
                            Uptlabl.Visible = true;
                            Panelcheack.Visible = false;
                            Panelhaed.Visible = true;
                            txtcheckid.Visible = false;
                            if (lblentercheak.Text == "null")
                                Panelq1.Visible = true;
                            else
                            {
                                UpQustions.FindControl("Panelq" + lblprestart.Text).Visible = true;
                            }
                            lblcheakexam.Text = "N";
                        }
                        else
                        {
                            lbltime.Text = lbltimein.Text;
                            Panel6.Visible = true;
                            Panelcheack.Visible = false;
                            Panelhaed.Visible = true;
                            Timerr.Enabled = true;
                        }
                    }
                }
            }
        }
        protected void Timer_Tick(object sender, EventArgs e)
        {
            if (DateTime.Compare(DateTime.Parse(lbltimein.Text), DateTime.Parse(datefull())) <= 0 && DateTime.Compare(DateTime.Parse(lbltimeout.Text), DateTime.Parse(datefull())) >= 0)
            {
                if (lblcheakexam.Text == "N")
                {
                    lblcheakexam.Text = "Y";
                    lbltimelogin.Text = lbltimein.Text;
                    if (DateTime.Compare(DateTime.Parse(lbltimein.Text), DateTime.Parse(datefull())) <= 0)
                        lbltimelogin.Text = datefull();
                    string[] tm;
                    if (lblentercheak.Text != "null")
                        tm = DateTime.Parse(lbltimeout.Text).Subtract(DateTime.Parse(datefull())).ToString().Split(':');
                    else
                        tm = DateTime.Parse(lbltimeout.Text).Subtract(DateTime.Parse(lbltimelogin.Text)).ToString().Split(':');
                    lblhh.Text = tm[0];
                    lblmm.Text = tm[1];
                    lblss.Text = "0";
                    Uptlabl.Visible = true;
                    Panelcheack.Visible = false;
                    Panelhaed.Visible = true;
                    txtcheckid.Visible = false;
                    if (lblentercheak.Text == "null")
                        Panelq1.Visible = true;
                    else
                    {
                        UpQustions.FindControl("Panelq" + lblprestart.Text).Visible = true;
                    }
                }
                lblss.Text = (int.Parse(lblss.Text) - 1).ToString();
                if (int.Parse(lblss.Text) < 0)
                {
                    lblmm.Text = (int.Parse(lblmm.Text) - 1).ToString();
                    lblss.Text = "59";
                }
                if (int.Parse(lblmm.Text) < 0)
                {
                    lblhh.Text = (int.Parse(lblhh.Text) - 1).ToString();
                    lblmm.Text = "59";
                }
                if (int.Parse(lblhh.Text) < 0)
                {
                    Label1.Text = "time out";
                    Timerr.Enabled = false;
                    Panel1.Visible = false;
                    for (int i = 1; i <= 40; i++)
                    {
                        UpQustions.FindControl("Panelq" + i).Visible = false;
                    }
                    Finsh();
                    UpQustions.Update();
                }
            }
            else
                lblcheakexam.Text = "N";
            Close_sql();
            {
                /*if (lblentertimer.Text == "N" && lblouttimer.Text == "N")
                if (DateTime.Compare(DateTime.Parse(Session["tm"].ToString()), DateTime.Now) >= 0)
                    {
                        Ltime.Text = "time left :" + ((Int32)DateTime.Parse(Session["tm"].ToString()).Subtract(DateTime.Now).TotalHours).ToString() +
                            " : " + (((Int32)DateTime.Parse(Session["tm"].ToString()).Subtract(DateTime.Now).TotalMinutes) % 60).ToString() +
                            " : " + (((Int32)DateTime.Parse(Session["tm"].ToString()).Subtract(DateTime.Now).TotalSeconds) % 60).ToString();

                        lblsubtime.Text = ((((Int32)DateTime.Parse(Session["tm"].ToString()).Subtract(DateTime.Now).TotalHours) * 60)
                             + (((Int32)DateTime.Parse(Session["tm"].ToString()).Subtract(DateTime.Now).TotalMinutes) % 60)).ToString();
                    }
                    else
                    {
                        Ltime.Text = "time out";
                        for (int i = 1; i <= 40; i++)
                        {
                            UpQustions.FindControl("Panelq" + i).Visible = false;
                        }
                        Finsh();
                    }
                else
                {
                    if (DateTime.Compare(DateTime.Parse(Session["tm"].ToString()), DateTime.Now) >= 0)
                    {
                        Ltime.Text = "time left :" + ((Int32)DateTime.Parse(Session["tm"].ToString()).Subtract(DateTime.Now).TotalHours).ToString() +
                            " : " + (((Int32)DateTime.Parse(Session["tm"].ToString()).Subtract(DateTime.Now).TotalMinutes) % 60).ToString() +
                            " : " + (((Int32)DateTime.Parse(Session["tm"].ToString()).Subtract(DateTime.Now).TotalSeconds) % 60).ToString();

                        lblsubtime.Text = ((((Int32)DateTime.Parse(Session["tm"].ToString()).Subtract(DateTime.Now).TotalHours) * 60)
                             + (((Int32)DateTime.Parse(Session["tm"].ToString()).Subtract(DateTime.Now).TotalMinutes) % 60)).ToString();
                    }
                    else
                    {
                        Ltime.Text = "time out";
                        for (int i = 1; i <= 40; i++)
                        {
                            UpQustions.FindControl("Panelq" + i).Visible = false;
                        }
                        Finsh();
                    }
                }*/
            }
        }
        protected void Bq40_Click(object sender, EventArgs e)
        {
            z[40] = op.Split(lbxQ.Items[39].ToString())[lbxQ.Items[39].ToString().Length - 6].ToString();
            qres[40] = op.Wrong(RadioButton157, RadioButton158, RadioButton159, RadioButton160, z[40], 40);
            txtresult.Text += qres[40];
            Panelq40.Visible = false;
            op.Fs(txtcheckid.Text, 40, qres[40], lblsttype.Text);
            lblsum.Text = (int.Parse(lblsum.Text) + op.Check_ans(RadioButton157, RadioButton158, RadioButton159, RadioButton160, z[40])).ToString();
            Opp.EXPathsave(txtcheckid.Text, lblsttype.Text, lblsum.Text, 40);
            qm40.Visible = false;
            Finsh();
        }

        #region Question buttons
        protected void Bq1_Click(object sender, EventArgs e)
        {
            btnrun(1);

            /*z[1] = op.Split(lbxQ.Items[0].ToString())[lbxQ.Items[0].ToString().Length - 6].ToString();
            qres[1] = op.Wrong(RadioButton1, RadioButton2, RadioButton3, RadioButton4, z[1], 1);
            Panelq1.Visible = false;
            qm1.Visible = false;
            txtresult.Text += qres[1];
            op.Fs(txtcheckid.Text, 1, lblmonth.Text, qres[1], lblsttype.Text);
            lblsum.Text = (int.Parse(lblsum.Text) + op.Check_ans(RadioButton1, RadioButton2, RadioButton3, RadioButton4, z[1])).ToString();
            Opp.EXPathsave(txtcheckid.Text, lblsttype.Text, lblsubtime.Text, lblmonth.Text, lblsum.Text, 1);
            if (int.Parse(lblHQN.Text) == 1)
            {
                Finsh();
                Panel4.Visible = true;
            }
            else
                Panelq2.Visible = true;*/
        }

        protected void Bq2_Click(object sender, EventArgs e)
        {
            btnrun(2);
        }
        protected void Bq3_Click(object sender, EventArgs e)
        {
            btnrun(3);
        }

        protected void Bq4_Click(object sender, EventArgs e)
        {
            btnrun(4);
        }

        protected void Bq5_Click(object sender, EventArgs e)
        {
            btnrun(5);
        }

        protected void Bq6_Click(object sender, EventArgs e)
        {
            btnrun(6);
        }

        protected void Bq7_Click(object sender, EventArgs e)
        {
            btnrun(7);
        }

        protected void Bq8_Click(object sender, EventArgs e)
        {
            btnrun(8);
        }

        protected void Bq9_Click(object sender, EventArgs e)
        {
            btnrun(9);
        }

        protected void Bq10_Click(object sender, EventArgs e)
        {
            btnrun(10);
        }

        protected void Bq11_Click(object sender, EventArgs e)
        {
            btnrun(11);
        }

        protected void Bq12_Click(object sender, EventArgs e)
        {
            btnrun(12);
        }

        protected void Bq13_Click(object sender, EventArgs e)
        {
            btnrun(13);
        }

        protected void Bq14_Click(object sender, EventArgs e)
        {
            btnrun(14);
        }

        protected void Bq15_Click(object sender, EventArgs e)
        {
            btnrun(15);
        }

        protected void Bq16_Click(object sender, EventArgs e)
        {
            btnrun(16);
        }

        protected void Bq17_Click(object sender, EventArgs e)
        {
            btnrun(17);
        }

        protected void Bq18_Click(object sender, EventArgs e)
        {
            btnrun(18);
        }

        protected void Bq19_Click(object sender, EventArgs e)
        {
            btnrun(19);
        }

        protected void Bq20_Click(object sender, EventArgs e)
        {
            btnrun(20);
        }

        protected void Bq21_Click(object sender, EventArgs e)
        {
            btnrun(21);
        }

        protected void Bq22_Click(object sender, EventArgs e)
        {
            btnrun(22);
        }

        protected void Bq23_Click(object sender, EventArgs e)
        {
            btnrun(23);
        }

        protected void Bq24_Click(object sender, EventArgs e)
        {
            btnrun(24);
        }

        protected void Bq25_Click(object sender, EventArgs e)
        {
            btnrun(25);
        }

        protected void Bq26_Click(object sender, EventArgs e)
        {
            btnrun(26);
        }

        protected void Bq27_Click(object sender, EventArgs e)
        {
            btnrun(27);
        }

        protected void Bq28_Click(object sender, EventArgs e)
        {
            btnrun(28);
        }

        protected void Bq29_Click(object sender, EventArgs e)
        {
            btnrun(29);
        }

        protected void Bq30_Click(object sender, EventArgs e)
        {
            btnrun(30);
        }

        protected void Bq31_Click(object sender, EventArgs e)
        {
            btnrun(31);
        }

        protected void Bq32_Click(object sender, EventArgs e)
        {
            btnrun(32);
        }

        protected void Bq33_Click(object sender, EventArgs e)
        {
            btnrun(33);
        }

        protected void Bq34_Click(object sender, EventArgs e)
        {
            btnrun(34);
        }

        protected void Bq35_Click(object sender, EventArgs e)
        {
            btnrun(35);
        }

        protected void Bq36_Click(object sender, EventArgs e)
        {
            btnrun(36);
        }

        protected void Bq37_Click(object sender, EventArgs e)
        {
            btnrun(37);
        }

        protected void Bq38_Click(object sender, EventArgs e)
        {
            btnrun(38);
        }

        protected void Bq39_Click(object sender, EventArgs e)
        {
            btnrun(39);
        }
#endregion

        #region RadioButtons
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

        protected void RadioButton5_CheckedChanged(object sender, EventArgs e)
        {
            Bq2.Visible = true;
        }

        protected void RadioButton6_CheckedChanged(object sender, EventArgs e)
        {
            Bq2.Visible = true;
        }

        protected void RadioButton7_CheckedChanged(object sender, EventArgs e)
        {
            Bq2.Visible = true;
        }

        protected void RadioButton8_CheckedChanged(object sender, EventArgs e)
        {
            Bq2.Visible = true;
        }

        protected void RadioButton9_CheckedChanged(object sender, EventArgs e)
        {
            Bq3.Visible = true;
        }

        protected void RadioButton10_CheckedChanged(object sender, EventArgs e)
        {
            Bq3.Visible = true;
        }

        protected void RadioButton11_CheckedChanged(object sender, EventArgs e)
        {
            Bq3.Visible = true;
        }

        protected void RadioButton12_CheckedChanged(object sender, EventArgs e)
        {
            Bq3.Visible = true;
        }

        protected void RadioButton13_CheckedChanged(object sender, EventArgs e)
        {
            Bq4.Visible = true;
        }

        protected void RadioButton14_CheckedChanged(object sender, EventArgs e)
        {
            Bq4.Visible = true;
        }

        protected void RadioButton15_CheckedChanged(object sender, EventArgs e)
        {
            Bq4.Visible = true;
        }

        protected void RadioButton16_CheckedChanged(object sender, EventArgs e)
        {
            Bq4.Visible = true;
        }

        protected void RadioButton17_CheckedChanged(object sender, EventArgs e)
        {
            Bq5.Visible = true;
        }

        protected void RadioButton18_CheckedChanged(object sender, EventArgs e)
        {
            Bq5.Visible = true;
        }

        protected void RadioButton19_CheckedChanged(object sender, EventArgs e)
        {
            Bq5.Visible = true;
        }

        protected void RadioButton20_CheckedChanged(object sender, EventArgs e)
        {
            Bq5.Visible = true;
        }

        protected void RadioButton21_CheckedChanged(object sender, EventArgs e)
        {
            Bq6.Visible = true;
        }

        protected void RadioButton22_CheckedChanged(object sender, EventArgs e)
        {
            Bq6.Visible = true;
        }

        protected void RadioButton23_CheckedChanged(object sender, EventArgs e)
        {
            Bq6.Visible = true;
        }

        protected void RadioButton24_CheckedChanged(object sender, EventArgs e)
        {
            Bq6.Visible = true;
        }

        protected void RadioButton25_CheckedChanged(object sender, EventArgs e)
        {
            Bq7.Visible = true;
        }

        protected void RadioButton26_CheckedChanged(object sender, EventArgs e)
        {
            Bq7.Visible = true;
        }

        protected void RadioButton27_CheckedChanged(object sender, EventArgs e)
        {
            Bq7.Visible = true;
        }

        protected void RadioButton28_CheckedChanged(object sender, EventArgs e)
        {
            Bq7.Visible = true;
        }

        protected void RadioButton29_CheckedChanged(object sender, EventArgs e)
        {
            Bq8.Visible = true;
        }

        protected void RadioButton30_CheckedChanged(object sender, EventArgs e)
        {
            Bq8.Visible = true;
        }

        protected void RadioButton31_CheckedChanged(object sender, EventArgs e)
        {
            Bq8.Visible = true;
        }

        protected void RadioButton32_CheckedChanged(object sender, EventArgs e)
        {
            Bq8.Visible = true;
        }

        protected void RadioButton33_CheckedChanged(object sender, EventArgs e)
        {
            Bq9.Visible = true;
        }

        protected void RadioButton34_CheckedChanged(object sender, EventArgs e)
        {
            Bq9.Visible = true;
        }

        protected void RadioButton35_CheckedChanged(object sender, EventArgs e)
        {
            Bq9.Visible = true;
        }

        protected void RadioButton36_CheckedChanged(object sender, EventArgs e)
        {
            Bq9.Visible = true;
        }

        protected void RadioButton37_CheckedChanged(object sender, EventArgs e)
        {
            Bq10.Visible = true;
        }

        protected void RadioButton38_CheckedChanged(object sender, EventArgs e)
        {
            Bq10.Visible = true;
        }

        protected void RadioButton39_CheckedChanged(object sender, EventArgs e)
        {
            Bq10.Visible = true;
        }

        protected void RadioButton40_CheckedChanged(object sender, EventArgs e)
        {
            Bq10.Visible = true;
        }

        protected void RadioButton41_CheckedChanged(object sender, EventArgs e)
        {
            Bq11.Visible = true;
        }

        protected void RadioButton42_CheckedChanged(object sender, EventArgs e)
        {
            Bq11.Visible = true;
        }

        protected void RadioButton43_CheckedChanged(object sender, EventArgs e)
        {
            Bq11.Visible = true;
        }

        protected void RadioButton44_CheckedChanged(object sender, EventArgs e)
        {
            Bq11.Visible = true;
        }

        protected void RadioButton45_CheckedChanged(object sender, EventArgs e)
        {
            Bq12.Visible = true;
        }

        protected void RadioButton46_CheckedChanged(object sender, EventArgs e)
        {
            Bq12.Visible = true;
        }

        protected void RadioButton47_CheckedChanged(object sender, EventArgs e)
        {
            Bq12.Visible = true;
        }

        protected void RadioButton48_CheckedChanged(object sender, EventArgs e)
        {
            Bq12.Visible = true;
        }

        protected void RadioButton49_CheckedChanged(object sender, EventArgs e)
        {
            Bq13.Visible = true;
        }

        protected void RadioButton50_CheckedChanged(object sender, EventArgs e)
        {
            Bq13.Visible = true;
        }

        protected void RadioButton51_CheckedChanged(object sender, EventArgs e)
        {
            Bq13.Visible = true;
        }

        protected void RadioButton52_CheckedChanged(object sender, EventArgs e)
        {
            Bq13.Visible = true;
        }

        protected void RadioButton53_CheckedChanged(object sender, EventArgs e)
        {
            Bq14.Visible = true;
        }

        protected void RadioButton54_CheckedChanged(object sender, EventArgs e)
        {
            Bq14.Visible = true;
        }

        protected void RadioButton55_CheckedChanged(object sender, EventArgs e)
        {
            Bq14.Visible = true;
        }

        protected void RadioButton56_CheckedChanged(object sender, EventArgs e)
        {
            Bq14.Visible = true;
        }

        protected void RadioButton57_CheckedChanged(object sender, EventArgs e)
        {
            Bq15.Visible = true;
        }

        protected void RadioButton58_CheckedChanged(object sender, EventArgs e)
        {
            Bq15.Visible = true;
        }

        protected void RadioButton59_CheckedChanged(object sender, EventArgs e)
        {
            Bq15.Visible = true;
        }

        protected void RadioButton60_CheckedChanged(object sender, EventArgs e)
        {
            Bq15.Visible = true;
        }

        protected void RadioButton61_CheckedChanged(object sender, EventArgs e)
        {
            Bq16.Visible = true;
        }

        protected void RadioButton62_CheckedChanged(object sender, EventArgs e)
        {
            Bq16.Visible = true;
        }

        protected void RadioButton63_CheckedChanged(object sender, EventArgs e)
        {
            Bq16.Visible = true;
        }

        protected void RadioButton64_CheckedChanged(object sender, EventArgs e)
        {
            Bq16.Visible = true;
        }

        protected void RadioButton65_CheckedChanged(object sender, EventArgs e)
        {
            Bq17.Visible = true;
        }

        protected void RadioButton66_CheckedChanged(object sender, EventArgs e)
        {
            Bq17.Visible = true;
        }

        protected void RadioButton67_CheckedChanged(object sender, EventArgs e)
        {
            Bq17.Visible = true;
        }

        protected void RadioButton68_CheckedChanged(object sender, EventArgs e)
        {
            Bq17.Visible = true;
        }

        protected void RadioButton69_CheckedChanged(object sender, EventArgs e)
        {
            Bq18.Visible = true;
        }

        protected void RadioButton70_CheckedChanged(object sender, EventArgs e)
        {
            Bq18.Visible = true;
        }

        protected void RadioButton71_CheckedChanged(object sender, EventArgs e)
        {
            Bq18.Visible = true;
        }

        protected void RadioButton72_CheckedChanged(object sender, EventArgs e)
        {
            Bq18.Visible = true;
        }

        protected void RadioButton73_CheckedChanged(object sender, EventArgs e)
        {
            Bq19.Visible = true;
        }

        protected void RadioButton74_CheckedChanged(object sender, EventArgs e)
        {
            Bq19.Visible = true;
        }

        protected void RadioButton75_CheckedChanged(object sender, EventArgs e)
        {
            Bq19.Visible = true;
        }

        protected void RadioButton76_CheckedChanged(object sender, EventArgs e)
        {
            Bq19.Visible = true;
        }

        protected void RadioButton77_CheckedChanged(object sender, EventArgs e)
        {
            Bq20.Visible = true;
        }

        protected void RadioButton78_CheckedChanged(object sender, EventArgs e)
        {
            Bq20.Visible = true;
        }

        protected void RadioButton79_CheckedChanged(object sender, EventArgs e)
        {
            Bq20.Visible = true;
        }

        protected void RadioButton80_CheckedChanged(object sender, EventArgs e)
        {
            Bq20.Visible = true;
        }

        protected void RadioButton81_CheckedChanged(object sender, EventArgs e)
        {
            Bq21.Visible = true;
        }

        protected void RadioButton82_CheckedChanged(object sender, EventArgs e)
        {
            Bq21.Visible = true;
        }

        protected void RadioButton83_CheckedChanged(object sender, EventArgs e)
        {
            Bq21.Visible = true;
        }

        protected void RadioButton84_CheckedChanged(object sender, EventArgs e)
        {
            Bq21.Visible = true;
        }

        protected void RadioButton85_CheckedChanged(object sender, EventArgs e)
        {
            Bq22.Visible = true;
        }

        protected void RadioButton86_CheckedChanged(object sender, EventArgs e)
        {
            Bq22.Visible = true;
        }

        protected void RadioButton87_CheckedChanged(object sender, EventArgs e)
        {
            Bq22.Visible = true;
        }

        protected void RadioButton88_CheckedChanged(object sender, EventArgs e)
        {
            Bq22.Visible = true;
        }

        protected void RadioButton89_CheckedChanged(object sender, EventArgs e)
        {
            Bq23.Visible = true;
        }

        protected void RadioButton90_CheckedChanged(object sender, EventArgs e)
        {
            Bq23.Visible = true;
        }

        protected void RadioButton91_CheckedChanged(object sender, EventArgs e)
        {
            Bq23.Visible = true;
        }

        protected void RadioButton92_CheckedChanged(object sender, EventArgs e)
        {
            Bq23.Visible = true;
        }

        protected void RadioButton93_CheckedChanged(object sender, EventArgs e)
        {
            Bq24.Visible = true;
        }

        protected void RadioButton94_CheckedChanged(object sender, EventArgs e)
        {
            Bq24.Visible = true;
        }

        protected void RadioButton95_CheckedChanged(object sender, EventArgs e)
        {
            Bq24.Visible = true;
        }

        protected void RadioButton96_CheckedChanged(object sender, EventArgs e)
        {
            Bq24.Visible = true;
        }

        protected void RadioButton97_CheckedChanged(object sender, EventArgs e)
        {
            Bq25.Visible = true;
        }

        protected void RadioButton98_CheckedChanged(object sender, EventArgs e)
        {
            Bq25.Visible = true;
        }

        protected void RadioButton99_CheckedChanged(object sender, EventArgs e)
        {
            Bq25.Visible = true;
        }

        protected void RadioButton100_CheckedChanged(object sender, EventArgs e)
        {
            Bq25.Visible = true;
        }

        protected void RadioButton101_CheckedChanged(object sender, EventArgs e)
        {
            Bq26.Visible = true;
        }

        protected void RadioButton102_CheckedChanged(object sender, EventArgs e)
        {
            Bq26.Visible = true;
        }

        protected void RadioButton103_CheckedChanged(object sender, EventArgs e)
        {
            Bq26.Visible = true;
        }

        protected void RadioButton104_CheckedChanged(object sender, EventArgs e)
        {
            Bq26.Visible = true;
        }

        protected void RadioButton105_CheckedChanged(object sender, EventArgs e)
        {
            Bq27.Visible = true;
        }

        protected void RadioButton106_CheckedChanged(object sender, EventArgs e)
        {
            Bq27.Visible = true;
        }

        protected void RadioButton107_CheckedChanged(object sender, EventArgs e)
        {
            Bq27.Visible = true;
        }

        protected void RadioButton108_CheckedChanged(object sender, EventArgs e)
        {
            Bq27.Visible = true;
        }

        protected void RadioButton109_CheckedChanged(object sender, EventArgs e)
        {
            Bq28.Visible = true;
        }

        protected void RadioButton110_CheckedChanged(object sender, EventArgs e)
        {
            Bq28.Visible = true;
        }

        protected void RadioButton111_CheckedChanged(object sender, EventArgs e)
        {
            Bq28.Visible = true;
        }

        protected void RadioButton112_CheckedChanged(object sender, EventArgs e)
        {
            Bq28.Visible = true;
        }

        protected void RadioButton113_CheckedChanged(object sender, EventArgs e)
        {
            Bq29.Visible = true;
        }

        protected void RadioButton114_CheckedChanged(object sender, EventArgs e)
        {
            Bq29.Visible = true;
        }

        protected void RadioButton115_CheckedChanged(object sender, EventArgs e)
        {
            Bq29.Visible = true;
        }

        protected void RadioButton116_CheckedChanged(object sender, EventArgs e)
        {
            Bq29.Visible = true;
        }

        protected void RadioButton117_CheckedChanged(object sender, EventArgs e)
        {
            Bq30.Visible = true;
        }

        protected void RadioButton118_CheckedChanged(object sender, EventArgs e)
        {
            Bq30.Visible = true;
        }

        protected void RadioButton119_CheckedChanged(object sender, EventArgs e)
        {
            Bq30.Visible = true;
        }

        protected void RadioButton120_CheckedChanged(object sender, EventArgs e)
        {
            Bq30.Visible = true;
        }

        protected void RadioButton121_CheckedChanged(object sender, EventArgs e)
        {
            Bq31.Visible = true;
        }

        protected void RadioButton122_CheckedChanged(object sender, EventArgs e)
        {
            Bq31.Visible = true;
        }

        protected void RadioButton123_CheckedChanged(object sender, EventArgs e)
        {
            Bq31.Visible = true;
        }

        protected void RadioButton124_CheckedChanged(object sender, EventArgs e)
        {
            Bq31.Visible = true;
        }

        protected void RadioButton125_CheckedChanged(object sender, EventArgs e)
        {
            Bq32.Visible = true;
        }

        protected void RadioButton126_CheckedChanged(object sender, EventArgs e)
        {
            Bq32.Visible = true;
        }

        protected void RadioButton127_CheckedChanged(object sender, EventArgs e)
        {
            Bq32.Visible = true;
        }

        protected void RadioButton128_CheckedChanged(object sender, EventArgs e)
        {
            Bq32.Visible = true;
        }

        protected void RadioButton129_CheckedChanged(object sender, EventArgs e)
        {
            Bq33.Visible = true;
        }

        protected void RadioButton130_CheckedChanged(object sender, EventArgs e)
        {
            Bq33.Visible = true;
        }

        protected void RadioButton131_CheckedChanged(object sender, EventArgs e)
        {
            Bq33.Visible = true;
        }

        protected void RadioButton132_CheckedChanged(object sender, EventArgs e)
        {
            Bq33.Visible = true;
        }

        protected void RadioButton133_CheckedChanged(object sender, EventArgs e)
        {
            Bq34.Visible = true;
        }

        protected void RadioButton134_CheckedChanged(object sender, EventArgs e)
        {
            Bq34.Visible = true;
        }

        protected void RadioButton135_CheckedChanged(object sender, EventArgs e)
        {
            Bq34.Visible = true;
        }

        protected void RadioButton136_CheckedChanged(object sender, EventArgs e)
        {
            Bq34.Visible = true;
        }

        protected void RadioButton137_CheckedChanged(object sender, EventArgs e)
        {
            Bq35.Visible = true;
        }

        protected void RadioButton138_CheckedChanged(object sender, EventArgs e)
        {
            Bq35.Visible = true;
        }

        protected void RadioButton139_CheckedChanged(object sender, EventArgs e)
        {
            Bq35.Visible = true;
        }

        protected void RadioButton140_CheckedChanged(object sender, EventArgs e)
        {
            Bq35.Visible = true;
        }

        protected void RadioButton141_CheckedChanged(object sender, EventArgs e)
        {
            Bq36.Visible = true;
        }

        protected void RadioButton142_CheckedChanged(object sender, EventArgs e)
        {
            Bq36.Visible = true;
        }

        protected void RadioButton143_CheckedChanged(object sender, EventArgs e)
        {
            Bq36.Visible = true;
        }

        protected void RadioButton144_CheckedChanged(object sender, EventArgs e)
        {
            Bq36.Visible = true;
        }

        protected void RadioButton145_CheckedChanged(object sender, EventArgs e)
        {
            Bq37.Visible = true;
        }

        protected void RadioButton146_CheckedChanged(object sender, EventArgs e)
        {
            Bq37.Visible = true;
        }

        protected void RadioButton147_CheckedChanged(object sender, EventArgs e)
        {
            Bq37.Visible = true;
        }

        protected void RadioButton148_CheckedChanged(object sender, EventArgs e)
        {
            Bq37.Visible = true;
        }

        protected void RadioButton149_CheckedChanged(object sender, EventArgs e)
        {
            Bq38.Visible = true;
        }

        protected void RadioButton150_CheckedChanged(object sender, EventArgs e)
        {
            Bq38.Visible = true;
        }

        protected void RadioButton151_CheckedChanged(object sender, EventArgs e)
        {
            Bq38.Visible = true;
        }

        protected void RadioButton152_CheckedChanged(object sender, EventArgs e)
        {
            Bq38.Visible = true;
        }

        protected void RadioButton153_CheckedChanged(object sender, EventArgs e)
        {
            Bq39.Visible = true;
        }

        protected void RadioButton154_CheckedChanged(object sender, EventArgs e)
        {
            Bq39.Visible = true;
        }

        protected void RadioButton155_CheckedChanged(object sender, EventArgs e)
        {
            Bq39.Visible = true;
        }

        protected void RadioButton156_CheckedChanged(object sender, EventArgs e)
        {
            Bq39.Visible = true;
        }

        protected void RadioButton157_CheckedChanged(object sender, EventArgs e)
        {
            Bq40.Visible = true;
        }

        protected void RadioButton158_CheckedChanged(object sender, EventArgs e)
        {
            Bq40.Visible = true;
        }

        protected void RadioButton159_CheckedChanged(object sender, EventArgs e)
        {
            Bq40.Visible = true;
        }

        protected void RadioButton160_CheckedChanged(object sender, EventArgs e)
        {
            Bq40.Visible = true;
        }
#endregion

        protected void btndown_Click(object sender, EventArgs e)
        {
            createpdf_new_exam(txtcheckid.Text, lblsttype.Text, int.Parse(lblHQN.Text), lbxQ);
            if(File.Exists(Server.MapPath("~\\exam pdf temp\\") + txtcheckid.Text + "_" + lblsttype.Text + "_" + DateTime.Now.Month + ".pdf"))
            {
                Response.Clear();
                Response.ContentType = "application/octect-stream";
                Response.AppendHeader("content-disposition", "filename=" + txtcheckid.Text + "_" + lblsttype.Text + "_" + DateTime.Now.Month +".pdf");
                Response.TransmitFile(Server.MapPath("~\\exam pdf temp\\") + txtcheckid.Text + "_" + lblsttype.Text + "_" + DateTime.Now.Month + ".pdf");
                Response.End();
            }
        }
        public void createpdf_new_exam(string intid, string type, int qnum, ListBox listQ)
        {
            Document pdfd;
            pdfd = new Document(PageSize.A4, 5f, 5f, 10f, 10f);
            iTextSharp.text.Font font = FontFactory.GetFont(iTextSharp.text.Font.FontFamily.TIMES_ROMAN.ToString(), 16, iTextSharp.text.Font.NORMAL);
            iTextSharp.text.Image imaget = null;
            Paragraph pr1 = new Paragraph();
            System.Drawing.Image images;
            try
            {
                PdfWriter pwrt = PdfWriter.GetInstance(pdfd, new FileStream(Server.MapPath("~\\exam pdf temp\\") + intid + "_" + type + "_" + DateTime.Now.Month + ".pdf", FileMode.Create));
                pdfd.Open();
                double perc = 1;
                int maxwidth = int.Parse(pdfd.PageSize.Width.ToString());
                int maxheight = int.Parse(pdfd.PageSize.Height.ToString());
                System.Drawing.Image imagea = System.Drawing.Image.FromFile(Server.MapPath("~\\datay\\ll.png"));
            N:
                double widh = imagea.Width * perc;
                if (widh > maxwidth - 20)
                {
                    perc -= 0.01;
                    goto N;
                }
                imagea = resize(imagea, (int)(imagea.Width * perc), (int)(imagea.Height * perc));
                imaget = iTextSharp.text.Image.GetInstance(imagea, System.Drawing.Imaging.ImageFormat.Jpeg);
                imaget.Alignment = Element.ALIGN_LEFT;
                pdfd.Add(imaget);
                int hig = (int)(imagea.Height * perc);
                ///////////////////////////////
                for (int i = 0; i < qnum; i++)
                {
                    images = System.Drawing.Image.FromFile(Server.MapPath("~\\") + listQ.Items[i].ToString());
                    double percent = 1;
                p:
                    double wid = images.Width * percent;
                    if (wid > maxwidth - 30)
                    {
                        percent -= 0.01;
                        goto p;
                    }
                    pr1 = new Paragraph((i + 1) + " )", font);
                    images = resize(images, (int)(images.Width * percent), (int)(images.Height * percent));
                    imaget = iTextSharp.text.Image.GetInstance(images, System.Drawing.Imaging.ImageFormat.Jpeg);
                    imaget.Alignment = Element.ALIGN_LEFT;
                    hig = hig + 25 + (int)(images.Height * percent);
                Y:
                    if (hig > maxheight - 10)
                    {
                        hig = 20;
                        pdfd.NewPage();
                        goto Y;
                    }
                    else
                    {
                        pdfd.Add(pr1);
                        pdfd.Add(imaget);
                    }
                }
                pdfd.Close();
            }
            catch
            {
                if (pdfd.IsOpen() == true)
                    pdfd.Close();
            }
        }
        private System.Drawing.Image resize(System.Drawing.Image image, int w, int h)
        {
            Bitmap btm = new Bitmap(w, h);
            Graphics gr = Graphics.FromImage(btm);
            gr.DrawImage(image, 0, 0, w, h);
            gr.Dispose();
            return btm;
        }
    }
}