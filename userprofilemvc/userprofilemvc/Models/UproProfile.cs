using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using userprofilemvc;


namespace userprofilemvc.Models
{
    public class UproProfile
    {
        public string name { get; set; }
        public string address { get; set; }
        public int age { get; set; }
        public string email { get; set; }
        public string photo { get; set; }
        public string gender { get; set; }

        public string msg { get; set; }
    }
}