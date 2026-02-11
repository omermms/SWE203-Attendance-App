using Microsoft.AspNetCore.Mvc;
using Homework.Models;
using System;


namespace Homework.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            
            var signedStudents = Repository.Students.Where(s => s.Signed).ToList();
            ViewBag.CourseCode = "SWE203";
            ViewBag.CourseName = "Web Programming";
            ViewBag.Today = DateTime.Now.ToString("dd MMMM yyyy");
            ViewBag.SignedCount = signedStudents.Count;
            return View("~/Views/Home/Index.cshtml", signedStudents);
        }

    }
}