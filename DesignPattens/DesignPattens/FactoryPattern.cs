using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPattens
{
    interface database
    {
        string[] Showdata();
    }
    internal class SqlData : database
    {
        public string[] Showdata()
        {
            string[] data = { "India", "SwitzerLand", "UK" };
            return data;
        }
    }
    internal class OracleData : database
    {
        public string[] Showdata()
        {
            string[] data = { "RCB", "GI", "CSK" };
            return data;

        }
    }
    internal class MYSqlData : database
    {
        public string[] Showdata()
        {
            string[] data = { "Kedernath", "Badrinath", "Kaasi" };
            return data;

        }
    }

    class FactoryPattern
    {
        //return the instance based upon the input 
        public static database GetInstance(int i)
        {
            if (i == 1)
            {
                return new SqlData();
            }
            if (i == 2)
            {
                return new OracleData();
            }
            else
            {
                return new MYSqlData();
            }

        }
    }
}
