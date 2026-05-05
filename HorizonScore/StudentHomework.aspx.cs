using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace HorizonScore
{
    public partial class StudentHomework : System.Web.UI.Page
    {
        private static string con = ConfigurationManager.ConnectionStrings["sqlcon"].ConnectionString;
        SqlConnection sqlconn = new SqlConnection(con);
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
        
        protected void Page_Load(object sender, EventArgs e)
        {
            Label1.Text = DateTime.Now.AddDays(-3).ToShortDateString();
        }
    }
}