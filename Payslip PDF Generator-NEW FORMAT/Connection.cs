using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;

public class Connection
{
    public static string GetConnectionString()
    {
        string sConnString = ConfigurationManager.ConnectionStrings["ES_ConnectionString"].ConnectionString;
   
        sConnString += "pwd=sql2026*gh";
        return sConnString;
    }

    public static string GetConnectionString_ESS()
    {
        string sConnString = ConfigurationManager.ConnectionStrings["ES_ESS_ConnectionString"].ConnectionString;
   
        sConnString += "pwd=sql2026*gh";
        return sConnString;
    }
}