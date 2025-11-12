using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using userprofilemvc.Models;

namespace userprofilemvc.Controllers
{

    public class InsertDBController : Controller
    {
        mvcdemoEntities mvcdemo = new mvcdemoEntities();
        // GET: InsertDB
        public ActionResult Page_load()
        {
            List<StClass> st = new List<StClass>
            { new StClass {sId=1 ,sName="Kerala"} ,
            new StClass {sId=1 ,sName="TamilNadu"} ,
            new StClass {sId=1 ,sName="Goa"} ,
            new StClass {sId=1 ,sName="Karnataka"} ,
            new StClass {sId=1 ,sName="Karanthur"} ,
            };

           

            ViewBag.state = new SelectList(st, "sId", "sName");

            testcls user = new testcls();
            user.MyFacQual = getQualdata();
            return View(user);
        }

        public List<checkboxlisthelper> getQualdata()
        {
            List<checkboxlisthelper> quals = new List<checkboxlisthelper>()
            {
            new checkboxlisthelper { value ="SSLC",text="SSLC",ischecked=true},
            new checkboxlisthelper { value ="Plus two",text="Plus two",ischecked=false},
            new checkboxlisthelper { value ="Degree",text="Degree",ischecked=false},
            new checkboxlisthelper { value ="PG",text="PG",ischecked=false},
            new checkboxlisthelper { value ="Doctarate",text="Doctarate",ischecked=false},
            };
            return quals;

        }


        public ActionResult insert_submit(testcls obj, HttpPostedFileBase file, FormCollection form)
        {
            if (ModelState.IsValid)
            {
                if (file.ContentLength > 0)
                {
                    string filename = Path.GetFileName(file.FileName);
                    var s = Server.MapPath("~/PHS");
                    string pa = Path.Combine(s, filename);
                    file.SaveAs(pa);
                    var fullpath = Path.Combine("~/PHS", filename);
                    obj.photo = fullpath;
                }
                List<StClass> st = new List<StClass>
            { 
                    new StClass {sId=1 ,sName="Kerala"} ,
                    new StClass {sId=1 ,sName="TamilNadu"} ,
                    new StClass {sId=1 ,sName="kalaala"} ,
                    new StClass {sId=1 ,sName="Karnataka"} ,
                    new StClass {sId=1 ,sName="Karanthur"}
            };

                int selectedtateid = Convert.ToInt32(form["selstates"]);
                StClass selectedItem = st.FirstOrDefault(c => c.sId == selectedtateid);
                obj.sId = selectedItem.sId;
                obj.sName = selectedItem.sName;
                ViewBag.state = new SelectList(st, "sId", "sName");

                var quid = string.Join(",", obj.selectedqual);
                obj.qualification = quid;
                obj.MyFacQual = getQualdata();

                mvcdemo.pro_insert(obj.name, obj.age, obj.address, obj.email, obj.photo, obj.gender, obj.sName, obj.qualification, obj.username, obj.password);
                obj.msg = "User Registration Completed";
                return View("Page_load", obj);
            }

            else
            {
                List<StClass> st = new List<StClass>

            { 
                      new StClass {sId=1 ,sName="Kerala"} ,
                      new StClass {sId=2 ,sName="TamilNadu"} ,
                      new StClass {sId=3 ,sName="Goa"} ,
                      new StClass {sId=4 ,sName="Karnataka"} ,
                      new StClass {sId=5 ,sName="Karanthur"}
            };

                ViewBag.state = new SelectList(st, "sId", "sName");
                obj.MyFacQual = getQualdata();
                return View("Page_load", obj);

            }
                           
        }
    }
}