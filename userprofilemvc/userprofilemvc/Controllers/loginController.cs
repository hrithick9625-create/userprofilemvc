using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using userprofilemvc.Models;

namespace userprofilemvc.Controllers
{
    public class loginController : Controller
    {
        mvcdemoEntities dbobj = new mvcdemoEntities();
        // GET: login
        public ActionResult login_load()
        {
            return View();
        }
        public ActionResult login_click(loginpage obj)
        {
            if (ModelState.IsValid)
            {
                ObjectParameter op = new ObjectParameter("status", typeof(int));
                dbobj.sp_loginreg(obj.username, obj.password,op);
                int val = Convert.ToInt32(op.Value);
                if (val == 1) 
                {
                    Session["uname"] = obj.username;
                    return RedirectToAction("Home");
                }
                else
                {
                    obj.msg = "Invalid Username or Password..!!";
                    return View("login_load", obj);
                }
            }
            else
            {
                ModelState.Clear();
                obj.msg = "Invalid Login";
                return View("login_load", dbobj);
            }

        }

        public ActionResult Home()
        {
            return View();
        }

    }

}