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

namespace HorizonScore
{
    public partial class ST_W_Home : System.Web.UI.Page
    {
        private static string con = ConfigurationManager.ConnectionStrings["sqlcon"].ConnectionString;
        private static SqlConnection sqlconn = new SqlConnection(con);
        private static SqlCommand cmd;
        private static SqlDataReader dr;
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
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                try
                {
                    lblidnew.Text = Session["prest"].ToString();
                    tr1.Visible = false;
                    tr6.Visible = true;
                }
                catch
                {
                    tr1.Visible = true;
                    tr6.Visible = false;
                }
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (TextBox2.Text == TextBox4.Text)
                {
                    Label1.Text = "";
                    string id = "", grade = "", Class = "", type = "", lvl = "";
                    if (TextBox1.Text.Length > 0 && TextBox2.Text.Length > 0 && TextBox3.Text.Length == 11 && TextBox4.Text.Length > 0 && TextBox5.Text.Length == 11)
                    {
                        grade = DropDownList1.SelectedItem.Value;
                        Class = DropDownList3.SelectedItem.Value;
                        type = DropDownList2.SelectedItem.Value;
                        if (DropDownList1.SelectedItem.Value == "1h")
                            lvl = "2nd";
                        else if (DropDownList1.SelectedItem.Value == "2h")
                            lvl = "1st";
                        else
                            lvl = "Ready";
                        int vl;
                        string num;
                        if (Class == "A")
                            vl = 1;
                        else if (Class == "B")
                            vl = 21;
                        else
                            vl = 61;
                        h:
                        string cheak = "", cheakp1 = "", cheakp2 = "";
                        if (vl < 10)
                            num = "0" + vl;
                        else
                            num = vl.ToString();
                        id = grade + type + num;
                        vl++;
                        string typee ="";
                        if (type == "e") { typee = "لغات"; }
                        if (type == "a") { typee = "عربي"; }
                        Open_sql();
                        cmd = new SqlCommand("SELECT [ID] FROM [dbo].[pre_st_register] WHERE ID=@st", sqlconn);
                        cmd.Parameters.AddWithValue("@st", id);
                        dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            cheak = dr.GetValue(0).ToString();
                        }
                        Close_sql();
                        if (cheak != "")
                        {
                            goto h;
                        }
                        else if ((Class == "A" && vl > 20) || (Class == "B" && vl > 60) || (Class == "C" && vl > 100))
                        {
                            Label1.Text = "لقد اكتملت المجموعه";
                        }
                        else
                        {
                            Open_sql();
                            cmd = new SqlCommand("SELECT [ID],[ST_Phone],[parent_Phone] FROM [dbo].[ST_Data] WHERE ID=@st", sqlconn);
                            cmd.Parameters.AddWithValue("@st", id);
                            dr = cmd.ExecuteReader();
                            while (dr.Read())
                            {
                                cheak = dr.GetValue(0).ToString();
                                cheakp1 = dr.GetValue(1).ToString();
                                cheakp2 = dr.GetValue(2).ToString();
                            }
                            Close_sql();
                            if (cheakp1 == TextBox5.Text && cheakp2 == TextBox5.Text)
                            {
                                Label1.Text = "الطالب موجود";
                            }
                            else
                            {
                                if (cheak != "")
                                {
                                    goto h;
                                }
                                else if ((Class == "A" && vl > 20) || (Class == "B" && vl > 60) || (Class == "C" && vl > 100))
                                {
                                    Label1.Text = "لقد اكتملت المجموعه";
                                }
                                else
                                {
                                    lblidnew.Text = id;
                                    Open_sql();
                                    cmd = new SqlCommand("INSERT INTO [dbo].[pre_st_register]([ID],[Name],[Grade],[Leval],[Class],[ST_Phone],[Type],[parent_Phone],[pass])VALUES(@id,@nm,N'ثانوي',@lv,@cl,@sp,@ty,@pp,@ps)", sqlconn);
                                    cmd.Parameters.AddWithValue("@id", id);
                                    cmd.Parameters.AddWithValue("@nm", TextBox1.Text);
                                    cmd.Parameters.AddWithValue("@lv", lvl);
                                    cmd.Parameters.AddWithValue("@ty", typee);
                                    cmd.Parameters.AddWithValue("@cl", Class);
                                    cmd.Parameters.AddWithValue("@sp", TextBox5.Text);
                                    cmd.Parameters.AddWithValue("@pp", TextBox3.Text);
                                    cmd.Parameters.AddWithValue("@ps", TextBox2.Text);
                                    cmd.ExecuteNonQuery();
                                    Close_sql();
                                    tr5.Visible = false;
                                    tr6.Visible = true;
                                    Session["prest"] = id;
                                }
                            }
                        }
                    }
                    else
                    {
                        Label1.Text = "تأكد من جميع القيم المدخله";
                    }
                }
                else
                    Label1.Text = "كلمة السر غير متطابقه";
        }
            catch
            {
                Label1.Text = "تأكد من جميع القيم المدخله";
            }
}

        protected void Button2_Click(object sender, EventArgs e)
        {
            tr1.Visible = false;
            tr2.Visible = true;
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            tr2.Visible = false;
            tr3.Visible = true;
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            tr3.Visible = false;
            tr4.Visible = true;
        }

        protected void Button5_Click(object sender, EventArgs e)
        {
            tr4.Visible = false;
            tr5.Visible = true;
        }
        #region checks
        protected void CheckBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox1.Checked == true && CheckBox2.Checked == true && CheckBox3.Checked == true && CheckBox4.Checked == true && CheckBox5.Checked == true)
            { Button2.Visible = true; UpdatePanel1.Update(); }
            else
                Button2.Visible = false;
        }

        protected void CheckBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox1.Checked == true && CheckBox2.Checked == true && CheckBox3.Checked == true && CheckBox4.Checked == true && CheckBox5.Checked == true)
                { Button2.Visible = true; UpdatePanel1.Update(); }
            else
                Button2.Visible = false;
        }

        protected void CheckBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox1.Checked == true && CheckBox2.Checked == true && CheckBox3.Checked == true && CheckBox4.Checked == true && CheckBox5.Checked == true)
                { Button2.Visible = true; UpdatePanel1.Update(); }
            else
                Button2.Visible = false;
        }

        protected void CheckBox4_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox1.Checked == true && CheckBox2.Checked == true && CheckBox3.Checked == true && CheckBox4.Checked == true && CheckBox5.Checked == true)
                { Button2.Visible = true; UpdatePanel1.Update(); }
            else
                Button2.Visible = false;
        }

        protected void CheckBox5_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox1.Checked == true && CheckBox2.Checked == true && CheckBox3.Checked == true && CheckBox4.Checked == true && CheckBox5.Checked == true)
                { Button2.Visible = true; UpdatePanel1.Update(); }
            else
                Button2.Visible = false;
        }

        protected void CheckBox6_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox6.Checked == true && CheckBox7.Checked == true && CheckBox8.Checked == true && CheckBox9.Checked == true && CheckBox10.Checked == true && CheckBox11.Checked == true && CheckBox12.Checked == true)
                { Button3.Visible = true; UpdatePanel1.Update(); }
            else
                Button3.Visible = false;
        }

        protected void CheckBox7_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox6.Checked == true && CheckBox7.Checked == true && CheckBox8.Checked == true && CheckBox9.Checked == true && CheckBox10.Checked == true && CheckBox11.Checked == true && CheckBox12.Checked == true)
                { Button3.Visible = true; UpdatePanel1.Update(); }
            else
                Button3.Visible = false;
        }

        protected void CheckBox8_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox6.Checked == true && CheckBox7.Checked == true && CheckBox8.Checked == true && CheckBox9.Checked == true && CheckBox10.Checked == true && CheckBox11.Checked == true && CheckBox12.Checked == true)
                { Button3.Visible = true; UpdatePanel1.Update(); }
            else
                Button3.Visible = false;
        }

        protected void CheckBox9_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox6.Checked == true && CheckBox7.Checked == true && CheckBox8.Checked == true && CheckBox9.Checked == true && CheckBox10.Checked == true && CheckBox11.Checked == true && CheckBox12.Checked == true)
                { Button3.Visible = true; UpdatePanel1.Update(); }
            else
                Button3.Visible = false;
        }

        protected void CheckBox10_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox6.Checked == true && CheckBox7.Checked == true && CheckBox8.Checked == true && CheckBox9.Checked == true && CheckBox10.Checked == true && CheckBox11.Checked == true && CheckBox12.Checked == true)
                { Button3.Visible = true; UpdatePanel1.Update(); }
            else
                Button3.Visible = false;
        }

        protected void CheckBox11_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox6.Checked == true && CheckBox7.Checked == true && CheckBox8.Checked == true && CheckBox9.Checked == true && CheckBox10.Checked == true && CheckBox11.Checked == true && CheckBox12.Checked == true)
                { Button3.Visible = true; UpdatePanel1.Update(); }
            else
                Button3.Visible = false;
        }

        protected void CheckBox12_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox6.Checked == true && CheckBox7.Checked == true && CheckBox8.Checked == true && CheckBox9.Checked == true && CheckBox10.Checked == true && CheckBox11.Checked == true && CheckBox12.Checked == true)
                { Button3.Visible = true; UpdatePanel1.Update(); }
            else
                Button3.Visible = false;
        }

        protected void CheckBox13_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox13.Checked == true && CheckBox14.Checked == true && CheckBox15.Checked == true && CheckBox16.Checked == true && CheckBox17.Checked == true )
                { Button4.Visible = true; UpdatePanel1.Update(); }
            else
                Button4.Visible = false;
        }

        protected void CheckBox14_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox13.Checked == true && CheckBox14.Checked == true && CheckBox15.Checked == true && CheckBox16.Checked == true && CheckBox17.Checked == true)
                { Button4.Visible = true; UpdatePanel1.Update(); }
            else
                Button4.Visible = false;
        }

        protected void CheckBox15_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox13.Checked == true && CheckBox14.Checked == true && CheckBox15.Checked == true && CheckBox16.Checked == true && CheckBox17.Checked == true)
                { Button4.Visible = true; UpdatePanel1.Update(); }
            else
                Button4.Visible = false;
        }

        protected void CheckBox16_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox13.Checked == true && CheckBox14.Checked == true && CheckBox15.Checked == true && CheckBox16.Checked == true && CheckBox17.Checked == true)
                { Button4.Visible = true; UpdatePanel1.Update(); }
            else
                Button4.Visible = false;
        }

        protected void CheckBox17_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox13.Checked == true && CheckBox14.Checked == true && CheckBox15.Checked == true && CheckBox16.Checked == true && CheckBox17.Checked == true)
                { Button4.Visible = true; UpdatePanel1.Update(); }
            else
                Button4.Visible = false;
        }

        protected void CheckBox19_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox19.Checked == true && CheckBox20.Checked == true && CheckBox21.Checked == true && CheckBox22.Checked == true)
                { Button5.Visible = true; UpdatePanel1.Update(); }
            else
                Button5.Visible = false;
        }

        protected void CheckBox20_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox19.Checked == true && CheckBox20.Checked == true && CheckBox21.Checked == true && CheckBox22.Checked == true)
                { Button5.Visible = true; UpdatePanel1.Update(); }
            else
                Button5.Visible = false;
        }

        protected void CheckBox21_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox19.Checked == true && CheckBox20.Checked == true && CheckBox21.Checked == true && CheckBox22.Checked == true)
                { Button5.Visible = true; UpdatePanel1.Update(); }
            else
                Button5.Visible = false;
        }

        protected void CheckBox22_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox19.Checked == true && CheckBox20.Checked == true && CheckBox21.Checked == true && CheckBox22.Checked == true)
                { Button5.Visible = true; UpdatePanel1.Update(); }
            else
                Button5.Visible = false;
        }
        #endregion

        protected void btndown_Click(object sender, EventArgs e)
        {
            if (!File.Exists(Server.MapPath("~\\datay\\")+ "Horizon.apk"))
            {
                
            }
            else
            {
                Response.Clear();
                Response.ContentType = "application/octect-stream";
                Response.AppendHeader("content-disposition", "attachment;filename=Horizon.apk");
                Response.TransmitFile(Server.MapPath("~\\datay\\") + "Horizon.apk");
                Response.End();
            }
        }

        protected void btndown2_Click(object sender, EventArgs e)
        {
            if (!File.Exists(Server.MapPath("~\\datay\\") + "Horizon_8.0.apk"))
            {

            }
            else
            {
                Response.Clear();
                Response.ContentType = "application/octect-stream";
                Response.AppendHeader("content-disposition", "attachment;filename=Horizon_8.0.apk");
                Response.TransmitFile(Server.MapPath("~\\datay\\") + "Horizon_8.0.apk");
                Response.End();
            }
        }
    }
}