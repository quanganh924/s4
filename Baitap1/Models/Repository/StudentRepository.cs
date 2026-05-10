using Baitap1.Data;
using Baitap1.Models.Domain;
using Baitap1.Models.ViewModel;

namespace Baitap1.Models.Repository
{
    public class StudentRepository : IStudentRepository
    {
        private SchoolDbContext dbContext;

        public StudentRepository(SchoolDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public IEnumerable<Student> GetAll()
        {
            return dbContext.Students.ToList();
        }

        public Student GetById(int id)
        {
            return dbContext.Students.FirstOrDefault(p => p.Id == id);
        }

        public void Add(Student student)
        {
            dbContext.Students.Add(student);
            dbContext.SaveChanges();
        }

        public void Update(Student student)
        {
            var StudentById = dbContext.Students.FirstOrDefault(p => p.Id == student.Id);
            if (StudentById != null)
            {
                StudentById.Name = student.Name;
                StudentById.Birth = student.Birth;
                StudentById.Gender = student.Gender;
                StudentById.ImgUrl = student.ImgUrl;
                StudentById.Mssv = student.Mssv;
                StudentById.Description = student.Description;
            }
            dbContext.Update(StudentById);
            dbContext.SaveChanges();
        }

        public void AddStudent(VMStudent Model)
        {
            bool GenderData;
            if (Model.Gender == "male")
                GenderData = true;
            else GenderData = false;

            var student = new Student()
            {
                Name = Model.Name,
                Birth = Model.Birth,
                Gender = GenderData,
                ImgUrl = Model.ImgUrl,
                Mssv = Model.Mssv,
                Description = Model.Description
            };

            dbContext.Students.Add(student);
            dbContext.SaveChanges();
        }

        public void Delete(int id)
        {
            var student = dbContext.Students.FirstOrDefault(p => p.Id == id);
            dbContext.Students.Remove(student);
            dbContext.SaveChanges();
        }
    }
}
