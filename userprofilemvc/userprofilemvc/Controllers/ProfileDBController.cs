using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using userprofilemvc.Models;

namespace userprofilemvc.Controllers
{
    public class ProfileDBController : Controller
    {
        mvcdemoEntities dbobj = new mvcdemoEntities();
        // GET: ProfileDB
        public ActionResult Profile_Load()
        {
            string un = "test1";
            var getdata = dbobj.sp_profileview(un).FirstOrDefault();
            return View(new UproProfile
            {
                name = getdata.Name,
                address =getdata.Address,
                age = getdata.Age,
                email =getdata.Email,
                photo=getdata.Photo,
                gender=getdata.Gender
            }) ;

        }
        public ActionResult Profile_updating(UproProfile obj)
        {
            string un = "test1";
            dbobj.sp_prfileupdate(obj.name,obj.age,obj.address,obj.email,un);
            return RedirectToAction("Profile_Load");

        }
    }
}