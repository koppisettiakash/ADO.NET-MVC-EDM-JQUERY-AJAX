using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication26.Models;

namespace WebApplication26.Controllers
{
    public class EmployeeController : Controller
    {
        // GET: Employee
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ActionResult SearchEmp(string str)
        {
            AkashEntities db = new AkashEntities();
            List<Employees2> emps = db.Employees2.Where(temp => temp.EmpName.Contains(str)).ToList();
            return Json(emps, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Index1()
        {
            return View();
        }

        [HttpPost]
        public ActionResult InsertEmp(Employees2 emp)
        {
            AkashEntities db = new AkashEntities();
            db.Employees2.Add(emp);
            db.SaveChanges();
            return Content("Successfully Inserted");
        }

        public ActionResult Index2()
        {
            return View();
        }

        [HttpPost]
        public ActionResult UpdateEmp(Employees2 emp)
        {
            AkashEntities db = new AkashEntities();
            Employees2 e = db.Employees2.Where(temp => temp.EmpId == emp.EmpId).FirstOrDefault();
            e.EmpName = emp.EmpName;
            e.Salary = emp.Salary;
            db.SaveChanges();
            return Content("Successfully Updated");
        }

        public ActionResult Index3()
        {
            return View();
        }

        [HttpPost]
        public ActionResult DeleteEmp(int eno)
        {
            AkashEntities db = new AkashEntities();
            Employees2 e = db.Employees2.Where(temp => temp.EmpId == eno).FirstOrDefault();
            db.Employees2.Remove(e);
            db.SaveChanges();
            return Content("Successfully Deleted");
        }
    }
}