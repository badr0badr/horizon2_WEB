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
    public partial class periodic_exam : System.Web.UI.Page
    {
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
        SQLSheet sql = new SQLSheet();
        void run_btn(int num)
        {
            lblstartQ.Text = num.ToString();
            if (lblmainanswers.Text[num - 1].ToString() == "F")
                Bq1.Visible = true;
            Imq1.ImageUrl = @lbxQ.Items[num - 1].ToString();
            RadioButton1.Checked = false;
            RadioButton2.Checked = false;
            RadioButton3.Checked = false;
            RadioButton4.Checked = false;
        }
        void Finsh()
        {
            tbq.Visible = false;
            Timerr.Enabled = false;
            lblcomplete.Visible = false;
            lblerror.Visible = false;
            tbfinsh.Visible = false;
            int sum = 0;
            for (int i = 0; i < lblmainanswers.Text.Length; i++)
            {
                if (lblmainanswers.Text[i] == lblstanswers.Text[i])
                    sum++;
            }
            if (sql.Update_New_Exams_Data(new New_Exams_Data()
            {
                ID = lblid.Text,
                department = lblsttype.Text,
                Date = lbldate.Text,
                result = sum,
                finshed = true,
                ST_answers=lblstanswers.Text,
                Last_index=int.Parse(lblstartQ.Text)
            }) > 0)
            {
                lblcomplete.Visible = true;
                lblcomplete.Text = "you have finshed your exam";
            }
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
                    //lblid.Text = "2he40";
                    lblname.Text = sql.GetAll_ST_Data().Where(d => d.ID == lblid.Text).FirstOrDefault().Name;
                    string date = sql.GetDate();
                    string time = sql.GetTime();
                    var examdata = sql.GetAll_New_Exams_Data().Where(d => d.ID == lblid.Text && d.Date == date && DateTime.Compare(DateTime.Parse(d.Timein_out.Split('/')[0]), DateTime.Parse(time)) <= 0 && DateTime.Compare(DateTime.Parse(d.Timein_out.Split('/')[1]), DateTime.Parse(time)) >= 0).FirstOrDefault();
                    if (examdata.ID == null)
                    {
                        lblerror.Visible = true;
                        lblerror.Text = "your Not Start yet";
                    }
                    else
                    {
                        if (examdata.finshed)
                        {
                            lblerror.Visible = true;
                            lblerror.Text = "You have finshed your exam";
                        }
                        else
                        {
                            tbq.Visible = true;
                            tbfinsh.Visible = true;
                            lblsttype.Text = examdata.department;
                            lbldate.Text = examdata.Date;
                            lbltimein.Text = examdata.Timein_out.Split('/')[0];
                            lbltimeout.Text = examdata.Timein_out.Split('/')[1];
                            lblstanswers.Text = examdata.ST_answers;
                            lblmainanswers.Text = examdata.answers;
                            lblNQ.Text = examdata.NQ.ToString();
                            var paths = examdata.paths.Split('*');
                            foreach (var item in paths)
                            {
                                lbxQ.Items.Add(item);
                            }
                            for (int i = 1; i <= lblstanswers.Text.Length; i++)
                            {
                                (form1.FindControl("btnQC" + i) as Button).Visible = true;
                                if (lblstanswers.Text[i - 1].ToString() != "N")
                                    (form1.FindControl("btnQC" + i) as Button).BackColor = Color.Yellow;
                            }
                            Imq1.ImageUrl = @lbxQ.Items[examdata.Last_index - 1].ToString();
                            lblstartQ.Text = examdata.Last_index.ToString();
                            string[] tm = DateTime.Parse(lbltimeout.Text).Subtract(DateTime.Parse(time)).ToString().Split(':');
                            lblhh.Text = tm[0];
                            lblmm.Text = tm[1];
                            lblss.Text = "0";
                            Uptlabl.Visible = true;
                            Timerr.Enabled = true;
                        }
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
                Finsh();
                UpdatePanel2.Update();
            }
        }
        protected void Bq1_Click(object sender, EventArgs e)
        {
            int index = int.Parse(lblstartQ.Text) - 1;
            var ans = Splits(lblstanswers.Text);
            if (RadioButton1.Checked == true)
                ans[index] = "A";
            else if (RadioButton2.Checked == true)
                ans[index] = "B";
            else if (RadioButton3.Checked == true)
                ans[index] = "C";
            else if (RadioButton4.Checked == true)
                ans[index] = "D";
            else
                ans[index] = "E";
            lblstanswers.Text = string.Empty;
            foreach (var item in ans)
            {
                lblstanswers.Text += item;
            }
            if (sql.Update_New_Exams_Data(new New_Exams_Data()
            {
                ID = lblid.Text,
                department = lblsttype.Text,
                Date = lbldate.Text,
                ST_answers = lblstanswers.Text,
                Last_index = int.Parse(lblstartQ.Text)
            }) > 0)
            {
                (form1.FindControl("btnQC" + lblstartQ.Text) as Button).BackColor = Color.Yellow;
                if (lbxQ.Items.Count > int.Parse(lblstartQ.Text))
                {
                    lblstartQ.Text = (int.Parse(lblstartQ.Text) + 1).ToString();
                    Imq1.ImageUrl = @lbxQ.Items[index].ToString();
                    RadioButton1.Checked = false;
                    RadioButton2.Checked = false;
                    RadioButton3.Checked = false;
                    RadioButton4.Checked = false;
                    Bq1.Visible = false;
                    if (lblmainanswers.Text[index].ToString() == "F")
                        Bq1.Visible = true;
                }
            }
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
        protected void CheckBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox1.Checked == true)
            {
                btnfinsh.Visible = true;
            }
            if (CheckBox1.Checked == false)
            {
                btnfinsh.Visible = false;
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
    }
}