using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace HorizonScore
{
    public class SQLSheet
    {
        #region connection
        private static string con = ConfigurationManager.ConnectionStrings["sqlcon"].ConnectionString;
        private static SqlConnection sqlconn = new SqlConnection(con);
        private SqlCommand cmd;
        private SqlDataReader dr;
        private void Open_sql()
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
        private void Close_sql()
        {
            try
            {
                sqlconn.Close();
            }
            catch { }
        }
        public List<Setting> GetAll_Setting()
        {
            List<Setting> data = new List<Setting>();
            Open_sql();
            cmd = new SqlCommand("SELECT * FROM [dbo].[Setting]", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Setting record = new Setting();
                record.comand_name = dr["comand_name"].ToString();
                record.comand_value = dr["comand_value"].ToString();
                data.Add(record);
            }
            Close_sql();
            return data;
        }
        #endregion
        #region GetDateTime
        public int GetMonth()
        {
            cmd = new SqlCommand("select DATEPART(MM,GETDATE())", sqlconn);
            Open_sql();
            string x = cmd.ExecuteScalar().ToString();
            Close_sql();
            return int.Parse(x);
        }
        public int GetDay()
        {
            cmd = new SqlCommand("select DATEPART(DD,GETDATE())", sqlconn);
            Open_sql();
            string x = cmd.ExecuteScalar().ToString();
            Close_sql();
            return int.Parse(x);
        }
        public int GetYear()
        {
            cmd = new SqlCommand("select DATEPART(YY,GETDATE())", sqlconn);
            Open_sql();
            string x = cmd.ExecuteScalar().ToString();
            Close_sql();
            return int.Parse(x);
        }
        public string GetWeek()
        {
            string day = "";
            cmd = new SqlCommand("select DATEPART(WEEKDAY,GETDATE())", sqlconn);
            Open_sql();
            string x = cmd.ExecuteScalar().ToString();
            int dy = int.Parse(x);
            Close_sql();
            switch (dy)
            {
                case 1:
                    day = "sunday";
                    break;
                case 2:
                    day = "monday";
                    break;
                case 3:
                    day = "tuesday";
                    break;
                case 4:
                    day = "wednesday";
                    break;
                case 5:
                    day = "thursday";
                    break;
                case 6:
                    day = "friday";
                    break;
                case 7:
                case 0:
                    day = "saturday";
                    break;
            }
            return day;
        }
        public string GetDateTime()
        {
            cmd = new SqlCommand("declare @day nvarchar(2),@HH nvarchar(2),@MN nvarchar(2),@month nvarchar(2),@year nvarchar(4),@date nvarchar(20) set @day= DATEPART(DD,GETDATE()) set @month= DATEPART(MM,GETDATE()) set @year= DATEPART(YYYY,GETDATE()) set @HH= DATEPART(HH,GETDATE()) set @MN= DATEPART(MI,GETDATE()) set @date=@day+'/'+@month+'/'+@year+'   '+@HH+':'+@MN select @date", sqlconn);
            Open_sql();
            string x = cmd.ExecuteScalar().ToString();
            Close_sql();
            return x;
        }
        public string GetDate()
        {
            cmd = new SqlCommand("declare @day nvarchar(2),@month nvarchar(2),@year nvarchar(4),@date nvarchar(20) set @day= DATEPART(DD,GETDATE()) set @month= DATEPART(MM,GETDATE()) set @year= DATEPART(YYYY,GETDATE()) set @date=@day+'/'+@month+'/'+@year select @date", sqlconn);
            Open_sql();
            string x = cmd.ExecuteScalar().ToString();
            Close_sql();
            return x;
        }
        public string GetTime()
        {
            cmd = new SqlCommand("declare @HH nvarchar(2),@MN nvarchar(2),@date nvarchar(20) set @HH= DATEPART(HH,GETDATE()) set @MN= DATEPART(MI,GETDATE()) set @date=@HH+':'+@MN select @date", sqlconn);
            Open_sql();
            string x = cmd.ExecuteScalar().ToString();
            Close_sql();
            return x;
        }
        public string DefultDateTimeFormat(DateTime Date)
        {
            string Result = "";
            Result = Date.Day + "/" + Date.Month + "/" + Date.Year;
            return Result;
        }
        #endregion
        #region ST_Data
        public List<ST_Data> GetAll_ST_Data()
        {
            List<ST_Data> data = new List<ST_Data>();
            Open_sql();
            cmd = new SqlCommand("SELECT * FROM [dbo].[ST_Data]", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                ST_Data record = new ST_Data();
                record.ID = dr["ID"].ToString();
                record.Name = dr["Name"].ToString();
                record.Class = dr["Class"].ToString();
                record.Leval = dr["Leval"].ToString();
                record.parent_Phone = dr["parent_Phone"].ToString();
                record.ST_Phone = dr["ST_Phone"].ToString();
                record.Type = dr["Type"].ToString();
                record.Grade = dr["Grade"].ToString();
                record.Date = dr["Date"].ToString();
                record.start_guid_note = dr["start_guid_note"].ToString();
                record.start_admin_note = dr["start_admin_note"].ToString();
                record.end_guid_note = dr["end_guid_note"].ToString();
                record.end_admin_note = dr["end_admin_note"].ToString();
                if (!string.IsNullOrEmpty(dr["start_periodic_exam"].ToString()))
                    record.start_periodic_exam = double.Parse(dr["start_periodic_exam"].ToString());
                else
                    record.start_periodic_exam = 0;
                if (!string.IsNullOrEmpty(dr["end_periodic_exam"].ToString()))
                    record.end_periodic_exam = double.Parse(dr["end_periodic_exam"].ToString());
                else
                    record.end_periodic_exam = 0;
                data.Add(record);
            }
            Close_sql();
            return data;
        }
        public int Getsom_ST_Data(ST_Data data)
        {
            List<ST_Data> dat = new List<ST_Data>();
            int y = 0;
            Open_sql();
            cmd = new SqlCommand("SELECT * FROM [dbo].[ST_Data] where Leval=@Leval and Class= @Class ", sqlconn);
            cmd.Parameters.Add("@Leval", data.Leval);
            cmd.Parameters.Add("@Class", data.Leval);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                ST_Data record = new ST_Data();
                record.ID = dr["ID"].ToString();
                record.Name = dr["Name"].ToString();
                record.Class = dr["Class"].ToString();
                record.Leval = dr["Leval"].ToString();
                record.parent_Phone = dr["parent_Phone"].ToString();
                record.ST_Phone = dr["ST_Phone"].ToString();
                record.Type = dr["Type"].ToString();
                record.Grade = dr["Grade"].ToString();
                record.Date = dr["Date"].ToString();
                dat.Add(record);
            }
            Close_sql();
            return y;
        }
        public int insert_ST_Data(ST_Data data)
        {
            int num = 0;
            Open_sql();
            cmd = new SqlCommand("INSERT INTO [dbo].[ST_Data]([ID],[Name],[Grade],[Leval],[Class],[ST_Phone],[Type],[Date],[parent_Phone]) VALUES (@ID,@ Name,@ Grade, @Leval, @Class, @ST_Phone, @Type,@Date,@parent_Phone)", sqlconn);
            cmd.Parameters.AddWithValue("@ID", data.ID);
            cmd.Parameters.AddWithValue("@Name", data.Name);
            cmd.Parameters.AddWithValue("@Grade", data.Grade);
            cmd.Parameters.AddWithValue("@Leval", data.Leval);
            cmd.Parameters.AddWithValue("@Class", data.Class);
            cmd.Parameters.AddWithValue("@ST_Phone", data.ST_Phone);
            cmd.Parameters.AddWithValue("@Type", data.Type);
            cmd.Parameters.AddWithValue("@Date", data.Date);
            cmd.Parameters.AddWithValue("@parent_Phone", data.parent_Phone);
            try
            {
                cmd.ExecuteNonQuery();
                num = 1;
            }
            catch
            {
                num = -1;
            }
            Close_sql();
            return num;
        }
        public int Update_ST_Data(ST_Data data)
        {
            int num = 0;
            Open_sql();
            string command = "UPDATE [dbo].[ST_Data] SET ";
            cmd = new SqlCommand();
            if (data.Name != null)
            {
                command += "[Name] = @Name,";
                cmd.Parameters.AddWithValue("@Name", data.Name);
            }
            if (data.Grade != null)
            {
                command += "[Grade] = @Grade,";
                cmd.Parameters.AddWithValue("@Grade", data.Grade);
            }
            if (data.Leval != null)
            {
                command += "[Leval] = @Leval,";
                cmd.Parameters.AddWithValue("@Leval", data.Leval);
            }
            if (data.Class != null)
            {
                command += "[Class] = @Class,";
                cmd.Parameters.AddWithValue("@Class", data.Class);
            }
            if (data.ST_Phone != null)
            {
                command += "[ST_Phone] = @ST_Phone,";
                cmd.Parameters.AddWithValue("@ST_Phone", data.ST_Phone);
            }
            if (data.Type != null)
            {
                command += "[Type] = @Type,";
                cmd.Parameters.AddWithValue("@Type", data.Type);
            }
            if (data.Date != null)
            {
                command += "[Date] = @Date,";
                cmd.Parameters.AddWithValue("@Date", data.Date);
            }
            if (data.parent_Phone != null)
            {
                command += "[parent_Phone] = @parent_Phone,";
                cmd.Parameters.AddWithValue("@parent_Phone", data.parent_Phone);
            }
            if (data.start_guid_note != null)
            {
                command += "[start_guid_note] = @start_guid_note,";
                cmd.Parameters.AddWithValue("@start_guid_note", data.start_guid_note);
            }
            if (data.end_guid_note != null)
            {
                command += "[end_guid_note] = @end_guid_note,";
                cmd.Parameters.AddWithValue("@end_guid_note", data.end_guid_note);
            }
            if (data.start_admin_note != null)
            {
                command += "[start_admin_note] = @start_admin_note,";
                cmd.Parameters.AddWithValue("@start_admin_note", data.start_admin_note);
            }
            if (data.end_admin_note != null)
            {
                command += "[end_admin_note] = @end_admin_note,";
                cmd.Parameters.AddWithValue("@end_admin_note", data.end_admin_note);
            }
            if (data.start_periodic_exam != null)
            {
                command += "[start_periodic_exam] = @start_periodic_exam,";
                cmd.Parameters.AddWithValue("@start_periodic_exam", data.start_periodic_exam);
            }
            if (data.end_periodic_exam != null)
            {
                command += "[end_periodic_exam] = @end_periodic_exam,";
                cmd.Parameters.AddWithValue("@end_periodic_exam", data.end_periodic_exam);
            }
            command = command.Remove(command.Length - 1);
            command += " WHERE [ID]=@ID";
            cmd.Parameters.AddWithValue("@ID", data.ID);
            cmd.Connection = sqlconn;
            cmd.CommandText = command;
            try
            {
                cmd.ExecuteNonQuery();
                num = 1;
            }
            catch
            {
                num = -1;
            }
            Close_sql();
            return num;
        }
        #endregion
        #region New_Exams_Data
        public List<New_Exams_Data> GetAll_New_Exams_Data()
        {
            List<New_Exams_Data> data = new List<New_Exams_Data>();
            Open_sql();
            cmd = new SqlCommand("SELECT * FROM [dbo].[New_Exams_Data]", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                New_Exams_Data record = new New_Exams_Data();
                record.ID = dr["ID"].ToString();
                record.month = int.Parse(dr["month"].ToString());
                record.Etype = dr["Etype"].ToString();
                record.department = dr["department"].ToString();
                record.Timein_out = dr["Timein_out"].ToString();
                record.Date = dr["Date"].ToString();
                record.result = double.Parse(dr["result"].ToString());
                record.Last_index = int.Parse(dr["Last_index"].ToString());
                record.NQ = int.Parse(dr["NQ"].ToString());
                record.qanswer = dr["qanswer"].ToString();
                record.ST_answers = dr["ST_answers"].ToString();
                record.answers = dr["answers"].ToString();
                record.paths = dr["paths"].ToString();
                record.finshed = bool.Parse(dr["finshed"].ToString());
                data.Add(record);
            }
            Close_sql();
            return data;
        }
        public int Update_New_Exams_Data(New_Exams_Data Data)
        {
            int num = 0;
            Open_sql();
            cmd = new SqlCommand("UPDATE [dbo].[New_Exams_Data] SET [result] = @result,[Last_index] = @Last_index,[ST_answers] = @ST_answers,[finshed] = @finshed WHERE [ID]=@ID and [department]=@department and [Date]=@Date", sqlconn);
            cmd.Parameters.AddWithValue("@ID", Data.ID);
            cmd.Parameters.AddWithValue("@department", Data.department);
            cmd.Parameters.AddWithValue("@Date", Data.Date);
            cmd.Parameters.AddWithValue("@result", Data.result);
            cmd.Parameters.AddWithValue("@Last_index", Data.Last_index);
            cmd.Parameters.AddWithValue("@ST_answers", Data.ST_answers);
            cmd.Parameters.AddWithValue("@finshed", Data.finshed);
            try
            {
                cmd.ExecuteNonQuery();
                num = 1;
            }
            catch
            {
                num = -1;
            }
            Close_sql();
            return num;
        }
        public int Update_New_Exams_Data_DateTime(New_Exams_Data Data)
        {
            int num = 0;
            Open_sql();
            string command = "UPDATE [dbo].[New_Exams_Data] SET ";
            if (Data.month > 0)
                command += "[month] = @month,";
            if (Data.Date != null && Data.Date != "")
                command += "[Date] = @Date,";
            if (Data.Timein_out != null && Data.Timein_out != "")
                command += "[Timein_out] = @Timein_out,";
            command = command.Remove(command.Length - 1);
            command += " WHERE [ID]=@ID and [department]=@department";
            cmd = new SqlCommand(command, sqlconn);
            cmd.Parameters.AddWithValue("@ID", Data.ID);
            cmd.Parameters.AddWithValue("@department", Data.department);
            if (Data.Date != null && Data.Date != "")
                cmd.Parameters.AddWithValue("@Date", Data.Date);
            if (Data.month > 0)
                cmd.Parameters.AddWithValue("@month", Data.month);
            if (Data.Timein_out != null && Data.Timein_out != "")
                cmd.Parameters.AddWithValue("@Timein_out", Data.Timein_out);
            try
            {
                cmd.ExecuteNonQuery();
                num = 1;
            }
            catch
            {
                num = -1;
            }
            Close_sql();
            return num;
        }
        #endregion
        #region Months Data
        public List<jan_Data> GetAll_jan_Data()
        {
            List<jan_Data> data = new List<jan_Data>();
            Open_sql();
            cmd = new SqlCommand("SELECT * FROM [dbo].[jan_Data]", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                jan_Data record = new jan_Data();
                record.ID = dr["ID"].ToString();
                record.HW1 = double.Parse(dr["HW1"].ToString());
                record.HW2 = double.Parse(dr["HW2"].ToString());
                record.HW3 = double.Parse(dr["HW3"].ToString());
                record.HW4 = double.Parse(dr["HW4"].ToString());
                record.HW5 = double.Parse(dr["HW5"].ToString());
                record.HW6 = double.Parse(dr["HW6"].ToString());
                record.HW7 = double.Parse(dr["HW7"].ToString());
                record.HW8 = double.Parse(dr["HW8"].ToString());
                record.HW9 = double.Parse(dr["HW9"].ToString());
                record.HW10 = double.Parse(dr["HW10"].ToString());
                record.CL1 = double.Parse(dr["CL1"].ToString());
                record.CL2 = double.Parse(dr["CL2"].ToString());
                record.CL3 = double.Parse(dr["CL3"].ToString());
                record.CL4 = double.Parse(dr["CL4"].ToString());
                record.CL5 = double.Parse(dr["CL5"].ToString());
                record.CL6 = double.Parse(dr["CL6"].ToString());
                record.CL7 = double.Parse(dr["CL7"].ToString());
                record.CL8 = double.Parse(dr["CL8"].ToString());
                record.CL9 = double.Parse(dr["CL9"].ToString());
                record.CL10= double.Parse(dr["CL10"].ToString());
                record.DH1 = dr["DH1"].ToString();
                record.DH2 = dr["DH2"].ToString();
                record.DH3 = dr["DH3"].ToString();
                record.DH4 = dr["DH4"].ToString();
                record.DH5 = dr["DH5"].ToString();
                record.DH6 = dr["DH6"].ToString();
                record.DH7 = dr["DH7"].ToString();
                record.DH8 = dr["DH8"].ToString();
                record.DH9 = dr["DH9"].ToString();
                record.DH10= dr["DH10"].ToString();
                record.DC1 = dr["DC1"].ToString();
                record.DC2 = dr["DC2"].ToString();
                record.DC3 = dr["DC3"].ToString();
                record.DC4 = dr["DC4"].ToString();
                record.DC5 = dr["DC5"].ToString();
                record.DC6 = dr["DC6"].ToString();
                record.DC7 = dr["DC7"].ToString();
                record.DC8 = dr["DC8"].ToString();
                record.DC9 = dr["DC9"].ToString();
                record.DC10= dr["DC10"].ToString();
                record.NH1 = dr["NH1"].ToString();
                record.NH2 = dr["NH2"].ToString();
                record.NH3 = dr["NH3"].ToString();
                record.NH4 = dr["NH4"].ToString();
                record.NH5 = dr["NH5"].ToString();
                record.NH6 = dr["NH6"].ToString();
                record.NH7 = dr["NH7"].ToString();
                record.NH8 = dr["NH8"].ToString();
                record.NH9 = dr["NH9"].ToString();
                record.NH10= dr["NH10"].ToString();
                record.NC1 = dr["NC1"].ToString();
                record.NC2 = dr["NC2"].ToString();
                record.NC3 = dr["NC3"].ToString();
                record.NC4 = dr["NC4"].ToString();
                record.NC5 = dr["NC5"].ToString();
                record.NC6 = dr["NC6"].ToString();
                record.NC7 = dr["NC7"].ToString();
                record.NC8 = dr["NC8"].ToString();
                record.NC9 = dr["NC9"].ToString();
                record.NC10= dr["NC10"].ToString();
                record.NHH1 = dr["NHH1"].ToString();
                record.NHH2 = dr["NHH2"].ToString();
                record.NHH3 = dr["NHH3"].ToString();
                record.NHH4 = dr["NHH4"].ToString();
                record.NHH5 = dr["NHH5"].ToString();
                record.NHH6 = dr["NHH6"].ToString();
                record.NHH7 = dr["NHH7"].ToString();
                record.NHH8 = dr["NHH8"].ToString();
                record.NHH9 = dr["NHH9"].ToString();
                record.NHH10= dr["NHH10"].ToString();
                record.NCC1 =dr["NCC1"].ToString();
                record.NCC2 = dr["NCC2"].ToString();
                record.NCC3 = dr["NCC3"].ToString();
                record.NCC4 = dr["NCC4"].ToString();
                record.NCC5 = dr["NCC5"].ToString();
                record.NCC6 = dr["NCC6"].ToString();
                record.NCC7 = dr["NCC7"].ToString();
                record.NCC8 = dr["NCC8"].ToString();
                record.NCC9 = dr["NCC9"].ToString();
                record.NCC10= dr["NCC10"].ToString();
                record.Exam = double.Parse(dr["Exam"].ToString());
                record.DExam = dr["DExam"].ToString();
                record.HWSum = double.Parse(dr["HWSum"].ToString());
                record.CLSum = double.Parse(dr["CLSum"].ToString());
                record.TotalSum = double.Parse(dr["TotalSum"].ToString());
                record.mony = (dr["mony"].ToString());
                record.dayleft = int.Parse(dr["dayleft"].ToString());
                record.rate = (dr["rate"].ToString());
                record.horizonscore = double.Parse(dr["horizon score"].ToString());
                record.notes = (dr["notes"].ToString());
                data.Add(record);
            }
            Close_sql();
            return data;
        }
        public List<feb_Data> GetAll_feb_Data()
        {
            List<feb_Data> data = new List<feb_Data>();
            Open_sql();
            cmd = new SqlCommand("SELECT * FROM [dbo].[feb_Data]", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                feb_Data record = new feb_Data();
                record.ID = dr["ID"].ToString();
                record.HW1 = double.Parse(dr["HW1"].ToString());
                record.HW2 = double.Parse(dr["HW2"].ToString());
                record.HW3 = double.Parse(dr["HW3"].ToString());
                record.HW4 = double.Parse(dr["HW4"].ToString());
                record.HW5 = double.Parse(dr["HW5"].ToString());
                record.HW6 = double.Parse(dr["HW6"].ToString());
                record.HW7 = double.Parse(dr["HW7"].ToString());
                record.HW8 = double.Parse(dr["HW8"].ToString());
                record.HW9 = double.Parse(dr["HW9"].ToString());
                record.HW10 = double.Parse(dr["HW10"].ToString());
                record.CL1 = double.Parse(dr["CL1"].ToString());
                record.CL2 = double.Parse(dr["CL2"].ToString());
                record.CL3 = double.Parse(dr["CL3"].ToString());
                record.CL4 = double.Parse(dr["CL4"].ToString());
                record.CL5 = double.Parse(dr["CL5"].ToString());
                record.CL6 = double.Parse(dr["CL6"].ToString());
                record.CL7 = double.Parse(dr["CL7"].ToString());
                record.CL8 = double.Parse(dr["CL8"].ToString());
                record.CL9 = double.Parse(dr["CL9"].ToString());
                record.CL10 = double.Parse(dr["CL10"].ToString());
                record.DH1 = dr["DH1"].ToString();
                record.DH2 = dr["DH2"].ToString();
                record.DH3 = dr["DH3"].ToString();
                record.DH4 = dr["DH4"].ToString();
                record.DH5 = dr["DH5"].ToString();
                record.DH6 = dr["DH6"].ToString();
                record.DH7 = dr["DH7"].ToString();
                record.DH8 = dr["DH8"].ToString();
                record.DH9 = dr["DH9"].ToString();
                record.DH10 = dr["DH10"].ToString();
                record.DC1 = dr["DC1"].ToString();
                record.DC2 = dr["DC2"].ToString();
                record.DC3 = dr["DC3"].ToString();
                record.DC4 = dr["DC4"].ToString();
                record.DC5 = dr["DC5"].ToString();
                record.DC6 = dr["DC6"].ToString();
                record.DC7 = dr["DC7"].ToString();
                record.DC8 = dr["DC8"].ToString();
                record.DC9 = dr["DC9"].ToString();
                record.DC10 = dr["DC10"].ToString();
                record.NH1 = dr["NH1"].ToString();
                record.NH2 = dr["NH2"].ToString();
                record.NH3 = dr["NH3"].ToString();
                record.NH4 = dr["NH4"].ToString();
                record.NH5 = dr["NH5"].ToString();
                record.NH6 = dr["NH6"].ToString();
                record.NH7 = dr["NH7"].ToString();
                record.NH8 = dr["NH8"].ToString();
                record.NH9 = dr["NH9"].ToString();
                record.NH10 = dr["NH10"].ToString();
                record.NC1 = dr["NC1"].ToString();
                record.NC2 = dr["NC2"].ToString();
                record.NC3 = dr["NC3"].ToString();
                record.NC4 = dr["NC4"].ToString();
                record.NC5 = dr["NC5"].ToString();
                record.NC6 = dr["NC6"].ToString();
                record.NC7 = dr["NC7"].ToString();
                record.NC8 = dr["NC8"].ToString();
                record.NC9 = dr["NC9"].ToString();
                record.NC10 = dr["NC10"].ToString();
                record.NHH1 = dr["NHH1"].ToString();
                record.NHH2 = dr["NHH2"].ToString();
                record.NHH3 = dr["NHH3"].ToString();
                record.NHH4 = dr["NHH4"].ToString();
                record.NHH5 = dr["NHH5"].ToString();
                record.NHH6 = dr["NHH6"].ToString();
                record.NHH7 = dr["NHH7"].ToString();
                record.NHH8 = dr["NHH8"].ToString();
                record.NHH9 = dr["NHH9"].ToString();
                record.NHH10 = dr["NHH10"].ToString();
                record.NCC1 = dr["NCC1"].ToString();
                record.NCC2 = dr["NCC2"].ToString();
                record.NCC3 = dr["NCC3"].ToString();
                record.NCC4 = dr["NCC4"].ToString();
                record.NCC5 = dr["NCC5"].ToString();
                record.NCC6 = dr["NCC6"].ToString();
                record.NCC7 = dr["NCC7"].ToString();
                record.NCC8 = dr["NCC8"].ToString();
                record.NCC9 = dr["NCC9"].ToString();
                record.NCC10 = dr["NCC10"].ToString();
                record.Exam = double.Parse(dr["Exam"].ToString());
                record.DExam = dr["DExam"].ToString();
                record.HWSum = double.Parse(dr["HWSum"].ToString());
                record.CLSum = double.Parse(dr["CLSum"].ToString());
                record.TotalSum = double.Parse(dr["TotalSum"].ToString());
                record.mony = (dr["mony"].ToString());
                record.dayleft = int.Parse(dr["dayleft"].ToString());
                record.rate = (dr["rate"].ToString());
                record.horizonscore = double.Parse(dr["horizon score"].ToString());
                record.notes = (dr["notes"].ToString());
                data.Add(record);
            }
            Close_sql();
            return data;
        }
        public List<march_Data> GetAll_march_Data()
        {
            List<march_Data> data = new List<march_Data>();
            Open_sql();
            cmd = new SqlCommand("SELECT * FROM [dbo].[march_Data]", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                march_Data record = new march_Data();
                record.ID = dr["ID"].ToString();
                record.HW1 = double.Parse(dr["HW1"].ToString());
                record.HW2 = double.Parse(dr["HW2"].ToString());
                record.HW3 = double.Parse(dr["HW3"].ToString());
                record.HW4 = double.Parse(dr["HW4"].ToString());
                record.HW5 = double.Parse(dr["HW5"].ToString());
                record.HW6 = double.Parse(dr["HW6"].ToString());
                record.HW7 = double.Parse(dr["HW7"].ToString());
                record.HW8 = double.Parse(dr["HW8"].ToString());
                record.HW9 = double.Parse(dr["HW9"].ToString());
                record.HW10 = double.Parse(dr["HW10"].ToString());
                record.CL1 = double.Parse(dr["CL1"].ToString());
                record.CL2 = double.Parse(dr["CL2"].ToString());
                record.CL3 = double.Parse(dr["CL3"].ToString());
                record.CL4 = double.Parse(dr["CL4"].ToString());
                record.CL5 = double.Parse(dr["CL5"].ToString());
                record.CL6 = double.Parse(dr["CL6"].ToString());
                record.CL7 = double.Parse(dr["CL7"].ToString());
                record.CL8 = double.Parse(dr["CL8"].ToString());
                record.CL9 = double.Parse(dr["CL9"].ToString());
                record.CL10 = double.Parse(dr["CL10"].ToString());
                record.DH1 = dr["DH1"].ToString();
                record.DH2 = dr["DH2"].ToString();
                record.DH3 = dr["DH3"].ToString();
                record.DH4 = dr["DH4"].ToString();
                record.DH5 = dr["DH5"].ToString();
                record.DH6 = dr["DH6"].ToString();
                record.DH7 = dr["DH7"].ToString();
                record.DH8 = dr["DH8"].ToString();
                record.DH9 = dr["DH9"].ToString();
                record.DH10 = dr["DH10"].ToString();
                record.DC1 = dr["DC1"].ToString();
                record.DC2 = dr["DC2"].ToString();
                record.DC3 = dr["DC3"].ToString();
                record.DC4 = dr["DC4"].ToString();
                record.DC5 = dr["DC5"].ToString();
                record.DC6 = dr["DC6"].ToString();
                record.DC7 = dr["DC7"].ToString();
                record.DC8 = dr["DC8"].ToString();
                record.DC9 = dr["DC9"].ToString();
                record.DC10 = dr["DC10"].ToString();
                record.NH1 = dr["NH1"].ToString();
                record.NH2 = dr["NH2"].ToString();
                record.NH3 = dr["NH3"].ToString();
                record.NH4 = dr["NH4"].ToString();
                record.NH5 = dr["NH5"].ToString();
                record.NH6 = dr["NH6"].ToString();
                record.NH7 = dr["NH7"].ToString();
                record.NH8 = dr["NH8"].ToString();
                record.NH9 = dr["NH9"].ToString();
                record.NH10 = dr["NH10"].ToString();
                record.NC1 = dr["NC1"].ToString();
                record.NC2 = dr["NC2"].ToString();
                record.NC3 = dr["NC3"].ToString();
                record.NC4 = dr["NC4"].ToString();
                record.NC5 = dr["NC5"].ToString();
                record.NC6 = dr["NC6"].ToString();
                record.NC7 = dr["NC7"].ToString();
                record.NC8 = dr["NC8"].ToString();
                record.NC9 = dr["NC9"].ToString();
                record.NC10 = dr["NC10"].ToString();
                record.NHH1 = dr["NHH1"].ToString();
                record.NHH2 = dr["NHH2"].ToString();
                record.NHH3 = dr["NHH3"].ToString();
                record.NHH4 = dr["NHH4"].ToString();
                record.NHH5 = dr["NHH5"].ToString();
                record.NHH6 = dr["NHH6"].ToString();
                record.NHH7 = dr["NHH7"].ToString();
                record.NHH8 = dr["NHH8"].ToString();
                record.NHH9 = dr["NHH9"].ToString();
                record.NHH10 = dr["NHH10"].ToString();
                record.NCC1 = dr["NCC1"].ToString();
                record.NCC2 = dr["NCC2"].ToString();
                record.NCC3 = dr["NCC3"].ToString();
                record.NCC4 = dr["NCC4"].ToString();
                record.NCC5 = dr["NCC5"].ToString();
                record.NCC6 = dr["NCC6"].ToString();
                record.NCC7 = dr["NCC7"].ToString();
                record.NCC8 = dr["NCC8"].ToString();
                record.NCC9 = dr["NCC9"].ToString();
                record.NCC10 = dr["NCC10"].ToString();
                record.Exam = double.Parse(dr["Exam"].ToString());
                record.DExam = dr["DExam"].ToString();
                record.HWSum = double.Parse(dr["HWSum"].ToString());
                record.CLSum = double.Parse(dr["CLSum"].ToString());
                record.TotalSum = double.Parse(dr["TotalSum"].ToString());
                record.mony = (dr["mony"].ToString());
                record.dayleft = int.Parse(dr["dayleft"].ToString());
                record.rate = (dr["rate"].ToString());
                record.horizonscore = double.Parse(dr["horizon score"].ToString());
                record.notes = (dr["notes"].ToString());
                data.Add(record);
            }
            Close_sql();
            return data;
        }
        public List<apr_Data> GetAll_apr_Data()
        {
            List<apr_Data> data = new List<apr_Data>();
            Open_sql();
            cmd = new SqlCommand("SELECT * FROM [dbo].[apr_Data]", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                apr_Data record = new apr_Data();
                record.ID = dr["ID"].ToString();
                record.HW1 = double.Parse(dr["HW1"].ToString());
                record.HW2 = double.Parse(dr["HW2"].ToString());
                record.HW3 = double.Parse(dr["HW3"].ToString());
                record.HW4 = double.Parse(dr["HW4"].ToString());
                record.HW5 = double.Parse(dr["HW5"].ToString());
                record.HW6 = double.Parse(dr["HW6"].ToString());
                record.HW7 = double.Parse(dr["HW7"].ToString());
                record.HW8 = double.Parse(dr["HW8"].ToString());
                record.HW9 = double.Parse(dr["HW9"].ToString());
                record.HW10 = double.Parse(dr["HW10"].ToString());
                record.CL1 = double.Parse(dr["CL1"].ToString());
                record.CL2 = double.Parse(dr["CL2"].ToString());
                record.CL3 = double.Parse(dr["CL3"].ToString());
                record.CL4 = double.Parse(dr["CL4"].ToString());
                record.CL5 = double.Parse(dr["CL5"].ToString());
                record.CL6 = double.Parse(dr["CL6"].ToString());
                record.CL7 = double.Parse(dr["CL7"].ToString());
                record.CL8 = double.Parse(dr["CL8"].ToString());
                record.CL9 = double.Parse(dr["CL9"].ToString());
                record.CL10 = double.Parse(dr["CL10"].ToString());
                record.DH1 = dr["DH1"].ToString();
                record.DH2 = dr["DH2"].ToString();
                record.DH3 = dr["DH3"].ToString();
                record.DH4 = dr["DH4"].ToString();
                record.DH5 = dr["DH5"].ToString();
                record.DH6 = dr["DH6"].ToString();
                record.DH7 = dr["DH7"].ToString();
                record.DH8 = dr["DH8"].ToString();
                record.DH9 = dr["DH9"].ToString();
                record.DH10 = dr["DH10"].ToString();
                record.DC1 = dr["DC1"].ToString();
                record.DC2 = dr["DC2"].ToString();
                record.DC3 = dr["DC3"].ToString();
                record.DC4 = dr["DC4"].ToString();
                record.DC5 = dr["DC5"].ToString();
                record.DC6 = dr["DC6"].ToString();
                record.DC7 = dr["DC7"].ToString();
                record.DC8 = dr["DC8"].ToString();
                record.DC9 = dr["DC9"].ToString();
                record.DC10 = dr["DC10"].ToString();
                record.NH1 = dr["NH1"].ToString();
                record.NH2 = dr["NH2"].ToString();
                record.NH3 = dr["NH3"].ToString();
                record.NH4 = dr["NH4"].ToString();
                record.NH5 = dr["NH5"].ToString();
                record.NH6 = dr["NH6"].ToString();
                record.NH7 = dr["NH7"].ToString();
                record.NH8 = dr["NH8"].ToString();
                record.NH9 = dr["NH9"].ToString();
                record.NH10 = dr["NH10"].ToString();
                record.NC1 = dr["NC1"].ToString();
                record.NC2 = dr["NC2"].ToString();
                record.NC3 = dr["NC3"].ToString();
                record.NC4 = dr["NC4"].ToString();
                record.NC5 = dr["NC5"].ToString();
                record.NC6 = dr["NC6"].ToString();
                record.NC7 = dr["NC7"].ToString();
                record.NC8 = dr["NC8"].ToString();
                record.NC9 = dr["NC9"].ToString();
                record.NC10 = dr["NC10"].ToString();
                record.NHH1 = dr["NHH1"].ToString();
                record.NHH2 = dr["NHH2"].ToString();
                record.NHH3 = dr["NHH3"].ToString();
                record.NHH4 = dr["NHH4"].ToString();
                record.NHH5 = dr["NHH5"].ToString();
                record.NHH6 = dr["NHH6"].ToString();
                record.NHH7 = dr["NHH7"].ToString();
                record.NHH8 = dr["NHH8"].ToString();
                record.NHH9 = dr["NHH9"].ToString();
                record.NHH10 = dr["NHH10"].ToString();
                record.NCC1 = dr["NCC1"].ToString();
                record.NCC2 = dr["NCC2"].ToString();
                record.NCC3 = dr["NCC3"].ToString();
                record.NCC4 = dr["NCC4"].ToString();
                record.NCC5 = dr["NCC5"].ToString();
                record.NCC6 = dr["NCC6"].ToString();
                record.NCC7 = dr["NCC7"].ToString();
                record.NCC8 = dr["NCC8"].ToString();
                record.NCC9 = dr["NCC9"].ToString();
                record.NCC10 = dr["NCC10"].ToString();
                record.Exam = double.Parse(dr["Exam"].ToString());
                record.DExam = dr["DExam"].ToString();
                record.HWSum = double.Parse(dr["HWSum"].ToString());
                record.CLSum = double.Parse(dr["CLSum"].ToString());
                record.TotalSum = double.Parse(dr["TotalSum"].ToString());
                record.mony = (dr["mony"].ToString());
                record.dayleft = int.Parse(dr["dayleft"].ToString());
                record.rate = (dr["rate"].ToString());
                record.horizonscore = double.Parse(dr["horizon score"].ToString());
                record.notes = (dr["notes"].ToString());
                data.Add(record);
            }
            Close_sql();
            return data;
        }
        public List<may_Data> GetAll_may_Data()
        {
            List<may_Data> data = new List<may_Data>();
            Open_sql();
            cmd = new SqlCommand("SELECT * FROM [dbo].[may_Data]", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                may_Data record = new may_Data();
                record.ID = dr["ID"].ToString();
                record.HW1 = double.Parse(dr["HW1"].ToString());
                record.HW2 = double.Parse(dr["HW2"].ToString());
                record.HW3 = double.Parse(dr["HW3"].ToString());
                record.HW4 = double.Parse(dr["HW4"].ToString());
                record.HW5 = double.Parse(dr["HW5"].ToString());
                record.HW6 = double.Parse(dr["HW6"].ToString());
                record.HW7 = double.Parse(dr["HW7"].ToString());
                record.HW8 = double.Parse(dr["HW8"].ToString());
                record.HW9 = double.Parse(dr["HW9"].ToString());
                record.HW10 = double.Parse(dr["HW10"].ToString());
                record.CL1 = double.Parse(dr["CL1"].ToString());
                record.CL2 = double.Parse(dr["CL2"].ToString());
                record.CL3 = double.Parse(dr["CL3"].ToString());
                record.CL4 = double.Parse(dr["CL4"].ToString());
                record.CL5 = double.Parse(dr["CL5"].ToString());
                record.CL6 = double.Parse(dr["CL6"].ToString());
                record.CL7 = double.Parse(dr["CL7"].ToString());
                record.CL8 = double.Parse(dr["CL8"].ToString());
                record.CL9 = double.Parse(dr["CL9"].ToString());
                record.CL10 = double.Parse(dr["CL10"].ToString());
                record.DH1 = dr["DH1"].ToString();
                record.DH2 = dr["DH2"].ToString();
                record.DH3 = dr["DH3"].ToString();
                record.DH4 = dr["DH4"].ToString();
                record.DH5 = dr["DH5"].ToString();
                record.DH6 = dr["DH6"].ToString();
                record.DH7 = dr["DH7"].ToString();
                record.DH8 = dr["DH8"].ToString();
                record.DH9 = dr["DH9"].ToString();
                record.DH10 = dr["DH10"].ToString();
                record.DC1 = dr["DC1"].ToString();
                record.DC2 = dr["DC2"].ToString();
                record.DC3 = dr["DC3"].ToString();
                record.DC4 = dr["DC4"].ToString();
                record.DC5 = dr["DC5"].ToString();
                record.DC6 = dr["DC6"].ToString();
                record.DC7 = dr["DC7"].ToString();
                record.DC8 = dr["DC8"].ToString();
                record.DC9 = dr["DC9"].ToString();
                record.DC10 = dr["DC10"].ToString();
                record.NH1 = dr["NH1"].ToString();
                record.NH2 = dr["NH2"].ToString();
                record.NH3 = dr["NH3"].ToString();
                record.NH4 = dr["NH4"].ToString();
                record.NH5 = dr["NH5"].ToString();
                record.NH6 = dr["NH6"].ToString();
                record.NH7 = dr["NH7"].ToString();
                record.NH8 = dr["NH8"].ToString();
                record.NH9 = dr["NH9"].ToString();
                record.NH10 = dr["NH10"].ToString();
                record.NC1 = dr["NC1"].ToString();
                record.NC2 = dr["NC2"].ToString();
                record.NC3 = dr["NC3"].ToString();
                record.NC4 = dr["NC4"].ToString();
                record.NC5 = dr["NC5"].ToString();
                record.NC6 = dr["NC6"].ToString();
                record.NC7 = dr["NC7"].ToString();
                record.NC8 = dr["NC8"].ToString();
                record.NC9 = dr["NC9"].ToString();
                record.NC10 = dr["NC10"].ToString();
                record.NHH1 = dr["NHH1"].ToString();
                record.NHH2 = dr["NHH2"].ToString();
                record.NHH3 = dr["NHH3"].ToString();
                record.NHH4 = dr["NHH4"].ToString();
                record.NHH5 = dr["NHH5"].ToString();
                record.NHH6 = dr["NHH6"].ToString();
                record.NHH7 = dr["NHH7"].ToString();
                record.NHH8 = dr["NHH8"].ToString();
                record.NHH9 = dr["NHH9"].ToString();
                record.NHH10 = dr["NHH10"].ToString();
                record.NCC1 = dr["NCC1"].ToString();
                record.NCC2 = dr["NCC2"].ToString();
                record.NCC3 = dr["NCC3"].ToString();
                record.NCC4 = dr["NCC4"].ToString();
                record.NCC5 = dr["NCC5"].ToString();
                record.NCC6 = dr["NCC6"].ToString();
                record.NCC7 = dr["NCC7"].ToString();
                record.NCC8 = dr["NCC8"].ToString();
                record.NCC9 = dr["NCC9"].ToString();
                record.NCC10 = dr["NCC10"].ToString();
                record.Exam = double.Parse(dr["Exam"].ToString());
                record.DExam = dr["DExam"].ToString();
                record.HWSum = double.Parse(dr["HWSum"].ToString());
                record.CLSum = double.Parse(dr["CLSum"].ToString());
                record.TotalSum = double.Parse(dr["TotalSum"].ToString());
                record.mony = (dr["mony"].ToString());
                record.dayleft = int.Parse(dr["dayleft"].ToString());
                record.rate = (dr["rate"].ToString());
                record.horizonscore = double.Parse(dr["horizon score"].ToString());
                record.notes = (dr["notes"].ToString());
                data.Add(record);
            }
            Close_sql();
            return data;
        }
        public List<jun_Data> GetAll_jun_Data()
        {
            List<jun_Data> data = new List<jun_Data>();
            Open_sql();
            cmd = new SqlCommand("SELECT * FROM [dbo].[jun_Data]", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                jun_Data record = new jun_Data();
                record.ID = dr["ID"].ToString();
                record.HW1 = double.Parse(dr["HW1"].ToString());
                record.HW2 = double.Parse(dr["HW2"].ToString());
                record.HW3 = double.Parse(dr["HW3"].ToString());
                record.HW4 = double.Parse(dr["HW4"].ToString());
                record.HW5 = double.Parse(dr["HW5"].ToString());
                record.HW6 = double.Parse(dr["HW6"].ToString());
                record.HW7 = double.Parse(dr["HW7"].ToString());
                record.HW8 = double.Parse(dr["HW8"].ToString());
                record.HW9 = double.Parse(dr["HW9"].ToString());
                record.HW10 = double.Parse(dr["HW10"].ToString());
                record.CL1 = double.Parse(dr["CL1"].ToString());
                record.CL2 = double.Parse(dr["CL2"].ToString());
                record.CL3 = double.Parse(dr["CL3"].ToString());
                record.CL4 = double.Parse(dr["CL4"].ToString());
                record.CL5 = double.Parse(dr["CL5"].ToString());
                record.CL6 = double.Parse(dr["CL6"].ToString());
                record.CL7 = double.Parse(dr["CL7"].ToString());
                record.CL8 = double.Parse(dr["CL8"].ToString());
                record.CL9 = double.Parse(dr["CL9"].ToString());
                record.CL10 = double.Parse(dr["CL10"].ToString());
                record.DH1 = dr["DH1"].ToString();
                record.DH2 = dr["DH2"].ToString();
                record.DH3 = dr["DH3"].ToString();
                record.DH4 = dr["DH4"].ToString();
                record.DH5 = dr["DH5"].ToString();
                record.DH6 = dr["DH6"].ToString();
                record.DH7 = dr["DH7"].ToString();
                record.DH8 = dr["DH8"].ToString();
                record.DH9 = dr["DH9"].ToString();
                record.DH10 = dr["DH10"].ToString();
                record.DC1 = dr["DC1"].ToString();
                record.DC2 = dr["DC2"].ToString();
                record.DC3 = dr["DC3"].ToString();
                record.DC4 = dr["DC4"].ToString();
                record.DC5 = dr["DC5"].ToString();
                record.DC6 = dr["DC6"].ToString();
                record.DC7 = dr["DC7"].ToString();
                record.DC8 = dr["DC8"].ToString();
                record.DC9 = dr["DC9"].ToString();
                record.DC10 = dr["DC10"].ToString();
                record.NH1 = dr["NH1"].ToString();
                record.NH2 = dr["NH2"].ToString();
                record.NH3 = dr["NH3"].ToString();
                record.NH4 = dr["NH4"].ToString();
                record.NH5 = dr["NH5"].ToString();
                record.NH6 = dr["NH6"].ToString();
                record.NH7 = dr["NH7"].ToString();
                record.NH8 = dr["NH8"].ToString();
                record.NH9 = dr["NH9"].ToString();
                record.NH10 = dr["NH10"].ToString();
                record.NC1 = dr["NC1"].ToString();
                record.NC2 = dr["NC2"].ToString();
                record.NC3 = dr["NC3"].ToString();
                record.NC4 = dr["NC4"].ToString();
                record.NC5 = dr["NC5"].ToString();
                record.NC6 = dr["NC6"].ToString();
                record.NC7 = dr["NC7"].ToString();
                record.NC8 = dr["NC8"].ToString();
                record.NC9 = dr["NC9"].ToString();
                record.NC10 = dr["NC10"].ToString();
                record.NHH1 = dr["NHH1"].ToString();
                record.NHH2 = dr["NHH2"].ToString();
                record.NHH3 = dr["NHH3"].ToString();
                record.NHH4 = dr["NHH4"].ToString();
                record.NHH5 = dr["NHH5"].ToString();
                record.NHH6 = dr["NHH6"].ToString();
                record.NHH7 = dr["NHH7"].ToString();
                record.NHH8 = dr["NHH8"].ToString();
                record.NHH9 = dr["NHH9"].ToString();
                record.NHH10 = dr["NHH10"].ToString();
                record.NCC1 = dr["NCC1"].ToString();
                record.NCC2 = dr["NCC2"].ToString();
                record.NCC3 = dr["NCC3"].ToString();
                record.NCC4 = dr["NCC4"].ToString();
                record.NCC5 = dr["NCC5"].ToString();
                record.NCC6 = dr["NCC6"].ToString();
                record.NCC7 = dr["NCC7"].ToString();
                record.NCC8 = dr["NCC8"].ToString();
                record.NCC9 = dr["NCC9"].ToString();
                record.NCC10 = dr["NCC10"].ToString();
                record.Exam = double.Parse(dr["Exam"].ToString());
                record.DExam = dr["DExam"].ToString();
                record.HWSum = double.Parse(dr["HWSum"].ToString());
                record.CLSum = double.Parse(dr["CLSum"].ToString());
                record.TotalSum = double.Parse(dr["TotalSum"].ToString());
                record.mony = (dr["mony"].ToString());
                record.dayleft = int.Parse(dr["dayleft"].ToString());
                record.rate = (dr["rate"].ToString());
                record.horizonscore = double.Parse(dr["horizon score"].ToString());
                record.notes = (dr["notes"].ToString());
                data.Add(record);
            }
            Close_sql();
            return data;
        }
        public List<jul_Data> GetAll_jul_Data()
        {
            List<jul_Data> data = new List<jul_Data>();
            Open_sql();
            cmd = new SqlCommand("SELECT * FROM [dbo].[jul_Data]", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                jul_Data record = new jul_Data();
                record.ID = dr["ID"].ToString();
                record.HW1 = double.Parse(dr["HW1"].ToString());
                record.HW2 = double.Parse(dr["HW2"].ToString());
                record.HW3 = double.Parse(dr["HW3"].ToString());
                record.HW4 = double.Parse(dr["HW4"].ToString());
                record.HW5 = double.Parse(dr["HW5"].ToString());
                record.HW6 = double.Parse(dr["HW6"].ToString());
                record.HW7 = double.Parse(dr["HW7"].ToString());
                record.HW8 = double.Parse(dr["HW8"].ToString());
                record.HW9 = double.Parse(dr["HW9"].ToString());
                record.HW10 = double.Parse(dr["HW10"].ToString());
                record.CL1 = double.Parse(dr["CL1"].ToString());
                record.CL2 = double.Parse(dr["CL2"].ToString());
                record.CL3 = double.Parse(dr["CL3"].ToString());
                record.CL4 = double.Parse(dr["CL4"].ToString());
                record.CL5 = double.Parse(dr["CL5"].ToString());
                record.CL6 = double.Parse(dr["CL6"].ToString());
                record.CL7 = double.Parse(dr["CL7"].ToString());
                record.CL8 = double.Parse(dr["CL8"].ToString());
                record.CL9 = double.Parse(dr["CL9"].ToString());
                record.CL10 = double.Parse(dr["CL10"].ToString());
                record.DH1 = dr["DH1"].ToString();
                record.DH2 = dr["DH2"].ToString();
                record.DH3 = dr["DH3"].ToString();
                record.DH4 = dr["DH4"].ToString();
                record.DH5 = dr["DH5"].ToString();
                record.DH6 = dr["DH6"].ToString();
                record.DH7 = dr["DH7"].ToString();
                record.DH8 = dr["DH8"].ToString();
                record.DH9 = dr["DH9"].ToString();
                record.DH10 = dr["DH10"].ToString();
                record.DC1 = dr["DC1"].ToString();
                record.DC2 = dr["DC2"].ToString();
                record.DC3 = dr["DC3"].ToString();
                record.DC4 = dr["DC4"].ToString();
                record.DC5 = dr["DC5"].ToString();
                record.DC6 = dr["DC6"].ToString();
                record.DC7 = dr["DC7"].ToString();
                record.DC8 = dr["DC8"].ToString();
                record.DC9 = dr["DC9"].ToString();
                record.DC10 = dr["DC10"].ToString();
                record.NH1 = dr["NH1"].ToString();
                record.NH2 = dr["NH2"].ToString();
                record.NH3 = dr["NH3"].ToString();
                record.NH4 = dr["NH4"].ToString();
                record.NH5 = dr["NH5"].ToString();
                record.NH6 = dr["NH6"].ToString();
                record.NH7 = dr["NH7"].ToString();
                record.NH8 = dr["NH8"].ToString();
                record.NH9 = dr["NH9"].ToString();
                record.NH10 = dr["NH10"].ToString();
                record.NC1 = dr["NC1"].ToString();
                record.NC2 = dr["NC2"].ToString();
                record.NC3 = dr["NC3"].ToString();
                record.NC4 = dr["NC4"].ToString();
                record.NC5 = dr["NC5"].ToString();
                record.NC6 = dr["NC6"].ToString();
                record.NC7 = dr["NC7"].ToString();
                record.NC8 = dr["NC8"].ToString();
                record.NC9 = dr["NC9"].ToString();
                record.NC10 = dr["NC10"].ToString();
                record.NHH1 = dr["NHH1"].ToString();
                record.NHH2 = dr["NHH2"].ToString();
                record.NHH3 = dr["NHH3"].ToString();
                record.NHH4 = dr["NHH4"].ToString();
                record.NHH5 = dr["NHH5"].ToString();
                record.NHH6 = dr["NHH6"].ToString();
                record.NHH7 = dr["NHH7"].ToString();
                record.NHH8 = dr["NHH8"].ToString();
                record.NHH9 = dr["NHH9"].ToString();
                record.NHH10 = dr["NHH10"].ToString();
                record.NCC1 = dr["NCC1"].ToString();
                record.NCC2 = dr["NCC2"].ToString();
                record.NCC3 = dr["NCC3"].ToString();
                record.NCC4 = dr["NCC4"].ToString();
                record.NCC5 = dr["NCC5"].ToString();
                record.NCC6 = dr["NCC6"].ToString();
                record.NCC7 = dr["NCC7"].ToString();
                record.NCC8 = dr["NCC8"].ToString();
                record.NCC9 = dr["NCC9"].ToString();
                record.NCC10 = dr["NCC10"].ToString();
                record.Exam = double.Parse(dr["Exam"].ToString());
                record.DExam = dr["DExam"].ToString();
                record.HWSum = double.Parse(dr["HWSum"].ToString());
                record.CLSum = double.Parse(dr["CLSum"].ToString());
                record.TotalSum = double.Parse(dr["TotalSum"].ToString());
                record.mony = (dr["mony"].ToString());
                record.dayleft = int.Parse(dr["dayleft"].ToString());
                record.rate = (dr["rate"].ToString());
                record.horizonscore = double.Parse(dr["horizon score"].ToString());
                record.notes = (dr["notes"].ToString());
                data.Add(record);
            }
            Close_sql();
            return data;
        }
        public List<aug_Data> GetAll_aug_Data()
        {
            List<aug_Data> data = new List<aug_Data>();
            Open_sql();
            cmd = new SqlCommand("SELECT * FROM [dbo].[aug_Data]", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                aug_Data record = new aug_Data();
                record.ID = dr["ID"].ToString();
                record.HW1 = double.Parse(dr["HW1"].ToString());
                record.HW2 = double.Parse(dr["HW2"].ToString());
                record.HW3 = double.Parse(dr["HW3"].ToString());
                record.HW4 = double.Parse(dr["HW4"].ToString());
                record.HW5 = double.Parse(dr["HW5"].ToString());
                record.HW6 = double.Parse(dr["HW6"].ToString());
                record.HW7 = double.Parse(dr["HW7"].ToString());
                record.HW8 = double.Parse(dr["HW8"].ToString());
                record.HW9 = double.Parse(dr["HW9"].ToString());
                record.HW10 = double.Parse(dr["HW10"].ToString());
                record.CL1 = double.Parse(dr["CL1"].ToString());
                record.CL2 = double.Parse(dr["CL2"].ToString());
                record.CL3 = double.Parse(dr["CL3"].ToString());
                record.CL4 = double.Parse(dr["CL4"].ToString());
                record.CL5 = double.Parse(dr["CL5"].ToString());
                record.CL6 = double.Parse(dr["CL6"].ToString());
                record.CL7 = double.Parse(dr["CL7"].ToString());
                record.CL8 = double.Parse(dr["CL8"].ToString());
                record.CL9 = double.Parse(dr["CL9"].ToString());
                record.CL10 = double.Parse(dr["CL10"].ToString());
                record.DH1 = dr["DH1"].ToString();
                record.DH2 = dr["DH2"].ToString();
                record.DH3 = dr["DH3"].ToString();
                record.DH4 = dr["DH4"].ToString();
                record.DH5 = dr["DH5"].ToString();
                record.DH6 = dr["DH6"].ToString();
                record.DH7 = dr["DH7"].ToString();
                record.DH8 = dr["DH8"].ToString();
                record.DH9 = dr["DH9"].ToString();
                record.DH10 = dr["DH10"].ToString();
                record.DC1 = dr["DC1"].ToString();
                record.DC2 = dr["DC2"].ToString();
                record.DC3 = dr["DC3"].ToString();
                record.DC4 = dr["DC4"].ToString();
                record.DC5 = dr["DC5"].ToString();
                record.DC6 = dr["DC6"].ToString();
                record.DC7 = dr["DC7"].ToString();
                record.DC8 = dr["DC8"].ToString();
                record.DC9 = dr["DC9"].ToString();
                record.DC10 = dr["DC10"].ToString();
                record.NH1 = dr["NH1"].ToString();
                record.NH2 = dr["NH2"].ToString();
                record.NH3 = dr["NH3"].ToString();
                record.NH4 = dr["NH4"].ToString();
                record.NH5 = dr["NH5"].ToString();
                record.NH6 = dr["NH6"].ToString();
                record.NH7 = dr["NH7"].ToString();
                record.NH8 = dr["NH8"].ToString();
                record.NH9 = dr["NH9"].ToString();
                record.NH10 = dr["NH10"].ToString();
                record.NC1 = dr["NC1"].ToString();
                record.NC2 = dr["NC2"].ToString();
                record.NC3 = dr["NC3"].ToString();
                record.NC4 = dr["NC4"].ToString();
                record.NC5 = dr["NC5"].ToString();
                record.NC6 = dr["NC6"].ToString();
                record.NC7 = dr["NC7"].ToString();
                record.NC8 = dr["NC8"].ToString();
                record.NC9 = dr["NC9"].ToString();
                record.NC10 = dr["NC10"].ToString();
                record.NHH1 = dr["NHH1"].ToString();
                record.NHH2 = dr["NHH2"].ToString();
                record.NHH3 = dr["NHH3"].ToString();
                record.NHH4 = dr["NHH4"].ToString();
                record.NHH5 = dr["NHH5"].ToString();
                record.NHH6 = dr["NHH6"].ToString();
                record.NHH7 = dr["NHH7"].ToString();
                record.NHH8 = dr["NHH8"].ToString();
                record.NHH9 = dr["NHH9"].ToString();
                record.NHH10 = dr["NHH10"].ToString();
                record.NCC1 = dr["NCC1"].ToString();
                record.NCC2 = dr["NCC2"].ToString();
                record.NCC3 = dr["NCC3"].ToString();
                record.NCC4 = dr["NCC4"].ToString();
                record.NCC5 = dr["NCC5"].ToString();
                record.NCC6 = dr["NCC6"].ToString();
                record.NCC7 = dr["NCC7"].ToString();
                record.NCC8 = dr["NCC8"].ToString();
                record.NCC9 = dr["NCC9"].ToString();
                record.NCC10 = dr["NCC10"].ToString();
                record.Exam = double.Parse(dr["Exam"].ToString());
                record.DExam = dr["DExam"].ToString();
                record.HWSum = double.Parse(dr["HWSum"].ToString());
                record.CLSum = double.Parse(dr["CLSum"].ToString());
                record.TotalSum = double.Parse(dr["TotalSum"].ToString());
                record.mony = (dr["mony"].ToString());
                record.dayleft = int.Parse(dr["dayleft"].ToString());
                record.rate = (dr["rate"].ToString());
                record.horizonscore = double.Parse(dr["horizon score"].ToString());
                record.notes = (dr["notes"].ToString());
                data.Add(record);
            }
            Close_sql();
            return data;
        }
        public List<sep_Data> GetAll_sep_Data()
        {
            List<sep_Data> data = new List<sep_Data>();
            Open_sql();
            cmd = new SqlCommand("SELECT * FROM [dbo].[sep_Data]", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                sep_Data record = new sep_Data();
                record.ID = dr["ID"].ToString();
                record.HW1 = double.Parse(dr["HW1"].ToString());
                record.HW2 = double.Parse(dr["HW2"].ToString());
                record.HW3 = double.Parse(dr["HW3"].ToString());
                record.HW4 = double.Parse(dr["HW4"].ToString());
                record.HW5 = double.Parse(dr["HW5"].ToString());
                record.HW6 = double.Parse(dr["HW6"].ToString());
                record.HW7 = double.Parse(dr["HW7"].ToString());
                record.HW8 = double.Parse(dr["HW8"].ToString());
                record.HW9 = double.Parse(dr["HW9"].ToString());
                record.HW10 = double.Parse(dr["HW10"].ToString());
                record.CL1 = double.Parse(dr["CL1"].ToString());
                record.CL2 = double.Parse(dr["CL2"].ToString());
                record.CL3 = double.Parse(dr["CL3"].ToString());
                record.CL4 = double.Parse(dr["CL4"].ToString());
                record.CL5 = double.Parse(dr["CL5"].ToString());
                record.CL6 = double.Parse(dr["CL6"].ToString());
                record.CL7 = double.Parse(dr["CL7"].ToString());
                record.CL8 = double.Parse(dr["CL8"].ToString());
                record.CL9 = double.Parse(dr["CL9"].ToString());
                record.CL10 = double.Parse(dr["CL10"].ToString());
                record.DH1 = dr["DH1"].ToString();
                record.DH2 = dr["DH2"].ToString();
                record.DH3 = dr["DH3"].ToString();
                record.DH4 = dr["DH4"].ToString();
                record.DH5 = dr["DH5"].ToString();
                record.DH6 = dr["DH6"].ToString();
                record.DH7 = dr["DH7"].ToString();
                record.DH8 = dr["DH8"].ToString();
                record.DH9 = dr["DH9"].ToString();
                record.DH10 = dr["DH10"].ToString();
                record.DC1 = dr["DC1"].ToString();
                record.DC2 = dr["DC2"].ToString();
                record.DC3 = dr["DC3"].ToString();
                record.DC4 = dr["DC4"].ToString();
                record.DC5 = dr["DC5"].ToString();
                record.DC6 = dr["DC6"].ToString();
                record.DC7 = dr["DC7"].ToString();
                record.DC8 = dr["DC8"].ToString();
                record.DC9 = dr["DC9"].ToString();
                record.DC10 = dr["DC10"].ToString();
                record.NH1 = dr["NH1"].ToString();
                record.NH2 = dr["NH2"].ToString();
                record.NH3 = dr["NH3"].ToString();
                record.NH4 = dr["NH4"].ToString();
                record.NH5 = dr["NH5"].ToString();
                record.NH6 = dr["NH6"].ToString();
                record.NH7 = dr["NH7"].ToString();
                record.NH8 = dr["NH8"].ToString();
                record.NH9 = dr["NH9"].ToString();
                record.NH10 = dr["NH10"].ToString();
                record.NC1 = dr["NC1"].ToString();
                record.NC2 = dr["NC2"].ToString();
                record.NC3 = dr["NC3"].ToString();
                record.NC4 = dr["NC4"].ToString();
                record.NC5 = dr["NC5"].ToString();
                record.NC6 = dr["NC6"].ToString();
                record.NC7 = dr["NC7"].ToString();
                record.NC8 = dr["NC8"].ToString();
                record.NC9 = dr["NC9"].ToString();
                record.NC10 = dr["NC10"].ToString();
                record.NHH1 = dr["NHH1"].ToString();
                record.NHH2 = dr["NHH2"].ToString();
                record.NHH3 = dr["NHH3"].ToString();
                record.NHH4 = dr["NHH4"].ToString();
                record.NHH5 = dr["NHH5"].ToString();
                record.NHH6 = dr["NHH6"].ToString();
                record.NHH7 = dr["NHH7"].ToString();
                record.NHH8 = dr["NHH8"].ToString();
                record.NHH9 = dr["NHH9"].ToString();
                record.NHH10 = dr["NHH10"].ToString();
                record.NCC1 = dr["NCC1"].ToString();
                record.NCC2 = dr["NCC2"].ToString();
                record.NCC3 = dr["NCC3"].ToString();
                record.NCC4 = dr["NCC4"].ToString();
                record.NCC5 = dr["NCC5"].ToString();
                record.NCC6 = dr["NCC6"].ToString();
                record.NCC7 = dr["NCC7"].ToString();
                record.NCC8 = dr["NCC8"].ToString();
                record.NCC9 = dr["NCC9"].ToString();
                record.NCC10 = dr["NCC10"].ToString();
                record.Exam = double.Parse(dr["Exam"].ToString());
                record.DExam = dr["DExam"].ToString();
                record.HWSum = double.Parse(dr["HWSum"].ToString());
                record.CLSum = double.Parse(dr["CLSum"].ToString());
                record.TotalSum = double.Parse(dr["TotalSum"].ToString());
                record.mony = (dr["mony"].ToString());
                record.dayleft = int.Parse(dr["dayleft"].ToString());
                record.rate = (dr["rate"].ToString());
                record.horizonscore = double.Parse(dr["horizon score"].ToString());
                record.notes = (dr["notes"].ToString());
                data.Add(record);
            }
            Close_sql();
            return data;
        }
        public List<oct_Data> GetAll_oct_Data()
        {
            List<oct_Data> data = new List<oct_Data>();
            Open_sql();
            cmd = new SqlCommand("SELECT * FROM [dbo].[oct_Data]", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                oct_Data record = new oct_Data();
                record.ID = dr["ID"].ToString();
                record.HW1 = double.Parse(dr["HW1"].ToString());
                record.HW2 = double.Parse(dr["HW2"].ToString());
                record.HW3 = double.Parse(dr["HW3"].ToString());
                record.HW4 = double.Parse(dr["HW4"].ToString());
                record.HW5 = double.Parse(dr["HW5"].ToString());
                record.HW6 = double.Parse(dr["HW6"].ToString());
                record.HW7 = double.Parse(dr["HW7"].ToString());
                record.HW8 = double.Parse(dr["HW8"].ToString());
                record.HW9 = double.Parse(dr["HW9"].ToString());
                record.HW10 = double.Parse(dr["HW10"].ToString());
                record.CL1 = double.Parse(dr["CL1"].ToString());
                record.CL2 = double.Parse(dr["CL2"].ToString());
                record.CL3 = double.Parse(dr["CL3"].ToString());
                record.CL4 = double.Parse(dr["CL4"].ToString());
                record.CL5 = double.Parse(dr["CL5"].ToString());
                record.CL6 = double.Parse(dr["CL6"].ToString());
                record.CL7 = double.Parse(dr["CL7"].ToString());
                record.CL8 = double.Parse(dr["CL8"].ToString());
                record.CL9 = double.Parse(dr["CL9"].ToString());
                record.CL10 = double.Parse(dr["CL10"].ToString());
                record.DH1 = dr["DH1"].ToString();
                record.DH2 = dr["DH2"].ToString();
                record.DH3 = dr["DH3"].ToString();
                record.DH4 = dr["DH4"].ToString();
                record.DH5 = dr["DH5"].ToString();
                record.DH6 = dr["DH6"].ToString();
                record.DH7 = dr["DH7"].ToString();
                record.DH8 = dr["DH8"].ToString();
                record.DH9 = dr["DH9"].ToString();
                record.DH10 = dr["DH10"].ToString();
                record.DC1 = dr["DC1"].ToString();
                record.DC2 = dr["DC2"].ToString();
                record.DC3 = dr["DC3"].ToString();
                record.DC4 = dr["DC4"].ToString();
                record.DC5 = dr["DC5"].ToString();
                record.DC6 = dr["DC6"].ToString();
                record.DC7 = dr["DC7"].ToString();
                record.DC8 = dr["DC8"].ToString();
                record.DC9 = dr["DC9"].ToString();
                record.DC10 = dr["DC10"].ToString();
                record.NH1 = dr["NH1"].ToString();
                record.NH2 = dr["NH2"].ToString();
                record.NH3 = dr["NH3"].ToString();
                record.NH4 = dr["NH4"].ToString();
                record.NH5 = dr["NH5"].ToString();
                record.NH6 = dr["NH6"].ToString();
                record.NH7 = dr["NH7"].ToString();
                record.NH8 = dr["NH8"].ToString();
                record.NH9 = dr["NH9"].ToString();
                record.NH10 = dr["NH10"].ToString();
                record.NC1 = dr["NC1"].ToString();
                record.NC2 = dr["NC2"].ToString();
                record.NC3 = dr["NC3"].ToString();
                record.NC4 = dr["NC4"].ToString();
                record.NC5 = dr["NC5"].ToString();
                record.NC6 = dr["NC6"].ToString();
                record.NC7 = dr["NC7"].ToString();
                record.NC8 = dr["NC8"].ToString();
                record.NC9 = dr["NC9"].ToString();
                record.NC10 = dr["NC10"].ToString();
                record.NHH1 = dr["NHH1"].ToString();
                record.NHH2 = dr["NHH2"].ToString();
                record.NHH3 = dr["NHH3"].ToString();
                record.NHH4 = dr["NHH4"].ToString();
                record.NHH5 = dr["NHH5"].ToString();
                record.NHH6 = dr["NHH6"].ToString();
                record.NHH7 = dr["NHH7"].ToString();
                record.NHH8 = dr["NHH8"].ToString();
                record.NHH9 = dr["NHH9"].ToString();
                record.NHH10 = dr["NHH10"].ToString();
                record.NCC1 = dr["NCC1"].ToString();
                record.NCC2 = dr["NCC2"].ToString();
                record.NCC3 = dr["NCC3"].ToString();
                record.NCC4 = dr["NCC4"].ToString();
                record.NCC5 = dr["NCC5"].ToString();
                record.NCC6 = dr["NCC6"].ToString();
                record.NCC7 = dr["NCC7"].ToString();
                record.NCC8 = dr["NCC8"].ToString();
                record.NCC9 = dr["NCC9"].ToString();
                record.NCC10 = dr["NCC10"].ToString();
                record.Exam = double.Parse(dr["Exam"].ToString());
                record.DExam = dr["DExam"].ToString();
                record.HWSum = double.Parse(dr["HWSum"].ToString());
                record.CLSum = double.Parse(dr["CLSum"].ToString());
                record.TotalSum = double.Parse(dr["TotalSum"].ToString());
                record.mony = (dr["mony"].ToString());
                record.dayleft = int.Parse(dr["dayleft"].ToString());
                record.rate = (dr["rate"].ToString());
                record.horizonscore = double.Parse(dr["horizon score"].ToString());
                record.notes = (dr["notes"].ToString());
                data.Add(record);
            }
            Close_sql();
            return data;
        }
        public List<nov_Data> GetAll_nov_Data()
        {
            List<nov_Data> data = new List<nov_Data>();
            Open_sql();
            cmd = new SqlCommand("SELECT * FROM [dbo].[nov_Data]", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                nov_Data record = new nov_Data();
                record.ID = dr["ID"].ToString();
                record.HW1 = double.Parse(dr["HW1"].ToString());
                record.HW2 = double.Parse(dr["HW2"].ToString());
                record.HW3 = double.Parse(dr["HW3"].ToString());
                record.HW4 = double.Parse(dr["HW4"].ToString());
                record.HW5 = double.Parse(dr["HW5"].ToString());
                record.HW6 = double.Parse(dr["HW6"].ToString());
                record.HW7 = double.Parse(dr["HW7"].ToString());
                record.HW8 = double.Parse(dr["HW8"].ToString());
                record.HW9 = double.Parse(dr["HW9"].ToString());
                record.HW10 = double.Parse(dr["HW10"].ToString());
                record.CL1 = double.Parse(dr["CL1"].ToString());
                record.CL2 = double.Parse(dr["CL2"].ToString());
                record.CL3 = double.Parse(dr["CL3"].ToString());
                record.CL4 = double.Parse(dr["CL4"].ToString());
                record.CL5 = double.Parse(dr["CL5"].ToString());
                record.CL6 = double.Parse(dr["CL6"].ToString());
                record.CL7 = double.Parse(dr["CL7"].ToString());
                record.CL8 = double.Parse(dr["CL8"].ToString());
                record.CL9 = double.Parse(dr["CL9"].ToString());
                record.CL10 = double.Parse(dr["CL10"].ToString());
                record.DH1 = dr["DH1"].ToString();
                record.DH2 = dr["DH2"].ToString();
                record.DH3 = dr["DH3"].ToString();
                record.DH4 = dr["DH4"].ToString();
                record.DH5 = dr["DH5"].ToString();
                record.DH6 = dr["DH6"].ToString();
                record.DH7 = dr["DH7"].ToString();
                record.DH8 = dr["DH8"].ToString();
                record.DH9 = dr["DH9"].ToString();
                record.DH10 = dr["DH10"].ToString();
                record.DC1 = dr["DC1"].ToString();
                record.DC2 = dr["DC2"].ToString();
                record.DC3 = dr["DC3"].ToString();
                record.DC4 = dr["DC4"].ToString();
                record.DC5 = dr["DC5"].ToString();
                record.DC6 = dr["DC6"].ToString();
                record.DC7 = dr["DC7"].ToString();
                record.DC8 = dr["DC8"].ToString();
                record.DC9 = dr["DC9"].ToString();
                record.DC10 = dr["DC10"].ToString();
                record.NH1 = dr["NH1"].ToString();
                record.NH2 = dr["NH2"].ToString();
                record.NH3 = dr["NH3"].ToString();
                record.NH4 = dr["NH4"].ToString();
                record.NH5 = dr["NH5"].ToString();
                record.NH6 = dr["NH6"].ToString();
                record.NH7 = dr["NH7"].ToString();
                record.NH8 = dr["NH8"].ToString();
                record.NH9 = dr["NH9"].ToString();
                record.NH10 = dr["NH10"].ToString();
                record.NC1 = dr["NC1"].ToString();
                record.NC2 = dr["NC2"].ToString();
                record.NC3 = dr["NC3"].ToString();
                record.NC4 = dr["NC4"].ToString();
                record.NC5 = dr["NC5"].ToString();
                record.NC6 = dr["NC6"].ToString();
                record.NC7 = dr["NC7"].ToString();
                record.NC8 = dr["NC8"].ToString();
                record.NC9 = dr["NC9"].ToString();
                record.NC10 = dr["NC10"].ToString();
                record.NHH1 = dr["NHH1"].ToString();
                record.NHH2 = dr["NHH2"].ToString();
                record.NHH3 = dr["NHH3"].ToString();
                record.NHH4 = dr["NHH4"].ToString();
                record.NHH5 = dr["NHH5"].ToString();
                record.NHH6 = dr["NHH6"].ToString();
                record.NHH7 = dr["NHH7"].ToString();
                record.NHH8 = dr["NHH8"].ToString();
                record.NHH9 = dr["NHH9"].ToString();
                record.NHH10 = dr["NHH10"].ToString();
                record.NCC1 = dr["NCC1"].ToString();
                record.NCC2 = dr["NCC2"].ToString();
                record.NCC3 = dr["NCC3"].ToString();
                record.NCC4 = dr["NCC4"].ToString();
                record.NCC5 = dr["NCC5"].ToString();
                record.NCC6 = dr["NCC6"].ToString();
                record.NCC7 = dr["NCC7"].ToString();
                record.NCC8 = dr["NCC8"].ToString();
                record.NCC9 = dr["NCC9"].ToString();
                record.NCC10 = dr["NCC10"].ToString();
                record.Exam = double.Parse(dr["Exam"].ToString());
                record.DExam = dr["DExam"].ToString();
                record.HWSum = double.Parse(dr["HWSum"].ToString());
                record.CLSum = double.Parse(dr["CLSum"].ToString());
                record.TotalSum = double.Parse(dr["TotalSum"].ToString());
                record.mony = (dr["mony"].ToString());
                record.dayleft = int.Parse(dr["dayleft"].ToString());
                record.rate = (dr["rate"].ToString());
                record.horizonscore = double.Parse(dr["horizon score"].ToString());
                record.notes = (dr["notes"].ToString());
                data.Add(record);
            }
            Close_sql();
            return data;
        }
        public List<dec_Data> GetAll_dec_Data()
        {
            List<dec_Data> data = new List<dec_Data>();
            Open_sql();
            cmd = new SqlCommand("SELECT * FROM [dbo].[dec_Data]", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                dec_Data record = new dec_Data();
                record.ID = dr["ID"].ToString();
                record.HW1 = double.Parse(dr["HW1"].ToString());
                record.HW2 = double.Parse(dr["HW2"].ToString());
                record.HW3 = double.Parse(dr["HW3"].ToString());
                record.HW4 = double.Parse(dr["HW4"].ToString());
                record.HW5 = double.Parse(dr["HW5"].ToString());
                record.HW6 = double.Parse(dr["HW6"].ToString());
                record.HW7 = double.Parse(dr["HW7"].ToString());
                record.HW8 = double.Parse(dr["HW8"].ToString());
                record.HW9 = double.Parse(dr["HW9"].ToString());
                record.HW10 = double.Parse(dr["HW10"].ToString());
                record.CL1 = double.Parse(dr["CL1"].ToString());
                record.CL2 = double.Parse(dr["CL2"].ToString());
                record.CL3 = double.Parse(dr["CL3"].ToString());
                record.CL4 = double.Parse(dr["CL4"].ToString());
                record.CL5 = double.Parse(dr["CL5"].ToString());
                record.CL6 = double.Parse(dr["CL6"].ToString());
                record.CL7 = double.Parse(dr["CL7"].ToString());
                record.CL8 = double.Parse(dr["CL8"].ToString());
                record.CL9 = double.Parse(dr["CL9"].ToString());
                record.CL10 = double.Parse(dr["CL10"].ToString());
                record.DH1 = dr["DH1"].ToString();
                record.DH2 = dr["DH2"].ToString();
                record.DH3 = dr["DH3"].ToString();
                record.DH4 = dr["DH4"].ToString();
                record.DH5 = dr["DH5"].ToString();
                record.DH6 = dr["DH6"].ToString();
                record.DH7 = dr["DH7"].ToString();
                record.DH8 = dr["DH8"].ToString();
                record.DH9 = dr["DH9"].ToString();
                record.DH10 = dr["DH10"].ToString();
                record.DC1 = dr["DC1"].ToString();
                record.DC2 = dr["DC2"].ToString();
                record.DC3 = dr["DC3"].ToString();
                record.DC4 = dr["DC4"].ToString();
                record.DC5 = dr["DC5"].ToString();
                record.DC6 = dr["DC6"].ToString();
                record.DC7 = dr["DC7"].ToString();
                record.DC8 = dr["DC8"].ToString();
                record.DC9 = dr["DC9"].ToString();
                record.DC10 = dr["DC10"].ToString();
                record.NH1 = dr["NH1"].ToString();
                record.NH2 = dr["NH2"].ToString();
                record.NH3 = dr["NH3"].ToString();
                record.NH4 = dr["NH4"].ToString();
                record.NH5 = dr["NH5"].ToString();
                record.NH6 = dr["NH6"].ToString();
                record.NH7 = dr["NH7"].ToString();
                record.NH8 = dr["NH8"].ToString();
                record.NH9 = dr["NH9"].ToString();
                record.NH10 = dr["NH10"].ToString();
                record.NC1 = dr["NC1"].ToString();
                record.NC2 = dr["NC2"].ToString();
                record.NC3 = dr["NC3"].ToString();
                record.NC4 = dr["NC4"].ToString();
                record.NC5 = dr["NC5"].ToString();
                record.NC6 = dr["NC6"].ToString();
                record.NC7 = dr["NC7"].ToString();
                record.NC8 = dr["NC8"].ToString();
                record.NC9 = dr["NC9"].ToString();
                record.NC10 = dr["NC10"].ToString();
                record.NHH1 = dr["NHH1"].ToString();
                record.NHH2 = dr["NHH2"].ToString();
                record.NHH3 = dr["NHH3"].ToString();
                record.NHH4 = dr["NHH4"].ToString();
                record.NHH5 = dr["NHH5"].ToString();
                record.NHH6 = dr["NHH6"].ToString();
                record.NHH7 = dr["NHH7"].ToString();
                record.NHH8 = dr["NHH8"].ToString();
                record.NHH9 = dr["NHH9"].ToString();
                record.NHH10 = dr["NHH10"].ToString();
                record.NCC1 = dr["NCC1"].ToString();
                record.NCC2 = dr["NCC2"].ToString();
                record.NCC3 = dr["NCC3"].ToString();
                record.NCC4 = dr["NCC4"].ToString();
                record.NCC5 = dr["NCC5"].ToString();
                record.NCC6 = dr["NCC6"].ToString();
                record.NCC7 = dr["NCC7"].ToString();
                record.NCC8 = dr["NCC8"].ToString();
                record.NCC9 = dr["NCC9"].ToString();
                record.NCC10 = dr["NCC10"].ToString();
                record.Exam = double.Parse(dr["Exam"].ToString());
                record.DExam = dr["DExam"].ToString();
                record.HWSum = double.Parse(dr["HWSum"].ToString());
                record.CLSum = double.Parse(dr["CLSum"].ToString());
                record.TotalSum = double.Parse(dr["TotalSum"].ToString());
                record.mony = (dr["mony"].ToString());
                record.dayleft = int.Parse(dr["dayleft"].ToString());
                record.rate = (dr["rate"].ToString());
                record.horizonscore = double.Parse(dr["horizon score"].ToString());
                record.notes = (dr["notes"].ToString());
                data.Add(record);
            }
            Close_sql();
            return data;
        }
        public List<Month_Data> GetAll_Month_Data(string Month)
        {
            List<Month_Data> data = new List<Month_Data>();
            Open_sql();
            cmd = new SqlCommand("SELECT * FROM [dbo].[" + Month + "_Data]", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Month_Data record = new Month_Data();
                record.ID = dr["ID"].ToString();
                record.HW1 = double.Parse(dr["HW1"].ToString());
                record.HW2 = double.Parse(dr["HW2"].ToString());
                record.HW3 = double.Parse(dr["HW3"].ToString());
                record.HW4 = double.Parse(dr["HW4"].ToString());
                record.HW5 = double.Parse(dr["HW5"].ToString());
                record.HW6 = double.Parse(dr["HW6"].ToString());
                record.HW7 = double.Parse(dr["HW7"].ToString());
                record.HW8 = double.Parse(dr["HW8"].ToString());
                record.HW9 = double.Parse(dr["HW9"].ToString());
                record.HW10 = double.Parse(dr["HW10"].ToString());
                record.CL1 = double.Parse(dr["CL1"].ToString());
                record.CL2 = double.Parse(dr["CL2"].ToString());
                record.CL3 = double.Parse(dr["CL3"].ToString());
                record.CL4 = double.Parse(dr["CL4"].ToString());
                record.CL5 = double.Parse(dr["CL5"].ToString());
                record.CL6 = double.Parse(dr["CL6"].ToString());
                record.CL7 = double.Parse(dr["CL7"].ToString());
                record.CL8 = double.Parse(dr["CL8"].ToString());
                record.CL9 = double.Parse(dr["CL9"].ToString());
                record.CL10 = double.Parse(dr["CL10"].ToString());
                record.DH1 = dr["DH1"].ToString();
                record.DH2 = dr["DH2"].ToString();
                record.DH3 = dr["DH3"].ToString();
                record.DH4 = dr["DH4"].ToString();
                record.DH5 = dr["DH5"].ToString();
                record.DH6 = dr["DH6"].ToString();
                record.DH7 = dr["DH7"].ToString();
                record.DH8 = dr["DH8"].ToString();
                record.DH9 = dr["DH9"].ToString();
                record.DH10 = dr["DH10"].ToString();
                record.DC1 = dr["DC1"].ToString();
                record.DC2 = dr["DC2"].ToString();
                record.DC3 = dr["DC3"].ToString();
                record.DC4 = dr["DC4"].ToString();
                record.DC5 = dr["DC5"].ToString();
                record.DC6 = dr["DC6"].ToString();
                record.DC7 = dr["DC7"].ToString();
                record.DC8 = dr["DC8"].ToString();
                record.DC9 = dr["DC9"].ToString();
                record.DC10 = dr["DC10"].ToString();
                record.NH1 = dr["NH1"].ToString();
                record.NH2 = dr["NH2"].ToString();
                record.NH3 = dr["NH3"].ToString();
                record.NH4 = dr["NH4"].ToString();
                record.NH5 = dr["NH5"].ToString();
                record.NH6 = dr["NH6"].ToString();
                record.NH7 = dr["NH7"].ToString();
                record.NH8 = dr["NH8"].ToString();
                record.NH9 = dr["NH9"].ToString();
                record.NH10 = dr["NH10"].ToString();
                record.NC1 = dr["NC1"].ToString();
                record.NC2 = dr["NC2"].ToString();
                record.NC3 = dr["NC3"].ToString();
                record.NC4 = dr["NC4"].ToString();
                record.NC5 = dr["NC5"].ToString();
                record.NC6 = dr["NC6"].ToString();
                record.NC7 = dr["NC7"].ToString();
                record.NC8 = dr["NC8"].ToString();
                record.NC9 = dr["NC9"].ToString();
                record.NC10 = dr["NC10"].ToString();
                record.NHH1 = dr["NHH1"].ToString();
                record.NHH2 = dr["NHH2"].ToString();
                record.NHH3 = dr["NHH3"].ToString();
                record.NHH4 = dr["NHH4"].ToString();
                record.NHH5 = dr["NHH5"].ToString();
                record.NHH6 = dr["NHH6"].ToString();
                record.NHH7 = dr["NHH7"].ToString();
                record.NHH8 = dr["NHH8"].ToString();
                record.NHH9 = dr["NHH9"].ToString();
                record.NHH10 = dr["NHH10"].ToString();
                record.NCC1 = dr["NCC1"].ToString();
                record.NCC2 = dr["NCC2"].ToString();
                record.NCC3 = dr["NCC3"].ToString();
                record.NCC4 = dr["NCC4"].ToString();
                record.NCC5 = dr["NCC5"].ToString();
                record.NCC6 = dr["NCC6"].ToString();
                record.NCC7 = dr["NCC7"].ToString();
                record.NCC8 = dr["NCC8"].ToString();
                record.NCC9 = dr["NCC9"].ToString();
                record.NCC10 = dr["NCC10"].ToString();
                record.Exam = double.Parse(dr["Exam"].ToString());
                record.DExam = dr["DExam"].ToString();
                record.HWSum = double.Parse(dr["HWSum"].ToString());
                record.CLSum = double.Parse(dr["CLSum"].ToString());
                record.TotalSum = double.Parse(dr["TotalSum"].ToString());
                record.mony = (dr["mony"].ToString());
                record.dayleft = int.Parse(dr["dayleft"].ToString());
                record.rate = (dr["rate"].ToString());
                record.horizonscore = double.Parse(dr["horizon score"].ToString());
                record.notes = (dr["notes"].ToString());
                data.Add(record);
            }
            Close_sql();
            return data;
        }
        #endregion
        #region sugdates
        public List<sugdates> GetAll_sugdates()
        {
            List<sugdates> data = new List<sugdates>();
            Open_sql();
            cmd = new SqlCommand("SELECT * FROM [dbo].[sugdates]", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                sugdates record = new sugdates();
                record.gid = dr["gid"].ToString();
                record.day = dr["day"].ToString();
                record.inn = dr["inn"].ToString();
                record.outt = dr["outt"].ToString();
                record.rday = dr["rday"].ToString();
                record.rin = dr["rin"].ToString();
                record.rout = dr["rout"].ToString();
                record.tyday = int.Parse(dr["tyday"].ToString());
                record.hall = dr["hall"].ToString();
                record.guide = dr["guide"].ToString();
                record.eval = dr["eval"].ToString();
                data.Add(record);
            }
            Close_sql();
            return data;
        }
        #endregion
        #region Groups_table_dates
        public List<Groups_table_dates> GetAll_Groups_table_dates()
        {
            List<Groups_table_dates> data = new List<Groups_table_dates>();
            Open_sql();
            cmd = new SqlCommand("SELECT * FROM [dbo].[Groups_table_dates]", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Groups_table_dates record = new Groups_table_dates();
                record.GroupName = dr["GroupName"].ToString();
                record.DayData = dr["DayData"].ToString();
                record.Enter = dr["Enter"].ToString();
                record.Out = dr["Out"].ToString();
                record.Holl = dr["Holl"].ToString();
                record.Guidid = dr["Guidid"].ToString();
                record.evalid = dr["evalid"].ToString();
                data.Add(record);
            }
            Close_sql();
            return data;
        }
        public int insert_Groups_table_dates(Groups_table_dates data)
        {
            int num = 0;
            Open_sql();
            cmd = new SqlCommand("insert into [dbo].[Groups_table_dates]  (GroupName,DayData,Enter,Out,Holl,Guidid,evalid) values(@GroupName,@DayData,@Enter,@Out,@Holl,@Guidid,@evalid)", sqlconn);
            cmd.Parameters.AddWithValue("@GroupName", data.GroupName);
            cmd.Parameters.AddWithValue("@DayData", data.DayData);
            cmd.Parameters.AddWithValue("@Enter", data.Enter);
            cmd.Parameters.AddWithValue("@Out", data.Out);
            cmd.Parameters.AddWithValue("@Holl", data.Holl);
            cmd.Parameters.AddWithValue("@Guidid", data.Guidid);
            cmd.Parameters.AddWithValue("@evalid", data.evalid);
            try
            {
                cmd.ExecuteNonQuery();
                num = 1;
            }
            catch
            {
                num = -1;
            }
            Close_sql();
            return num;
        }
        public int Update_Groups_table_dates(Groups_table_dates Data)
        {
            int num = 0;
            Open_sql();
            string command = "UPDATE [dbo].[Groups_table_dates] SET ";
            if (Data.DayData != null && Data.DayData != "")
                command += "[DayData] = @month,";
            if (Data.Enter != null && Data.Enter != "")
                command += "[Enter] = @Enter,";
            if (Data.Out != null && Data.Out != "")
                command += "[Out] = @Out,";
            if (Data.Guidid != null && Data.Guidid != "")
                command += "[Guidid] = @Guidid,";
            if (Data.evalid != null && Data.evalid != "")
                command += "[evalid] = @evalid,";
            command = command.Remove(command.Length - 1);
            command += " WHERE [GroupName]=@GroupName and [DayData]=@DayData";
            cmd = new SqlCommand(command, sqlconn);
            cmd.Parameters.AddWithValue("@GroupName", Data.GroupName);
            cmd.Parameters.AddWithValue("@DayData", Data.DayData);
            try
            {
                cmd.ExecuteNonQuery();
                num = 1;
            }
            catch
            {
                num = -1;
            }
            Close_sql();
            return num;
        }
        #endregion
        #region wstdataa
        public List<wstdataa> GetAll_wstdataa()
        {
            List<wstdataa> dat = new List<wstdataa>();
            Open_sql();
            cmd = new SqlCommand("select * from wstdataa", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                wstdataa record = new wstdataa();
                record.name = dr["name"].ToString();
                record.pphone = dr["pphone"].ToString();
                record.sphone = dr["sphone"].ToString();
                record.grade = dr["grade"].ToString();
                record.level = dr["level"].ToString();
                record.type = dr["type"].ToString();
                record.clasS = dr["clasS"].ToString();
                record.guid_note = dr["guid_note"].ToString();
                record.admin_note = dr["admin_note"].ToString();
                if (!string.IsNullOrEmpty(dr["periodic_exam"].ToString()))
                    record.periodic_exam = double.Parse(dr["periodic_exam"].ToString());
                dat.Add(record);
            }
            Close_sql();
            return dat;
        }
        public int Delete_wstdataa(wstdataa data)
        {
            int result = 0;
            Open_sql();
            cmd = new SqlCommand("DELETE FROM [dbo].[wstdataa] WHERE [name]=@name", sqlconn);
            cmd.Parameters.AddWithValue("@name", data.name);
            try
            {
                cmd.ExecuteNonQuery();
                result = 1;
            }
            catch
            {
                result = -1;
            }
            Close_sql();
            return result;
        }
        public int insert_wstdataa(wstdataa data)
        {
            int num = 0;
            Open_sql();
            cmd = new SqlCommand("INSERT INTO [dbo].[wstdataa] ([name],[pphone],[sphone],[grade],[level],[type],[class],[guid_note],[admin_note],[periodic_exam]) VALUES (@name,@pphone,@sphone,@grade,@level,@type,@class,@guid_note,@admin_note,@periodic_exam)", sqlconn);
            cmd.Parameters.AddWithValue("@name", data.name);
            cmd.Parameters.AddWithValue("@pphone", data.pphone);
            cmd.Parameters.AddWithValue("@sphone", data.sphone);
            cmd.Parameters.AddWithValue("@grade", data.grade);
            cmd.Parameters.AddWithValue("@level", data.level);
            cmd.Parameters.AddWithValue("@type", data.type);
            cmd.Parameters.AddWithValue("@class", data.clasS);
            cmd.Parameters.AddWithValue("@guid_note", data.guid_note);
            cmd.Parameters.AddWithValue("@admin_note", data.admin_note);
            cmd.Parameters.AddWithValue("@periodic_exam", data.periodic_exam);
            try
            {
                cmd.ExecuteNonQuery();
                num = 1;
            }
            catch
            {
                num = -1;
            }
            Close_sql();
            return num;
        }
        public int Update_wstdataa(wstdataa data)
        {
            int num = 0;
            Open_sql();
            cmd.Parameters.AddWithValue("@name", data.name);
            cmd.Parameters.AddWithValue("@guid_note", data.guid_note);
            cmd.Parameters.AddWithValue("@admin_note", data.admin_note);
            cmd.Connection = sqlconn;
            cmd.CommandText = "UPDATE [dbo].[wstdataa] SET [guid_note] = @guid_note,[admin_note] = @admin_note WHERE [name] =@name";
            try
            {
                cmd.ExecuteNonQuery();
                num = 1;
            }
            catch
            {
                num = -1;
            }
            Close_sql();
            return num;
        }
        #endregion
        #region add student
        public string[] GetIdToAddStudent(Add_Student Data)
        {
            string[] result = new string[2]; 
            int vl = 0;
            bool flag = true;
            var St_data = GetAll_ST_Data();
            string id = "", ty = "", gr = "", level = "";
            switch (Data.Leval)
            {
                case "Ready":
                    level = "3";
                    break;
                case "1st":
                    level = "2";
                    break;
                case "2nd":
                    level = "1";
                    break;
                case "3rd":
                    level = "3";
                    break;
                case "4Th":
                    level = "2";
                    break;
                case "5Th":
                    level = "1";
                    break;
                case "6Th":
                    level = "6";
                    break;
                case "7Th":
                    level = "5";
                    break;
                case "8Th":
                    level = "4";
                    break;
                case "9Th":
                    level = "3";
                    break;
                case "10Th":
                    level = "2";
                    break;
            }
            if (Data.Type == "لغات")
                ty = "e";
            else
                ty = "a";
            if (Data.Grade == "ثانوي")
                gr = "h";
            else if (Data.Grade == "اعدادي")
                gr = "g";
            else
                gr = "f";
            if (Data.Class == "A")
                vl = 1;
            else if (Data.Class == "B")
                vl = 21;
            else
                vl = 61;
            string lvl = "";
            if ( Data.ID!="")
            while (flag)
            {
                if (vl < 10)
                    lvl = "0" + vl;
                else
                    lvl = vl.ToString();
                id = level + gr + ty + lvl;
                if (St_data.FirstOrDefault(p => p.ID == id) == null)
                    flag = false;
                else
                    vl++;
            }
            result[0] = id;
            result[1] = level + gr + ty + Data.Class;
            return result;
        }
        public int Stored_Procedure_add_student(Add_Student Data)
        {
            int num = 0;
            Open_sql();
            cmd = new SqlCommand("Adding_student", sqlconn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@id", Data.ID);
            cmd.Parameters.AddWithValue("@name", Data.Name);
            cmd.Parameters.AddWithValue("@grade", Data.Grade);
            cmd.Parameters.AddWithValue("@level", Data.Leval);
            cmd.Parameters.AddWithValue("@class", Data.Class);
            cmd.Parameters.AddWithValue("@phone", Data.ST_Phone);
            cmd.Parameters.AddWithValue("@type", Data.Type);
            cmd.Parameters.AddWithValue("@phoneP", Data.parent_Phone);
            if (Data.Date != null)
                cmd.Parameters.AddWithValue("@date", Data.Date);
            else
                cmd.Parameters.AddWithValue("@date", "N");

            if (Data.num != null)
                cmd.Parameters.AddWithValue("@num", Data.num.Value);
            else
                cmd.Parameters.AddWithValue("@num", 0);

            if (Data.password != null)
                cmd.Parameters.AddWithValue("@pass", Data.password);
            else
                cmd.Parameters.AddWithValue("@pass", "N");

            if (Data.group != null)
                cmd.Parameters.AddWithValue("@group", Data.group);
            else
                cmd.Parameters.AddWithValue("@group", "N");

            if (Data.dayleft != null)
                cmd.Parameters.AddWithValue("@dayleft", Data.dayleft.Value);
            else
                cmd.Parameters.AddWithValue("@dayleft", "30");       
            try
            {
                cmd.ExecuteNonQuery();
                num = 1;
            }
            catch
            {
                num = -1;
            }
            Close_sql();
            return num;
        }
        #endregion
        #region FeesValue
        public List<FeesValue> GetAll_FeesValue()
        {
            List<FeesValue> all = new List<FeesValue>();
            Open_sql();
            cmd = new SqlCommand("select * from FeesValue", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                FeesValue re = new FeesValue();
                re.Grade = dr["Grade"].ToString();
                re.Value = int.Parse(dr["Value"].ToString());
                all.Add(re);
            }
            Close_sql();
            return all;
        }
        public int update_FeesValue(FeesValue zx)
        {
            int b = 0;
            Open_sql();
            cmd = new SqlCommand("Update FeesValue set Value =@as where Grade =@df", sqlconn);
            cmd.Parameters.AddWithValue("@as",zx.Value);
            cmd.Parameters.AddWithValue("@df",zx.Grade);
            try
            {
                cmd.ExecuteNonQuery();
                b = 1;
            }
            catch
            {
                b = -1;
            }
            Close_sql();
            return b;
        }
        #endregion
        #region free_spcial_fee
        public List<free_spcial_fee> GetAll_free_spcial_fee()
        {
            List<free_spcial_fee> all = new List<free_spcial_fee>();
            Open_sql();
            cmd = new SqlCommand("select * from free_spcial_fee", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                free_spcial_fee re = new free_spcial_fee();
                re.ID = dr["ID"].ToString();
                re.Name = dr["Name"].ToString();
                re.feevalue = int.Parse(dr["feevalue"].ToString());
                re.jan = int.Parse(dr["jan"].ToString());
                re.feb = int.Parse(dr["feb"].ToString());
                re.march = int.Parse(dr["march"].ToString());
                re.apr = int.Parse(dr["apr"].ToString());
                re.may = int.Parse(dr["may"].ToString());
                re.jun = int.Parse(dr["jun"].ToString());
                re.jul = int.Parse(dr["jul"].ToString());
                re.aug = int.Parse(dr["aug"].ToString());
                re.sep = int.Parse(dr["sep"].ToString());
                re.oct = int.Parse(dr["oct"].ToString());
                re.nov = int.Parse(dr["nov"].ToString());
                re.dec = int.Parse(dr["dec"].ToString());
                re.del = dr["del"].ToString();
                all.Add(re);
            }
            Close_sql();
            return all;
        }
        public int insert_free_spcial_fee(free_spcial_fee data)
        {
            int num = 0;
            Open_sql();
            cmd = new SqlCommand("insert into free_spcial_fee (ID , feevalue, Name) values ( @ID,@feevalue,@Name)", sqlconn);
            cmd.Parameters.AddWithValue("@ID", data.ID);
            cmd.Parameters.AddWithValue("@Name", data.Name);
            cmd.Parameters.AddWithValue("@feevalue", data.feevalue);
            try
            {
                cmd.ExecuteNonQuery();
                num = 1;
            }
            catch
            {
                num = -1;
            }
            Close_sql();
            return num;
        }
        public int update_free_spcial_fee(free_spcial_fee zx)
        {
            int b = 0;
            Open_sql();
            cmd = new SqlCommand("Update free_spcial_fee set feevalue =@as where ID =@df", sqlconn);
            cmd.Parameters.AddWithValue("@as", zx.feevalue);
            cmd.Parameters.AddWithValue("@df", zx.ID);
            try
            {
                cmd.ExecuteNonQuery();
                b = 1;
            }
            catch
            {
                b = -1;
            }
            Close_sql();
            return b;
        }
        #endregion
        #region Admins
        public List<Admins> GetAll_Admins()
        {
            List<Admins> all = new List<Admins>();
            Open_sql();
            cmd = new SqlCommand("select * from Admins", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Admins re = new Admins();
                re.ID = dr["ID"].ToString();
                re.pass = dr["pass"].ToString();
                re.Name = dr["Name"].ToString();
                re.type = dr["type"].ToString();
                re.salary = dr["salary"].ToString();
                re.time_work = dr["time_work"].ToString();
                re.spicial_GD = dr["spicial_GD"].ToString();
                all.Add(re);
            }
            Close_sql();
            return all;
        }
        public int insert_Admins(Admins data)
        {
            int num = 0;
            Open_sql();
            cmd = new SqlCommand("insert into Admins (ID , pass, Name,type) values ( @ID,@pass,@Name,@type)", sqlconn);
            cmd.Parameters.AddWithValue("@ID", data.ID);
            cmd.Parameters.AddWithValue("@Name", data.Name);
            cmd.Parameters.AddWithValue("@pass", data.pass);
            cmd.Parameters.AddWithValue("@type", data.type);
            try
            {
                cmd.ExecuteNonQuery();
                num = 1;
            }
            catch
            {
                num = -1;
            }
            Close_sql();
            return num;
        }
        public int update_Admins(Admins zx)
        {
            int b = 0;
            Open_sql();
            cmd = new SqlCommand("Update Admins set Name =@as where ID =@df", sqlconn);
            cmd.Parameters.AddWithValue("@as", zx.Name);
            cmd.Parameters.AddWithValue("@df", zx.ID);
            try
            {
                cmd.ExecuteNonQuery();
                b = 1;
            }
            catch
            {
                b = -1;
            }
            Close_sql();
            return b;
        }
        #endregion 
        #region finance
        public List<finance> GetAll_finance()
        {
            List<finance> all = new List<finance>();
            Open_sql();
            cmd = new SqlCommand("select * from finance", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                finance re = new finance();
                re.month = dr["month"].ToString();
                re.credit = dr["credit"].ToString();
                re.debt = dr["debt"].ToString();
                re.fees = dr["fees"].ToString();
                re.salary = dr["salary"].ToString();
                re.expenditure = dr["expenditure"].ToString();
                re.service = dr["service"].ToString();
                re.total = dr["total"].ToString();
                re.casee = dr["casee"].ToString();
                all.Add(re);
            }
            Close_sql();
            return all;
        }
        public int update_finance_credit(finance zx)
        {
            int b = 0;
            Open_sql();
            cmd = new SqlCommand("Update finance set credit =@as where month =@df", sqlconn);
            cmd.Parameters.AddWithValue("@as", zx.credit);
            cmd.Parameters.AddWithValue("@df", zx.month);
            try
            {
                cmd.ExecuteNonQuery();
                b = 1;
            }
            catch
            {
                b = -1;
            }
            Close_sql();
            return b;
        }
        public int update_finance_debt(finance zx)
        {
            int b = 0;
            Open_sql();
            cmd = new SqlCommand("Update finance set debt =@as where month =@df", sqlconn);
            cmd.Parameters.AddWithValue("@as", zx.debt);
            cmd.Parameters.AddWithValue("@df", zx.month);
            try
            {
                cmd.ExecuteNonQuery();
                b = 1;
            }
            catch
            {
                b = -1;
            }
            Close_sql();
            return b;
        }
        public int update_finance_fees(finance zx)
        {
            int b = 0;
            Open_sql();
            cmd = new SqlCommand("Update finance set fees =@as where month =@df", sqlconn);
            cmd.Parameters.AddWithValue("@as", zx.fees);
            cmd.Parameters.AddWithValue("@df", zx.month);
            try
            {
                cmd.ExecuteNonQuery();
                b = 1;
            }
            catch
            {
                b = -1;
            }
            Close_sql();
            return b;
        }
        public int update_finance_salary(finance zx)
        {
            int b = 0;
            Open_sql();
            cmd = new SqlCommand("Update finance set salary =@as where month =@df", sqlconn);
            cmd.Parameters.AddWithValue("@as", zx.salary);
            cmd.Parameters.AddWithValue("@df", zx.month);
            try
            {
                cmd.ExecuteNonQuery();
                b = 1;
            }
            catch
            {
                b = -1;
            }
            Close_sql();
            return b;
        }
        public int update_finance_expenditure(finance zx)
        {
            int b = 0;
            Open_sql();
            cmd = new SqlCommand("Update finance set expenditure =@as where month =@df", sqlconn);
            cmd.Parameters.AddWithValue("@as", zx.expenditure);
            cmd.Parameters.AddWithValue("@df", zx.month);
            try
            {
                cmd.ExecuteNonQuery();
                b = 1;
            }
            catch
            {
                b = -1;
            }
            Close_sql();
            return b;
        }
        public int update_finance_service(finance zx)
        {
            int b = 0;
            Open_sql();
            cmd = new SqlCommand("Update finance set service =@as where month =@df", sqlconn);
            cmd.Parameters.AddWithValue("@as", zx.service);
            cmd.Parameters.AddWithValue("@df", zx.month);
            try
            {
                cmd.ExecuteNonQuery();
                b = 1;
            }
            catch
            {
                b = -1;
            }
            Close_sql();
            return b;
        }
        public int update_finance_total(finance zx)
        {
            int b = 0;
            Open_sql();
            cmd = new SqlCommand("Update finance set total =@as where month =@df", sqlconn);
            cmd.Parameters.AddWithValue("@as", zx.total);
            cmd.Parameters.AddWithValue("@df", zx.month);
            try
            {
                cmd.ExecuteNonQuery();
                b = 1;
            }
            catch
            {
                b = -1;
            }
            Close_sql();
            return b;
        }
        public int update_finance_casee(finance zx)
        {
            int b = 0;
            Open_sql();
            cmd = new SqlCommand("Update finance set casee =@as where month =@df", sqlconn);
            cmd.Parameters.AddWithValue("@as", zx.casee);
            cmd.Parameters.AddWithValue("@df", zx.month);
            try
            {
                cmd.ExecuteNonQuery();
                b = 1;
            }
            catch
            {
                b = -1;
            }
            Close_sql();
            return b;
        }
        #endregion
        #region AdminfeeRule
        public List<AdminfeeRule> GetAll_AdminfeeRule()
        {
            List<AdminfeeRule> all = new List<AdminfeeRule>();
            Open_sql();
            cmd = new SqlCommand("select * from AdminfeeRule", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                AdminfeeRule re = new AdminfeeRule();
                re.ID = dr["ID"].ToString();
                re.note = dr["note"].ToString();
                re.vale = Convert.ToInt16(dr["vale"].ToString());
                re.date = dr["date"].ToString();
                re.form = dr["form"].ToString();
                re.discreption = dr["discreption"].ToString();
                all.Add(re);
            }
            Close_sql();
            return all;
        }
        public int insert_AdminfeeRule(AdminfeeRule data)
        {
            int num = 0;
            Open_sql();
            cmd = new SqlCommand("INSERT INTO [dbo].[AdminfeeRule]([note],[vale],[date],[ID],[form],[discreption])VALUES(@note,@vale,@date,@ID,@form,@discreption)", sqlconn);
            cmd.Parameters.AddWithValue("@ID", data.ID);
            cmd.Parameters.AddWithValue("@note", data.note);
            cmd.Parameters.AddWithValue("@vale", data.vale);
            cmd.Parameters.AddWithValue("@date", data.date);
            cmd.Parameters.AddWithValue("@form", data.form);
            cmd.Parameters.AddWithValue("@discreption", data.discreption);
            try
            {
                cmd.ExecuteNonQuery();
                num = 1;
            }
            catch
            {
                num = -1;
            }
            Close_sql();
            return num;
        }
        #endregion
        #region Special_fee
        public List<Special_fee> GetAll_Special_fee()
        {
            List<Special_fee> all = new List<Special_fee>();
            Open_sql();
            cmd = new SqlCommand("select * from Special_fee", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Special_fee re = new Special_fee();
                re.value = Convert.ToInt16( dr["value"].ToString());
                re.note = dr["note"].ToString();
                re.date = dr["date"].ToString();
                re.cases = dr["cases"].ToString();
                re.Financiar = dr["Financiar"].ToString();
                all.Add(re);
            }
            Close_sql();
            return all;
        }
        public int insert_Special_fee(Special_fee data)
        {
            int num = 0;
            Open_sql();
            cmd = new SqlCommand("INSERT INTO [dbo].[Special_fee]([value],[note],[date],[cases],[Financiar])VALUES(@value,@note,@date,@cases,@Financiar)", sqlconn);
            cmd.Parameters.AddWithValue("@value", data.value);
            cmd.Parameters.AddWithValue("@note", data.note);
            cmd.Parameters.AddWithValue("@date", data.date);
            cmd.Parameters.AddWithValue("@cases", data.cases);
            cmd.Parameters.AddWithValue("@Financiar", data.Financiar);
            try
            {
                cmd.ExecuteNonQuery();
                num = 1;
            }
            catch
            {
                num = -1;
            }
            Close_sql();
            return num;
        }
        #endregion 
        #region inspection
        public List<inspection> GetAll_inspection()
        {
            List<inspection> all = new List<inspection>();
            Open_sql();
            cmd = new SqlCommand("select * from inspection", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                inspection re = new inspection();
                re.ID = (dr["ID"].ToString());
                re.month = dr["month"].ToString();
                re.inc = Convert.ToInt16(dr["inc"].ToString());
                re.hard_total = double.Parse(dr["hard_total"].ToString());
                re.technician_total = double.Parse(dr["technician_total"].ToString());
                re.Problem_solve_total = double.Parse(dr["Problem_solve_total"].ToString());
                re.Class_management_total = double.Parse(dr["Class_management_total"].ToString());
                re.Time_Management_total = double.Parse(dr["Time_Management_total"].ToString());
                re.hard1 = double.Parse(dr["hard1"].ToString());
                re.technician1 = double.Parse(dr["technician1"].ToString());
                re.Problem_solve1 = double.Parse(dr["Problem_solve1"].ToString());
                re.Class_management1 = double.Parse(dr["Class_management1"].ToString());
                re.Time_Management1 = double.Parse(dr["Time_Management1"].ToString());
                re.note1 =(dr["note1"].ToString());
                re.date1 = (dr["date1"].ToString());
                re.hard2 = double.Parse(dr["hard2"].ToString());
                re.technician2 = double.Parse(dr["technician2"].ToString());
                re.Problem_solve2 = double.Parse(dr["Problem_solve2"].ToString());
                re.Class_management2 = double.Parse(dr["Class_management2"].ToString());
                re.Time_Management2 = double.Parse(dr["Time_Management2"].ToString());
                re.note2 = (dr["note2"].ToString());
                re.date2 = (dr["date2"].ToString());
                re.hard3 = double.Parse(dr["hard3"].ToString());
                re.technician3 = double.Parse(dr["technician3"].ToString());
                re.Problem_solve3 = double.Parse(dr["Problem_solve3"].ToString());
                re.Class_management3 = double.Parse(dr["Class_management3"].ToString());
                re.Time_Management3 = double.Parse(dr["Time_Management3"].ToString());
                re.note3 = (dr["note3"].ToString());
                re.date3 = (dr["date3"].ToString());
                re.hard4 = double.Parse(dr["hard4"].ToString());
                re.technician4 = double.Parse(dr["technician4"].ToString());
                re.Problem_solve4 = double.Parse(dr["Problem_solve4"].ToString());
                re.Class_management4 = double.Parse(dr["Class_management4"].ToString());
                re.Time_Management4 = double.Parse(dr["Time_Management4"].ToString());
                re.note4 = (dr["note4"].ToString());
                re.date4 = (dr["date4"].ToString());
                re.hard5 = double.Parse(dr["hard5"].ToString());
                re.technician5 = double.Parse(dr["technician5"].ToString());
                re.Problem_solve5 = double.Parse(dr["Problem_solve5"].ToString());
                re.Class_management5 = double.Parse(dr["Class_management5"].ToString());
                re.Time_Management5 = double.Parse(dr["Time_Management5"].ToString());
                re.note5 = (dr["note5"].ToString());
                re.date5 = (dr["date5"].ToString());
                re.hard6 = double.Parse(dr["hard6"].ToString());
                re.technician6 = double.Parse(dr["technician6"].ToString());
                re.Problem_solve6 = double.Parse(dr["Problem_solve6"].ToString());
                re.Class_management6 = double.Parse(dr["Class_management6"].ToString());
                re.Time_Management6 = double.Parse(dr["Time_Management6"].ToString());
                re.note6 = (dr["note6"].ToString());
                re.date6 = (dr["date6"].ToString());
                re.hard7 = double.Parse(dr["hard7"].ToString());
                re.technician7 = double.Parse(dr["technician7"].ToString());
                re.Problem_solve7 = double.Parse(dr["Problem_solve7"].ToString());
                re.Class_management7 = double.Parse(dr["Class_management7"].ToString());
                re.Time_Management7 = double.Parse(dr["Time_Management7"].ToString());
                re.note7 = (dr["note7"].ToString());
                re.date7 = (dr["date7"].ToString());
                re.hard8 = double.Parse(dr["hard8"].ToString());
                re.technician8 = double.Parse(dr["technician8"].ToString());
                re.Problem_solve8 = double.Parse(dr["Problem_solve8"].ToString());
                re.Class_management8 = double.Parse(dr["Class_management8"].ToString());
                re.Time_Management8 = double.Parse(dr["Time_Management8"].ToString());
                re.note8 = (dr["note8"].ToString());
                re.date8 = (dr["date8"].ToString());
                re.hard9 = double.Parse(dr["hard9"].ToString());
                re.technician9 = double.Parse(dr["technician9"].ToString());
                re.Problem_solve9 = double.Parse(dr["Problem_solve9"].ToString());
                re.Class_management9 = double.Parse(dr["Class_management9"].ToString());
                re.Time_Management9 = double.Parse(dr["Time_Management9"].ToString());
                re.note9 = (dr["note9"].ToString());
                re.date9 = (dr["date9"].ToString());
                re.hard10= double.Parse(dr["hard10"].ToString());
                re.technician10 = double.Parse(dr["technician10"].ToString());
                re.Problem_solve10 = double.Parse(dr["Problem_solve10"].ToString());
                re.Class_management10 = double.Parse(dr["Class_management10"].ToString());
                re.Time_Management10 = double.Parse(dr["Time_Management10"].ToString());
                re.note10 = (dr["note10"].ToString());
                re.date10 = (dr["date10"].ToString());
                re.hard11 = double.Parse(dr["hard11"].ToString());
                re.technician11 = double.Parse(dr["technician11"].ToString());
                re.Problem_solve11 = double.Parse(dr["Problem_solve11"].ToString());
                re.Class_management11 = double.Parse(dr["Class_management11"].ToString());
                re.Time_Management11 = double.Parse(dr["Time_Management11"].ToString());
                re.note11 = (dr["note11"].ToString());
                re.date11= (dr["date11"].ToString());
                re.hard12 = double.Parse(dr["hard12"].ToString());
                re.technician12 = double.Parse(dr["technician12"].ToString());
                re.Problem_solve12 = double.Parse(dr["Problem_solve12"].ToString());
                re.Class_management12 = double.Parse(dr["Class_management12"].ToString());
                re.Time_Management12 = double.Parse(dr["Time_Management12"].ToString());
                re.note12 = (dr["note12"].ToString());
                re.date12 = (dr["date12"].ToString());
                re.hard13 = double.Parse(dr["hard13"].ToString());
                re.technician13 = double.Parse(dr["technician13"].ToString());
                re.Problem_solve13 = double.Parse(dr["Problem_solve13"].ToString());
                re.Class_management13 = double.Parse(dr["Class_management13"].ToString());
                re.Time_Management13 = double.Parse(dr["Time_Management13"].ToString());
                re.note13 = (dr["note13"].ToString());
                re.date13 = (dr["date13"].ToString());
                re.hard14 = double.Parse(dr["hard14"].ToString());
                re.technician14 = double.Parse(dr["technician14"].ToString());
                re.Problem_solve14 = double.Parse(dr["Problem_solve14"].ToString());
                re.Class_management14 = double.Parse(dr["Class_management14"].ToString());
                re.Time_Management14 = double.Parse(dr["Time_Management14"].ToString());
                re.note14 = (dr["note14"].ToString());
                re.date14 = (dr["date14"].ToString());
                re.hard15 = double.Parse(dr["hard15"].ToString());
                re.technician15 = double.Parse(dr["technician15"].ToString());
                re.Problem_solve15 = double.Parse(dr["Problem_solve15"].ToString());
                re.Class_management15 = double.Parse(dr["Class_management15"].ToString());
                re.Time_Management15 = double.Parse(dr["Time_Management15"].ToString());
                re.note15 = (dr["note15"].ToString());
                re.hard16 = double.Parse(dr["hard16"].ToString());
                re.technician16 = double.Parse(dr["technician16"].ToString());
                re.Problem_solve16 = double.Parse(dr["Problem_solve16"].ToString());
                re.Class_management16 = double.Parse(dr["Class_management16"].ToString());
                re.Time_Management16 = double.Parse(dr["Time_Management16"].ToString());
                re.note16 = (dr["note16"].ToString());
                re.date16 = (dr["date16"].ToString());
                re.hard17 = double.Parse(dr["hard17"].ToString());
                re.technician17 = double.Parse(dr["technician17"].ToString());
                re.Problem_solve17 = double.Parse(dr["Problem_solve17"].ToString());
                re.Class_management17 = double.Parse(dr["Class_management17"].ToString());
                re.Time_Management17 = double.Parse(dr["Time_Management17"].ToString());
                re.note17 = (dr["note17"].ToString());
                re.date17 = (dr["date17"].ToString());
                re.hard18 = double.Parse(dr["hard18"].ToString());
                re.technician18 = double.Parse(dr["technician18"].ToString());
                re.Problem_solve18 = double.Parse(dr["Problem_solve18"].ToString());
                re.Class_management18 = double.Parse(dr["Class_management18"].ToString());
                re.Time_Management18 = double.Parse(dr["Time_Management18"].ToString());
                re.note18 = (dr["note18"].ToString());
                re.date18 = (dr["date18"].ToString());
                re.hard19 = double.Parse(dr["hard19"].ToString());
                re.technician19 = double.Parse(dr["technician19"].ToString());
                re.Problem_solve19 = double.Parse(dr["Problem_solve19"].ToString());
                re.Class_management19 = double.Parse(dr["Class_management19"].ToString());
                re.Time_Management19 = double.Parse(dr["Time_Management19"].ToString());
                re.note19 = (dr["note19"].ToString());
                re.date19 = (dr["date19"].ToString());
                re.hard20 = double.Parse(dr["hard20"].ToString());
                re.technician20= double.Parse(dr["technician20"].ToString());
                re.Problem_solve20= double.Parse(dr["Problem_solve20"].ToString());
                re.Class_management20= double.Parse(dr["Class_management20"].ToString());
                re.Time_Management20= double.Parse(dr["Time_Management20"].ToString());
                re.note20= (dr["note20"].ToString());
                re.date20= (dr["date20"].ToString());
                re.date15 = (dr["date15"].ToString());
                re.total = double.Parse(dr["total"].ToString());
                all.Add(re);
            }
            Close_sql();
            return all;
        }
       #endregion
        #region pre_st_register
        public int Delete_pre_st_register(pre_st_register data)
        {
            int result = 0;
            Open_sql();
            cmd = new SqlCommand("DELETE FROM [dbo].[pre_st_register] WHERE [name]=@name", sqlconn);
            cmd.Parameters.AddWithValue("@name", data.ID);
            try
            {
                cmd.ExecuteNonQuery();
                result = 1;
            }
            catch
            {
                result = -1;
            }
            Close_sql();
            return result;
        }
        #endregion
        #region st_report
        public List<st_report> GetAll_st_report()
        {
            List<st_report> all = new List<st_report>();
            Open_sql();
            cmd = new SqlCommand("select * from st_report", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                st_report re = new st_report();
                re.id= (dr["id"].ToString());
                re.reff = double.Parse(dr["reff"].ToString());
                re.hw1 = double.Parse(dr["hw1"].ToString());
                re.hwc1 = (dr["hwc1"].ToString());
                re.hw2 = double.Parse(dr["hw2"].ToString());
                re.hwc2 = (dr["hwc2"].ToString());
                re.hw3 = double.Parse(dr["hw3"].ToString());
                re.hwc3 = (dr["hwc3"].ToString());
                re.hw4 = double.Parse(dr["hw4"].ToString());
                re.hwc4 = (dr["hwc4"].ToString());
                re.hw5 = double.Parse(dr["hw5"].ToString());
                re.hwc5 = (dr["hwc5"].ToString());
                re.hw6 = double.Parse(dr["hw6"].ToString());
                re.hwc6 = (dr["hwc6"].ToString());
                re.hw7 = double.Parse(dr["hw7"].ToString());
                re.hwc7 = (dr["hwc7"].ToString());
                re.hw8 = double.Parse(dr["hw8"].ToString());
                re.hwc8 = (dr["hwc8"].ToString());
                re.hw9 = double.Parse(dr["hw9"].ToString());
                re.hwc9 = (dr["hwc9"].ToString());
                re.hw10 = double.Parse(dr["hw10"].ToString());
                re.hwc10= (dr["hwc10"].ToString());
                re.hw11 = double.Parse(dr["hw11"].ToString());
                re.hwc11= (dr["hwc11"].ToString());
                re.hw12 = double.Parse(dr["hw12"].ToString());
                re.hwc12= (dr["hwc12"].ToString());
                re.cl1 = double.Parse(dr["cl1"].ToString());
                re.clc1 = (dr["clc1"].ToString());
                re.cl2 = double.Parse(dr["cl2"].ToString());
                re.clc2 = (dr["clc2"].ToString());
                re.cl3 = double.Parse(dr["cl3"].ToString());
                re.clc3 = (dr["clc3"].ToString());
                re.cl4 = double.Parse(dr["cl4"].ToString());
                re.clc4 = (dr["clc4"].ToString());
                re.cl5 = double.Parse(dr["cl5"].ToString());
                re.clc5 = (dr["clc5"].ToString());
                re.cl6 = double.Parse(dr["cl6"].ToString());
                re.clc6 = (dr["clc6"].ToString());
                re.cl7 = double.Parse(dr["cl7"].ToString());
                re.clc7 = (dr["clc7"].ToString());
                re.cl8 = double.Parse(dr["cl8"].ToString());
                re.clc8 = (dr["clc8"].ToString());
                re.cl9 = double.Parse(dr["cl9"].ToString());
                re.clc9 = (dr["clc9"].ToString());
                re.cl10 = double.Parse(dr["cl10"].ToString());
                re.clc10= (dr["clc10"].ToString());
                re.cl11 = double.Parse(dr["cl11"].ToString());
                re.clc11= (dr["clc11"].ToString());
                re.cl12 = double.Parse(dr["cl12"].ToString());
                re.clc12= (dr["clc12"].ToString());
                re.ex1 = double.Parse(dr["ex1"].ToString());
                re.exc1 = (dr["exc1"].ToString());
                re.ex2 = double.Parse(dr["ex2"].ToString());
                re.exc2 = (dr["exc2"].ToString());
                re.ex3 = double.Parse(dr["ex3"].ToString());
                re.exc3 = (dr["exc3"].ToString());
                re.ex4 = double.Parse(dr["ex4"].ToString());
                re.exc4 = (dr["exc4"].ToString());
                re.ex5 = double.Parse(dr["ex5"].ToString());
                re.exc5 = (dr["exc5"].ToString());
                re.ex6 = double.Parse(dr["ex6"].ToString());
                re.exc6 = (dr["exc6"].ToString());
                re.ex7 = double.Parse(dr["ex7"].ToString());
                re.exc7 = (dr["exc7"].ToString());
                re.ex8 = double.Parse(dr["ex8"].ToString());
                re.exc8 = (dr["exc8"].ToString());
                re.ex9 = double.Parse(dr["ex9"].ToString());
                re.exc9 = (dr["exc9"].ToString());
                re.ex10 = double.Parse(dr["ex10"].ToString());
                re.exc10= (dr["exc10"].ToString());
                re.ex11 = double.Parse(dr["ex11"].ToString());
                re.exc11= (dr["exc11"].ToString());
                re.ex12 = double.Parse(dr["ex12"].ToString());
                re.exc12= (dr["exc12"].ToString());
                re.tot1 = double.Parse(dr["tot1"].ToString());
                re.totc1 = (dr["totc1"].ToString());
                re.tot12 = double.Parse(dr["tot12"].ToString());
                re.totc12= (dr["totc12"].ToString());
                re.tot2 = double.Parse(dr["tot2"].ToString());
                re.totc2 = (dr["totc2"].ToString());
                re.tot3 = double.Parse(dr["tot3"].ToString());
                re.totc3 = (dr["totc3"].ToString());
                re.tot4 = double.Parse(dr["tot4"].ToString());
                re.totc4 = (dr["totc4"].ToString());
                re.tot5 = double.Parse(dr["tot5"].ToString());
                re.totc5 = (dr["totc5"].ToString());
                re.tot6 = double.Parse(dr["tot6"].ToString());
                re.totc6 = (dr["totc6"].ToString());
                re.tot7 = double.Parse(dr["tot7"].ToString());
                re.totc7 = (dr["totc7"].ToString());
                re.totc8 = (dr["totc8"].ToString());
                re.tot8 = double.Parse(dr["tot8"].ToString());
                re.tot9 = double.Parse(dr["tot9"].ToString());
                re.totc9 = (dr["totc9"].ToString());
                re.tot10 = double.Parse(dr["tot10"].ToString());
                re.totc10= (dr["totc10"].ToString());
                re.tot11 = double.Parse(dr["tot11"].ToString());
                re.totc11= (dr["totc11"].ToString());
                re.factorh =double.Parse (dr["factorh"].ToString());
                all.Add(re);
            }
            Close_sql();
            return all;
        }
        public int Update_st_report(st_report data)
        {
            int num = 0;
            Open_sql();
            string command = "UPDATE [dbo].[st_report] SET ";
            cmd = new SqlCommand();
            if (data.reff != 0)
            {
                command += "[reff] = @reff,";
                cmd.Parameters.AddWithValue("@reff", data.reff);
            }
            if (data.hw1 != 0)
            {
                command += "[hw1] = @hw1,";
                cmd.Parameters.AddWithValue("@hw1", data.hw1);
            }
            if (data.hwc1 != null)
            {
                command += "[hwc1] = @hwc1,";
                cmd.Parameters.AddWithValue("@hwc1", data.hwc1);
            }
            if (data.hw2 != 0)
            {
                command += "[hw2] = @hw2,";
                cmd.Parameters.AddWithValue("@hw2", data.hw2);
            }
            if (data.hwc2 != null)
            {
                command += "[hwc2] = @hwc2,";
                cmd.Parameters.AddWithValue("@hwc2", data.hwc2);
            }
            if (data.hw3 != 0)
            {
                command += "[hw3] = @hw3,";
                cmd.Parameters.AddWithValue("@hw3", data.hw3);
            }
            if (data.hwc3 != null)
            {
                command += "[hwc3] = @hwc3,";
                cmd.Parameters.AddWithValue("@hwc3", data.hwc3);
            }
            if (data.hw4 != 0)
            {
                command += "[hw4] = @hw4,";
                cmd.Parameters.AddWithValue("@hw4", data.hw4);
            }
            if (data.hwc4 != null)
            {
                command += "[hwc4] = @hwc4,";
                cmd.Parameters.AddWithValue("@hwc4", data.hwc4);
            }
            if (data.hw5 != 0)
            {
                command += "[hw5] = @hw5,";
                cmd.Parameters.AddWithValue("@hw5", data.hw5);
            }
            if (data.hwc5 != null)
            {
                command += "[hwc5] = @hwc5,";
                cmd.Parameters.AddWithValue("@hwc5", data.hwc5);
            }
            if (data.hw6 != 0)
            {
                command += "[hw6] = @hw6,";
                cmd.Parameters.AddWithValue("@hw6", data.hw6);
            }
            if (data.hwc6 != null)
            {
                command += "[hwc6] = @hwc6,";
                cmd.Parameters.AddWithValue("@hwc6", data.hwc6);
            }
            if (data.hw7 != 0)
            {
                command += "[hw7] = @hw7,";
                cmd.Parameters.AddWithValue("@hw7", data.hw7);
            }
            if (data.hwc7 != null)
            {
                command += "[hwc7] = @hwc7,";
                cmd.Parameters.AddWithValue("@hwc7", data.hwc7);
            }
            if (data.hw8 != 0)
            {
                command += "[hw8] = @hw8,";
                cmd.Parameters.AddWithValue("@hw8", data.hw8);
            }
            if (data.hwc8 != null)
            {
                command += "[hwc8] = @hwc8,";
                cmd.Parameters.AddWithValue("@hwc8", data.hwc8);
            }
            if (data.hw9 != 0)
            {
                command += "[hw9] = @hw9,";
                cmd.Parameters.AddWithValue("@hw9", data.hw9);
            }
            if (data.hwc9 != null)
            {
                command += "[hwc9] = @hwc9,";
                cmd.Parameters.AddWithValue("@hwc9", data.hwc9);
            }
            if (data.hw10!= 0)
            {
                command += "[hw10] = @hw10,";
                cmd.Parameters.AddWithValue("@hw10", data.hw10);
            }
            if (data.hwc10 != null)
            {
                command += "[hwc10] = @hwc10,";
                cmd.Parameters.AddWithValue("@hwc10", data.hwc10);
            }
            if (data.hw11 != 0)
            {
                command += "[hw11] = @hw11,";
                cmd.Parameters.AddWithValue("@hw11", data.hw11);
            }
            if (data.hwc11 != null)
            {
                command += "[hwc11] = @hwc11,";
                cmd.Parameters.AddWithValue("@hwc11", data.hwc11);
            }
            if (data.hw12 != 0)
            {
                command += "[hw12] = @hw12,";
                cmd.Parameters.AddWithValue("@hw12", data.hw12);
            }
            if (data.hwc12 != null)
            {
                command += "[hwc12] = @hwc12,";
                cmd.Parameters.AddWithValue("@hwc12", data.hwc12);
            }
            if (data.cl1 != 0)
            {
                command += "[cl1] = @cl1,";
                cmd.Parameters.AddWithValue("@cl1", data.cl1);
            }
            if (data.clc1 != null)
            {
                command += "[clc1] = @clc1,";
                cmd.Parameters.AddWithValue("@clc1", data.clc1);
            }
            if (data.cl2 != 0)
            {
                command += "[cl2] = @cl2,";
                cmd.Parameters.AddWithValue("@cl2", data.cl2);
            }
            if (data.clc2 != null)
            {
                command += "[clc2] = @clc2,";
                cmd.Parameters.AddWithValue("@clc2", data.clc2);
            }
            if (data.cl3 != 0)
            {
                command += "[cl3] = @cl3,";
                cmd.Parameters.AddWithValue("@cl3", data.cl3);
            }
            if (data.clc3 != null)
            {
                command += "[clc3] = @clc3,";
                cmd.Parameters.AddWithValue("@clc3", data.clc3);
            }
            if (data.cl4 != 0)
            {
                command += "[cl4] = @cl4,";
                cmd.Parameters.AddWithValue("@cl4", data.cl4);
            }
            if (data.clc4 != null)
            {
                command += "[clc4] = @clc4,";
                cmd.Parameters.AddWithValue("@clc4", data.clc4);
            }
            if (data.cl5 != 0)
            {
                command += "[cl5] = @cl5,";
                cmd.Parameters.AddWithValue("@cl5", data.cl5);
            }
            if (data.clc5 != null)
            {
                command += "[clc5] = @clc5,";
                cmd.Parameters.AddWithValue("@clc5", data.clc5);
            }
            if (data.cl6 != 0)
            {
                command += "[cl6] = @cl6,";
                cmd.Parameters.AddWithValue("@cl6", data.cl6);
            }
            if (data.clc6 != null)
            {
                command += "[clc6] = @clc6,";
                cmd.Parameters.AddWithValue("@clc6", data.clc6);
            }
            if (data.cl7 != 0)
            {
                command += "[cl7] = @cl7,";
                cmd.Parameters.AddWithValue("@cl7", data.cl7);
            }
            if (data.clc7 != null)
            {
                command += "[clc7] = @clc7,";
                cmd.Parameters.AddWithValue("@clc7", data.clc7);
            }
            if (data.cl8 != 0)
            {
                command += "[cl8] = @cl8,";
                cmd.Parameters.AddWithValue("@cl8", data.cl8);
            }
            if (data.clc8 != null)
            {
                command += "[clc8] = @clc8,";
                cmd.Parameters.AddWithValue("@clc8", data.clc8);
            }
            if (data.cl9 != 0)
            {
                command += "[cl9] = @cl9,";
                cmd.Parameters.AddWithValue("@cl9", data.cl9);
            }
            if (data.clc9 != null)
            {
                command += "[clc9] = @clc9,";
                cmd.Parameters.AddWithValue("@clc9", data.clc9);
            }
            if (data.cl10!= 0)
            {
                command += "[cl10] = @cl10,";
                cmd.Parameters.AddWithValue("@cl10", data.cl10);
            }
            if (data.clc10 != null)
            {
                command += "[clc10] = @clc10,";
                cmd.Parameters.AddWithValue("@clc10", data.clc10);
            }
            if (data.ex1 != 0)
            {
                command += "[ex1] = @ex1,";
                cmd.Parameters.AddWithValue("@ex1", data.ex1);
            }
            if (data.exc1 != null)
            {
                command += "[exc1] = @exc1,";
                cmd.Parameters.AddWithValue("@exc1", data.exc1);
            }
            if (data.ex2 != 0)
            {
                command += "[ex2] = @ex2,";
                cmd.Parameters.AddWithValue("@ex2", data.ex2);
            }
            if (data.exc2 != null)
            {
                command += "[exc2] = @exc2,";
                cmd.Parameters.AddWithValue("@exc2", data.exc2);
            }
            if (data.ex3 != 0)
            {
                command += "[ex3] = @ex3,";
                cmd.Parameters.AddWithValue("@ex3", data.ex3);
            }
            if (data.exc3 != null)
            {
                command += "[exc3] = @exc3,";
                cmd.Parameters.AddWithValue("@exc3", data.exc3);
            }
            if (data.ex4 != 0)
            {
                command += "[ex4] = @ex4,";
                cmd.Parameters.AddWithValue("@ex4", data.ex4);
            }
            if (data.exc4 != null)
            {
                command += "[exc4] = @exc4,";
                cmd.Parameters.AddWithValue("@exc4", data.exc4);
            }
            if (data.ex5 != 0)
            {
                command += "[ex5] = @ex5,";
                cmd.Parameters.AddWithValue("@ex5", data.ex5);
            }
            if (data.exc5 != null)
            {
                command += "[exc5] = @exc5,";
                cmd.Parameters.AddWithValue("@exc5", data.exc5);
            }
            if (data.ex6 != 0)
            {
                command += "[ex6] = @ex6,";
                cmd.Parameters.AddWithValue("@ex6", data.ex6);
            }
            if (data.exc6 != null)
            {
                command += "[exc6] = @exc6,";
                cmd.Parameters.AddWithValue("@exc6", data.exc6);
            }
            if (data.ex7 != 0)
            {
                command += "[ex7] = @ex7,";
                cmd.Parameters.AddWithValue("@ex7", data.ex7);
            }
            if (data.exc7 != null)
            {
                command += "[exc7] = @exc7,";
                cmd.Parameters.AddWithValue("@exc7", data.exc7);
            }
            if (data.ex8 != 0)
            {
                command += "[ex8] = @ex8,";
                cmd.Parameters.AddWithValue("@ex8", data.ex8);
            }
            if (data.exc8 != null)
            {
                command += "[exc8] = @exc8,";
                cmd.Parameters.AddWithValue("@exc8", data.exc8);
            }
            if (data.ex9 != 0)
            {
                command += "[ex9] = @ex9,";
                cmd.Parameters.AddWithValue("@ex9", data.ex9);
            }
            if (data.exc9 != null)
            {
                command += "[exc9] = @exc9,";
                cmd.Parameters.AddWithValue("@exc9", data.exc9);
            }
            if (data.ex10 != 0)
            {
                command += "[ex10] = @ex10,";
                cmd.Parameters.AddWithValue("@ex10", data.ex10);
            }
            if (data.exc10 != null)
            {
                command += "[exc10] = @exc10,";
                cmd.Parameters.AddWithValue("@exc10", data.exc10);
            }
            if (data.ex11 != 0)
            {
                command += "[ex11] = @ex11,";
                cmd.Parameters.AddWithValue("@ex11", data.ex11);
            }
            if (data.exc11 != null)
            {
                command += "[exc11] = @exc11,";
                cmd.Parameters.AddWithValue("@exc11", data.exc11);
            }
            if (data.ex12 != 0)
            {
                command += "[ex12] = @ex12,";
                cmd.Parameters.AddWithValue("@ex12", data.ex12);
            }
            if (data.exc12 != null)
            {
                command += "[exc12] = @exc12,";
                cmd.Parameters.AddWithValue("@exc12", data.exc12);
            }
            if (data.tot1 != 0)
            {
                command += "[tot1] = @tot1,";
                cmd.Parameters.AddWithValue("@tot1", data.tot1);
            }
            if (data.totc1 != null)
            {
                command += "[totc1] = @totc1,";
                cmd.Parameters.AddWithValue("@totc1", data.totc1);
            }
            if (data.tot2 != 0)
            {
                command += "[tot2] = @tot2,";
                cmd.Parameters.AddWithValue("@tot2", data.tot2);
            }
            if (data.totc2 != null)
            {
                command += "[totc2] = @totc2,";
                cmd.Parameters.AddWithValue("@totc2", data.totc2);
            }
            if (data.tot3 != 0)
            {
                command += "[tot3] = @tot3,";
                cmd.Parameters.AddWithValue("@tot3", data.tot3);
            }
            if (data.totc3 != null)
            {
                command += "[totc3] = @totc3,";
                cmd.Parameters.AddWithValue("@totc3", data.totc3);
            }
            if (data.tot4 != 0)
            {
                command += "[tot4] = @tot4,";
                cmd.Parameters.AddWithValue("@tot4", data.tot4);
            }
            if (data.totc4 != null)
            {
                command += "[totc4] = @totc4,";
                cmd.Parameters.AddWithValue("@totc4", data.totc4);
            }
            if (data.tot5 != 0)
            {
                command += "[tot5] = @tot5,";
                cmd.Parameters.AddWithValue("@tot5", data.tot5);
            }
            if (data.totc5 != null)
            {
                command += "[totc5] = @totc5,";
                cmd.Parameters.AddWithValue("@totc5", data.totc5);
            }
            if (data.tot6 != 0)
            {
                command += "[tot6] = @tot6,";
                cmd.Parameters.AddWithValue("@tot6", data.tot6);
            }
            if (data.totc6 != null)
            {
                command += "[totc6] = @totc6,";
                cmd.Parameters.AddWithValue("@totc6", data.totc6);
            }
            if (data.tot7 != 0)
            {
                command += "[tot7] = @tot7,";
                cmd.Parameters.AddWithValue("@tot7", data.tot7);
            }
            if (data.totc7 != null)
            {
                command += "[totc7] = @totc7,";
                cmd.Parameters.AddWithValue("@totc7", data.totc7);
            }
            if (data.tot8 != 0)
            {
                command += "[tot8] = @tot8,";
                cmd.Parameters.AddWithValue("@tot8", data.tot8);
            }
            if (data.totc8 != null)
            {
                command += "[totc8] = @totc8,";
                cmd.Parameters.AddWithValue("@totc8", data.totc8);
            }
            if (data.tot9 != 0)
            {
                command += "[tot9] = @tot9,";
                cmd.Parameters.AddWithValue("@tot9", data.tot9);
            }
            if (data.totc9 != null)
            {
                command += "[totc9] = @totc9,";
                cmd.Parameters.AddWithValue("@totc9", data.totc9);
            }
            if (data.tot10 != 0)
            {
                command += "[tot10] = @tot10,";
                cmd.Parameters.AddWithValue("@tot10", data.tot10);
            }
            if (data.totc11 != null)
            {
                command += "[totc11] = @totc11,";
                cmd.Parameters.AddWithValue("@totc11", data.totc11);
            }
            if (data.tot12 != 0)
            {
                command += "[tot12] = @tot12,";
                cmd.Parameters.AddWithValue("@tot12", data.tot12);
            }
            if (data.totc12 != null)
            {
                command += "[totc12] = @totc12,";
                cmd.Parameters.AddWithValue("@totc12", data.totc12);
            }
            if (data.factorh != 0)
            {
                command += "[factorh] = @factorh,";
                cmd.Parameters.AddWithValue("@factorh", data.factorh);
            }
            command = command.Remove(command.Length - 1);
            command += " WHERE [id]=@id";
            cmd.Parameters.AddWithValue("@ID", data.id);
            cmd.Connection = sqlconn;
            cmd.CommandText = command;
            try
            {
                cmd.ExecuteNonQuery();
                num = 1;
            }
            catch
            {
                num = -1;
            }
            Close_sql();
            return num;
        }
        #endregion
        # region Guidtasks
        public List<Guidtasks> GetAll_Guidtasks()
        {
            List<Guidtasks> all = new List<Guidtasks>();
            Open_sql();
            cmd = new SqlCommand("select * from Guidtasks", sqlconn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Guidtasks re = new Guidtasks();
                re.Guidid = (dr["Guidid"].ToString());
                re.Task1 = (dr["Task1"].ToString());
                re.Task2 = (dr["Task2"].ToString());
                re.Task3 = (dr["Task3"].ToString());
                re.Task4 = (dr["Task4"].ToString());
                re.Date = (dr["Date"].ToString());
                re.taskdone3 = (dr["taskdone3"].ToString());
                re.taskdone2 = (dr["taskdone2"].ToString());
                re.taskdone1 = (dr["taskdone1"].ToString());
                re.taskdone4 = (dr["taskdone4"].ToString());
                re.taskcheacked4 = (dr["taskcheacked4"].ToString());
                re.taskcheacked1 = (dr["taskcheacked1"].ToString());
                re.taskcheacked2 = (dr["taskcheacked2"].ToString());
                re.taskcheacked3 = (dr["taskcheacked3"].ToString());
                all.Add(re);
            }
            Close_sql();
            return all;
        }
        public int Update_Guidtasks(Guidtasks data)
        {
            int num = 0;
            Open_sql();
            string command = "UPDATE [dbo].[Guidtasks] SET ";
            cmd = new SqlCommand();
            if (data.Guidid != null)
            {
                command += "[Guidid] = @Guidid,";
                cmd.Parameters.AddWithValue("@Guidid", data.Guidid);
            }
            if (data.Task1 != null)
            {
                command += "[Task1] = @Task1,";
                cmd.Parameters.AddWithValue("@Task1", data.Task1);
            }
            if (data.Task2 != null)
            {
                command += "[Task2] = @Task2,";
                cmd.Parameters.AddWithValue("@Task2", data.Task2);
            }
            if (data.Task3 != null)
            {
                command += "[Task3] = @Task3,";
                cmd.Parameters.AddWithValue("@Task3", data.Task3);
            }
            if (data.Task4 != null)
            {
                command += "[Task4] = @Task4,";
                cmd.Parameters.AddWithValue("@Task4", data.Task4);
            }
            if (data.Date != null)
            {
                command += "[Date] = @Date,";
                cmd.Parameters.AddWithValue("@Date", data.Date);
            }
            if (data.taskdone3 != null)
            {
                command += "[taskdone3] = @taskdone3,";
                cmd.Parameters.AddWithValue("@taskdone3", data.taskdone3);
            }
            if (data.taskdone2 != null)
            {
                command += "[taskdone2] = @taskdone2,";
                cmd.Parameters.AddWithValue("@taskdone2", data.taskdone2);
            }
            if (data.taskdone1 != null)
            {
                command += "[taskdone1] = @taskdone1,";
                cmd.Parameters.AddWithValue("@taskdone1", data.taskdone1);
            }
            if (data.taskdone4 != null)
            {
                command += "[taskdone4] = @taskdone4,";
                cmd.Parameters.AddWithValue("@taskdone4", data.taskdone4);
            }
            if (data.taskcheacked4 != null)
            {
                command += "[taskcheacked4] = @taskcheacked4,";
                cmd.Parameters.AddWithValue("@taskcheacked4", data.taskcheacked4);
            }
            if (data.taskcheacked1 != null)
            {
                command += "[taskcheacked1] = @taskcheacked1,";
                cmd.Parameters.AddWithValue("@taskcheacked1", data.taskcheacked1);
            }
            if (data.taskcheacked2 != null)
            {
                command += "[taskcheacked2] = @taskcheacked2,";
                cmd.Parameters.AddWithValue("@taskcheacked2", data.taskcheacked2);
            }
            if (data.taskcheacked3 != null)
            {
                command += "[taskcheacked3] = @taskcheacked3,";
                cmd.Parameters.AddWithValue("@taskcheacked3", data.taskcheacked3);
            }
            command = command.Remove(command.Length - 1);
            command += " WHERE [Guidid]=@Guidid";
            command += " WHERE [Date]=@Date";
            cmd.Parameters.AddWithValue("@Guidid", data.Guidid);
            cmd.Parameters.AddWithValue("@Date", data.Date);
            cmd.Connection = sqlconn;
            cmd.CommandText = command;
            try
            {
                cmd.ExecuteNonQuery();
                num = 1;
            }
            catch
            {
                num = -1;
            }
            Close_sql();
            return num;
        }
        #endregion 
    }
     
}