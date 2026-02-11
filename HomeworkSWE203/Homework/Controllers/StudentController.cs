using Microsoft.AspNetCore.Mvc;
using Homework.Models;
using System;



namespace Homework.Controllers
{
    public class StudentsController : Controller
    {
        public IActionResult Index()
        {
            
            var all = Repository.Students;
            ViewBag.TotalStudents = all.Count;
            var signedStudents = Repository.Students.Where(s => s.Signed).ToList();
            ViewBag.SignedCount = signedStudents.Count;
            return View("~/Views/Students/Index.cshtml", all);
        }

        public IActionResult Details(string id)
        {
            var student = Repository.Students.FirstOrDefault(s => s.StudentId == id);
            if (student == null)
                return NotFound();
            return View(student);
        }

        [HttpGet]
        public IActionResult Sign() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Sign(string studentID)
        {
            var student = Repository.Students.FirstOrDefault(s => s.StudentId == studentID);
            if (student == null)
            {
                ViewBag.Message = "Student not found!";
                return View();
            }

            // mark signed
            student.Signed = true;
            student.SignedAt = DateTime.Now;

            var signedStudents = Repository.Students.Where(s => s.Signed).ToList();
            ViewBag.SignedCount = signedStudents.Count;
            ViewBag.Message = $"{student.StudentId} {student.Name} {student.Surname} signed successfully.";
            return View("SignSuccess");

        }   
    }
}
