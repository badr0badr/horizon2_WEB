using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HorizonScore
{
    public partial class test_form : System.Web.UI.Page
    {
        SqlCommand cmd;
        SqlDataReader dr;
        private static string con = ConfigurationManager.ConnectionStrings["sqlcon"].ConnectionString;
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
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            DataTable table = new DataTable();
            table.Columns.Add("txt1");
            table.Columns.Add("txt2");
            Open_sql();
            cmd = new SqlCommand("SELECT [ID],[Name] FROM [dbo].[ST_Data] where ID like'%h%'", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                DataRow row = table.NewRow();
                row["txt1"] = dr.GetValue(0).ToString();
                row["txt2"] = dr.GetValue(1).ToString();
                table.Rows.Add(row);
            }
            Close_sql();
            GridView1.DataSource = table;
            GridView1.DataBind();
            for (int i = 0; i < GridView1.Rows.Count; i++)
            {
                cmd = new SqlCommand("INSERT INTO [dbo].[ST_IDs]([ID],[Name]) VALUES (@id,@nm)", sqlconn);
                cmd.Parameters.AddWithValue("@id", GridView1.Rows[i].Cells[0].Text);
                cmd.Parameters.AddWithValue("@nm", GridView1.Rows[i].Cells[1].Text);
                Open_sql();
                try
                {
                    cmd.ExecuteNonQuery();
                }
                catch { }
                Close_sql();
            }
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "del")
            {
                int indx = int.Parse(e.CommandArgument.ToString())-1;
                DataTable table = new DataTable();
                table.Columns.Add("num");
                table.Columns.Add("txt1");
                table.Columns.Add("txt2");
                table.Columns.Add("txt3");
                int xx = 1;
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
                    }
                }
                GridView1.DataSource = table;
                GridView1.DataBind();
            }
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            DataTable table = new DataTable();
            table.Columns.Add("num");
            table.Columns.Add("txt1");
            table.Columns.Add("txt2");
            table.Columns.Add("txt3");
            int xx = 1;
            for (int i = 0; i < GridView1.Rows.Count; i++)
            {
                DataRow row = table.NewRow();
                row["num"] = xx;
                row["txt1"] = GridView1.Rows[i].Cells[1].Text;
                row["txt2"] = GridView1.Rows[i].Cells[2].Text;
                row["txt3"] = GridView1.Rows[i].Cells[3].Text;
                table.Rows.Add(row);
                xx++;
            }
            DataRow row2 = table.NewRow();
            row2["num"] = xx;
            row2["txt1"] = TextBox1.Text;
            row2["txt2"] = TextBox2.Text;
            row2["txt3"] = TextBox3.Text;
            table.Rows.Add(row2);
            GridView1.DataSource = table;
            GridView1.DataBind();
        }
    }
}