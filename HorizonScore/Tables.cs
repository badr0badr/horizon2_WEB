using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HorizonScore
{
    public class ST_Data
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public string Grade { get; set; }
        public string Leval { get; set; }
        public string Class { get; set; }
        public string ST_Phone { get; set; }
        public string Type { get; set; }
        public string Date { get; set; }
        public string parent_Phone { get; set; }
        public string start_guid_note { get; set; }
        public string start_admin_note { get; set; }
        public string end_guid_note { get; set; }
        public string end_admin_note { get; set; }
        public double? start_periodic_exam { get; set; }
        public double? end_periodic_exam { get; set; }
    }
    public class New_Exams_Data
    {
        public string ID { get; set; }
        public int month { get; set; }
        public string Etype { get; set; }
        public string department { get; set; }
        public string Timein_out { get; set; }
        public string Date { get; set; }
        public double result { get; set; }
        public int Last_index { get; set; }
        public int NQ { get; set; }
        public string qanswer { get; set; }
        public string ST_answers { get; set; }
        public string answers { get; set; }
        public string paths { get; set; }
        public bool finshed { get; set; }
    }
    public class group_last_indx
    {
        public string groupid { get; set; }
        public string type { get; set; }
        public string lastunit { get; set; }
        public string lastindx { get; set; }
        public string lastexindx { get; set; }
        public string perexindx { get; set; }
    }
    public class class_Q_data
    {
        public string Q_path { get; set; }
        public string department { get; set; }
        public double Q_unit { get; set; }
        public int Q_diffeculte { get; set; }
    }
    public class examination_Q_data
    {
        public string Q_path { get; set; }
        public string department { get; set; }
        public double Q_unit { get; set; }
        public int Q_diffeculte { get; set; }
        public int units { get; set; }
        public string exam { get; set; }
        public double lesson { get; set; }
    }
    public class examples_Q_data
    {
        public string Q_path { get; set; }
        public string department { get; set; }
        public double Q_unit { get; set; }
        public int indx { get; set; }
    }
    public class hw_Q_data
    {
        public string Q_path { get; set; }
        public string department { get; set; }
        public double Q_unit { get; set; }
        public int Q_diffeculte { get; set; }
        public int indx { get; set; }
    }
    public class sammary_Q_data
    {
        public string Q_path { get; set; }
        public string department { get; set; }
        public double Q_unit { get; set; }
        public int indx { get; set; }
    }
    public class AdminfeeRule
    {
        public string ID { get; set; }
        public string note { get; set; }
        public int vale { get; set; }
        public string date { get; set; }
        public string form { get; set; }
        public string discreption { get; set; }
    }
    public class Admins_register
    {
        public string Guidid { get; set; }
        public string enter { get; set; }
        public string outt { get; set; }
        public int houres { get; set; }
        public int day { get; set; }
        public int month { get; set; }
        public double actual_hours { get; set; }
        public double actual_hourss { get; set; }
    }
    public class Month_Data
    {
        public string ID { get; set; }
        public double HW1 { get; set; }
        public double HW2 { get; set; }
        public double HW3 { get; set; }
        public double HW4 { get; set; }
        public double HW5 { get; set; }
        public double HW6 { get; set; }
        public double HW7 { get; set; }
        public double HW8 { get; set; }
        public double HW9 { get; set; }
        public double HW10 { get; set; }
        public double CL1 { get; set; }
        public double CL2 { get; set; }
        public double CL3 { get; set; }
        public double CL4 { get; set; }
        public double CL5 { get; set; }
        public double CL6 { get; set; }
        public double CL7 { get; set; }
        public double CL8 { get; set; }
        public double CL9 { get; set; }
        public double CL10 { get; set; }
        public string DH1 { get; set; }
        public string DH2 { get; set; }
        public string DH3 { get; set; }
        public string DH4 { get; set; }
        public string DH5 { get; set; }
        public string DH6 { get; set; }
        public string DH7 { get; set; }
        public string DH8 { get; set; }
        public string DH9 { get; set; }
        public string DH10 { get; set; }
        public string DC1 { get; set; }
        public string DC2 { get; set; }
        public string DC3 { get; set; }
        public string DC4 { get; set; }
        public string DC5 { get; set; }
        public string DC6 { get; set; }
        public string DC7 { get; set; }
        public string DC8 { get; set; }
        public string DC9 { get; set; }
        public string DC10 { get; set; }
        public string NH1 { get; set; }
        public string NH2 { get; set; }
        public string NH3 { get; set; }
        public string NH4 { get; set; }
        public string NH5 { get; set; }
        public string NH6 { get; set; }
        public string NH7 { get; set; }
        public string NH8 { get; set; }
        public string NH9 { get; set; }
        public string NH10 { get; set; }
        public string NC1 { get; set; }
        public string NC2 { get; set; }
        public string NC3 { get; set; }
        public string NC4 { get; set; }
        public string NC5 { get; set; }
        public string NC6 { get; set; }
        public string NC7 { get; set; }
        public string NC8 { get; set; }
        public string NC9 { get; set; }
        public string NC10 { get; set; }
        public string NHH1 { get; set; }
        public string NHH2 { get; set; }
        public string NHH3 { get; set; }
        public string NHH4 { get; set; }
        public string NHH5 { get; set; }
        public string NHH6 { get; set; }
        public string NHH7 { get; set; }
        public string NHH8 { get; set; }
        public string NHH9 { get; set; }
        public string NHH10 { get; set; }
        public string NCC1 { get; set; }
        public string NCC2 { get; set; }
        public string NCC3 { get; set; }
        public string NCC4 { get; set; }
        public string NCC5 { get; set; }
        public string NCC6 { get; set; }
        public string NCC7 { get; set; }
        public string NCC8 { get; set; }
        public string NCC9 { get; set; }
        public string NCC10 { get; set; }
        public double Exam { get; set; }
        public string DExam { get; set; }
        public double HWSum { get; set; }
        public double CLSum { get; set; }
        public double TotalSum { get; set; }
        public string mony { get; set; }
        public int dayleft { get; set; }
        public string rate { get; set; }
        public double horizonscore { get; set; }
        public string notes { get; set; }
    }
    public class jan_Data : Month_Data { }
    public class feb_Data : Month_Data { }
    public class march_Data : Month_Data { }
    public class apr_Data : Month_Data { }
    public class may_Data : Month_Data { }
    public class jun_Data : Month_Data { }
    public class jul_Data : Month_Data { }
    public class aug_Data : Month_Data { }
    public class sep_Data : Month_Data { }
    public class oct_Data : Month_Data { }
    public class nov_Data : Month_Data { }
    public class dec_Data : Month_Data { }
    public  class sugdates
{
        public string gid { get; set; }
        public string day { get; set; }
        public string inn { get; set; }
        public string outt { get; set; }
        public string rday { get; set; }
        public string rin { get; set; }
        public string rout { get; set; }
        public int tyday { get; set; }
        public string hall { get; set; }
        public string guide { get; set; }
        public string eval { get; set; }  
}
    public class Groups_table_dates
    {
        public string  GroupName   { get; set;}
        public string DayData { get; set; }
        public string Enter { get; set; }
        public string Out { get; set; }
        public string Holl { get; set; }
        public string Guidid { get; set; }
        public string evalid { get; set; }
    }
    public class wstdataa
    {
        public string name { set; get; }
        public string pphone { set; get; }
        public string sphone { set; get; }
        public string grade { set; get; }
        public string level { set; get; }
        public string type { set; get; }
        public string clasS { set; get; }
        public string guid_note { set; get; }
        public string admin_note { set; get; }
        public double? periodic_exam { set; get; }
    }
    public class Setting
    {
        public string comand_name { set; get; }
        public string comand_value { set; get; }
    }
    public class FeesValue
    {
        public string Grade {set;get;}
        public int Value { set; get; }

    }
    public class free_spcial_fee
    {
        public string ID {set; get;}
        public string Name { set; get; }
        public int feevalue { set; get; }
        public int jan { set; get; }
        public int feb { set; get; }
        public int march { set; get; }
        public int apr { set; get; }
        public int may { set; get; }
        public int jun { set; get; }
        public int jul { set; get; }
        public int aug { set; get; }
        public int sep { set; get; }
        public int oct { set; get; }
        public int nov { set; get; }
        public int dec { set; get; }
        public string del { set; get; }
    }
    public class Admins
    {
        public string ID { get; set; }
        public string pass { get; set; }
        public string Name { get; set; }
        public string type { get; set; }
        public string salary { get; set; }
        public string time_work { get; set; }
        public string spicial_GD { get; set; }
    }
    public class finance
    {
        public string month { set; get; }
        public string credit { set; get; }
        public string debt { set; get; }
        public string fees { set; get; }
        public string salary { set; get; }
        public string expenditure { set; get; }
        public string service { set; get; }
        public string total { set; get; }
        public string casee { set; get; }
    }
    public class Special_fee
    {
        public int  value {get; set;}
        public string note { get; set; }
        public string date { get; set; }
        public string cases { get; set; }
        public string Financiar { get; set; }
    }
    public class inspection
    {
        public string ID { set; get; }
        public string month { set; get; }
        public int inc { set; get; }
        public double hard_total { set; get; }
        public double technician_total { set; get; }
        public double Problem_solve_total { set; get; }
        public double Class_management_total { set; get; }
        public double Time_Management_total { set; get; }
        public double hard1 { set; get; }
        public double technician1 { set; get; }
        public double Problem_solve1 { set; get; }
        public double Class_management1 { set; get; }
        public double Time_Management1 { set; get; }
        public string note1 { set; get; }
        public string date1 { set; get; }
        public double hard2 { set; get; }
        public double technician2 { set; get; }
        public double Problem_solve2 { set; get; }
        public double Class_management2 { set; get; }
        public double Time_Management2 { set; get; }
        public string note2 { set; get; }
        public string date2 { set; get; }
        public double hard3 { set; get; }
        public double technician3 { set; get; }
        public double Problem_solve3 { set; get; }
        public double Class_management3 { set; get; }
        public double Time_Management3 { set; get; }
        public string note3 { set; get; }
        public string date3 { set; get; }
        public double hard4 { set; get; }
        public double technician4 { set; get; }
        public double Problem_solve4 { set; get; }
        public double Class_management4 { set; get; }
        public double Time_Management4 { set; get; }
        public string note4 { set; get; }
        public string date4 { set; get; }
        public double hard5 { set; get; }
        public double technician5 { set; get; }
        public double Problem_solve5 { set; get; }
        public double Class_management5 { set; get; }
        public double Time_Management5 { set; get; }
        public string note5 { set; get; }
        public string date5 { set; get; }
        public double hard6 { set; get; }
        public double technician6 { set; get; }
        public double Problem_solve6 { set; get; }
        public double Class_management6 { set; get; }
        public double Time_Management6 { set; get; }
        public string note6 { set; get; }
        public string date6 { set; get; }
        public double hard7 { set; get; }
        public double technician7 { set; get; }
        public double Problem_solve7 { set; get; }
        public double Class_management7 { set; get; }
        public double Time_Management7 { set; get; }
        public string note7 { set; get; }
        public string date7 { set; get; }
        public double hard8 { set; get; }
        public double technician8 { set; get; }
        public double Problem_solve8 { set; get; }
        public double Class_management8 { set; get; }
        public double Time_Management8 { set; get; }
        public string note8 { set; get; }
        public string date8 { set; get; }
        public double hard9 { set; get; }
        public double technician9 { set; get; }
        public double Problem_solve9 { set; get; }
        public double Class_management9 { set; get; }
        public double Time_Management9 { set; get; }
        public string note9 { set; get; }
        public string date9 { set; get; }
        public double hard10{ set; get; }
        public double technician10{ set; get; }
        public double Problem_solve10{ set; get; }
        public double Class_management10{ set; get; }
        public double Time_Management10{ set; get; }
        public string note10{ set; get; }
        public string date10{ set; get; }
        public double hard11{ set; get; }
        public double technician11{ set; get; }
        public double Problem_solve11{ set; get; }
        public double Class_management11{ set; get; }
        public double Time_Management11{ set; get; }
        public string note11{ set; get; }
        public string date11{ set; get; }
        public double hard12{ set; get; }
        public double technician12{ set; get; }
        public double Problem_solve12{ set; get; }
        public double Class_management12{ set; get; }
        public double Time_Management12{ set; get; }
        public string note12{ set; get; }
        public string date12{ set; get; }
        public double hard13{ set; get; }
        public double technician13{ set; get; }
        public double Problem_solve13{ set; get; }
        public double Class_management13{ set; get; }
        public double Time_Management13{ set; get; }
        public string note13{ set; get; }
        public string date13{ set; get; }
        public double hard14{ set; get; }
        public double technician14{ set; get; }
        public double Problem_solve14{ set; get; }
        public double Class_management14{ set; get; }
        public double Time_Management14{ set; get; }
        public string note14{ set; get; }
        public string date14{ set; get; }
        public double hard15{ set; get; }
        public double technician15{ set; get; }
        public double Problem_solve15{ set; get; }
        public double Class_management15{ set; get; }
        public double Time_Management15{ set; get; }
        public string note15{ set; get; }
        public string date15{ set; get; }
        public double hard16{ set; get; }
        public double technician16{ set; get; }
        public double Problem_solve16{ set; get; }
        public double Class_management16{ set; get; }
        public double Time_Management16{ set; get; }
        public string note16{ set; get; }
        public string date16{ set; get; }
        public double hard17{ set; get; }
        public double technician17{ set; get; }
        public double Problem_solve17{ set; get; }
        public double Class_management17{ set; get; }
        public double Time_Management17{ set; get; }
        public string note17{ set; get; }
        public string date17{ set; get; }
        public double hard18{ set; get; }
        public double technician18{ set; get; }
        public double Problem_solve18{ set; get; }
        public double Class_management18{ set; get; }
        public double Time_Management18{ set; get; }
        public string note18{ set; get; }
        public string date18{ set; get; }
        public double hard19{ set; get; }
        public double technician19{ set; get; }
        public double Problem_solve19{ set; get; }
        public double Class_management19{ set; get; }
        public double Time_Management19{ set; get; }
        public string note19{ set; get; }
        public string date19{ set; get; }
        public double hard20{ set; get; }
        public double technician20{ set; get; }
        public double Problem_solve20{ set; get; }
        public double Class_management20{ set; get; }
        public double Time_Management20{ set; get; }
        public string note20{ set; get; }
        public string date20{ set; get; }
        public double total { set; get; }
    }
    public class pre_st_register
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public string Grade { get; set; }
        public string Leval { get; set; }
        public string Class { get; set; }
        public string ST_Phone { get; set; }
        public string Type { get; set; }
        public string parent_Phone { get; set; }
        public string pass { get; set; }
    }
    public class st_report
    {
        public string id { set; get; }
        public double reff { set; get; }
        public double hw1  { set; get; }
        public string hwc1  { set; get; }
        public double hw2 { set; get; }
        public string hwc2 { set; get; }
        public double hw3 { set; get; }
        public string hwc3 { set; get; }
        public double hw4 { set; get; }
        public string hwc4 { set; get; }
        public double hw5 { set; get; }
        public string hwc5 { set; get; }
        public double hw6 { set; get; }
        public string hwc6 { set; get; }
        public double hw7 { set; get; }
        public string hwc7 { set; get; }
        public double hw8 { set; get; }
        public string hwc8 { set; get; }
        public double hw9 { set; get; }
        public string hwc9 { set; get; }
        public double hw10 { set; get; }
        public string hwc10{ set; get; }
        public double hw11 { set; get; }
        public string hwc11{ set; get; }
        public double hw12 { set; get; }
        public string hwc12{ set; get; }
        public double cl1 { set; get; }
        public string clc1 { set; get; }
        public double cl2 { set; get; }
        public string clc2 { set; get; }
        public double cl3 { set; get; }
        public string clc3 { set; get; }
        public double cl4 { set; get; }
        public string clc4 { set; get; }
        public double cl5 { set; get; }
        public string clc5 { set; get; }
        public double cl6 { set; get; }
        public string clc6 { set; get; }
        public double cl7 { set; get; }
        public string clc7 { set; get; }
        public double cl8 { set; get; }
        public string clc8 { set; get; }
        public double cl9 { set; get; }
        public string clc9 { set; get; }
        public double cl10 { set; get; }
        public string clc10{ set; get; }
        public double cl11 { set; get; }
        public string clc11{ set; get; }
        public double cl12 { set; get; }
        public string clc12{ set; get; }
        public double ex1 { set; get; }
        public string exc1 { set; get; }
        public double ex2 { set; get; }
        public string exc2 { set; get; }
        public double ex3 { set; get; }
        public string exc3 { set; get; }
        public double ex4 { set; get; }
        public string exc4 { set; get; }
        public double ex5 { set; get; }
        public string exc5 { set; get; }
        public double ex6 { set; get; }
        public string exc6 { set; get; }
        public double ex7 { set; get; }
        public string exc7 { set; get; }
        public double ex8 { set; get; }
        public string exc8 { set; get; }
        public double ex9 { set; get; }
        public string exc9 { set; get; }
        public double ex10 { set; get; }
        public string exc10{ set; get; }
        public double ex11 { set; get; }
        public string exc11{ set; get; }
        public double ex12 { set; get; }
        public string exc12{ set; get; }
        public double tot1 { set; get; }
        public string totc1 { set; get; }
        public double tot2 { set; get; }
        public string totc2 { set; get; }
        public double tot3 { set; get; }
        public string totc3 { set; get; }
        public double tot4 { set; get; }
        public string totc4 { set; get; }
        public double tot5 { set; get; }
        public string totc5 { set; get; }
        public double tot6 { set; get; }
        public string totc6 { set; get; }
        public double tot7 { set; get; }
        public string totc7 { set; get; }
        public double tot8 { set; get; }
        public string totc8 { set; get; }
        public double tot9 { set; get; }
        public string totc9 { set; get; }
        public double tot10 { set; get; }
        public string totc10{ set; get; }
        public double tot11 { set; get; }
        public string totc11{ set; get; }
        public double tot12 { set; get; }
        public string totc12{ set; get; }
        public double factorh { set; get; }
    }
    public class Guidtasks
    {
        public string Guidid { set; get; }
        public string Task1 { set; get; }
        public string Task2 { set; get; }
        public string Task3 { set; get; }
        public string Task4 { set; get; }
        public string Date { set; get; }
        public string taskdone3 { set; get; }
        public string taskdone2 { set; get; }
        public string taskdone1 { set; get; }
        public string taskdone4 { set; get; }
        public string taskcheacked4 { set; get; }
        public string taskcheacked1 { set; get; }
        public string taskcheacked2 { set; get; }
        public string taskcheacked3 { set; get; }

    }
}