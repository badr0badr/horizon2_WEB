using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HorizonScore
{
    public class HelperFn
    {
        public string MonthyRevarseString(int i)
        {
            string month = "null";
            switch (i)
            {
                case 6:
                    month = "jan";
                    break;
                case 7:
                    month = "feb";
                    break;
                case 8:
                    month = "march";
                    break;
                case 9:
                    month = "apr";
                    break;
                case 10:
                    month = "may";
                    break;
                case 11:
                    month = "jun";
                    break;
                case 12:
                    month = "jul";
                    break;
                case 1:
                    month = "aug";
                    break;
                case 2:
                    month = "sep";
                    break;
                case 3:
                    month = "oct";
                    break;
                case 4:
                    month = "nov";
                    break;
                case 5:
                    month = "dec";
                    break;
            }
            return month;
        }
        public int MonthRevarseInt(int i)
        {
            int x = 0;
            switch (i)
            {
                case 1:
                    x = 8;
                    break;
                case 2:
                    x = 9;
                    break;
                case 3:
                    x = 10;
                    break;
                case 4:
                    x = 11;
                    break;
                case 5:
                    x = 12;
                    break;
                case 6:
                    x = 1;
                    break;
                case 7:
                    x = 2;
                    break;
                case 8:
                    x = 3;
                    break;
                case 9:
                    x = 4;
                    break;
                case 10:
                    x = 5;
                    break;
                case 11:
                    x = 6;
                    break;
                case 12:
                    x = 7;
                    break;
            }
            return x;
        }
        public int MonthIntRevarse(int i)
        {
            int x = 0;
            switch (i)
            {
                case 1:
                    x = 6;
                    break;
                case 2:
                    x = 7;
                    break;
                case 3:
                    x = 8;
                    break;
                case 4:
                    x = 9;
                    break;
                case 5:
                    x = 10;
                    break;
                case 6:
                    x = 11;
                    break;
                case 7:
                    x = 12;
                    break;
                case 8:
                    x = 1;
                    break;
                case 9:
                    x = 2;
                    break;
                case 10:
                    x = 3;
                    break;
                case 11:
                    x = 4;
                    break;
                case 12:
                    x = 5;
                    break;
            }
            return x;
        }
        public string GetGrade(string Id)
        {
            return Id[0].ToString() + Id[1].ToString() + Id[2].ToString();
        }
    }
}