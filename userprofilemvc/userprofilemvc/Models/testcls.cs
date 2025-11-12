using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace userprofilemvc.Models
{

    public class StClass
    { 
        public int sId { set; get; }
        public string sName { set; get; }
    }

    public class  checkboxlisthelper
    {
        public string value { get; set; }
        public string text { get; set; }
        public bool ischecked { get; set; }
    }

    public class testcls
    {
        public int sId { set; get; }
        public string sName { set; get; }

        public List<checkboxlisthelper> MyFacQual { set; get; }
        public string[] selectedqual { get; set; }

        [Required(ErrorMessage = "Name is Required")]
        public string name { set; get; }

        [Range(18, 60, ErrorMessage = "Enter Valid Age")]
        public int age { set; get; }

        [Required(ErrorMessage = "Address is Required")]
        public string address { set; get; }

        [EmailAddress(ErrorMessage = "Email is Required")]
        public string email { set; get; }

       
        public string photo { set; get; }

       
        public string gender { set; get; }

      
        public string state
        { set; get; }

    
        public string qualification { get; set; }

     
        public string username { get; set; }


        public string password { get; set; }
        [Compare("password", ErrorMessage = "Password Missmatch is Required")]
        public string cpassword { get; set; }

        public string msg { set; get; }
    }
}