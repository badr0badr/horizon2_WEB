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
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Globalization;

namespace HorizonScore
{
    public partial class Recovery_guide : System.Web.UI.Page
    {

        #region Main fn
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
        public string dateyear()
        {
            cmd = new SqlCommand("select DATEPART(YY,GETDATE())", sqlconn);
            Open_sql();
            string x = cmd.ExecuteScalar().ToString();
            Close_sql();
            return x;
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                try
                {
                 // Session["idval"] = "GD1";
                    lblid.Text = Session["idval"].ToString();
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
                    string [] vbn= Split(lblid.Text);
                    string zx= vbn[0]+vbn[1];
                    drlist.Items.Clear();
                    drlist.Items.Add("Select group");
                    Open_sql();
                    if (zx!="GD")
                    cmd = new SqlCommand("SELECT distinct([GroupName]) FROM [dbo].[Groups_table_dates] where [GroupName] like '%h%'", sqlconn);
                    else
                        cmd = new SqlCommand("SELECT distinct([GroupName]) FROM [dbo].[Groups_table_dates] where [GroupName] like '%h%' and [Guidid]=@st", sqlconn);
                    cmd.Parameters.AddWithValue("@st", lblid.Text);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        drlist.Items.Add(dr.GetValue(0).ToString());
                    }
                    Close_sql();
                }
                catch
                {
                    Response.Redirect("Log_in.aspx");
                }
            }
        }

        #endregion

        #region Edite scope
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
            //if (DateTime.Compare(DateTime.Now, DateTime.Parse(groupenter)) < 0 || DateTime.Compare(DateTime.Now, DateTime.Parse(groupout)) > 0)
            //{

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
            lblsttype.Text = drlisttype.Text;
            /////////////check new hw or not 
            if (!Directory.Exists(@"D:\horizon web publish\PDF\HW\recovery\" + sfid[0] + sfid[1] + "\\" + fid))
                Directory.CreateDirectory(@"D:\horizon web publish\PDF\HW\recovery\" + sfid[0] + sfid[1] + "\\" + fid);
            if (!Directory.Exists(@"D:\horizon web publish\PDF\Sammary\recovery\" + sfid[0] + sfid[1] + "\\" + fid))
                Directory.CreateDirectory(@"D:\horizon web publish\PDF\Sammary\recovery\" + sfid[0] + sfid[1] + "\\" + fid);
            if (!Directory.Exists(@"D:\horizon web publish\PDF\Examples\recovery\" + sfid[0] + sfid[1] + "\\" + fid))
                Directory.CreateDirectory(@"D:\horizon web publish\PDF\Examples\recovery\" + sfid[0] + sfid[1] + "\\" + fid);
            string cheakgo = "Y";
            /*try
            {
                string cheak = File.ReadAllText(@"D:\horizon web publish\PDF\HW\recovery\" + sfid[0] + sfid[1] + "\\" + fid + "\\HW_" + fid + "_" + classnum + "_" + DateTime.Now.Month + ".pdf");
                cheakgo = "N";
            }
            catch
            {
                cheakgo = "Y";
            }*/
            //////////////////new hw
            if (cheakgo == "Y")
            {
                lhwQ.Items.Clear();
                lexmpleQ.Items.Clear();
                lsammryQ.Items.Clear();
                Button4.Visible = true;
                int hw_num = 0;
                ///////////////////get how many hw Questions
                Open_sql();
                cmd = new SqlCommand("SELECT [HQNhw],[lastunit],[lastindx] FROM [dbo].[revison_hw_last_index] where [groupid]=@st and [type]=@ty", sqlconn);
                cmd.Parameters.AddWithValue("@st", fid);
                cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    hw_num = int.Parse(dr.GetValue(0).ToString());
                    lastunit.Text = dr.GetValue(1).ToString();
                    lastindx.Text = dr.GetValue(2).ToString();
                }
                Close_sql();
                //lastunit   end last unit
                //preunit   start last unit
                //lastindx   end last Q 
                //preindx   start last Q
                string lastunt = "", lastidx = "";
                Open_sql();
                cmd = new SqlCommand("SELECT top " + hw_num + " [Q_path],[Q_unit],[units] FROM [dbo].[" + sfid[0] + sfid[1] + sfid[2] + "_examination_Q_data] where [Q_path] not like N'%F%' and [department]=@ty and [Q_unit]=@lu and [units]>=@li order by [Q_unit],[units]", sqlconn);
                //cmd = new SqlCommand("SELECT [Q_path],[Q_unit],[units] FROM [dbo].[" + sfid[0] + sfid[1] + sfid[2] + "_examination_Q_data] where [Q_path] like N'%F%' and [department]=@ty", sqlconn);
                cmd.Parameters.AddWithValue("@st", sfid[0] + sfid[1] + sfid[2]);
                cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                cmd.Parameters.AddWithValue("@lu", lastunit.Text);
                cmd.Parameters.AddWithValue("@li", lastindx.Text);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lhwQ.Items.Add(dr.GetValue(0).ToString());
                    lastunt = dr.GetValue(1).ToString();
                    lastidx = dr.GetValue(2).ToString();
                }
                Close_sql();
                ////////////rest
                if (hw_num > lhwQ.Items.Count)
                {
                    Open_sql();
                    cmd = new SqlCommand("SELECT top " + (hw_num - lhwQ.Items.Count) + " [Q_path],[Q_unit],[units] FROM [dbo].[" + sfid[0] + sfid[1] + sfid[2] + "_examination_Q_data] where [Q_path] not like N'%F%' and [department]=@ty and [Q_unit]>@lu order by [Q_unit],[units]", sqlconn);
                    cmd.Parameters.AddWithValue("@st", sfid[0] + sfid[1] + sfid[2]);
                    cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                    cmd.Parameters.AddWithValue("@lu", lastunit.Text);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        lhwQ.Items.Add(dr.GetValue(0).ToString());
                        lastunt = dr.GetValue(1).ToString();
                        lastidx = dr.GetValue(2).ToString();
                    }
                    Close_sql();
                }
                preunit.Text = lastunit.Text;
                preindx.Text = lastindx.Text;
                lastindx.Text = lastidx;
                lastunit.Text = lastunt;
                /////////////// get examples
                Open_sql();
                cmd = new SqlCommand("SELECT [Q_path] FROM [dbo].[" + sfid[0] + sfid[1] + sfid[2] + "_examination_Q_data] where [Q_path] like N'%F%' and [department]=@ty and [Q_unit]>=@pu and [Q_unit]<=@lu order by [Q_unit],[units]", sqlconn);
                cmd.Parameters.AddWithValue("@st", sfid[0] + sfid[1] + sfid[2]);
                cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                cmd.Parameters.AddWithValue("@pu", preunit.Text);
                cmd.Parameters.AddWithValue("@lu", lastunit.Text);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lexmpleQ.Items.Add(dr.GetValue(0).ToString());
                }
                Close_sql();
                for (int i = 0; i < 100; i++)
                {
                    try
                    {
                        (form1.FindControl("imgex" + (i + 1)) as System.Web.UI.WebControls.Image).ImageUrl = lexmpleQ.Items[i].ToString();
                        form1.FindControl("ex" + (i + 1)).Visible = true;
                    }
                    catch
                    {
                        form1.FindControl("ex" + (i + 1)).Visible = false;
                    }
                }
                /////////////////////////// get sammary
                Open_sql();
                cmd = new SqlCommand("SELECT [Q_path] FROM [dbo].[" + sfid[0] + sfid[1] + sfid[2] + "_sammary_Q_data] where [department]=@ty and [Q_unit]>=@pu and [Q_unit]<=@lu order by [Q_unit],[indx]", sqlconn);
                cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
                cmd.Parameters.AddWithValue("@pu", preunit.Text);
                cmd.Parameters.AddWithValue("@lu", lastunit.Text);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lsammryQ.Items.Add(dr.GetValue(0).ToString());
                }
                Close_sql();
                for (int i = 0; i < 100; i++)
                {
                    try
                    {
                        (form1.FindControl("imgsam" + (i + 1)) as System.Web.UI.WebControls.Image).ImageUrl = lsammryQ.Items[i].ToString();
                        form1.FindControl("imgsam" + (i + 1)).Visible = true;
                    }
                    catch
                    {
                        form1.FindControl("imgsam" + (i + 1)).Visible = false;
                    }
                }

                Button6.Enabled = false;
                //}
                /////////////////no new
                //else
                //{

                //}
                ///////////////////////////
                Panelpreview.Visible = true;
                Upclassrun.Visible = false;
            }
        }
        protected void Button4_Click(object sender, EventArgs e)
        {
            string fid = lblfid.Text;
            string[] sfid = Split(lblfid.Text);
            string answers = "", pathes = "";
            for (int i = 0; i < lhwQ.Items.Count; i++)
            {
                answers += Split(lhwQ.Items[i].ToString())[lhwQ.Items[i].ToString().Length - 6].ToUpper();
                pathes += lhwQ.Items[i].ToString() + "*";
            }
            Open_sql();
            cmd = new SqlCommand("INSERT INTO [dbo].[revison_hw_data] ([groupid],[hwnum],[month],[type],[units],[hwanswer],[QPath],[Qnumber]) VALUES(@st,@num,@mn,@ty,@qu,@hwa,@pth,@qnum)", sqlconn);
            cmd.Parameters.AddWithValue("@st", lblfid.Text);
            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
            cmd.Parameters.AddWithValue("@mn", DateTime.Now.Month);
            cmd.Parameters.AddWithValue("@num", lblclassnumber.Text);
            cmd.Parameters.AddWithValue("@qu", preunit.Text + "*" + lastunit.Text);
            cmd.Parameters.AddWithValue("@hwa", answers);
            cmd.Parameters.AddWithValue("@pth", pathes);
            cmd.Parameters.AddWithValue("@qnum", lhwQ.Items.Count);
            cmd.ExecuteNonQuery();
            Close_sql();
            Open_sql();
            cmd = new SqlCommand("UPDATE [dbo].[revison_hw_last_index] SET [lastunit] =@lu,[lastindx] = @li,[preindx] = @pi,[preunit] = @pu WHERE [groupid]=@st and  [type]=@ty", sqlconn);
            cmd.Parameters.AddWithValue("@st", lblfid.Text);
            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
            cmd.Parameters.AddWithValue("@lu", lastunit.Text);
            cmd.Parameters.AddWithValue("@li", lastindx.Text);
            cmd.Parameters.AddWithValue("@pu", preunit.Text);
            cmd.Parameters.AddWithValue("@pi", preindx.Text);
            cmd.ExecuteNonQuery();
            Close_sql();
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
            /////////////// hw pdf
            {
                Document pdfd;
                pdfd = new Document(PageSize.A4, 5f, 5f, 10f, 10f);
                iTextSharp.text.Font font = FontFactory.GetFont(iTextSharp.text.Font.FontFamily.TIMES_ROMAN.ToString(), 16, iTextSharp.text.Font.NORMAL);
                iTextSharp.text.Image imaget = null;
                Paragraph pr1 = new Paragraph();
                System.Drawing.Image images;
                try
                {
                    PdfWriter pwrt = PdfWriter.GetInstance(pdfd, new FileStream(@"D:\horizon web publish\PDF\HW\recovery\" + sfid[0] + sfid[1] + "\\" + fid + "\\HW_" + fid + "_" + lblclassnumber.Text + "_" + DateTime.Now.Month + ".pdf", FileMode.Create));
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
                    for (int i = 0; i < lhwQ.Items.Count; i++)
                    {
                        images = null;
                        try
                        {
                            images = System.Drawing.Image.FromFile(@"D:\horizon web publish\" + lhwQ.Items[i].ToString());
                        }
                        catch
                        {
                            hw_errors += lhwQ.Items[i].ToString() + "*";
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
                    if (File.Exists(@"D:\horizon web publish\PDF\HW\recovery\" + sfid[0] + sfid[1] + "\\" + fid + "\\HW_" + fid + "_" + lblclassnumber.Text + "_" + DateTime.Now.Month + ".pdf"))
                        File.Delete(@"D:\horizon web publish\PDF\HW\recovery\" + sfid[0] + sfid[1] + "\\" + fid + "\\HW_" + fid + "_" + lblclassnumber.Text + "_" + DateTime.Now.Month + ".pdf");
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
                    PdfWriter pwrt = PdfWriter.GetInstance(pdfd, new FileStream(@"D:\horizon web publish\PDF\Sammary\recovery\" + sfid[0] + sfid[1] + "\\" + fid + "\\sammary_" + fid + "_" + lblclassnumber.Text + "_" + DateTime.Now.Month + ".pdf", FileMode.Create));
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
                    for (int i = 0; i < lsammryQ.Items.Count; i++)
                    {
                        images = null;
                        try
                        {
                            images = System.Drawing.Image.FromFile(@"D:\horizon web publish\" + lsammryQ.Items[i].ToString());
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
                    if (File.Exists(@"D:\horizon web publish\PDF\Sammary\recovery\" + sfid[0] + sfid[1] + "\\" + fid + "\\summary_" + fid + "_" + lblclassnumber.Text + "_" + DateTime.Now.Month + ".pdf"))
                        File.Delete(@"D:\horizon web publish\PDF\Sammary\recovery\" + sfid[0] + sfid[1] + "\\" + fid + "\\summary_" + fid + "_" + lblclassnumber.Text + "_" + DateTime.Now.Month + ".pdf");
                }
            }

            ///////////////////// export example pdf
            {
                Document pdfd;
                pdfd = new Document(PageSize.A4, 5f, 5f, 10f, 10f);
                iTextSharp.text.Font font = FontFactory.GetFont(iTextSharp.text.Font.FontFamily.TIMES_ROMAN.ToString(), 16, iTextSharp.text.Font.NORMAL);
                iTextSharp.text.Image imaget = null;
                System.Drawing.Image images;
                try
                {
                    PdfWriter pwrt = PdfWriter.GetInstance(pdfd, new FileStream(@"D:\horizon web publish\PDF\Examples\recovery\" + sfid[0] + sfid[1] + "\\" + fid + "\\examples_" + fid + "_" + lblclassnumber.Text + "_" + DateTime.Now.Month + ".pdf", FileMode.Create));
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
                    for (int i = 0; i < lexmpleQ.Items.Count; i++)
                    {
                        images = null;
                        try
                        {
                            images = System.Drawing.Image.FromFile(@"D:\horizon web publish\" + lexmpleQ.Items[i].ToString());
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
                    if (File.Exists(@"D:\horizon web publish\PDF\Examples\recovery\" + sfid[0] + sfid[1] + "\\" + fid + "\\examples_" + fid + "_" + lblclassnumber.Text + "_" + DateTime.Now.Month + ".pdf"))
                        File.Delete(@"D:\horizon web publish\PDF\Examples\recovery\" + sfid[0] + sfid[1] + "\\" + fid + "\\examples_" + fid + "_" + lblclassnumber.Text + "_" + DateTime.Now.Month + ".pdf");
                }
                if (!Directory.Exists(@"D:\horizon web publish\PDF\Examples\txt\recovery\" + sfid[0] + sfid[1] + "\\" + fid))
                    Directory.CreateDirectory(@"D:\horizon web publish\PDF\Examples\txt\recovery\" + sfid[0] + sfid[1] + "\\" + fid);
                string txtfile = "";
                for (int i = 0; i < lexmpleQ.Items.Count; i++)
                {
                    txtfile += lexmpleQ.Items[i].ToString();
                    if (i != lexmpleQ.Items.Count - 1)
                        txtfile += "\n";
                }
                using (StreamWriter sw = new StreamWriter(@"D:\horizon web publish\PDF\Examples\txt\recovery\" + sfid[0] + sfid[1] + "\\" + fid + "\\examples_txt_" + fid + "_" + lblclassnumber.Text + "_" + DateTime.Now.Month + ".txt")) { sw.Write(txtfile); }
            }
            ///// increment////////////
            ListBox hw = new ListBox(); ListBox mn = new ListBox();
            Open_sql();
            cmd = new SqlCommand("select top 2 [hwnum] , [month] from [revison_hw_data] where [month]='" + DateTime.Now.Month + "' and [groupid]= '" + drlist.SelectedItem.Text + "'and [type]='" + lblsttype.Text + "' order by    [month] desc , [hwnum] desc", sqlconn);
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
            ////////save task//////////
              double nd = 0, nnd = 0, ld = 0, lld = 0;
            string dayy = dateday(); nd = double.Parse(dayy) + 1; nnd = double.Parse(dayy) + 2; ld = double.Parse(dayy) - 1; lld = double.Parse(dayy) - 2;
            string monthy = datemon();
            string monthyy = datemon();
            string yeary = dateyear();
            string datenow = dayy + "/" + monthy + "/" + yeary;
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
            t2 = "> lesson " + uname;
            t3 = "> " + uname;
            Open_sql();
            cmd = new SqlCommand("INSERT INTO [dbo].[Guidtasks]([Guidid],[Task1],[Task2],[Task3],[Task4],[Date]) VALUES (@id,@t1,@t2,@t3,@t4,@dt)", sqlconn);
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
            /////////////////
            Button6.Enabled = true;
            Button4.Enabled = true;
            Upclassrun.Visible = false;
        }
        private void btn_run_hw(int num)
        {
            Label1.Text = num.ToString();
            Image2.ImageUrl = lhwpath.Items[num - 1].ToString();
            Label2.Text = lhwans.Items[num - 1].ToString();
        }
        protected void drlist_SelectedIndexChanged(object sender, EventArgs e)
        {
            drlisttype.Items.Clear();
            drlisttype.Items.Add("Select subject");
            Open_sql();
            cmd = new SqlCommand("select distinct [type] from [comp].[group_last_indx] where [groupid]='" + drlist.SelectedItem.Text + "'", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                drlisttype.Items.Add(dr.GetValue(0).ToString());
            }
            Close_sql();
        }
        #endregion

        protected void Button5_Click(object sender, EventArgs e)
        {
            drlist.Items.Clear();
            Open_sql();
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
            hwre.Visible = true;
        }

        private void load_hw_imge_to_btns()
        {
            string dayy = dateday();
            string monthy = datemon();
            Open_sql();
            cmd = new SqlCommand("SELECT top 1 [type] FROM [dbo].[revison_hw_data] where [groupid]=@st ORDER BY [year] DESC,[month] DESC, [hwnum] DESC", sqlconn);
            cmd.Parameters.AddWithValue("@st", lblfid.Text);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lblsttype.Text = dr.GetValue(0).ToString();
            }
            Close_sql();
            int incr = 1, Qnum = 0;
            string Qpathes = "", answers = "";
            Open_sql();
            cmd = new SqlCommand("SELECT top 2 [hwnum],[month],[hwanswer],[QPath],[Qnumber] FROM [dbo].[revison_hw_data] where [groupid]=@st and [type]=@ty ORDER BY [year] DESC,[month] DESC, [hwnum] DESC", sqlconn);
            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
            cmd.Parameters.AddWithValue("@st", lblfid.Text);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                if (incr == 2)
                {
                    lblhwvnum.Text = dr.GetValue(0).ToString();
                    lblhwvmonth.Text = dr.GetValue(1).ToString();
                    answers = dr.GetValue(2).ToString();
                    Qpathes = dr.GetValue(3).ToString();
                    Qnum = int.Parse(dr.GetValue(4).ToString());
                }
                else
                    incr++;
            }
            Close_sql();
            string[] asd = Split(answers);
            lhwpath.Items.Clear();
            lhwans.Items.Clear();
            if (lblhwvnum.Text != "N" || lblhwvmonth.Text != "N")
            {
                for (int i = 1; i <= asd.Length; i++)
                {
                    form1.FindControl("btnQ"+ i ).Visible = true;
                    lhwpath.Items.Add(Qpathes.Split('*')[i-1].ToString());
                    lhwans.Items.Add(asd[i-1].ToString());
                }
               
            }
            else
                Label4.Text = "لا يوجد واجب سابق لعرضه";
        }
        protected void Button2_Click(object sender, EventArgs e)
        {
            string ent = "", ou = "";
            Label4.Text = "";
            lblfid.Text = drlist.SelectedItem.Text;
            string[] vbn = Split(lblid.Text);
            string zx = vbn[0] + vbn[1];
            Open_sql();
            if (zx != "GD")
            cmd = new SqlCommand("SELECT [Enter],[Out] FROM [dbo].[Groups_table_dates] where [GroupName] =@id and [Guidid]=@st and [DayData]=@dy", sqlconn);
            else
                cmd = new SqlCommand("SELECT [Enter],[Out] FROM [dbo].[Groups_table_dates] where [GroupName] =@id and [DayData]=@dy", sqlconn);
            cmd.Parameters.AddWithValue("@st", lblid.Text);
            cmd.Parameters.AddWithValue("@dy", DateTime.Now.DayOfWeek.ToString().ToLower());
            cmd.Parameters.AddWithValue("@id", drlist.SelectedItem.Text);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                ent = dr.GetValue(0).ToString();
                ou = dr.GetValue(1).ToString();
            }
            Close_sql();
            if (DateTime.Compare(DateTime.Now, DateTime.Parse(ent, new CultureInfo("en-GB"))) > 0 || DateTime.Compare(DateTime.Now, DateTime.Parse(ou, new CultureInfo("en-GB"))) < 0)
            {
                load_hw_imge_to_btns();

            }
            else
            {
                Label4.Text = "الدخول اثناء الحصه فقط";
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
        private void load_sammary_imge_to_btns()
        {
            string dayy = dateday();
            string monthy = datemon();
            lblfid.Text = drlist.SelectedItem.ToString();
            string[] sfid = Split(lblfid.Text);
            lblsttype.Text = drlisttype.SelectedItem.ToString();
            string[] spid = Split(lblfid.Text);
            ////////////////////////////////////
            Open_sql();
            cmd = new SqlCommand("SELECT [preunit],[lastunit] FROM [dbo].[revison_hw_last_index] where [groupid]=@st and [type]=@ty", sqlconn);
            cmd.Parameters.AddWithValue("@st", lblfid.Text);
            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lastunit.Text = dr.GetValue(0).ToString();
                preunit.Text = dr.GetValue(1).ToString();
            }
            Close_sql();
            string aqw = sfid[0] + sfid[1] + sfid[2];
            lsammryQ.Items.Clear();
            Open_sql();
            cmd = new SqlCommand("SELECT [Q_path] FROM [dbo].[" + aqw + "_sammary_Q_data] where [department]=@ty and [Q_unit]>=@pu and [Q_unit]<=@lu order by [Q_unit],[indx]", sqlconn);
            cmd.Parameters.AddWithValue("@st", lblfid.Text);
            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
            cmd.Parameters.AddWithValue("@pu", preunit.Text);
            cmd.Parameters.AddWithValue("@lu", lastunit.Text);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lsammryQ.Items.Add(dr.GetValue(0).ToString());
            }
            Close_sql();
            if (lsammryQ.Items.Count == 0) { }
            else
            {
                for (int i = 0; i < lsammryQ.Items.Count; i++)
                {
                    (form1.FindControl("imgs" + (i + 1)) as System.Web.UI.WebControls.Image).ImageUrl = lsammryQ.Items[i].ToString();
                    form1.FindControl("imgs" + (i + 1)).Visible = true;
                }
            }
            Open_sql();
            cmd = new SqlCommand("SELECT [Q_path] FROM [dbo].[" + sfid[0] + sfid[1] + sfid[2] + "_examination_Q_data] where [Q_path] like N'%F%' and [department]=@ty and [Q_unit]>=@pu and [Q_unit]<=@lu order by [Q_unit],[units]", sqlconn);
            cmd.Parameters.AddWithValue("@st", sfid[0] + sfid[1] + sfid[2]);
            cmd.Parameters.AddWithValue("@ty", lblsttype.Text);
            cmd.Parameters.AddWithValue("@pu", preunit.Text);
            cmd.Parameters.AddWithValue("@lu", lastunit.Text);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lexmpleQ.Items.Add(dr.GetValue(0).ToString());
            }
            Close_sql();
            if (lexmpleQ.Items.Count == 0) { }
            else
            {
                imgexm.ImageUrl = lexmpleQ.Items[int.Parse(lblexamplenum.Text)].ToString();
                lblexamplenum.Text = (int.Parse(lblexamplenum.Text) + 1).ToString();
                imgexm2.ImageUrl = lexmpleQ.Items[int.Parse(lblexamplenum.Text)].ToString();
            }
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
            if (DateTime.Compare(DateTime.Now, DateTime.Parse(ent, new CultureInfo("en-GB"))) > 0 && DateTime.Compare(DateTime.Now, DateTime.Parse(ou, new CultureInfo("en-GB"))) < 0)
            {
                Open_sql();
                cmd = new SqlCommand("UPDATE [dbo].[class_student_count] SET [start] = 'Y' WHERE [groupid]=@st", sqlconn);
                cmd.Parameters.AddWithValue("@st", lblfid.Text);
                cmd.ExecuteNonQuery();
                Close_sql();
                lblfid.Text = drlist.SelectedItem.Text;
                load_sammary_imge_to_btns();
              //  Panelstart.Visible = false;
                Panelclass.Visible = true;

            }
            else
            {
                Label4.Text = "الدخول اثناء الحصه فقط";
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
        protected void btndown_Click(object sender, EventArgs e)
        {
            try
            {
                btnup.Enabled = true;
                btndown.Enabled = true;
                lblexamplenum.Text = (int.Parse(lblexamplenum.Text) + 1).ToString();
                imgexm.ImageUrl = lexmpleQ.Items[int.Parse(lblexamplenum.Text)].ToString();
                lblimgpath.Text = lexmpleQ.Items[int.Parse(lblexamplenum.Text)].ToString();
                if (int.Parse(lblexamplenum.Text) + 1 >= lexmpleQ.Items.Count)
                {
                    imgexm2.ImageUrl = "";
                    btndown.Enabled = false;
                }
                else
                {
                    imgexm2.ImageUrl = lexmpleQ.Items[int.Parse(lblexamplenum.Text) + 1].ToString();
                }
            }
            catch
            {
                btndown.Enabled = false;
            }
        }
        protected void btnup_Click(object sender, EventArgs e)
        {
            try
            {
                btnup.Enabled = true;
                btndown.Enabled = true;
                lblexamplenum.Text = (int.Parse(lblexamplenum.Text) - 1).ToString();
                imgexm.ImageUrl = lexmpleQ.Items[int.Parse(lblexamplenum.Text)].ToString();
                lblimgpath.Text = lexmpleQ.Items[int.Parse(lblexamplenum.Text)].ToString();
                if (int.Parse(lblexamplenum.Text) - 1 < 0)
                {
                    btnup.Enabled = false;
                }
                else
                {
                    imgexm2.ImageUrl = lexmpleQ.Items[int.Parse(lblexamplenum.Text) + 1].ToString();
                }
            }
            catch
            {
                btnup.Enabled = false;
            }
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
            cmd = new SqlCommand("delete [st_HW_data] where [id]='" + TextBox7.Text + "' and [hwnum]='" + TextBox8.Text + "' and [month]='" + TextBox9.Text + "'", sqlconn);
            cmd.ExecuteNonQuery();
            Close_sql();
        }


    }
}