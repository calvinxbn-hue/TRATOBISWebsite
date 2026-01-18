using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TRATOBIS.Models
{
    public class Users
    {
        public int Account_id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string ContactNumber { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Roles { get; set; }
    }
}