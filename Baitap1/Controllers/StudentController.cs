using Baitap1.Data;
using Baitap1.Models.Domain;
using Baitap1.Models.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Baitap1.Models.Repository;

namespace Baitap1.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudentRepository studentRepository;

        public StudentController(IStudentRepository studentRepository)
        {
            this.studentRepository = studentRepository;
        }

        public IActionResult GetAll()
        {
            var allStudent = studentRepository.GetAll();
            return View(allStudent);
        }

        public IActionResult GetStudentById(int id)
        {
            var student = studentRepository.GetById(id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }

        [HttpGet]
        public IActionResult AddStudent()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddStudent(VMStudent model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    bool GenderData;
                    if (model.Gender == "male")
                        GenderData = true;
                    else GenderData = false;

                    var student = new Student()
                    {
                        Name = model.Name,
                        Birth = model.Birth,
                        Gender = GenderData,
                        ImgUrl = model.ImgUrl,
                        Mssv = model.Mssv,
                        Description = model.Description
                    };

                    studentRepository.Add(student);
                    return RedirectToAction("GetAll");
                }
            }
            catch (Exception ex)
            {
                TempData["errorMessage"] = ex.Message;
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult EditStudentById(int id)
        {
            var student = studentRepository.GetById(id);
            if (student == null)
            {
                TempData["errorMessage"] = "Student not found";
                return RedirectToAction("GetAll");
            }

            var vmStudent = new VMStudent()
            {
                Name = student.Name,
                Birth = student.Birth,
                Mssv = student.Mssv,
                Gender = student.Gender ? "male" : "female",
                Description = student.Description,
                ImgUrl = student.ImgUrl
            };

            ViewBag.StudentId = id;
            return View(vmStudent);
        }

        [HttpPost]
        public IActionResult EditStudentById(int id, VMStudent model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    bool GenderData;
                    if (model.Gender == "male")
                        GenderData = true;
                    else GenderData = false;

                    var student = new Student()
                    {
                        Id = id,
                        Name = model.Name,
                        Birth = model.Birth,
                        Gender = GenderData,
                        ImgUrl = model.ImgUrl,
                        Mssv = model.Mssv,
                        Description = model.Description
                    };

                    studentRepository.Update(student);
                    return RedirectToAction("GetAll");
                }
            }
            catch (Exception ex)
            {
                TempData["errorMessage"] = ex.Message;
            }

            ViewBag.StudentId = id;
            return View(model);
        }

        public IActionResult DeleteStudentById(int id)
        {
            try
            {
                studentRepository.Delete(id);
            }
            catch (Exception ex)
            {
                TempData["errorMessage"] = ex.Message;
            }
            return RedirectToAction("GetAll");
        }
    }
}
