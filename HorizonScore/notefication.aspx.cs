using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
using iTextSharp;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Drawing;

namespace HorizonScore
{
    public partial class notefication : System.Web.UI.Page
    {
        private static string con = ConfigurationManager.ConnectionStrings["sqlcon"].ConnectionString;
        private static SqlConnection sqlconn = new SqlConnection(con);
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
        public void createpdf_new_exam(string intid, string type, int qnum, ListBox listQ, int examnumber)
        {
            Document pdfd;
            pdfd = new Document(PageSize.A4, 5f, 5f, 10f, 10f);
            iTextSharp.text.Font font = FontFactory.GetFont(iTextSharp.text.Font.FontFamily.TIMES_ROMAN.ToString(), 16, iTextSharp.text.Font.NORMAL);
            iTextSharp.text.Image imaget = null;
            Paragraph pr1 = new Paragraph();
            System.Drawing.Image images;
            try
            {
                PdfWriter pwrt = PdfWriter.GetInstance(pdfd, new FileStream(Server.MapPath("~\\3h"+ DropDownList1.Text+ " exam pdf\\") + intid + "_" + type + "_" + examnumber + ".pdf", FileMode.Create));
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
        protected void Button1_Click(object sender, EventArgs e)
        {
            DataTable table = new DataTable();
            table.Columns.Add("num");
            table.Columns.Add("txt1");
            table.Columns.Add("txt2");
            table.Columns.Add("txt3");
            int xx = 1;
            int sum = 0;
            for (int i = 0; i < GridView1.Rows.Count; i++)
            {
                DataRow row = table.NewRow();
                row["num"] = xx;
                row["txt1"] = GridView1.Rows[i].Cells[1].Text;
                row["txt2"] = GridView1.Rows[i].Cells[2].Text;
                row["txt3"] = GridView1.Rows[i].Cells[3].Text;
                table.Rows.Add(row);
                xx++;
                sum += int.Parse(GridView1.Rows[i].Cells[3].Text);
            }
            DataRow row2 = table.NewRow();
            row2["num"] = xx;
            row2["txt1"] = DropDownList3.Text;
            row2["txt2"] = TextBox2.Text;
            row2["txt3"] = TextBox3.Text;
            sum += int.Parse(TextBox3.Text);
            table.Rows.Add(row2);
            GridView1.DataSource = table;
            GridView1.DataBind();
            TextBox1.Text = (int.Parse(TextBox8.Text) - sum).ToString();
            TextBox2.Text = "";
            TextBox3.Text = "";
            if (int.Parse(TextBox1.Text) == 0)
                Button2.Enabled = true;
            else
                Button2.Enabled = false;
        }
        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "del")
            {
                int indx = int.Parse(e.CommandArgument.ToString()) - 1;
                DataTable table = new DataTable();
                table.Columns.Add("num");
                table.Columns.Add("txt1");
                table.Columns.Add("txt2");
                table.Columns.Add("txt3");
                int xx = 1;
                int sum = 0;
                for (int i = 0; i < GridView1.Rows.Count; i++)
                {
                    if (i != indx)
                    {
                        DataRow row = table.NewRow();
                        row["num"] = xx;
                        row["txt1"] = GridView1.Rows[i].Cells[1].Text;
                        row["txt2"] = GridView1.Rows[i].Cells[2].Text;
                        row["txt3"] = GridView1.Rows[i].Cells[3].Text;
                        table.Rows.Add(row);
                        xx++;
                        sum += int.Parse(GridView1.Rows[i].Cells[3].Text);
                    }
                }
                TextBox1.Text = (int.Parse(TextBox8.Text) - sum).ToString();
                GridView1.DataSource = table;
                GridView1.DataBind();
            }
        }
        protected void Button2_Click(object sender, EventArgs e)
        {
            ListBox lbxQ = new ListBox();
            if (DropDownList4.Text == "3h")
            {
                for (int i = 0; i < GridView1.Rows.Count; i++)
                {
                    Open_sql();
                    cmd = new SqlCommand("SELECT TOP " + GridView1.Rows[i].Cells[3].Text + " [Q_path] FROM [dbo].[3h" + DropDownList1.Text + "_examination_Q_data] where department=@dp and Q_diffeculte <=3 and [Q_unit]=@qu and Q_path not like '%F%'  order by NEWID()", sqlconn);
                    cmd.Parameters.AddWithValue("@dp", GridView1.Rows[i].Cells[1].Text);
                    cmd.Parameters.AddWithValue("@qu", GridView1.Rows[i].Cells[2].Text);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        lbxQ.Items.Add(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                }
                string[] incty = File.ReadAllText(Server.MapPath(@"~\datay\Exam increment.txt")).Split('_');
                int examnum = 0;
                if (DropDownList2.Text == "AL")
                {
                    examnum = int.Parse(incty[0]);
                    incty[0] = (int.Parse(incty[0]) + 1).ToString();
                }
                else if (DropDownList2.Text == "CL")
                {
                    examnum = int.Parse(incty[1]);
                    incty[1] = (int.Parse(incty[1]) + 1).ToString();
                }
                else if (DropDownList2.Text == "ST")
                {
                    examnum = int.Parse(incty[2]);
                    incty[2] = (int.Parse(incty[2]) + 1).ToString();
                }
                else if (DropDownList2.Text == "DI")
                {
                    examnum = int.Parse(incty[3]);
                    incty[3] = (int.Parse(incty[3]) + 1).ToString();
                }
                createpdf_new_exam("3h" + DropDownList1.Text, DropDownList2.Text, int.Parse(TextBox8.Text), lbxQ, examnum);
                string txtfile = incty[0] + "_" + incty[1] + "_" + incty[2] + "_" + incty[3];
                using (StreamWriter sw = new StreamWriter(Server.MapPath(@"~\datay\Exam increment.txt"))) { sw.Write(txtfile); }
                string ans = "";
                for (int i = 0; i < lbxQ.Items.Count; i++)
                {
                    ans += lbxQ.Items[i].ToString()[lbxQ.Items[i].ToString().Length - 6];
                }
                using (StreamWriter sw = new StreamWriter(Server.MapPath("~\\3h" + DropDownList1.Text + " exam pdf\\ans\\") + "3h" + DropDownList1.Text + "_" + DropDownList2.Text + "_" + examnum + "_ans.txt")) { sw.Write(ans); }
                GridView1.DataSource = null;
                GridView1.DataBind();
                Button2.Enabled = false;
            }
            else
            {
                for (int i = 0; i < GridView1.Rows.Count; i++)
                {
                    Open_sql();
                    cmd = new SqlCommand("SELECT TOP " + GridView1.Rows[i].Cells[3].Text + " [Q_path] FROM [dbo].[" + DropDownList4.Text + DropDownList1.Text + "_examination_Q_data] where department=@dp and Q_diffeculte <=3 and [Q_unit]=@qu and Q_path not like '%F%'  order by NEWID()", sqlconn);
                    cmd.Parameters.AddWithValue("@dp", GridView1.Rows[i].Cells[1].Text);
                    cmd.Parameters.AddWithValue("@qu", GridView1.Rows[i].Cells[2].Text);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        lbxQ.Items.Add(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                }
                for (int i = 0; i < lbxQ.Items.Count; i++)
                {
                    Open_sql();
                    cmd = new SqlCommand("INSERT INTO [dbo].[Randomexam] ([groupid],[Q_path]) VALUES(@id,@qp)", sqlconn);
                    cmd.Parameters.AddWithValue("@id", DropDownList4.Text + DropDownList1.Text);
                    cmd.Parameters.AddWithValue("@qp", lbxQ.Items[i].ToString());
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        lbxQ.Items.Add(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                }
                GridView1.DataSource = null;
                GridView1.DataBind();
                Button2.Enabled = false;
            }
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
        protected void Button3_Click(object sender, EventArgs e)
        {
            int sum = 0;
            for (int i = 0; i < TextBox6.Text.Length; i++)
            {
                if (TextBox6.Text[i].ToString().ToUpper() == TextBox5.Text[i].ToString().ToUpper())
                {
                    sum++;
                }
            }
            DataTable table = new DataTable();
            table.Columns.Add("num");
            table.Columns.Add("ID");
            table.Columns.Add("res");
            int xx = 1;
            for (int i = 0; i < GridView2.Rows.Count; i++)
            {
                DataRow row = table.NewRow();
                row["num"] = xx;
                row["ID"] = GridView2.Rows[i].Cells[1].Text;
                row["res"] = GridView2.Rows[i].Cells[2].Text;
                table.Rows.Add(row);
                xx++;
            }
            DataRow row2 = table.NewRow();
            row2["num"] = xx;
            row2["ID"] = TextBox4.Text;
            row2["res"] = sum;
            table.Rows.Add(row2);
            GridView2.DataSource = table;
            GridView2.DataBind();
        }
        protected void GridView2_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "del")
            {
                int indx = int.Parse(e.CommandArgument.ToString()) - 1;
                DataTable table = new DataTable();
                table.Columns.Add("num");
                table.Columns.Add("ID");
                table.Columns.Add("res");
                int xx = 1;
                for (int i = 0; i < GridView2.Rows.Count; i++)
                {
                    if (i != indx)
                    {
                        DataRow row = table.NewRow();
                        row["num"] = xx;
                        row["ID"] = GridView2.Rows[i].Cells[1].Text;
                        row["res"] = GridView2.Rows[i].Cells[2].Text;
                        table.Rows.Add(row);
                        xx++;
                    }
                }
                GridView2.DataSource = table;
                GridView2.DataBind();
            }
        }
    }
}