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

namespace operation
{
    class Opp
    {
        private static string con = ConfigurationManager.ConnectionStrings["sqlcon"].ConnectionString;
        private static SqlConnection sqlconn = new SqlConnection(con);
        private static void Open_sql()
        {
            try
            {
                sqlconn.Open();
            }
            catch { }
        }
        private static void Close_sql()
        {
            try
            {
                sqlconn.Close();
            }
            catch { }
        }
        public char[] Split(string idcode)
        {
            char[] result = new char[idcode.Length];
            int i = 0;
            foreach (char c in idcode)
            {
                result[i] = c;
                i++;
            }
            return result;
        }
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
        private System.Drawing.Image resize(System.Drawing.Image image, int w, int h)
        {
            Bitmap btm = new Bitmap(w, h);
            Graphics gr = Graphics.FromImage(btm);
            gr.DrawImage(image, 0, 0, w, h);
            gr.Dispose();
            return btm;
        }
        public static void EXPathsave(string id, string typ, string res, int num)
        {
            SqlCommand cmd;
            cmd = new SqlCommand("UPDATE [dbo].[exam_result] set [corrctans]=@ca ,[Qnumber] =@nm where ID=@id and extype=@ty", sqlconn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@ty", typ);
            cmd.Parameters.AddWithValue("@ca", res);
            cmd.Parameters.AddWithValue("@nm", num);
            Open_sql();
            cmd.ExecuteNonQuery();
            Close_sql();
        }
        public void Fs(string id, int num, string ans, string typ)
        {
            SqlCommand cmd;
            cmd = new SqlCommand("UPDATE [dbo].[exam_result] set [Q" + num + "] = @qt where ID=@id and extype=@ty", sqlconn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@ty", typ);
            cmd.Parameters.AddWithValue("@qt", ans);
            Open_sql();
            cmd.ExecuteNonQuery();
            Close_sql();
        }
        public static int Ans(string correct_ans, string enter_ans)
        {
            int x;
            if (correct_ans == enter_ans)
                x = 1;
            else
                x = 0;
            return x;
        }
        public static string St_ans(int a, int QNum, string ans)
        {
            string x;
            if (a == 1)
                x = "Q" + QNum + " is correct  +1";
            else
                x = "Q" + QNum + " is Wrong       The correct Ans is " + ans;
            return x;
        }
        public int Check_ans(RadioButton a1, RadioButton a2, RadioButton a3, RadioButton a4, string corect_ans)
        {
            int sum;
            if (a1.Checked == true)
                sum = Ans(corect_ans, a1.Text);
            else if (a2.Checked == true)
                sum = Ans(corect_ans, a2.Text);
            else if (a3.Checked == true)
                sum = Ans(corect_ans, a3.Text);
            else if (a4.Checked == true)
                sum = Ans(corect_ans, a4.Text);
            else
                sum = 0;
            return sum;
        }
        public string Wrong(RadioButton a1, RadioButton a2, RadioButton a3, RadioButton a4, string corect_ans, int QN)
        {
            string result;
            if (a1.Checked == true)
                result = St_ans(Ans(corect_ans, a1.Text), QN, corect_ans) + "        your answer is : " + a1.Text + "\n";
            else if (a2.Checked == true)
                result = St_ans(Ans(corect_ans, a2.Text), QN, corect_ans) + "        your answer is : " + a2.Text + "\n";
            else if (a3.Checked == true)
                result = St_ans(Ans(corect_ans, a3.Text), QN, corect_ans) + "        your answer is : " + a3.Text + "\n";
            else if (a4.Checked == true)
                result = St_ans(Ans(corect_ans, a4.Text), QN, corect_ans) + "        your answer is : " + a4.Text + "\n";
            else
                result = St_ans(0, QN, corect_ans) + "        NO Answer" + "\n";
            return result;
        }
        public static void EXNUM()
        {
            /*string purepath = "", typ = "", apppath = "", enn;
            int pureexamvalue = 0, appexamvalue = 0, en;
           Open_sql();
            cmd = new SqlCommand("SELECT[STPathPure],[STPathApp],[STLanguge] FROM [dbo].[ST_DATA_ID] where txtcheckid.Text=@st", sqlconn);
            cmd.Parameters.AddWithValue("@st", txtcheckid.Text);
            SqlDataReader dr3 = cmd.ExecuteReader();
            while (dr3.Read())
            {
                purepath = dr3.GetValue(0).ToString();
                apppath = dr3.GetValue(1).ToString();
            }
           Close_sql();
            if (rbtnpure.Checked == true)
            {
                pureexamvalue = int.Parse(File.ReadAllText(@purepath));
                typ = "pure";
            }
            if (rbtnapp.Checked == true)
            {
                appexamvalue = int.Parse(File.ReadAllText(@apppath));
                typ = "app";
            }
            if (pureexamvalue == 0)
                en = appexamvalue;
            else
                en = pureexamvalue;
            enn = typ + en;
            return enn;*/
        }
        public void createpdf(string intid, string type, int qnum, ListBox listQ, string month, string day, string headpath, string disk)
        {
            Document pdfd;
            pdfd = new Document(PageSize.A4, 5f, 5f, 10f, 10f);
            iTextSharp.text.Font font = FontFactory.GetFont(iTextSharp.text.Font.FontFamily.TIMES_ROMAN.ToString(), 16, iTextSharp.text.Font.NORMAL);
            iTextSharp.text.Image imaget = null;
            Paragraph pr1 = new Paragraph();
            System.Drawing.Image images;
            try
            {
                PdfWriter pwrt = PdfWriter.GetInstance(pdfd, new FileStream(disk[1] + @":\4o8l\exam pdf\classes\" + intid + "_" + type + "_" + month + "_" + day + ".pdf", FileMode.Create));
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
                ///////////////////////////////
                for (int i = 0; i < qnum; i++)
                {
                    images = System.Drawing.Image.FromFile(disk[0] + @":\horizon web publish\" + listQ.Items[i].ToString());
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
        public string ban(string id)
        {
            SqlCommand cmd;
            string Regaster = "null";
            Open_sql();
            cmd = new SqlCommand("SELECT [reguster] FROM [dbo].[ST_IDs] WHERE ID=@st", sqlconn);
            cmd.Parameters.AddWithValue("@st", id);
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Regaster = dr.GetValue(0).ToString();
            }
            Close_sql();
            return Regaster;
        }
        public string new_time(string id,string type)
        {
            SqlCommand cmd;
            string Regaster = "null";
            Open_sql();
            cmd = new SqlCommand("SELECT [timeinout] FROM [dbo].[exam_result] where [ID]=@st and [extype]=@ty", sqlconn);
            cmd.Parameters.AddWithValue("@st", id);
            cmd.Parameters.AddWithValue("@ty", type);
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Regaster = dr.GetValue(0).ToString();
            }
            Close_sql();
            return Regaster;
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
    }
}