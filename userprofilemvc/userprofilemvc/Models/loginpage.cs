using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace userprofilemvc.Models
{
    public class loginpage
    {
        [Required(ErrorMessage = "UserName Required!")]
        public string username { set; get; }

        [Required(ErrorMessage = "Password Required!")]
        public string password { get; set;}

        public string msg { get; set; }
    }
}