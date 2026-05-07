using Baitap1.Models;
using Microsoft.AspNetCore.Mvc;

namespace Baitap1.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult ListAll()
        {
            // Goi model -> ket noi CSDL lay thong tin sinh vien
            List<Student> ListStudents = new List<Student>()
            {
                new Student{ Id = 1, Name = "Đức Đạt", Age = 19, Gender = true, ImgUrl = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQxBWVQ0dDIcviaXW6DyFP4t5IxXOHE83zGBEyGoDZinHlvIkss&s", Des = "Mô tả thông tin sinh viên" },
                new Student{ Id = 2, Name = "Thùy Trâm", Age = 25, Gender = false, ImgUrl = "https://clipart-library.com/img/1421105.png", Des = "Mô tả thông tin sinh viên" },
                new Student{ Id = 3, Name = "Nhã Phương", Age = 23, Gender = false, ImgUrl = "https://clipart-library.com/img/1421105.png", Des = "Mô tả thông tin sinh viên" },
                new Student{ Id = 4, Name = "Thanh Viễn", Age = 20, Gender = true, ImgUrl = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQxBWVQ0dDIcviaXW6DyFP4t5IxXOHE83zGBEyGoDZinHlvIkss&s", Des = "Mô tả thông tin sinh viên" },
                new Student{ Id = 5, Name = "Hoàng Việt", Age = 19, Gender = true, ImgUrl = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQxBWVQ0dDIcviaXW6DyFP4t5IxXOHE83zGBEyGoDZinHlvIkss&s", Des = "Mô tả thông tin sinh viên" }
            };

            return View(ListStudents);
        }
        public ContentResult Index()
        {
            return new ContentResult()
            {
                Content = "Welcome to Student page",
                ContentType = "text/plain"
            };
        }
        [Route("File/Download-file")]
        public FileResult Indexs()
        {
            return File("/linq.pdf", "application/pdf");
        }
        [Route("Student/List")]
        public IActionResult ListOnlyStudent()
        {
            if (!Request.Query.ContainsKey("id"))
            {
                return BadRequest("Student ID is not provided");
            }

            int id = Convert.ToInt32(Request.Query["id"]);
            if (id < 1 || id > 1000)
            {
                return NotFound("Student Id not match");
            }
            return Content("Thong tin sinh vien:" + id, "text/html");
        }
        public string ListOnlyOne()
        {
            return "Liệt kê một sinh viên có id cụ thể";
        }
        public string EditStudent()
        {
            return "Chỉnh sửa thông tin một sinh viên có id cụ thể";
        }
        public IActionResult ListOnlyStudent([FromQuery] int? id)
        {
            if (!id.HasValue)
            {
                return BadRequest("Student ID is not provided");
            }

            return Content($"Thong tin sinh vien {id}");
        }
        [Route("Edit-student")]
        public IActionResult EditStudents()
        {
            //return RedirectToAction("Index","Home");//chuyển hướng về Controller=Home, action=Index
            return LocalRedirect("~/Home/Index");
        }
        public string AddStudent()
        {
            return "Thêm thông tin một sinh viên ";
        }

        public string DelStudent()
        {
            return "Xóa thông tin một sinh viên";
        }
    }
}
