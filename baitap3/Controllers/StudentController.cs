using baitap3.Models;
using Microsoft.AspNetCore.Mvc;

namespace baitap3.Controllers
{
    public class StudentController : Controller
    {
        private static List<Student> RegisteredStudents = new List<Student>();

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ShowKQ(Student student)
        {
            RegisteredStudents.Add(student);

            int sameMajorCount = RegisteredStudents
                .Count(s => s.ChuyenNganh == student.ChuyenNganh);

            ViewBag.MSSV = student.MSSV;
            ViewBag.HoTen = student.HoTen;
            ViewBag.ChuyenNganh = student.ChuyenNganh;
            ViewBag.SameMajorCount = sameMajorCount;

            return View();
        }
    }
}
