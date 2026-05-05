using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HorizonScore
{
    public partial class periodic : System.Web.UI.Page
    {
        private static string con = ConfigurationManager.ConnectionStrings["sqlcon"].ConnectionString;
        SqlConnection sqlconn = new SqlConnection(con);
        SqlCommand cmd;
        SqlDataReader dr;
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
        void run_btn(int num)
        {
            lblstartQ.Text = num.ToString();
            Imq1.ImageUrl = @lbxQ.Items[num - 1].ToString();
            RadioButton1.Checked = false;
            RadioButton2.Checked = false;
            RadioButton3.Checked = false;
            RadioButton4.Checked = false;
        }
        void Finsh()
        {
            tbq.Visible = false;
            Timerr.Enabled = true;
            lblcomplete.Visible = false;
            lblerror.Visible = false;
            int sum = 0;
            double totalsum;
            for (int i = 1; i <= lbxQ.Items.Count; i++)
            {
                Open_sql();
                cmd = new SqlCommand("SELECT [Q" + i + "] FROM [dbo].[periodic_result] where [ID]=@id and [examtype]=@ty", sqlconn);
                cmd.Parameters.AddWithValue("@id", lblid.Text);
                cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    if (dr.GetValue(0).ToString().Length == 2 && dr.GetValue(0).ToString()[0] == dr.GetValue(0).ToString()[1])
                    {
                        sum++;
                    }
                }
                Close_sql();
            }
            totalsum = (sum * 100 / lbxQ.Items.Count);
            Open_sql();
            cmd = new SqlCommand("UPDATE [dbo].[periodic_result] SET [result] = @rs,[totalresult] =@tr,[Note] = @nt WHERE [examtype]=@ty and [ID]=@id", sqlconn);
            cmd.Parameters.AddWithValue("@id", lblid.Text);
            cmd.Parameters.AddWithValue("@rs", sum);
            cmd.Parameters.AddWithValue("@nt", Ltime.Text);
            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
            cmd.Parameters.AddWithValue("@tr", Math.Round(totalsum, 2));
            cmd.ExecuteNonQuery();
            Close_sql();
            lblcomplete.Visible = true;
            lblcomplete.Text = "you have finshed your exam";
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                try
                {
                    lblcomplete.Visible = false;
                    lblerror.Visible = false;
                    tbq.Visible = false;
                    lblid.Text = Session["idstud"].ToString();
                   // lblid.Text = "2he40";
                    cmd = new SqlCommand("SELECT [Name] FROM [dbo].[ST_Data] where [ID]=@id", sqlconn);
                    cmd.Parameters.AddWithValue("@id", lblid.Text);
                    Open_sql();
                    try
                    {
                        lblname.Text = cmd.ExecuteScalar().ToString();
                    }
                    catch { }
                    Close_sql();
                    string chek = "N";
                    string indate = "";
                    int houres = 0;
                    Open_sql();
                    cmd = new SqlCommand("SELECT [timein],[type],[timeout] FROM [dbo].[groupsetting] where [groupid]=@id", sqlconn);
                    cmd.Parameters.AddWithValue("@id", lblid.Text[0].ToString() + lblid.Text[1].ToString() + lblid.Text[2].ToString());
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        indate = dr.GetValue(0).ToString();
                        houres = int.Parse(dr.GetValue(2).ToString());
                        lblsttype.Text = dr.GetValue(1).ToString();
                    }
                    Close_sql();
                    if (DateTime.Compare(DateTime.Parse(indate), DateTime.Now) > 0)
                    {
                        lblerror.Visible = true;
                        lblerror.Text = "your exam will start at " + indate;
                    }
                    else
                    {
                        tbq.Visible = true;
                        Open_sql();
                        cmd = new SqlCommand("SELECT [ID] FROM [dbo].[periodic_result] where [examtype]='" + lblsttype.Text + "' and [ID]='" + lblid.Text + "'", sqlconn);
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            chek = dr.GetValue(0).ToString();
                        }
                        Close_sql();
                        if (chek == "N")
                        {
                            Close_sql();
                            lbltimeout.Text = DateTime.Parse(indate).AddMinutes(houres).ToShortTimeString();
                            Open_sql();
                            cmd = new SqlCommand("SELECT [Q_path] FROM [dbo].[Randomexam] where [Groupid]=@id order by NEWID()", sqlconn);
                            cmd.Parameters.AddWithValue("@id", lblid.Text[0].ToString() + lblid.Text[1].ToString() + lblid.Text[2].ToString());
                            dr = cmd.ExecuteReader();
                            while (dr.Read())
                            {
                                lbxQ.Items.Add(dr.GetValue(0).ToString());
                            }
                            Close_sql();
                            cmd = new SqlCommand("INSERT INTO [dbo].[periodic_result] ([ID],[timeout],[examtype],[QNm]) VALUES (@id,@dt,@ty,@qn)", sqlconn);
                            cmd.Parameters.AddWithValue("@id", lblid.Text);
                            cmd.Parameters.AddWithValue("@dt", lbltimeout.Text);
                            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                            cmd.Parameters.AddWithValue("@qn", lbxQ.Items.Count);
                            Open_sql();
                            cmd.ExecuteNonQuery();
                            Close_sql();
                            for (int i = 1; i <= lbxQ.Items.Count; i++)
                            {
                                Open_sql();
                                cmd = new SqlCommand("UPDATE [dbo].[periodic_result] SET [Qtext" + i + "] =@qs WHERE [examtype]=@ty and [ID]=@id", sqlconn);
                                cmd.Parameters.AddWithValue("@id", lblid.Text);
                                cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                                cmd.Parameters.AddWithValue("@qs", lbxQ.Items[i - 1].ToString());
                                cmd.ExecuteNonQuery();
                                Close_sql();
                                (form1.FindControl("btnQC" + i) as Button).Visible = true;
                            }
                            Imq1.ImageUrl = @lbxQ.Items[0].ToString();
                            lblstartQ.Text = "1";
                        }
                        else
                        {
                            int hqn = 0;
                            int start = 0;
                            cmd = new SqlCommand("SELECT [timeout],[Qnumber],[QNm] FROM [dbo].[periodic_result] where [ID]=@id and [examtype]=@ty", sqlconn);
                            cmd.Parameters.AddWithValue("@id", lblid.Text);
                            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                            Open_sql();
                            dr = cmd.ExecuteReader();
                            while (dr.Read())
                            {
                                lbltimeout.Text = dr.GetValue(0).ToString();
                                hqn = int.Parse(dr.GetValue(2).ToString());
                                start = int.Parse(dr.GetValue(1).ToString());
                            }
                            Close_sql();
                            for (int i = 1; i <= hqn; i++)
                            {
                                Open_sql();
                                cmd = new SqlCommand("SELECT [Q" + i + "],[Qtext" + i + "] FROM [dbo].[periodic_result] where [examtype]=@ty and [ID]=@id", sqlconn);
                                cmd.Parameters.AddWithValue("@id", lblid.Text);
                                cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                                dr = cmd.ExecuteReader();
                                while (dr.Read())
                                {
                                    lbxQ.Items.Add(dr.GetValue(1).ToString());
                                    if (dr.GetValue(0).ToString() != "N")
                                        (form1.FindControl("btnQC" + i) as Button).BackColor = Color.Yellow;
                                }
                                Close_sql();
                                (form1.FindControl("btnQC" + i) as Button).Visible = true;
                            }
                            Imq1.ImageUrl = @lbxQ.Items[0].ToString();
                            lblstartQ.Text = "1";
                        }
                        Timerr.Enabled = true;
                    }
                }
                catch
                {
                    Response.Redirect("Log_in.aspx");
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
                Finsh();
            }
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
            data += lbxQ.Items[int.Parse(lblstartQ.Text) - 1].ToString()[lbxQ.Items[int.Parse(lblstartQ.Text) - 1].ToString().Length - 6].ToString();
            (form1.FindControl("btnQC" + lblstartQ.Text) as Button).BackColor = Color.Yellow;
            Open_sql();
            cmd = new SqlCommand("UPDATE [dbo].[periodic_result] SET [Q" + lblstartQ.Text + "] =@qs WHERE [examtype]=@ty and [ID]=@id", sqlconn);
            cmd.Parameters.AddWithValue("@id", lblid.Text);
            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
            cmd.Parameters.AddWithValue("@qs", data);
            cmd.ExecuteNonQuery();
            Close_sql();
            if (lbxQ.Items.Count > int.Parse(lblstartQ.Text))
            {
                lblstartQ.Text = (int.Parse(lblstartQ.Text) + 1).ToString();
                Imq1.ImageUrl = @lbxQ.Items[int.Parse(lblstartQ.Text) - 1].ToString();
            }
            RadioButton1.Checked = false;
            RadioButton2.Checked = false;
            RadioButton3.Checked = false;
            RadioButton4.Checked = false;
        }
        #region btnQC
        protected void btnQC1_Click(object sender, EventArgs e)
        {
            run_btn(1);
        }
        protected void btnQC2_Click(object sender, EventArgs e)
        {
            run_btn(2);
        }
        protected void btnQC3_Click(object sender, EventArgs e)
        {
            run_btn(3);
        }
        protected void btnQC4_Click(object sender, EventArgs e)
        {
            run_btn(4);
        }
        protected void btnQC5_Click(object sender, EventArgs e)
        {
            run_btn(5);
        }
        protected void btnQC6_Click(object sender, EventArgs e)
        {
            run_btn(6);
        }
        protected void btnQC7_Click(object sender, EventArgs e)
        {
            run_btn(7);
        }
        protected void btnQC8_Click(object sender, EventArgs e)
        {
            run_btn(8);
        }
        protected void btnQC9_Click(object sender, EventArgs e)
        {
            run_btn(9);
        }
        protected void btnQC10_Click(object sender, EventArgs e)
        {
            run_btn(10);
        }
        protected void btnQC11_Click(object sender, EventArgs e)
        {
            run_btn(11);
        }
        protected void btnQC12_Click(object sender, EventArgs e)
        {
            run_btn(12);
        }
        protected void btnQC13_Click(object sender, EventArgs e)
        {
            run_btn(13);
        }
        protected void btnQC14_Click(object sender, EventArgs e)
        {
            run_btn(14);
        }
        protected void btnQC15_Click(object sender, EventArgs e)
        {
            run_btn(15);
        }
        protected void btnQC16_Click(object sender, EventArgs e)
        {
            run_btn(16);
        }
        protected void btnQC17_Click(object sender, EventArgs e)
        {
            run_btn(17);
        }
        protected void btnQC18_Click(object sender, EventArgs e)
        {
            run_btn(18);
        }
        protected void btnQC19_Click(object sender, EventArgs e)
        {
            run_btn(19);
        }
        protected void btnQC20_Click(object sender, EventArgs e)
        {
            run_btn(20);
        }
        protected void btnQC21_Click(object sender, EventArgs e)
        {
            run_btn(21);
        }
        protected void btnQC22_Click(object sender, EventArgs e)
        {
            run_btn(22);
        }
        protected void btnQC23_Click(object sender, EventArgs e)
        {
            run_btn(23);
        }
        protected void btnQC24_Click(object sender, EventArgs e)
        {
            run_btn(24);
        }
        protected void btnQC25_Click(object sender, EventArgs e)
        {
            run_btn(25);
        }
        protected void btnQC26_Click(object sender, EventArgs e)
        {
            run_btn(26);
        }
        protected void btnQC27_Click(object sender, EventArgs e)
        {
            run_btn(27);
        }
        protected void btnQC28_Click(object sender, EventArgs e)
        {
            run_btn(28);
        }
        protected void btnQC29_Click(object sender, EventArgs e)
        {
            run_btn(29);
        }
        protected void btnQC30_Click(object sender, EventArgs e)
        {
            run_btn(30);
        }
        protected void btnQC31_Click(object sender, EventArgs e)
        {
            run_btn(31);
        }
        protected void btnQC32_Click(object sender, EventArgs e)
        {
            run_btn(32);
        }
        protected void btnQC33_Click(object sender, EventArgs e)
        {
            run_btn(33);
        }
        protected void btnQC34_Click(object sender, EventArgs e)
        {
            run_btn(34);
        }
        protected void btnQC35_Click(object sender, EventArgs e)
        {
            run_btn(35);
        }
        protected void btnQC36_Click(object sender, EventArgs e)
        {
            run_btn(36);
        }
        protected void btnQC37_Click(object sender, EventArgs e)
        {
            run_btn(37);
        }
        protected void btnQC38_Click(object sender, EventArgs e)
        {
            run_btn(38);
        }
        protected void btnQC39_Click(object sender, EventArgs e)
        {
            run_btn(39);
        }
        protected void btnQC40_Click(object sender, EventArgs e)
        {
            run_btn(40);
        }
        protected void btnQC41_Click(object sender, EventArgs e)
        {
            run_btn(41);
        }
        protected void btnQC42_Click(object sender, EventArgs e)
        {
            run_btn(42);
        }
        protected void btnQC43_Click(object sender, EventArgs e)
        {
            run_btn(43);
        }
        protected void btnQC44_Click(object sender, EventArgs e)
        {
            run_btn(44);
        }
        protected void btnQC45_Click(object sender, EventArgs e)
        {
            run_btn(45);
        }
        protected void btnQC46_Click(object sender, EventArgs e)
        {
            run_btn(46);
        }
        protected void btnQC47_Click(object sender, EventArgs e)
        {
            run_btn(47);
        }
        protected void btnQC48_Click(object sender, EventArgs e)
        {
            run_btn(48);
        }
        protected void btnQC49_Click(object sender, EventArgs e)
        {
            run_btn(49);
        }
        protected void btnQC50_Click(object sender, EventArgs e)
        {
            run_btn(50);
        }
        #endregion
        protected void btnfinsh_Click(object sender, EventArgs e)
        {
            Finsh();
        }
    }
}