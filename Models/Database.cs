using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;

namespace TRATOBIS.Models
{
    public class Database
    {
        //public static string constr = @"Data Source=DESKTOP-9S6NL8N;Initial Catalog=MVPwebsite;Integrated Security=true";
        public static string constr = @"workstation id=MVPdatabase.mssql.somee.com;packet size=4096;user id=ahmedu123_SQLLogin_1;pwd=9labkbpkia;data source=MVPdatabase.mssql.somee.com;persist security info=False;initial catalog=MVPdatabase;TrustServerCertificate=True";

        public SqlConnection con = new SqlConnection(constr);
    }
}