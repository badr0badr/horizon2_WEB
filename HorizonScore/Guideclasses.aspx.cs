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
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Globalization;


namespace HorizonScore
{
    public partial class Guideclasses : System.Web.UI.Page
    {
        private static string con = ConfigurationManager.ConnectionStrings["sqlcon"].ConnectionString;
        SqlCommand cmd;
        SqlDataReader dr;
        SqlConnection sqlconn = new SqlConnection(con);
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
        public string dateyear()
        {
            cmd = new SqlCommand("select DATEPART(YY,GETDATE())", sqlconn);
            Open_sql();
            string x = cmd.ExecuteScalar().ToString();
            Close_sql();
            return x;
        }
        private System.Drawing.Image resize(System.Drawing.Image image, int w, int h)
        {
            var destrec = new System.Drawing.Rectangle(0, 0, w, h);
            var output = new Bitmap(w, h);
            output.SetResolution(image.HorizontalResolution, image.VerticalResolution);
            using (var gr = Graphics.FromImage(output))
            {
                gr.CompositingMode = CompositingMode.SourceCopy;
                gr.CompositingQuality = CompositingQuality.HighQuality;
                gr.InterpolationMode = InterpolationMode.HighQualityBicubic;
                gr.SmoothingMode = SmoothingMode.HighQuality;
                gr.PixelOffsetMode = PixelOffsetMode.HighQuality;

                using (var wrapmode = new ImageAttributes())
                {
                    wrapmode.SetWrapMode(WrapMode.TileFlipXY);
                    gr.DrawImage(image, destrec, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, wrapmode);
                }
            }
            image.Dispose();
            return output;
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
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                try
                {
              //    Session["idval"] = "GD1";
                    lblid.Text = Session["idval"].ToString();
                    string[] vbn = Split(lblid.Text);
                    string zx = vbn[0] + vbn[1];
                    Open_sql();
                    if (zx != "GD")
                    {
                        Open_sql();
                        cmd = new SqlCommand("SELECT [Name] FROM [dbo].[Admins] WHERE ID=@st", sqlconn);
                        cmd.Parameters.AddWithValue("@st", lblid.Text);
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            Label3.Text = dr.GetValue(0).ToString();
                        }
                        Close_sql();
                        drlist.Items.Clear();
                        Open_sql();
                        cmd = new SqlCommand("SELECT distinct([GroupName]) FROM [dbo].[Groups_table_dates] where [GroupName] like '%h%'", sqlconn);
                        cmd.Parameters.AddWithValue("@st", lblid.Text);
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            drlist.Items.Add(dr.GetValue(0).ToString());
                        }
                        Close_sql();
                    }
                    else
                    {
                        Open_sql();
                        cmd = new SqlCommand("SELECT [Name] FROM [dbo].[Admins] WHERE ID=@st", sqlconn);
                        cmd.Parameters.AddWithValue("@st", lblid.Text);
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            Label3.Text = dr.GetValue(0).ToString();
                        }
                        Close_sql();
                        drlist.Items.Clear();
                        Open_sql();
                        cmd = new SqlCommand("SELECT distinct([GroupName]) FROM [dbo].[Groups_table_dates] where [GroupName] like '%h%' and [Guidid]=@st", sqlconn);
                        cmd.Parameters.AddWithValue("@st", lblid.Text);
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            drlist.Items.Add(dr.GetValue(0).ToString());
                        }
                        Close_sql();
                    }
                }
                catch
                {


                    Response.Redirect("Log_in.aspx");
                }
            }
        }
        private void load_sammary_imge_to_btns()
        {
            string dayy = dateday();
            string monthy = datemon();
            string[] spid = Split(lblfid.Text);
            Open_sql();
            cmd = new SqlCommand("select [classtype] from [class_index_inc] where [groupid]='" + drlist.SelectedItem.Text + "' and [indx]='0'", sqlconn);
            dr = cmd.ExecuteReader();
             while (dr.Read())
             {
                lblsttype.Text = dr.GetValue(0).ToString();
             }
            Open_sql();
            cmd = new SqlCommand("SELECT [inc_cheak],[classtype] FROM [dbo].[st_increment] where [groupid]=@st and [classtype]=@ty", sqlconn);
            cmd.Parameters.AddWithValue("@st", lblfid.Text);
            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lblsttype.Text = dr.GetValue(1).ToString();
                lblclassnum.Text = "Session ( " + dr.GetValue(0).ToString() + " )";
                lblentclass.Text = dr.GetValue(0).ToString();
            }
            Close_sql();
            string classunit = "";
            Open_sql();
            cmd = new SqlCommand("SELECT [units] FROM [dbo].[hw_data] where [groupid]=@st and [hwnum]=@hn and [type]=@ty and [month]=@mn", sqlconn);
            cmd.Parameters.AddWithValue("@st", lblfid.Text);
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
            lsam.Items.Clear();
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
            string last_ex = "0", preexindx = "0";
            Open_sql();
            cmd = new SqlCommand("SELECT [lastexindx],[perexindx] FROM [comp].[group_last_indx] where [groupid]=@st and [type]=@ty", sqlconn);
            cmd.Parameters.AddWithValue("@st", lblfid.Text);
            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                last_ex = dr.GetValue(0).ToString();
                preexindx = dr.GetValue(1).ToString();
            }
            Close_sql();
            /////////////////////////
            lexamples.Items.Clear();
            for (int i = 0; i < classunit.Split('*').Length; i++)
            {
                if (classunit.Split('*')[i].ToString() == max.ToString() && classunit.Split('*')[i].ToString() == min.ToString())
                {
                    cmd = new SqlCommand("SELECT [Q_path] FROM [dbo].[" + spid[0] + spid[1] + spid[2] + "_examples_Q_data] where [department]=@ty and [Q_unit]=@un and [indx]<=@mx and [indx]>@mn  order by [indx]", sqlconn);
                    cmd.Parameters.AddWithValue("@mx", last_ex);
                    cmd.Parameters.AddWithValue("@mn", preexindx);
                }
                else if (classunit.Split('*')[i].ToString() == max.ToString())
                {
                    cmd = new SqlCommand("SELECT [Q_path] FROM [dbo].[" + spid[0] + spid[1] + spid[2] + "_examples_Q_data] where [department]=@ty and [Q_unit]=@un and [indx]<=@mx order by [indx]", sqlconn);
                    cmd.Parameters.AddWithValue("@mx", last_ex);
                }
                else if (classunit.Split('*')[i].ToString() == min.ToString())
                {
                    cmd = new SqlCommand("SELECT [Q_path] FROM [dbo].[" + spid[0] + spid[1] + spid[2] + "_examples_Q_data] where [department]=@ty and [Q_unit]=@un and [indx]>@mn order by [indx]", sqlconn);
                    cmd.Parameters.AddWithValue("@mn", preexindx);
                }
                else
                {
                    cmd = new SqlCommand("SELECT [Q_path] FROM [dbo].[" + spid[0] + spid[1] + spid[2] + "_examples_Q_data] where [department]=@ty and [Q_unit]=@un order by [indx]", sqlconn);
                }
                cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                cmd.Parameters.AddWithValue("@un", classunit.Split('*')[i].ToString());
                Open_sql();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lexamples.Items.Add(dr.GetValue(0).ToString());
                }
                Close_sql();
            }
            imgexm.ImageUrl = lexamples.Items[int.Parse(lblexamplenum.Text)].ToString();
            lblexamplenum.Text = (int.Parse(lblexamplenum.Text) + 1).ToString();
            imgexm2.ImageUrl = lexamples.Items[int.Parse(lblexamplenum.Text)].ToString();
        }
        private void load_hw_imge_to_btns()
        {
            lblcorv.Text = "c";
            int incr = 1;
            Open_sql();
            cmd = new SqlCommand("SELECT top 2 [hwnum],[month] FROM [dbo].[hw_data] where [groupid]=@st and [type]=@ty ORDER BY [year] DESC,[month] DESC, [hwnum] DESC", sqlconn);
            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
            cmd.Parameters.AddWithValue("@st", lblfid.Text);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                if (incr == 2)
                {
                    lblhwvnum.Text = dr.GetValue(0).ToString();
                    lblhwvmonth.Text = dr.GetValue(1).ToString();
                }
                else
                    incr++;
            }
            Close_sql();
            lhwpath.Items.Clear();
            if (lblhwvnum.Text != "N" || lblhwvmonth.Text != "N")
            {
                    for (int i = 1; i <= 100; i++)
                    {
                        Open_sql();
                        cmd = new SqlCommand("SELECT [Q" + i + "] FROM [dbo].[hw_data] where [groupid]=@st and [type]=@ty and [hwnum]=@nm and [month]=@mn ", sqlconn);
                        cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                        cmd.Parameters.AddWithValue("@st", lblfid.Text);
                        cmd.Parameters.AddWithValue("@nm", lblhwvnum.Text);
                        cmd.Parameters.AddWithValue("@mn", lblhwvmonth.Text);
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            if (dr.GetValue(0).ToString() != "N")
                            {
                                lhwpath.Items.Add(dr.GetValue(0).ToString());
                                form1.FindControl("btnQ" + i).Visible = true;
                            }
                        }
                        Close_sql();
                    }
                    string[] cxz = Split(drlist.SelectedItem.Text);
                    string qaz = cxz[0] + cxz[1] + cxz[2];
                         ListBox dsa = new ListBox(); string abs = ""; int vc = 1;
                    Open_sql();
                    cmd = new SqlCommand("select [num] from [group_hw_number] where [classid]='"+qaz+"'and [type]='"+lblsttype.Text+"'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        vc = Convert.ToInt32(dr.GetValue(0).ToString());
                    }
                    double ze= Math.Round((Convert.ToDouble(vc)*20)/100,0);
                    string q = Convert.ToString(ze);
                    Open_sql();
                    cmd = new SqlCommand("select [month] from [hw_wrong_q]  where [month]='" + lblhwvmonth.Text + "' and [hwnum]='" + lblhwvnum.Text + "' and [groupid]='"+drlist.SelectedItem.Text+"'", sqlconn);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        abs = dr.GetValue(0).ToString();
                    }
                    Close_sql();
                    if (abs == "")
                    {
                        for (int i = 0; i < lhwpath.Items.Count; i++)
                        {
                            Open_sql();
                            cmd = new SqlCommand("select count (wrong) from [st_HW_data] where  [hwnum] = '" + lblhwvnum.Text + "' and [month] ='" + lblhwvmonth.Text + "'and  [groupid] like'" + drlist.SelectedItem.Text+ "%' and  ([wrong] like'" + (i + 1) + "-%' or [wrong] like '%*" + (i + 1) + "-%' or [wrong] like '%*" + (i + 1) + "-' )", sqlconn);
                            dr = cmd.ExecuteReader();
                            while (dr.Read())
                            {
                                dsa.Items.Add(dr.GetValue(0).ToString());
                            }
                            Close_sql();
                        }
                        for (int i = 0; i < dsa.Items.Count; i++)
                        {
                            Open_sql();
                            cmd = new SqlCommand("INSERT INTO [dbo].[hw_wrong_q]([groupid],[hwnum],[month],[qnr],[repeat]) VALUES ('" + drlist.SelectedItem.Text + "' , '" + lblhwvnum.Text + "','" + lblhwvmonth.Text + "','" + (i + 1) + "','" + dsa.Items[i].Text + "')", sqlconn);
                            cmd.ExecuteNonQuery();
                            Close_sql();
                        }
                    }
                    else if (abs != "") { }
                    DropDownList4.Items.Clear();
                    DropDownList4.Items.Add("Select question");
                    Open_sql();
                    cmd = new SqlCommand("select  top "+q+" [qnr]from [hw_wrong_q] where [groupid]='" + drlist.SelectedItem.Text + "' and [hwnum]='" + lblhwvnum.Text + "' and [month]='" + lblhwvmonth.Text + "'order by [repeat] desc", sqlconn);               
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        DropDownList4.Items.Add(dr.GetValue(0).ToString());
                    }
                    Close_sql();



            }
            else
                Label4.Text = "لا يوجد واجب سابق لعرضه";
        }
        protected void btnup_Click(object sender, EventArgs e)
        {
            try
            {
                btnup.Enabled = true;
                btndown.Enabled = true;
                lblexamplenum.Text = (int.Parse(lblexamplenum.Text) - 1).ToString();
                imgexm.ImageUrl = lexamples.Items[int.Parse(lblexamplenum.Text)].ToString();
                lblimgpath.Text = lexamples.Items[int.Parse(lblexamplenum.Text)].ToString();
                if (int.Parse(lblexamplenum.Text) - 1 < 0)
                {
                    btnup.Enabled = false;
                }
                else
                {
                    imgexm2.ImageUrl = lexamples.Items[int.Parse(lblexamplenum.Text) + 1].ToString();
                }
            }
            catch
            {
                btnup.Enabled = false;
            }
        }
        protected void btnend_Click(object sender, EventArgs e)
        {
            Open_sql();
            cmd = new SqlCommand("UPDATE [dbo].[st_stages_increment] SET [stage] ='4' WHERE [groupid]=@st", sqlconn);
            cmd.Parameters.AddWithValue("@st", lblfid.Text);
            cmd.ExecuteNonQuery();
            Close_sql();
            Open_sql();
            cmd = new SqlCommand("UPDATE [dbo].[class_student_count] SET [stnum] ='0',[start] = 'N' WHERE [groupid]=@st", sqlconn);
            cmd.Parameters.AddWithValue("@st", lblfid.Text);
            cmd.ExecuteNonQuery();
            Close_sql();
            Panelstart.Visible = true;
            Panelclass.Visible = false;
        }
        protected void btndown_Click(object sender, EventArgs e)
        {
            try
            {
                btnup.Enabled = true;
                btndown.Enabled = true;
                lblexamplenum.Text = (int.Parse(lblexamplenum.Text) + 1).ToString();
                imgexm.ImageUrl = lexamples.Items[int.Parse(lblexamplenum.Text)].ToString();
                lblimgpath.Text = lexamples.Items[int.Parse(lblexamplenum.Text)].ToString();
                if (int.Parse(lblexamplenum.Text) + 1 >= lexamples.Items.Count)
                {
                    imgexm2.ImageUrl = "";
                    btndown.Enabled = false;
                }
                else
                {
                    imgexm2.ImageUrl = lexamples.Items[int.Parse(lblexamplenum.Text) + 1].ToString();
                }
            }
            catch
            {
                btndown.Enabled = false;
            }
        }
        protected void btnveiw_Click(object sender, EventArgs e)
        {
            try
            {
                Open_sql();
                cmd = new SqlCommand("INSERT INTO [dbo].[exampels_GD_ST_increment] ([Qpath],[groupid]) VALUES (@lp,@st)", sqlconn);
                cmd.Parameters.AddWithValue("@st", lblfid.Text);
                cmd.Parameters.AddWithValue("@lp", lblimgpath.Text);
                cmd.ExecuteNonQuery();
                Close_sql();
            }
            catch
            {
                Open_sql();
                cmd = new SqlCommand("UPDATE [dbo].[exampels_GD_ST_increment] SET [Qpath] =@lp WHERE [groupid]=@st", sqlconn);
                cmd.Parameters.AddWithValue("@st", lblfid.Text);
                cmd.Parameters.AddWithValue("@lp", lblimgpath.Text);
                cmd.ExecuteNonQuery();
                Close_sql();
            }
            Open_sql();
            cmd = new SqlCommand("UPDATE [dbo].[class_student_count] SET [stnum] =@nm WHERE [groupid]=@st", sqlconn);
            cmd.Parameters.AddWithValue("@st", lblfid.Text);
            cmd.Parameters.AddWithValue("@nm", 0);
            cmd.ExecuteNonQuery();
            Close_sql();
        }
        protected void Timer1_Tick(object sender, EventArgs e)
        {
            Open_sql();
            cmd = new SqlCommand("SELECT [stnum] FROM [dbo].[class_student_count] where [groupid]=@st", sqlconn);
            cmd.Parameters.AddWithValue("@st", lblfid.Text);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lblstnum.Text = "Student number : " + dr.GetValue(0).ToString();
            }
            Close_sql();
            UpdatePanel4.Update();
        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            string ent = "", ou = "";
            Label4.Text = "";
            lblfid.Text = drlist.SelectedItem.Text;
            string[] vbn = Split(lblid.Text);
            string zx = vbn[0] + vbn[1];
            Open_sql();
            if (zx != "GD")
            cmd = new SqlCommand("SELECT [Enter],[Out] FROM [dbo].[Groups_table_dates] where [GroupName] =@id and [DayData]=@dy", sqlconn);
           else
            cmd = new SqlCommand("SELECT [Enter],[Out] FROM [dbo].[Groups_table_dates] where [GroupName] =@id and [Guidid]=@st and [DayData]=@dy", sqlconn);
            cmd.Parameters.AddWithValue("@st", lblid.Text);
            cmd.Parameters.AddWithValue("@dy", DateTime.Now.DayOfWeek.ToString().ToLower());
            cmd.Parameters.AddWithValue("@id", lblfid.Text);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                ent = dr.GetValue(0).ToString();
                ou = dr.GetValue(1).ToString();
            }
            Close_sql();
            if (DateTime.Compare(DateTime.Now, DateTime.Parse(ent , new CultureInfo("en-GB"))) > 0 && DateTime.Compare(DateTime.Now, DateTime.Parse(ou , new CultureInfo("en-GB"))) < 0)
            {
                Open_sql();
                cmd = new SqlCommand("UPDATE [dbo].[class_student_count] SET [start] = 'Y' WHERE [groupid]=@st", sqlconn);
                cmd.Parameters.AddWithValue("@st", lblfid.Text);
                cmd.ExecuteNonQuery();
                Close_sql();
                lblfid.Text = drlist.SelectedItem.Text;
                load_sammary_imge_to_btns();
                Panelstart.Visible = false;
                Panelclass.Visible = true;
                Timer1.Enabled = true;
            }
            else
            {
                Label4.Text = "الدخول اثناء الحصه فقط";
            }

        }
        protected void Button2_Click(object sender, EventArgs e)
        {
            string ent = "", ou = "";
            Label4.Text = "";
            Open_sql();
            lblfid.Text = drlist.SelectedItem.Text;
            if (lblid.Text!="GD1")
            cmd = new SqlCommand("SELECT [Enter],[Out] FROM [dbo].[Groups_table_dates] where [GroupName] =@id  and [DayData]=@dy", sqlconn);
            else
            cmd = new SqlCommand("SELECT [Enter],[Out] FROM [dbo].[Groups_table_dates] where [GroupName] =@id and [Guidid]=@st and [DayData]=@dy", sqlconn);
            cmd.Parameters.AddWithValue("@st", lblid.Text);
            cmd.Parameters.AddWithValue("@dy", DateTime.Now.DayOfWeek.ToString().ToLower());
            cmd.Parameters.AddWithValue("@id", lblfid.Text);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                ent = dr.GetValue(0).ToString();
                ou = dr.GetValue(1).ToString();
            }
            Close_sql();
            if (DateTime.Compare(DateTime.Now, DateTime.Parse(ent, new CultureInfo("en-GB"))) > 0 || DateTime.Compare(DateTime.Now, DateTime.Parse(ou, new CultureInfo("en-GB"))) < 0)
            {
                Open_sql();
                cmd = new SqlCommand("select [classtype] from [class_index_inc] where [groupid]='" + lblfid.Text + "' and [indx]='0'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lblsttype.Text = dr.GetValue(0).ToString();
                }
                Close_sql();
                load_hw_imge_to_btns();
                Timer1.Enabled = false;
            }
            else
            {
                Label4.Text = "الدخول اثناء الحصه فقط";
            }
        }
        private void btn_run_hw(int num)
        {
            if (lblcorv.Text == "c")
            {
                lblresultcorect.Text = "";
                lblQnum.Text = num.ToString();
                Image1.ImageUrl = lhwpath.Items[num - 1].ToString();
                string[] sq = Split(lhwpath.Items[num - 1].ToString());
                if (sq[sq.Length - 6] == "F")
                {
                    for (int i = 0; i < int.Parse(sq[sq.Length - 7]); i++)
                    {
                        lblresultcorect.Text += sq[sq.Length - 8 - i] + " ,";
                    }
                    lblresultcorect.Text = lblresultcorect.Text.Remove(lblresultcorect.Text.Length - 1);
                }
                else
                    lblresultcorect.Text = sq[sq.Length - 6];
            }
            else
            {
                Label2.Text = "";
                Label1.Text = num.ToString();
                Image2.ImageUrl = lhwpath.Items[num - 1].ToString();
                string[] sq = Split(lhwpath.Items[num - 1].ToString());
                if (sq[sq.Length - 6] == "F")
                {
                    for (int i = 0; i < int.Parse(sq[sq.Length - 7]); i++)
                    {
                        Label2.Text += sq[sq.Length - 8 - i] + " ,";
                    }
                    Label2.Text = Label2.Text.Remove(Label2.Text.Length - 1);
                }
                else
                    Label2.Text = sq[sq.Length - 6];
            }
        }
        #region btn hw
        protected void btnQ1_Click(object sender, EventArgs e)
        {
            btn_run_hw(1);
        }
        protected void btnQ2_Click(object sender, EventArgs e)
        {
            btn_run_hw(2);
        }
        protected void btnQ3_Click(object sender, EventArgs e)
        {
            btn_run_hw(3);
        }
        protected void btnQ4_Click(object sender, EventArgs e)
        {
            btn_run_hw(4);
        }
        protected void btnQ5_Click(object sender, EventArgs e)
        {
            btn_run_hw(5);
        }
        protected void btnQ6_Click(object sender, EventArgs e)
        {
            btn_run_hw(6);
        }
        protected void btnQ7_Click(object sender, EventArgs e)
        {
            btn_run_hw(7);
        }
        protected void btnQ8_Click(object sender, EventArgs e)
        {
            btn_run_hw(8);
        }
        protected void btnQ9_Click(object sender, EventArgs e)
        {
            btn_run_hw(9);
        }
        protected void btnQ10_Click(object sender, EventArgs e)
        {
            btn_run_hw(10);
        }
        protected void btnQ11_Click(object sender, EventArgs e)
        {
            btn_run_hw(11);
        }
        protected void btnQ12_Click(object sender, EventArgs e)
        {
            btn_run_hw(12);
        }
        protected void btnQ13_Click(object sender, EventArgs e)
        {
            btn_run_hw(13);
        }
        protected void btnQ14_Click(object sender, EventArgs e)
        {
            btn_run_hw(14);
        }
        protected void btnQ15_Click(object sender, EventArgs e)
        {
            btn_run_hw(15);
        }
        protected void btnQ16_Click(object sender, EventArgs e)
        {
            btn_run_hw(16);
        }
        protected void btnQ17_Click(object sender, EventArgs e)
        {
            btn_run_hw(17);
        }
        protected void btnQ18_Click(object sender, EventArgs e)
        {
            btn_run_hw(18);
        }
        protected void btnQ19_Click(object sender, EventArgs e)
        {
            btn_run_hw(19);
        }
        protected void btnQ20_Click(object sender, EventArgs e)
        {
            btn_run_hw(20);
        }
        protected void btnQ21_Click(object sender, EventArgs e)
        {
            btn_run_hw(21);
        }
        protected void btnQ22_Click(object sender, EventArgs e)
        {
            btn_run_hw(22);
        }
        protected void btnQ23_Click(object sender, EventArgs e)
        {
            btn_run_hw(23);
        }
        protected void btnQ24_Click(object sender, EventArgs e)
        {
            btn_run_hw(24);
        }
        protected void btnQ25_Click(object sender, EventArgs e)
        {
            btn_run_hw(25);
        }
        protected void btnQ26_Click(object sender, EventArgs e)
        {
            btn_run_hw(26);
        }
        protected void btnQ27_Click(object sender, EventArgs e)
        {
            btn_run_hw(27);
        }
        protected void btnQ28_Click(object sender, EventArgs e)
        {
            btn_run_hw(28);
        }
        protected void btnQ29_Click(object sender, EventArgs e)
        {
            btn_run_hw(29);
        }
        protected void btnQ30_Click(object sender, EventArgs e)
        {
            btn_run_hw(30);
        }
        protected void btnQ31_Click(object sender, EventArgs e)
        {
            btn_run_hw(31);
        }
        protected void btnQ32_Click(object sender, EventArgs e)
        {
            btn_run_hw(32);
        }
        protected void btnQ33_Click(object sender, EventArgs e)
        {
            btn_run_hw(33);
        }
        protected void btnQ34_Click(object sender, EventArgs e)
        {
            btn_run_hw(34);
        }
        protected void btnQ35_Click(object sender, EventArgs e)
        {
            btn_run_hw(35);
        }
        protected void btnQ36_Click(object sender, EventArgs e)
        {
            btn_run_hw(36);
        }
        protected void btnQ37_Click(object sender, EventArgs e)
        {
            btn_run_hw(37);
        }
        protected void btnQ38_Click(object sender, EventArgs e)
        {
            btn_run_hw(38);
        }
        protected void btnQ39_Click(object sender, EventArgs e)
        {
            btn_run_hw(39);
        }
        protected void btnQ40_Click(object sender, EventArgs e)
        {
            btn_run_hw(40);
        }
        protected void btnQ41_Click(object sender, EventArgs e)
        {
            btn_run_hw(41);
        }
        protected void btnQ42_Click(object sender, EventArgs e)
        {
            btn_run_hw(42);
        }
        protected void btnQ43_Click(object sender, EventArgs e)
        {
            btn_run_hw(43);
        }
        protected void btnQ44_Click(object sender, EventArgs e)
        {
            btn_run_hw(44);
        }
        protected void btnQ45_Click(object sender, EventArgs e)
        {
            btn_run_hw(45);
        }
        protected void btnQ46_Click(object sender, EventArgs e)
        {
            btn_run_hw(46);
        }
        protected void btnQ47_Click(object sender, EventArgs e)
        {
            btn_run_hw(47);
        }
        protected void btnQ48_Click(object sender, EventArgs e)
        {
            btn_run_hw(48);
        }
        protected void btnQ49_Click(object sender, EventArgs e)
        {
            btn_run_hw(49);
        }
        protected void btnQ50_Click(object sender, EventArgs e)
        {
            btn_run_hw(50);
        }
        protected void btnQ51_Click(object sender, EventArgs e)
        {
            btn_run_hw(51);
        }
        protected void btnQ52_Click(object sender, EventArgs e)
        {
            btn_run_hw(52);
        }
        protected void btnQ53_Click(object sender, EventArgs e)
        {
            btn_run_hw(53);
        }
        protected void btnQ54_Click(object sender, EventArgs e)
        {
            btn_run_hw(54);
        }
        protected void btnQ55_Click(object sender, EventArgs e)
        {
            btn_run_hw(55);
        }
        protected void btnQ56_Click(object sender, EventArgs e)
        {
            btn_run_hw(56);
        }
        protected void btnQ57_Click(object sender, EventArgs e)
        {
            btn_run_hw(57);
        }
        protected void btnQ58_Click(object sender, EventArgs e)
        {
            btn_run_hw(58);
        }
        protected void btnQ59_Click(object sender, EventArgs e)
        {
            btn_run_hw(59);
        }
        protected void btnQ60_Click(object sender, EventArgs e)
        {
            btn_run_hw(60);
        }
        protected void btnQ61_Click(object sender, EventArgs e)
        {
            btn_run_hw(61);
        }
        protected void btnQ62_Click(object sender, EventArgs e)
        {
            btn_run_hw(62);
        }
        protected void btnQ63_Click(object sender, EventArgs e)
        {
            btn_run_hw(63);
        }
        protected void btnQ64_Click(object sender, EventArgs e)
        {
            btn_run_hw(64);
        }
        protected void btnQ65_Click(object sender, EventArgs e)
        {
            btn_run_hw(65);
        }
        protected void btnQ66_Click(object sender, EventArgs e)
        {
            btn_run_hw(66);
        }
        protected void btnQ67_Click(object sender, EventArgs e)
        {
            btn_run_hw(67);
        }
        protected void btnQ68_Click(object sender, EventArgs e)
        {
            btn_run_hw(68);
        }
        protected void btnQ69_Click(object sender, EventArgs e)
        {
            btn_run_hw(69);
        }
        protected void btnQ70_Click(object sender, EventArgs e)
        {
            btn_run_hw(70);
        }
        protected void btnQ71_Click(object sender, EventArgs e)
        {
            btn_run_hw(71);
        }
        protected void btnQ72_Click(object sender, EventArgs e)
        {
            btn_run_hw(72);
        }
        protected void btnQ73_Click(object sender, EventArgs e)
        {
            btn_run_hw(73);
        }
        protected void btnQ74_Click(object sender, EventArgs e)
        {
            btn_run_hw(74);
        }
        protected void btnQ75_Click(object sender, EventArgs e)
        {
            btn_run_hw(75);
        }
        protected void btnQ76_Click(object sender, EventArgs e)
        {
            btn_run_hw(76);
        }
        protected void btnQ77_Click(object sender, EventArgs e)
        {
            btn_run_hw(77);
        }
        protected void btnQ78_Click(object sender, EventArgs e)
        {
            btn_run_hw(78);
        }
        protected void btnQ79_Click(object sender, EventArgs e)
        {
            btn_run_hw(79);
        }
        protected void btnQ80_Click(object sender, EventArgs e)
        {
            btn_run_hw(80);
        }
        protected void btnQ81_Click(object sender, EventArgs e)
        {
            btn_run_hw(81);
        }
        protected void btnQ82_Click(object sender, EventArgs e)
        {
            btn_run_hw(82);
        }
        protected void btnQ83_Click(object sender, EventArgs e)
        {
            btn_run_hw(83);
        }
        protected void btnQ84_Click(object sender, EventArgs e)
        {
            btn_run_hw(84);
        }
        protected void btnQ85_Click(object sender, EventArgs e)
        {
            btn_run_hw(85);
        }
        protected void btnQ86_Click(object sender, EventArgs e)
        {
            btn_run_hw(86);
        }
        protected void btnQ87_Click(object sender, EventArgs e)
        {
            btn_run_hw(87);
        }
        protected void btnQ88_Click(object sender, EventArgs e)
        {
            btn_run_hw(88);
        }
        protected void btnQ89_Click(object sender, EventArgs e)
        {
            btn_run_hw(89);
        }
        protected void btnQ90_Click(object sender, EventArgs e)
        {
            btn_run_hw(90);
        }
        protected void btnQ91_Click(object sender, EventArgs e)
        {
            btn_run_hw(91);
        }
        protected void btnQ92_Click(object sender, EventArgs e)
        {
            btn_run_hw(92);
        }
        protected void btnQ93_Click(object sender, EventArgs e)
        {
            btn_run_hw(93);
        }
        protected void btnQ94_Click(object sender, EventArgs e)
        {
            btn_run_hw(94);
        }
        protected void btnQ95_Click(object sender, EventArgs e)
        {
            btn_run_hw(95);
        }
        protected void btnQ96_Click(object sender, EventArgs e)
        {
            btn_run_hw(96);
        }
        protected void btnQ97_Click(object sender, EventArgs e)
        {
            btn_run_hw(97);
        }
        protected void btnQ98_Click(object sender, EventArgs e)
        {
            btn_run_hw(98);
        }
        protected void btnQ99_Click(object sender, EventArgs e)
        {
            btn_run_hw(99);
        }
        protected void btnQ100_Click(object sender, EventArgs e)
        {
            btn_run_hw(100);
        }

        #endregion
        protected void Button5_Click(object sender, EventArgs e)
        {
            drlist.Items.Clear();
            Open_sql();
            string[] vbn = Split(lblid.Text);
            string zx = vbn[0] + vbn[1];
            Open_sql();
            if (zx != "GD")
            cmd = new SqlCommand("SELECT distinct([GroupName]) FROM [dbo].[Groups_table_dates] where [GroupName] like '%h%'  and [DayData]=@dy", sqlconn);
            else
            cmd = new SqlCommand("SELECT distinct([GroupName]) FROM [dbo].[Groups_table_dates] where [GroupName] like '%h%' and [Guidid]=@st and [DayData]=@dy", sqlconn);
            cmd.Parameters.AddWithValue("@st", lblid.Text);
            cmd.Parameters.AddWithValue("@dy", DateTime.Now.DayOfWeek.ToString().ToLower());
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                drlist.Items.Add(dr.GetValue(0).ToString());
            }
            Close_sql();
            Button1.Enabled = true;
            Button2.Enabled = true;
            Upclassrun.Visible = true;
            Upclassrun.Update();
        }
        ///////////////////////
        protected void Button6_Click(object sender, EventArgs e)
        {
            string fid = drlist.Text;
            string[] sfid = Split(fid);
            lblfid.Text = fid;
            int classnum = 0;
            string groupenter = "", groupout = "";
            int class1 = 0, class2 = 0, month = 0;
            Open_sql();
            cmd = new SqlCommand("SELECT [Enter],[Out] FROM [dbo].[Groups_table_dates] where [GroupName]=@st and DayData=@dy", sqlconn);
            cmd.Parameters.AddWithValue("@st", fid);
            cmd.Parameters.AddWithValue("@dy", DateTime.Now.DayOfWeek.ToString().ToLower());
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                groupenter = dr.GetValue(0).ToString();
                groupout = dr.GetValue(1).ToString();
            }
            Close_sql();
            if (groupenter == "")
            {
                groupenter = "1:00 AM";
                groupout = "1:00 AM";
            }
            if (DateTime.Compare(DateTime.Now, DateTime.Parse(groupenter, new CultureInfo("en-GB"))) < 0 || DateTime.Compare(DateTime.Now, DateTime.Parse(groupout, new CultureInfo("en-GB"))) > 0)
            {
                ///////////////check and get class number
                Open_sql();
                cmd = new SqlCommand("SELECT [admincheakHW] FROM [dbo].[HW_CLASS_cheak_increment] WHERE [groupid]=@st", sqlconn);
                cmd.Parameters.AddWithValue("@st", fid);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    class1 = int.Parse(dr.GetValue(0).ToString());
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
                if (class1 == 10 && class2 > 10 && month == DateTime.Now.Month)
                {
                    classnum = class2+1;
                }
                else
                {
                    classnum = class1+1;
                }
                lblclassnumber.Text = classnum.ToString();
                Open_sql();
                cmd = new SqlCommand("SELECT classtype FROM [dbo].[class_index_inc] where [groupid]=@st and indx='1'", sqlconn);
                cmd.Parameters.AddWithValue("@st", fid);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lbldep.Text = dr.GetValue(0).ToString();
                }
                Close_sql();
                lblsttype.Text = lbldep.Text;
                /////////////check new hw or not 
                if (!Directory.Exists(@"E:\horizon web publish\PDF\HW\" + sfid[0] + sfid[1] + "\\" + fid))
                    Directory.CreateDirectory(@"E:\horizon web publish\PDF\HW\" + sfid[0] + sfid[1] + "\\" + fid);
                if (!Directory.Exists(@"E:\horizon web publish\PDF\Sammary\" + sfid[0] + sfid[1] + "\\" + fid))
                    Directory.CreateDirectory(@"E:\horizon web publish\PDF\Sammary\" + sfid[0] + sfid[1] + "\\" + fid);
                if (!Directory.Exists(@"E:\horizon web publish\PDF\Examples\" + sfid[0] + sfid[1] + "\\" + fid))
                    Directory.CreateDirectory(@"E:\horizon web publish\PDF\Examples\" + sfid[0] + sfid[1] + "\\" + fid);
                string cheakgo = "";
                try
                {
                    string cheak = File.ReadAllText(@"E:\horizon web publish\PDF\HW\" + sfid[0] + sfid[1] + "\\" + fid + "\\HW_" + fid + "_" + classnum + "_" + DateTime.Now.Month + ".pdf");
                    cheakgo = "N";
                }
                catch
                {
                    cheakgo = "Y";
                }
                //////////////////new hw
                if (cheakgo == "Y")
                {
                    Button3.Visible = true;
                    Button4.Visible = true;
                    int hw_num = 0;
                    lblsttype.Text = lbldep.Text;
                    ///////////////////get how many hw Questions
                    Open_sql();
                    cmd = new SqlCommand("SELECT [num] FROM [dbo].[group_hw_number] where [classid]=@st and [type]=@ty", sqlconn);
                    cmd.Parameters.AddWithValue("@st", sfid[0] + sfid[1] + sfid[2]);
                    cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        hw_num = int.Parse(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                    /////////////////////////get new hw index 
                    string last_index = "0", new_index = "0", last_unit = "0", new_unit = "0";
                    Open_sql();
                    cmd = new SqlCommand("SELECT [lastunit],[lastindx],[lastexindx] FROM [comp].[group_last_indx] where [groupid]=@st and [type]=@ty", sqlconn);
                    cmd.Parameters.AddWithValue("@st", fid);
                    cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        last_unit = dr.GetValue(0).ToString();
                        last_index = dr.GetValue(1).ToString();
                        preexindx.Text = dr.GetValue(2).ToString();
                    }
                    Close_sql();
                    if (last_unit == "0")
                    {
                        Open_sql();
                        cmd = new SqlCommand("INSERT INTO [comp].[group_last_indx]([groupid],[type]) VALUES (@st,@ty)", sqlconn);
                        cmd.Parameters.AddWithValue("@st", fid);
                        cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                        try
                        {
                            cmd.ExecuteNonQuery();
                        }
                        catch { }
                        Close_sql();
                    }
                    /////////////////////get hw data
                    else
                    {
                        lvunit.Items.Clear();
                        lvextotnum.Items.Clear();
                        lvlindx.Items.Clear();
                        lvlnum.Items.Clear();
                        lvltotnum.Items.Clear();
                        lvunit.Items.Add(last_unit);
                        new_unit = last_unit;
                        int sum_indx = 0;
                        string lindx = "";
                        Open_sql();
                        cmd = new SqlCommand("SELECT TOP " + hw_num + " [Q_unit],[indx] FROM [dbo].[" + sfid[0] + sfid[1] + sfid[2] + "_hw_Q_data] where [department]=@ty and (([Q_unit]=@qu and [indx]>@qin) or ([Q_unit]>@qu)) order by [Q_unit],[indx]", sqlconn);
                        cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                        cmd.Parameters.AddWithValue("@qu", last_unit);
                        cmd.Parameters.AddWithValue("@qin", last_index);
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            lindx = dr.GetValue(1).ToString();
                            if (new_unit != dr.GetValue(0).ToString())
                            {
                                lvlindx.Items.Add(lindx);
                                lvlnum.Items.Add(sum_indx.ToString());
                                lvunit.Items.Add(dr.GetValue(0).ToString());
                                new_unit = dr.GetValue(0).ToString();
                                sum_indx = 1;
                            }
                            else
                            {
                                sum_indx++;
                            }
                            new_index = dr.GetValue(1).ToString();
                        }
                        lvlindx.Items.Add(lindx);
                        lvlnum.Items.Add(sum_indx.ToString());
                        Close_sql();
                        for (int i = 0; i < lvunit.Items.Count; i++)
                        {
                            Open_sql();
                            cmd = new SqlCommand("SELECT max([indx]) FROM [dbo].[" + sfid[0] + sfid[1] + sfid[2] + "_hw_Q_data] where [department]=@ty and [Q_unit]=@qu", sqlconn);
                            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                            cmd.Parameters.AddWithValue("@qu", lvunit.Items[i].ToString());
                            dr = cmd.ExecuteReader();
                            while (dr.Read())
                            {
                                lvltotnum.Items.Add(dr.GetValue(0).ToString());
                            }
                            Close_sql();
                            Open_sql();
                            cmd = new SqlCommand("SELECT max([indx]) FROM [dbo].[" + sfid[0] + sfid[1] + sfid[2] + "_examples_Q_data] where [department]=@ty and [Q_unit]=@qu", sqlconn);
                            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                            cmd.Parameters.AddWithValue("@qu", lvunit.Items[i].ToString());
                            dr = cmd.ExecuteReader();
                            while (dr.Read())
                            {
                                lvextotnum.Items.Add(dr.GetValue(0).ToString());
                            }
                            Close_sql();
                        }
                        DataTable table = new DataTable();
                        table.Columns.Add("u");
                        table.Columns.Add("l");
                        table.Columns.Add("hwq");
                        table.Columns.Add("prc");
                        table.Columns.Add("ex");
                        for (int i = 0; i < lvunit.Items.Count; i++)
                        {
                            double U = double.Parse(lvunit.Items[i].ToString());
                            int L = int.Parse(lvltotnum.Items[i].ToString());
                            int ex = int.Parse(lvextotnum.Items[i].ToString());
                          int ind = int.Parse(lvlindx.Items[i].ToString());
                            int num = int.Parse(lvlnum.Items[i].ToString());
                            if (L == ind)
                            {
                                lvexout.Items.Add(Math.Ceiling((double)((double)num * (double)ex / (double)L)).ToString());
                            }
                            else
                            {
                                lvexout.Items.Add(Math.Ceiling((double)((double)num * (double)ex / (double)L)).ToString());
                            }
                            DataRow row = table.NewRow();
                            row["u"] = int.Parse(U.ToString().Split('.')[0].ToString());
                            row["l"] = int.Parse(U.ToString().Split('.')[1].ToString());
                            row["hwq"] = num.ToString();
                           row["prc"] = Math.Ceiling((double)num * 100D / (double)L);
                            double sum = (double)num * (double)ex / (double)L;
                            row["ex"] = Math.Ceiling(sum);
                            table.Rows.Add(row);
                        }
                        GridView1.DataSource = table;
                        GridView1.DataBind();
                        //////////////////// get examples
                        ///int.Parse(((TextBox)GridView1.Rows[i].FindControl("txtres")).Text)
                        lexamples.Items.Clear();
                        Open_sql();
                        cmd = new SqlCommand("SELECT top " + int.Parse(((TextBox)GridView1.Rows[0].FindControl("txtres")).Text) + " [Q_path] FROM [dbo].[" + sfid[0] + sfid[1] + sfid[2] + "_examples_Q_data] where [department]=@ty and [Q_unit]=@qu and [indx]>@mx  order by [indx]", sqlconn);
                        cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                        cmd.Parameters.AddWithValue("@qu", lvunit.Items[0].ToString());
                        cmd.Parameters.AddWithValue("@mx", preexindx.Text);
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            lexamples.Items.Add(dr.GetValue(0).ToString());
                        }
                        Close_sql();
                        for (int i = 1; i < lvunit.Items.Count; i++)
                        {
                            Open_sql();
                            cmd = new SqlCommand("SELECT top " + int.Parse(((TextBox)GridView1.Rows[i].FindControl("txtres")).Text) + " [Q_path] FROM [dbo].[" + sfid[0] + sfid[1] + sfid[2] + "_examples_Q_data] where [department]=@ty and [Q_unit]=@qu  order by [indx]", sqlconn);
                            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                            cmd.Parameters.AddWithValue("@qu", lvunit.Items[i].ToString());
                            cmd.Parameters.AddWithValue("@mx", preexindx.Text);
                            dr = cmd.ExecuteReader();
                            while (dr.Read())
                            {
                                lexamples.Items.Add(dr.GetValue(0).ToString());
                            }
                            Close_sql();
                        }
                        for (int i = 0; i < 100; i++)
                        {
                            try
                            {
                                (form1.FindControl("imgex" + (i + 1)) as System.Web.UI.WebControls.Image).ImageUrl = lexamples.Items[i].ToString();
                                form1.FindControl("ex" + (i + 1)).Visible = true;
                            }
                            catch
                            {
                                form1.FindControl("ex" + (i + 1)).Visible = false;
                            }
                        }
                        //////////////////// get sammary
                        lsammary.Items.Clear();
                        for (int i = 0; i < lvunit.Items.Count; i++)
                        {
                            if (int.Parse(((TextBox)GridView1.Rows[i].FindControl("txtres")).Text) > 0)
                            {
                                Open_sql();
                                cmd = new SqlCommand("SELECT [Q_path] FROM [dbo].[" + sfid[0] + sfid[1] + sfid[2] + "_sammary_Q_data] where [department]=@ty and [Q_unit]=@qu order by [indx]", sqlconn);
                                cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                                cmd.Parameters.AddWithValue("@qu", lvunit.Items[i].ToString());
                                dr = cmd.ExecuteReader();
                                while (dr.Read())
                                {
                                    lsammary.Items.Add(dr.GetValue(0).ToString());
                                }
                                Close_sql();
                            }
                        }
                        for (int i = 0; i < 100; i++)
                        {
                            try
                            {
                                (form1.FindControl("imgsam" + (i + 1)) as System.Web.UI.WebControls.Image).ImageUrl = lsammary.Items[i].ToString();
                                form1.FindControl("imgsam" + (i + 1)).Visible = true;
                            }
                            catch
                            {
                            }
                        }
                    }
                    Button6.Enabled = false;
                }
                /////////////////no new
                else
                {
                    Button3.Visible = false;
                    Button4.Visible = false;
                    //////////////get hw
                    string dayy = dateday();
                    string monthy = datemon();
                    Open_sql();
                    cmd = new SqlCommand("SELECT classtype FROM [dbo].[class_index_inc] where [groupid]=@st and indx='1'", sqlconn);
                    cmd.Parameters.AddWithValue("@st", fid);
                    dr = cmd.ExecuteReader();
                     while (dr.Read())
                    {
                        lbldep.Text = dr.GetValue(0).ToString();
                    }
                    Close_sql();
                    lblsttype.Text = lbldep.Text;
                    Open_sql();
                    cmd = new SqlCommand("SELECT top 1 [hwnum],[month] FROM [dbo].[hw_data] where [groupid]=@st and [type]=@ty ORDER BY [year] DESC,[month] DESC, [hwnum] DESC", sqlconn);
                    cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                    cmd.Parameters.AddWithValue("@st", lblfid.Text);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        lblhwvnum.Text = dr.GetValue(0).ToString();
                        lblhwvmonth.Text = dr.GetValue(1).ToString();
                    }
                    Close_sql();
                    lhwpath.Items.Clear();
                    try
                    {
                        for (int i = 1; i <= 100; i++)
                        {
                            Open_sql();
                            cmd = new SqlCommand("SELECT [Q" + i + "] FROM [dbo].[hw_data] where [groupid]=@st and [type]=@ty and [hwnum]=@nm and [month]=@mn ", sqlconn);
                            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                            cmd.Parameters.AddWithValue("@st", lblfid.Text);
                            cmd.Parameters.AddWithValue("@nm", lblhwvnum.Text);
                            cmd.Parameters.AddWithValue("@mn", lblhwvmonth.Text);
                            dr = cmd.ExecuteReader();
                            while (dr.Read())
                            {
                                if (dr.GetValue(0).ToString() != "N")
                                {
                                    lhwpath.Items.Add(dr.GetValue(0).ToString());
                                    form1.FindControl("btnvhw" + i).Visible = true;
                                }
                            }
                            Close_sql();
                        }
                        lblcorv.Text = "v";
                    }
                    catch
                    {
                        //Label4.Text = "لا يوجد واجب سابق لعرضه";
                    }
                    Open_sql();
                    cmd = new SqlCommand("UPDATE [dbo].[st_increment] SET [classlessons] ='N' WHERE [groupid]=@st and [classtype]=@ty", sqlconn);
                    cmd.Parameters.AddWithValue("@st", drlist.Text);
                    cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                    cmd.ExecuteNonQuery();
                    Close_sql();
                    /////////////////////// get ex & sammary
                    string classunit = "";
                    string[] spid = Split(lblfid.Text);
                    Open_sql();
                    cmd = new SqlCommand("SELECT [units] FROM [dbo].[hw_data] where [groupid]=@st and [hwnum]=@hn and [type]=@ty and [month]=@mn", sqlconn);
                    cmd.Parameters.AddWithValue("@st", lblfid.Text);
                    cmd.Parameters.AddWithValue("@hn", lblhwvnum.Text);
                    cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                    cmd.Parameters.AddWithValue("@mn", lblhwvmonth.Text);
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
                    if (lbllessonnames.Text == "") { }
                    else
                    {
                        lbllessonnames.Text = lbllessonnames.Text.Remove(lbllessonnames.Text.Length - 1);
                    }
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
                    lsam.Items.Clear();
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
                        (form1.FindControl("imgsam" + (i + 1)) as System.Web.UI.WebControls.Image).ImageUrl = lsam.Items[i].ToString();
                        form1.FindControl("imgsam" + (i + 1)).Visible = true;
                    }
                    ///////////////////////get example img
                    Open_sql();
                    string mxidx = "", mnidx = "";
                    cmd = new SqlCommand("SELECT [lastexindx],[perexindx] FROM [comp].[group_last_indx] where [groupid]=@st and [type]=@ty", sqlconn);
                    cmd.Parameters.AddWithValue("@st", lblfid.Text);
                    cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        mxidx = dr.GetValue(0).ToString();
                        mnidx = dr.GetValue(1).ToString();
                    }
                    Close_sql();
                    lexamples.Items.Clear();
                    for (int i = 0; i < classunit.Split('*').Length; i++)
                    {
                        if (classunit.Split('*')[i] == max.ToString())
                        {
                            Open_sql();
                            cmd = new SqlCommand("SELECT [Q_path] FROM [dbo].[" + spid[0] + spid[1] + spid[2] + "_examples_Q_data] where [department]=@ty and [Q_unit]=@un and [indx]<=@mx order by [indx]", sqlconn);
                            cmd.Parameters.AddWithValue("@mx", mxidx);
                            cmd.Parameters.AddWithValue("@un", classunit.Split('*')[i]);
                            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                            dr = cmd.ExecuteReader();
                            while (dr.Read())
                            {
                                lexamples.Items.Add(dr.GetValue(0).ToString());
                            }
                            Close_sql();
                        }
                        else if (classunit.Split('*')[i] == min.ToString())
                        {
                            Open_sql();
                            cmd = new SqlCommand("SELECT [Q_path] FROM [dbo].[" + spid[0] + spid[1] + spid[2] + "_examples_Q_data] where [department]=@ty and [Q_unit]=@un and [indx]>@mx order by [indx]", sqlconn);
                            cmd.Parameters.AddWithValue("@mx", mnidx);
                            cmd.Parameters.AddWithValue("@un", classunit.Split('*')[i]);
                            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                            dr = cmd.ExecuteReader();
                            while (dr.Read())
                            {
                                lexamples.Items.Add(dr.GetValue(0).ToString());
                            }
                            Close_sql();
                        }
                        else
                        {
                            Open_sql();
                            cmd = new SqlCommand("SELECT [Q_path] FROM [dbo].[" + spid[0] + spid[1] + spid[2] + "_examples_Q_data] where [department]=@ty and [Q_unit]=@un order by [indx]", sqlconn);
                            cmd.Parameters.AddWithValue("@un", classunit.Split('*')[i]);
                            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                            dr = cmd.ExecuteReader();
                            while (dr.Read())
                            {
                                lexamples.Items.Add(dr.GetValue(0).ToString());
                            }
                            Close_sql();
                        }
                    }
                    for (int i = 0; i < lexamples.Items.Count; i++)
                    {
                        (form1.FindControl("imgex" + (i + 1)) as System.Web.UI.WebControls.Image).ImageUrl = lexamples.Items[i].ToString();
                        form1.FindControl("ex" + (i + 1)).Visible = true;
                    }
                    //////////////////////

                    Panelpreview.Visible = true;
                }
                ///////////////////////////
                Upclassrun.Visible = false;
            }
        }
        protected void Button4_Click(object sender, EventArgs e)
        {

            Button4.Enabled = false;
            string last_ex_indx = "0", all_units = "";
            //////////////////// get examples
            string fid = lblfid.Text;
            string[] sfid = Split(lblfid.Text);
            lexamples.Items.Clear();
            Open_sql();
            cmd = new SqlCommand("SELECT top " + int.Parse(((TextBox)GridView1.Rows[0].FindControl("txtres")).Text) + " [Q_path],[indx] FROM [dbo].[" + sfid[0] + sfid[1] + sfid[2] + "_examples_Q_data] where [department]=@ty and [Q_unit]=@qu and [indx]>@mx  order by [indx]", sqlconn);
            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
            cmd.Parameters.AddWithValue("@qu", lvunit.Items[0].ToString());
            cmd.Parameters.AddWithValue("@mx", preexindx.Text);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lexamples.Items.Add(dr.GetValue(0).ToString());
                last_ex_indx = dr.GetValue(1).ToString();
            }
            Close_sql();
            for (int i = 0; i < lvunit.Items.Count; i++)
            {
                Open_sql();
                cmd = new SqlCommand("SELECT top " + int.Parse(((TextBox)GridView1.Rows[i].FindControl("txtres")).Text) + " [Q_path],[indx] FROM [dbo].[" + sfid[0] + sfid[1] + sfid[2] + "_examples_Q_data] where [department]=@ty and [Q_unit]=@qu  order by [indx]", sqlconn);
                cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                cmd.Parameters.AddWithValue("@qu", lvunit.Items[i].ToString());
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lexamples.Items.Add(dr.GetValue(0).ToString());
                    last_ex_indx = dr.GetValue(1).ToString();
                }
                Close_sql();
            }
            //////////////////// get sammary
            lsammary.Items.Clear();
            string unitname = "";
            for (int i = 0; i < lvunit.Items.Count; i++)
            {
                if (int.Parse(((TextBox)GridView1.Rows[i].FindControl("txtres")).Text) > 0)
                {
                    Open_sql();
                    cmd = new SqlCommand("SELECT [Q_path] FROM [dbo].[" + sfid[0] + sfid[1] + sfid[2] + "_sammary_Q_data] where [department]=@ty and [Q_unit]=@qu order by [indx]", sqlconn);
                    cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                    cmd.Parameters.AddWithValue("@qu", lvunit.Items[i].ToString());
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        lsammary.Items.Add(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                    all_units += lvunit.Items[i].ToString() + "*";
                    Open_sql();
                    cmd = new SqlCommand("SELECT [L_name] FROM [dbo].[lesson_name] where [classid]=@st and [unit]=@qu and [type]=@ty", sqlconn);
                    cmd.Parameters.AddWithValue("@st", sfid[0] + sfid[1] + sfid[2]);
                    cmd.Parameters.AddWithValue("@qu", lvunit.Items[i].ToString());
                    cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        unitname += dr.GetValue(0).ToString() + ",";
                    }
                    Close_sql();
                }
                if (unitname == "") { }
                else
                {
                    unitname = unitname.Remove(unitname.Length - 1);
                }
            }
            ////////////////////// changing classes type between them 
            ListBox l1 = new ListBox();
            ListBox l2 = new ListBox();
            ListBox lQpath = new ListBox();
            Open_sql();
            cmd = new SqlCommand("SELECT classtype,indx FROM [dbo].[class_index_inc] where [groupid]=@st order by indx", sqlconn);
            cmd.Parameters.AddWithValue("@st", fid);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                l1.Items.Add(dr.GetValue(0).ToString() + "*" + dr.GetValue(1).ToString());
            }
            Close_sql();
            string x;
            for (int i = 1; i < l1.Items.Count; i++)
            {
                x = l1.Items[i].ToString().Split('*')[0] + "*" + (i - 1).ToString();
                l2.Items.Add(x);
            }
            x = l1.Items[0].ToString().Split('*')[0] + "*" + (l1.Items.Count - 1).ToString();
            l2.Items.Add(x);
            for (int i = 0; i < l2.Items.Count; i++)
            {
                Open_sql();
                cmd = new SqlCommand("UPDATE [dbo].[class_index_inc] SET [indx] = '" + l2.Items[i].ToString().Split('*')[1] + "' WHERE [groupid]=@st and [classtype]='" + l2.Items[i].ToString().Split('*')[0] + "'", sqlconn);
                cmd.Parameters.AddWithValue("@st", fid);
                cmd.ExecuteNonQuery();
                Close_sql();
            }
            /////////// chack first or not lesson
            string chekid = "N", cheakfirst = "Y";
            Open_sql();
            cmd = new SqlCommand("SELECT [firsttime] FROM [dbo].[class_index_inc] where [groupid]=@st and [classtype]=@ty", sqlconn);
            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
            cmd.Parameters.AddWithValue("@st", fid);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                cheakfirst = dr.GetValue(0).ToString();
            }
            Close_sql();
            if (cheakfirst == "Y")
            {
                Open_sql();
                cmd = new SqlCommand("SELECT [hwnum] FROM [dbo].[hw_data] where [groupid]=@st and [type]=@ty", sqlconn);
                cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                cmd.Parameters.AddWithValue("@st", fid);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    chekid = dr.GetValue(0).ToString();
                }
                Close_sql();
                if (chekid != "N")
                {
                    Open_sql();
                    cmd = new SqlCommand("UPDATE [dbo].[class_index_inc] SET [firsttime] = 'N' WHERE [groupid]=@st and [classtype]=@ty", sqlconn);
                    cmd.Parameters.AddWithValue("@st", fid);
                    cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                    cmd.ExecuteNonQuery();
                    Close_sql();
                }
            }
            //////////////get how many hw Questions
            int hw_num = 0;
            Open_sql();
            cmd = new SqlCommand("SELECT [num] FROM [dbo].[group_hw_number] where [classid]=@st and [type]=@ty", sqlconn);
            cmd.Parameters.AddWithValue("@st", sfid[0] + sfid[1] + sfid[2]);
            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                hw_num = int.Parse(dr.GetValue(0).ToString());
            }
            Close_sql();
            //////////////// get hw data
            int ii = 0;
            string last_unit_indx = "", last_q_indx = "", start_indx = "", hw_task = "";
            Open_sql();
            cmd = new SqlCommand("SELECT [lastindx] FROM [comp].[group_last_indx] where [groupid]=@st and [type]=@ty", sqlconn);
            cmd.Parameters.AddWithValue("@st", fid);
            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                start_indx = dr.GetValue(0).ToString();
            }
            Close_sql();
            lQpath.Items.Clear();
            int hwtaskcount = 0;
            do
            {
                string U = lvunit.Items[ii].ToString();
                int L = int.Parse(lvltotnum.Items[ii].ToString());
                int ex = int.Parse(lvextotnum.Items[ii].ToString());
                int ind = int.Parse(lvlindx.Items[ii].ToString());
                int num = int.Parse(lvlnum.Items[ii].ToString());
                int nex = int.Parse(((TextBox)GridView1.Rows[ii].FindControl("txtres")).Text);
                int hwnum = int.Parse(Math.Ceiling((double)nex * (double)L / (double)ex).ToString());
                int hwnum2 = hw_num - lQpath.Items.Count;
                if (lvunit.Items.Count == 1)
                {
                    hwnum = hw_num;
                }
                else
                {
                    if (hwnum2 < hwnum)
                    {
                        hwnum = hw_num - lQpath.Items.Count;
                    }
                }

                Open_sql();
                if (ii == 0)
                {
                    cmd = new SqlCommand("SELECT top " + hwnum + " [Q_path],[indx] FROM [dbo].[" + sfid[0] + sfid[1] + sfid[2] + "_hw_Q_data] where [department]=@ty and [Q_unit]=@qu and [indx]>@dx order by [indx]", sqlconn);
                    cmd.Parameters.AddWithValue("@dx", start_indx);
                }
                else
                {
                    cmd = new SqlCommand("SELECT top " + hwnum + " [Q_path],[indx] FROM [dbo].[" + sfid[0] + sfid[1] + sfid[2] + "_hw_Q_data] where [department]=@ty and [Q_unit]=@qu order by [indx]", sqlconn);
                }
                cmd.Parameters.AddWithValue("@qu", lvunit.Items[ii].ToString());
                cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lQpath.Items.Add(dr.GetValue(0).ToString());
                    last_unit_indx = lvunit.Items[ii].ToString();
                    last_q_indx = dr.GetValue(1).ToString();
                    hwtaskcount++;
                }
                Close_sql();
                ii++;
            } while (ii < lvunit.Items.Count);
            hw_task = hwtaskcount + " Questions on exrcise " + unitname;
            if (hw_num > lQpath.Items.Count)
            {
                hwtaskcount = 0;
                int hwnum = hw_num - lQpath.Items.Count;
                Open_sql();
                cmd = new SqlCommand("SELECT top " + hwnum + " [Q_path] FROM [dbo].[" + sfid[0] + sfid[1] + sfid[2] + "_hw_Q_data] where [department]=@ty and [Q_unit]<@qu order by newid()", sqlconn);
                cmd.Parameters.AddWithValue("@qu", lvunit.Items[0].ToString());
                cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lQpath.Items.Add(dr.GetValue(0).ToString());
                    hwtaskcount++;
                }
                Close_sql();
                hw_task = " and " + hwtaskcount + " Question recovery";
            }
            /////////////// get answers
            ListBox lans = new ListBox();
            string answers = "";
            for (int i = 0; i < lQpath.Items.Count; i++)
            {
                string ans = Split(lQpath.Items[i].ToString())[lQpath.Items[i].ToString().Length - 6];
                if (ans.ToUpper() == "F")
                {
                    answers += ans.ToUpper();
                    answers += Split(lQpath.Items[i].ToString())[lQpath.Items[i].ToString().Length - 7];
                    for (int j = 0; j < int.Parse(Split(lQpath.Items[i].ToString())[lQpath.Items[i].ToString().Length - 7]); j++)
                    {
                        answers += Split(lQpath.Items[i].ToString())[lQpath.Items[i].ToString().Length - 8 - j];
                    }
                }
                else
                {
                    answers += ans.ToUpper();
                }
            }
            /////////////// save data in sql
            Open_sql();
            cmd = new SqlCommand("INSERT INTO [dbo].[hw_data] ([groupid],[hwnum],[month],[type],[units],[hwanswer]) VALUES (@st,@num,@mn,@ty,@qu,@hwa)", sqlconn);
            cmd.Parameters.AddWithValue("@st", fid);
            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
            cmd.Parameters.AddWithValue("@mn", DateTime.Now.Month);
            cmd.Parameters.AddWithValue("@num", lblclassnumber.Text);
            cmd.Parameters.AddWithValue("@qu", all_units);
            cmd.Parameters.AddWithValue("@hwa", answers);
            cmd.ExecuteNonQuery();
            Close_sql();
            for (int i = 0; i < lQpath.Items.Count; i++)
            {
                Open_sql();
                cmd = new SqlCommand("UPDATE [dbo].[hw_data] SET [Q" + (i + 1) + "] = @qu WHERE [groupid]=@st and [hwnum]=@num and [month]=@mn and [type]=@ty", sqlconn);
                cmd.Parameters.AddWithValue("@st", fid);
                cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                cmd.Parameters.AddWithValue("@mn", DateTime.Now.Month);
                cmd.Parameters.AddWithValue("@num", lblclassnumber.Text);
                cmd.Parameters.AddWithValue("@qu", lQpath.Items[i].ToString());
                cmd.ExecuteNonQuery();
                Close_sql();
            }
            ////////////////////// reset stage to students
            Open_sql();
            cmd = new SqlCommand("UPDATE [dbo].[st_stages_increment] SET [stage] ='1' WHERE [groupid]=@st", sqlconn);
            cmd.Parameters.AddWithValue("@st", fid);
            cmd.ExecuteNonQuery();
            Close_sql();
            /////////////////// export hw pdf
            string headpath = "N";
            string hw_errors = "";
            Open_sql();
            cmd = new SqlCommand("SELECT [comand_value] FROM [dbo].[Setting] where [comand_name]='logo_path'", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                headpath = dr.GetValue(0).ToString();
            }
            Close_sql();
            {
                Document pdfd;
                pdfd = new Document(PageSize.A2, 5f, 5f, 10f, 10f);
                iTextSharp.text.Font font = FontFactory.GetFont(iTextSharp.text.Font.FontFamily.TIMES_ROMAN.ToString(), 20, iTextSharp.text.Font.NORMAL);
                iTextSharp.text.Image imaget = null;
                Paragraph pr1 = new Paragraph();
                System.Drawing.Image images;
                try
                {
                    PdfWriter pwrt = PdfWriter.GetInstance(pdfd, new FileStream(@"E:\horizon web publish\PDF\HW\" + sfid[0] + sfid[1] + "\\" + fid + "\\HW_" + fid + "_" + lblclassnumber.Text + "_" + DateTime.Now.Month + ".pdf", FileMode.Create));
                    pdfd.Open();
                    double perc = 1;
                    int maxwidth = int.Parse(pdfd.PageSize.Width.ToString());
                    int maxheight = int.Parse(pdfd.PageSize.Height.ToString());
                    System.Drawing.Image imagea = System.Drawing.Image.FromFile(headpath);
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
                    for (int i = 0; i < lQpath.Items.Count; i++)
                    {
                        images = null;
                        try
                        {
                            images = System.Drawing.Image.FromFile(@"E:\horizon web publish\" + lQpath.Items[i].ToString());
                        }
                        catch
                        {
                            hw_errors += lQpath.Items[i].ToString() + "*";
                            goto o;
                        }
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
                            hig = 30;
                            pdfd.NewPage();
                            goto Y;
                        }
                        else
                        {
                            pdfd.Add(pr1);
                            pdfd.Add(imaget);
                        }
                    o: { }
                    }
                    pdfd.Close();
                }
                catch
                {
                    if (pdfd.IsOpen() == true)
                        pdfd.Close();
                    if (File.Exists(@"E:\horizon web publish\PDF\HW\" + sfid[0] + sfid[1] + "\\" + fid + "\\HW_" + fid + "_" + lblclassnumber.Text + "_" + DateTime.Now.Month + ".pdf"))
                        File.Delete(@"E:\horizon web publish\PDF\HW\" + sfid[0] + sfid[1] + "\\" + fid + "\\HW_" + fid + "_" + lblclassnumber.Text + "_" + DateTime.Now.Month + ".pdf");
                }
            }

            ////////////////// export sammary pdf
            {
                Document pdfd;
                pdfd = new Document(PageSize.A4, 5f, 5f, 10f, 10f);
                iTextSharp.text.Font font = FontFactory.GetFont(iTextSharp.text.Font.FontFamily.TIMES_ROMAN.ToString(), 16, iTextSharp.text.Font.NORMAL);
                iTextSharp.text.Image imaget = null;
                System.Drawing.Image images;
                try
                {
                    PdfWriter pwrt = PdfWriter.GetInstance(pdfd, new FileStream(@"E:\horizon web publish\PDF\Sammary\" + sfid[0] + sfid[1] + "\\" + fid + "\\summary_" + fid + "_" + lblclassnumber.Text + "_" + DateTime.Now.Month + ".pdf", FileMode.Create));
                    pdfd.Open();
                    double perc = 1;
                    int maxwidth = int.Parse(pdfd.PageSize.Width.ToString());
                    int maxheight = int.Parse(pdfd.PageSize.Height.ToString());
                    System.Drawing.Image imagea = System.Drawing.Image.FromFile(headpath);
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
                    for (int i = 0; i < lsammary.Items.Count; i++)
                    {
                        images = null;
                        try
                        {
                            images = System.Drawing.Image.FromFile(@"E:\horizon web publish\" + lsammary.Items[i].ToString());
                        }
                        catch
                        {

                            goto o;
                        }
                        double percent = 1;
                    p:
                        double wid = images.Width * percent;
                        if (wid > maxwidth - 30)
                        {
                            percent -= 0.01;
                            goto p;
                        }
                        images = resize(images, (int)(images.Width * percent), (int)(images.Height * percent));
                        imaget = iTextSharp.text.Image.GetInstance(images, System.Drawing.Imaging.ImageFormat.Jpeg);
                        imaget.Alignment = Element.ALIGN_LEFT;
                        hig = hig + 25 + (int)(images.Height * percent);
                    Y:
                        if (hig > maxheight - 10)
                        {
                            hig = 30;
                            pdfd.NewPage();
                            goto Y;
                        }
                        else
                        {
                            pdfd.Add(imaget);
                        }
                    o: { }
                    }
                    pdfd.Close();
                }
                catch
                {
                    if (pdfd.IsOpen() == true)
                        pdfd.Close();
                    if (File.Exists(@"E:\horizon web publish\PDF\Sammary\" + sfid[0] + sfid[1] + "\\" + fid + "\\summary_" + fid + "_" + lblclassnumber.Text + "_" + DateTime.Now.Month + ".pdf"))
                        File.Delete(@"E:\horizon web publish\PDF\Sammary\" + sfid[0] + sfid[1] + "\\" + fid + "\\summary_" + fid + "_" + lblclassnumber.Text + "_" + DateTime.Now.Month + ".pdf");
                }
            }
            /////////////////////// save hw indx
            Open_sql();
            cmd = new SqlCommand("UPDATE [comp].[group_last_indx] SET [lastunit] =@lq,[lastindx] =@lin,[lastexindx]=@exl,[perexindx]=@exp WHERE [groupid]=@st and [type]=@ty", sqlconn);
            cmd.Parameters.AddWithValue("@st", fid);
            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
            cmd.Parameters.AddWithValue("@lq", last_unit_indx);
            cmd.Parameters.AddWithValue("@lin", last_q_indx);
            cmd.Parameters.AddWithValue("@exl", last_ex_indx);
            cmd.Parameters.AddWithValue("@exp", preexindx.Text);
            cmd.ExecuteNonQuery();
            Close_sql();
            ///////////////////// export example pdf
            {
                Document pdfd;
                pdfd = new Document(PageSize.A4, 5f, 5f, 10f, 10f);
                iTextSharp.text.Font font = FontFactory.GetFont(iTextSharp.text.Font.FontFamily.TIMES_ROMAN.ToString(), 16, iTextSharp.text.Font.NORMAL);
                iTextSharp.text.Image imaget = null;
                System.Drawing.Image images;
                try
                {
                    PdfWriter pwrt = PdfWriter.GetInstance(pdfd, new FileStream(@"E:\horizon web publish\PDF\Examples\" + sfid[0] + sfid[1] + "\\" + fid + "\\examples_" + fid + "_" + lblclassnumber.Text + "_" + DateTime.Now.Month + ".pdf", FileMode.Create));
                    pdfd.Open();
                    double perc = 1;
                    int maxwidth = int.Parse(pdfd.PageSize.Width.ToString());
                    int maxheight = int.Parse(pdfd.PageSize.Height.ToString());
                    System.Drawing.Image imagea = System.Drawing.Image.FromFile(headpath);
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
                    for (int i = 0; i < lexamples.Items.Count; i++)
                    {
                        images = null;
                        try
                        {
                            images = System.Drawing.Image.FromFile(@"E:\horizon web publish\" + lexamples.Items[i].ToString());
                        }
                        catch
                        {

                            goto o;
                        }
                        double percent = 1;
                    p:
                        double wid = images.Width * percent;
                        if (wid > maxwidth - 30)
                        {
                            percent -= 0.01;
                            goto p;
                        }
                        images = resize(images, (int)(images.Width * percent), (int)(images.Height * percent));
                        imaget = iTextSharp.text.Image.GetInstance(images, System.Drawing.Imaging.ImageFormat.Jpeg);
                        imaget.Alignment = Element.ALIGN_LEFT;
                        hig = hig + 25 + (int)(images.Height * percent);
                    Y:
                        if (hig > maxheight - 10)
                        {
                            hig = 30;
                            pdfd.NewPage();
                            goto Y;
                        }
                        else
                        {
                            pdfd.Add(imaget);
                        }
                    o: { }
                    }
                    pdfd.Close();
                }
                catch
                {
                    if (pdfd.IsOpen() == true)
                        pdfd.Close();
                    if (File.Exists(@"E:\horizon web publish\PDF\Examples\" + sfid[0] + sfid[1] + "\\" + fid + "\\examples_" + fid + "_" + lblclassnumber.Text + "_" + DateTime.Now.Month + ".pdf"))
                        File.Delete(@"E:\horizon web publish\PDF\Examples\" + sfid[0] + sfid[1] + "\\" + fid + "\\examples_" + fid + "_" + lblclassnumber.Text + "_" + DateTime.Now.Month + ".pdf");
                }
                if (!Directory.Exists(@"E:\horizon web publish\PDF\Examples\txt\" + sfid[0] + sfid[1] + "\\" + fid))
                    Directory.CreateDirectory(@"E:\horizon web publish\PDF\Examples\txt\" + sfid[0] + sfid[1] + "\\" + fid);
                string txtfile = "";
                for (int i = 0; i < lexamples.Items.Count; i++)
                {
                    txtfile += lexamples.Items[i].ToString();
                    if (i != lexamples.Items.Count - 1)
                        txtfile += "\n";
                }
                using (StreamWriter sw = new StreamWriter(@"E:\horizon web publish\\PDF\\Examples\\txt\\" + sfid[0] + sfid[1] + "\\" + fid + "\\examples_txt_" + fid + "_" + lblclassnumber.Text + "_" + DateTime.Now.Month + ".txt")) { sw.Write(txtfile); }
            }
            /////////////////////////
            try
            {
                Open_sql();
                cmd = new SqlCommand("INSERT INTO [dbo].[exampels_GD_ST_increment] ([Qpath],[groupid]) VALUES(@qu,@st)", sqlconn);
                cmd.Parameters.AddWithValue("@st", fid);
                cmd.Parameters.AddWithValue("@qu", lexamples.Items[0].ToString());
                cmd.ExecuteNonQuery();
                Close_sql();
            }
            catch
            {
                Open_sql();
                cmd = new SqlCommand("UPDATE [dbo].[exampels_GD_ST_increment] SET [Qpath] = @qu WHERE [groupid] = @st", sqlconn);
                cmd.Parameters.AddWithValue("@st", fid);
                cmd.Parameters.AddWithValue("@qu", lexamples.Items[0].ToString());
                cmd.ExecuteNonQuery();
                Close_sql();
            }
            ///// increment////////////
            ListBox hw = new ListBox(); ListBox mn = new ListBox();
            Open_sql();
            cmd = new SqlCommand("select top 2 [hwnum] , [month] from [hw_data] where [month]='" + DateTime.Now.Month + "' and [groupid]= '" + drlist.SelectedItem.Text + "'and [type]='" + lblsttype.Text + "' order by    [month] desc , [hwnum] desc", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {

                hw.Items.Add(dr.GetValue(0).ToString());
                mn.Items.Add(dr.GetValue(1).ToString());
            }
            Close_sql();
            if (hw.Items.Count == 1)
            {
                Open_sql();
                cmd = new SqlCommand("update [st_increment] set [inc_cheak]='" + lblclassnumber.Text + "'  where  [groupid]= '" + drlist.SelectedItem.Text + "' and [classtype]='" + lblsttype.Text + "'", sqlconn);
                cmd.ExecuteNonQuery();
                Close_sql();
            }
            else if (hw.Items.Count != 1)
            {
                Open_sql();
                cmd = new SqlCommand("update [st_increment] set [inc_cheak]='" + lblclassnumber.Text + "' , [oldhwnum]='" + hw.Items[1].Text + "' ,[oldhwmonth]='" + mn.Items[1].Text + "' where  [groupid]= '" + drlist.SelectedItem.Text + "' and [classtype]='" + lblsttype.Text + "'", sqlconn);
                cmd.ExecuteNonQuery();
                Close_sql();
            }
            //------------------save task-------------------
            double nd = 0, nnd = 0, ld = 0, lld = 0;
            string dayy = dateday(); nd = double.Parse(dayy) + 1; nnd = double.Parse(dayy) + 2; ld = double.Parse(dayy) - 1; lld = double.Parse(dayy) - 2;
            string monthy = datemon();
            string yeary = dateyear();
            string monthyy = datemon();
            string nday = Convert.ToString(nd);
            string nnday = Convert.ToString(nnd);
            string ldayy = Convert.ToString(ld);
            string lldayy = Convert.ToString(lld);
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
            string nxtday = nday + "/" + monthy + "/" + yeary;
            string nnxtday = nnday + "/" + monthyy + "/" + yeary;
            string lday = ldayy + "/" + monthy + "/" + yeary;
            string llday = lldayy + "/" + monthy + "/" + yeary;
            string date = "", t1 = "", t2 = "", t3 = "", t4 = "", added = "N";
            if (DateTime.Now.AddDays(-1).DayOfWeek.ToString().ToLower() == "friday")
                date = llday;
            else
                date = lday;
            string aqq = "";
            Open_sql();
            cmd = new SqlCommand("select distinct [guidid] from [Groups_table_dates] where [GroupName]='" + drlist.SelectedItem.Text + "'", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                aqq = dr.GetValue(0).ToString();
            }
            Close_sql();
            Open_sql();
            cmd = new SqlCommand("SELECT [Task4] FROM [dbo].[Guidtasks] where [Date]=@dt and [Guidid]=@id", sqlconn);
            cmd.Parameters.AddWithValue("@id", aqq);
            cmd.Parameters.AddWithValue("@dt", date);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                t4 = dr.GetValue(0).ToString();
            }
            Close_sql();
            ListBox unts = new ListBox();
            Open_sql();
            cmd = new SqlCommand("SELECT [units] FROM [dbo].[hw_data] where [groupid]=@st and [type]=@ty order by [hwnum],[month],[year]", sqlconn);
            cmd.Parameters.AddWithValue("@st", fid);
            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                unts.Items.Add(dr.GetValue(0).ToString());
            }
            Close_sql();
            string units = "", uname = "";
            if (unts.Items.Count >= 2)
            {
                units = unts.Items[unts.Items.Count - 2].ToString();
                units = units.Remove(units.Length - 1);
                for (int i = 0; i < units.Split('*').Length; i++)
                {
                    Open_sql();
                    cmd = new SqlCommand("SELECT [L_name] FROM [dbo].[lesson_name] where [classid]=@st and [unit]=@qu and [type]=@ty", sqlconn);
                    cmd.Parameters.AddWithValue("@st", sfid[0] + sfid[1] + sfid[2]);
                    cmd.Parameters.AddWithValue("@qu", units.Split('*')[i].ToString());
                    cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        uname += dr.GetValue(0).ToString() + ",";
                    }
                    Close_sql();
                }
                uname = uname.Remove(uname.Length - 1);
            }
            else
                uname = "nothing";
            t1 = "> Quiz on " + uname;
            t2 = "> lesson " + unitname;
            t3 = "> " + hw_task;
            Open_sql();
            cmd = new SqlCommand("INSERT INTO [dbo].[Guidtasks]([Guidid],[Task1],[Task2],[Task3],[Task4],[Date]) VALUES (@id,@t1,@t2,@t3,@t4,@dt)", sqlconn);
            cmd.Parameters.AddWithValue("@id", lblid.Text);
            if (DateTime.Now.AddDays(1).DayOfWeek.ToString().ToLower() == "friday")
                cmd.Parameters.AddWithValue("@dt", nnxtday);
            else
                cmd.Parameters.AddWithValue("@dt", nxtday);
            cmd.Parameters.AddWithValue("@t1", t4);
            cmd.Parameters.AddWithValue("@t2", t1);
            cmd.Parameters.AddWithValue("@t3", t2);
            cmd.Parameters.AddWithValue("@t4", t3);
            try
            {
                cmd.ExecuteNonQuery();
                added = "Y";
            }
            catch { }
            Close_sql();
            if (added == "N")
            {
                Open_sql();
                cmd = new SqlCommand("SELECT [Task2],[Task3],[Task4] FROM [dbo].[Guidtasks] where [Date]=@dt and [Guidid]=@id", sqlconn);
                cmd.Parameters.AddWithValue("@id", aqq);
                if (DateTime.Now.AddDays(1).DayOfWeek.ToString().ToLower() == "friday")
                    cmd.Parameters.AddWithValue("@dt", nnxtday);
                else
                    cmd.Parameters.AddWithValue("@dt", nxtday);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    t1 = dr.GetValue(0).ToString() + "\n" + t1;
                    t2 = dr.GetValue(1).ToString() + "\n" + t2;
                    t3 = dr.GetValue(2).ToString() + "\n" + t3;
                }
                Close_sql();
                Open_sql();
                cmd = new SqlCommand("UPDATE [dbo].[Guidtasks] SET [Task1] =@t1,[Task2] = @t2,[Task3] =@t3,[Task4] =@t4 WHERE [Date]=@dt and [Guidid]=@id", sqlconn);
                cmd.Parameters.AddWithValue("@id", aqq);
                if (DateTime.Now.AddDays(1).DayOfWeek.ToString().ToLower() == "friday")
                    cmd.Parameters.AddWithValue("@dt", nnxtday);
                else
                    cmd.Parameters.AddWithValue("@dt", nxtday);
                cmd.Parameters.AddWithValue("@t1", t4);
                cmd.Parameters.AddWithValue("@t2", t1);
                cmd.Parameters.AddWithValue("@t3", t2);
                cmd.Parameters.AddWithValue("@t4", t3);
                try
                {
                    cmd.ExecuteNonQuery();
                }
                catch { }
                Close_sql();
            }
            //--------------lesson persent-------------
            double lu = 0, li = 0, aq = 1;
            Open_sql();
            cmd = new SqlCommand("SELECT [lastunit],[lastindx] FROM [comp].[group_last_indx] where [groupid]=@st and [type]=@ty", sqlconn);
            cmd.Parameters.AddWithValue("@st", fid);
            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lu = double.Parse(dr.GetValue(0).ToString());
                li = double.Parse(dr.GetValue(1).ToString());
            }
            Close_sql();

            Open_sql();
            cmd = new SqlCommand("SELECT count([Q_path]) FROM [dbo].[" + fid[0].ToString() + fid[1].ToString() + fid[2].ToString() + "_hw_Q_data] where [Q_unit]=@un and [department]=@ty", sqlconn);
            cmd.Parameters.AddWithValue("@un", lu);
            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                aq = double.Parse(dr.GetValue(0).ToString());
            }
            Close_sql();
            double incry = 1.01;
            while (incry < lu)
            {
                try
                {
                    Open_sql();
                    cmd = new SqlCommand("INSERT INTO [dbo].[lesson_progress] ([groupid],[unit],[persent],[type]) VALUES (@st,@un,@pr,@ty)", sqlconn);
                    cmd.Parameters.AddWithValue("@st", fid);
                    cmd.Parameters.AddWithValue("@un", incry);
                    cmd.Parameters.AddWithValue("@pr", "100");
                    cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                    cmd.ExecuteNonQuery();
                    Close_sql();
                }
                catch
                {
                    Open_sql();
                    cmd = new SqlCommand("UPDATE [dbo].[lesson_progress] SET [persent] =@pr WHERE [groupid]=@st and [type]=@ty and [unit]=@un", sqlconn);
                    cmd.Parameters.AddWithValue("@st", fid);
                    cmd.Parameters.AddWithValue("@un", incry);
                    cmd.Parameters.AddWithValue("@pr", "100");
                    cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                    cmd.ExecuteNonQuery();
                    Close_sql();
                }
                incry += 0.01;
            }
            try
            {
                Open_sql();
                cmd = new SqlCommand("INSERT INTO [dbo].[lesson_progress] ([groupid],[unit],[persent],[type]) VALUES (@st,@un,@pr,@ty)", sqlconn);
                cmd.Parameters.AddWithValue("@st", fid);
                cmd.Parameters.AddWithValue("@un", lu);
                cmd.Parameters.AddWithValue("@pr", (int)(li * 100 / aq));
                cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                cmd.ExecuteNonQuery();
                Close_sql();
            }
            catch
            {
                Open_sql();
                cmd = new SqlCommand("UPDATE [dbo].[lesson_progress] SET [persent] =@pr WHERE [groupid]=@st and [type]=@ty and [unit]=@un", sqlconn);
                cmd.Parameters.AddWithValue("@st", fid);
                cmd.Parameters.AddWithValue("@un", lu);
                cmd.Parameters.AddWithValue("@pr", (int)(li * 100 / aq));
                cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                cmd.ExecuteNonQuery();
                Close_sql();
            }
            ////////////////////////
            Button6.Enabled = true;
            Button4.Enabled = true;
            Upclassrun.Visible = false;
            //UpdatePanel3.Update();
            //////////////////increment ///////////////
            ListBox hww = new ListBox(); ListBox mnn = new ListBox(); string hwa = "", mna = ""; string mont = DateTime.Now.Month.ToString();
            Open_sql();
            cmd = new SqlCommand("select top 2 [hwnum] , [month] from [hw_data] where [month]='" + mont + "' and [groupid]= '" + drlist.SelectedItem.Text + "'and [type]='" + lblsttype.Text + "' order by    [month] desc , [hwnum] desc", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {

                hww.Items.Add(dr.GetValue(0).ToString());
                mnn.Items.Add(dr.GetValue(1).ToString());
            }
            Close_sql();
            for (int i = 0; i < hww.Items.Count; i++)
            {
                if (i == 1)
                {
                  hwa = hww.Items[i].Text;
                }
            }
            for (int i = 0; i < mnn.Items.Count; i++)
            {
                if (i == 1)
                {
                  mna = mnn.Items[i].Text;
                }
            }
            if (hww.Items.Count == 1)
            {
                Open_sql();
                cmd = new SqlCommand("update [st_increment] set [inc_cheak]='" + lblclassnumber.Text + "'  where  [groupid]= '" + drlist.SelectedItem.Text + "' and [classtype]='" + lblsttype.Text + "'", sqlconn);
                cmd.ExecuteNonQuery();
                Close_sql();
            }
            else if (hww.Items.Count != 1)
            {
                Open_sql();
                cmd = new SqlCommand("update [st_increment] set [inc_cheak]='" + lblclassnumber.Text + "' , [oldhwnum]='" + hwa + "' ,[oldhwmonth]='" + mna + "' where  [groupid]= '" + drlist.SelectedItem.Text + "' and [classtype]='" + lblsttype.Text + "'", sqlconn);
                cmd.ExecuteNonQuery();
                Close_sql();
            }
        }
        protected void Button3_Click(object sender, EventArgs e)
        {
            //////////////////// get examples
            string fid = drlist.SelectedItem.ToString();
            string[] sfid = Split(fid);
            lexamples.Items.Clear();
            Open_sql();
            cmd = new SqlCommand("SELECT top " + int.Parse(((TextBox)GridView1.Rows[0].FindControl("txtres")).Text) + " [Q_path] FROM [dbo].[" + sfid[0] + sfid[1] + sfid[2] + "_examples_Q_data] where [department]=@ty and [Q_unit]=@qu and [indx]>@mx  order by [indx]", sqlconn);
            cmd.Parameters.AddWithValue("@ty", lbldep.Text);
            cmd.Parameters.AddWithValue("@qu", lvunit.Items[0].ToString());
            cmd.Parameters.AddWithValue("@mx", preexindx.Text);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lexamples.Items.Add(dr.GetValue(0).ToString());
            }
            Close_sql();
            for (int i = 1; i < lvunit.Items.Count; i++)
            {
                Open_sql();
                cmd = new SqlCommand("SELECT top " + int.Parse(((TextBox)GridView1.Rows[i].FindControl("txtres")).Text) + " [Q_path] FROM [dbo].[" + sfid[0] + sfid[1] + sfid[2] + "_examples_Q_data] where [department]=@ty and [Q_unit]=@qu  order by [indx]", sqlconn);
                cmd.Parameters.AddWithValue("@ty", lbldep.Text);
                cmd.Parameters.AddWithValue("@qu", lvunit.Items[i].ToString());
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lexamples.Items.Add(dr.GetValue(0).ToString());
                }
                Close_sql();
            }
            for (int i = 0; i < 100; i++)
            {
                try
                {
                    (form1.FindControl("imgex" + (i + 1)) as System.Web.UI.WebControls.Image).ImageUrl = lexamples.Items[i].ToString();
                    form1.FindControl("ex" + (i + 1)).Visible = true;
                }
                catch
                {
                    form1.FindControl("ex" + (i + 1)).Visible = false;
                }
            }
            //////////////////// get sammary
            lsammary.Items.Clear();
            for (int i = 0; i < lvunit.Items.Count; i++)
            {
                if (int.Parse(((TextBox)GridView1.Rows[i].FindControl("txtres")).Text) > 0)
                {
                    Open_sql();
                    cmd = new SqlCommand("SELECT [Q_path] FROM [dbo].[" + sfid[0] + sfid[1] + sfid[2] + "_sammary_Q_data] where [department]=@ty and [Q_unit]=@qu order by [indx]", sqlconn);
                    cmd.Parameters.AddWithValue("@ty", lbldep.Text);
                    cmd.Parameters.AddWithValue("@qu", lvunit.Items[i].ToString());
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        lsammary.Items.Add(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                }
            }
            for (int i = 0; i < 100; i++)
            {
                try
                {
                    (form1.FindControl("imgsam" + (i + 1)) as System.Web.UI.WebControls.Image).ImageUrl = lsammary.Items[i].ToString();
                    form1.FindControl("imgsam" + (i + 1)).Visible = true;
                }
                catch
                {
                    form1.FindControl("imgsam" + (i + 1)).Visible = false;
                }
            }
        }
        protected void Button7_Click(object sender, EventArgs e)
        {
            Open_sql();
            cmd = new SqlCommand("UPDATE [dbo].[st_stages_increment] SET [stage] =@inc WHERE [groupid]=@st", sqlconn);
            cmd.Parameters.AddWithValue("@st", TextBox1.Text);
            cmd.Parameters.AddWithValue("@inc", DropDownList1.SelectedItem.Value.ToString());
            cmd.ExecuteNonQuery();
            Close_sql();
        }
        protected void Button8_Click(object sender, EventArgs e)
        {
            Open_sql();
            cmd = new SqlCommand("UPDATE [dbo].[st_stages_increment] SET [stage] =@inc WHERE [stid]=@st", sqlconn);
            cmd.Parameters.AddWithValue("@st", TextBox2.Text);
            cmd.Parameters.AddWithValue("@inc", DropDownList2.SelectedItem.Value.ToString());
            cmd.ExecuteNonQuery();
            Close_sql();
        }
        protected void Button10_Click(object sender, EventArgs e)
        {
            Open_sql();
            cmd = new SqlCommand("UPDATE [dbo].[st_increment] SET [inc_cheak] =@inc,[oldhwnum] =@ohw,[oldhwmonth] =@omn WHERE [groupid]=@id and [classtype]=@ty", sqlconn);
            cmd.Parameters.AddWithValue("@id", TextBox3.Text);
            cmd.Parameters.AddWithValue("@ty", DropDownList3.SelectedItem.Value.ToString());
            cmd.Parameters.AddWithValue("@inc", TextBox4.Text);
            cmd.Parameters.AddWithValue("@ohw", TextBox5.Text);
            cmd.Parameters.AddWithValue("@omn", TextBox6.Text);
            cmd.ExecuteNonQuery();
            Close_sql();
        }
        protected void Button9_Click(object sender, EventArgs e)
        {
            Open_sql();
            cmd = new SqlCommand("delete [st_HW_data] where [id]='"+TextBox7.Text+"' and [hwnum]='"+TextBox8.Text+"' and [month]='"+TextBox9.Text+"'", sqlconn);
            cmd.ExecuteNonQuery();
            Close_sql();
        }
        protected void drlist_SelectedIndexChanged(object sender, EventArgs e)
        {
    
        }
        protected void Button11_Click(object sender, EventArgs e)
        {
            if (TextBox8.Text=="")
            {
                    Label104.Text = "يجب إدخال رقم الواجب";
            }
            if (TextBox9.Text=="")
            {
                    Label104.Text = "يجب إدخال  الشهر";
            }
            else
            {
                lhwpath.Items.Clear();
              /*  Open_sql();
                cmd = new SqlCommand("select [classtype] from [class_index_inc] where [groupid]='" + drlist.SelectedItem.Text + "' and [indx]='0'", sqlconn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lblsttype.Text = dr.GetValue(0).ToString();
                }*/

                for (int i = 1; i <= 100; i++)
                {
                    Open_sql();
                    cmd = new SqlCommand("SELECT [Q" + i + "] FROM [dbo].[hw_data] where [groupid]=@st  and [hwnum]=@nm and [month]=@mn ", sqlconn);
                    cmd.Parameters.AddWithValue("@st", drlist.SelectedItem.Text);
                    cmd.Parameters.AddWithValue("@nm", TextBox8.Text);
                    cmd.Parameters.AddWithValue("@mn", TextBox9.Text);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        if (dr.GetValue(0).ToString() != "N")
                        {
                            lhwpath.Items.Add(dr.GetValue(0).ToString());
                            form1.FindControl("btnQ" + i).Visible = true;
                        }
                    }
                    Close_sql();
                    lblcorv.Text = "c";
                }
            }
            }

        protected void DropDownList4_SelectedIndexChanged(object sender, EventArgs e)
        {
            string asd = (DropDownList4.SelectedItem.Text);
            if (asd == "Select question") { }
            else if (asd != "Select question")
            {
                int num = Convert.ToUInt16(asd);
                if (lblcorv.Text == "c")
                {
                    lblresultcorect.Text = "";
                    lblQnum.Text = num.ToString();
                    Image1.ImageUrl = lhwpath.Items[num - 1].ToString();
                    string[] sq = Split(lhwpath.Items[num - 1].ToString());
                    if (sq[sq.Length - 6] == "F")
                    {
                        for (int i = 0; i < int.Parse(sq[sq.Length - 7]); i++)
                        {
                            lblresultcorect.Text += sq[sq.Length - 8 - i] + " ,";
                        }
                        lblresultcorect.Text = lblresultcorect.Text.Remove(lblresultcorect.Text.Length - 1);
                    }
                    else
                        lblresultcorect.Text = sq[sq.Length - 6];
                }
                else
                {
                    Label2.Text = "";
                    Label1.Text = num.ToString();
                    Image2.ImageUrl = lhwpath.Items[num - 1].ToString();
                    string[] sq = Split(lhwpath.Items[num - 1].ToString());
                    if (sq[sq.Length - 6] == "F")
                    {
                        for (int i = 0; i < int.Parse(sq[sq.Length - 7]); i++)
                        {
                            Label2.Text += sq[sq.Length - 8 - i] + " ,";
                        }
                        Label2.Text = Label2.Text.Remove(Label2.Text.Length - 1);
                    }
                    else
                        Label2.Text = sq[sq.Length - 6];
                }
            }
        }
    }
}