using Lab05.DAL;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Migrations;
using System.Linq;

namespace Lab05.BUS
{
    public class StudentService
    {
        public List<Student> GetAll()
        {
            using (StudentModel context = new StudentModel())
            {
                return context.Students
                    .Include(s => s.Faculty)
                    .Include(s => s.Major)
                    .ToList();
            }
        }

        public List<Student> GetAllHasNoMajor()
        {
            using (StudentModel context = new StudentModel())
            {
                return context.Students
                    .Include(s => s.Faculty)
                    .Where(s => s.MajorID == null)
                    .ToList();
            }
        }

        public void InsertUpdate(Student s)
        {
            using (StudentModel context = new StudentModel())
            {
                context.Students.AddOrUpdate(s);
                context.SaveChanges();
            }
        }

        public void Delete(string studentId)
        {
            using (StudentModel context = new StudentModel())
            {
                var st = context.Students.FirstOrDefault(x => x.StudentID == studentId);
                if (st != null)
                {
                    context.Students.Remove(st);
                    context.SaveChanges();
                }
            }
        }
    }
}