using Lab05.DAL;
using System.Collections.Generic;
using System.Linq;

namespace Lab05.BUS
{
    public class MajorService
    {
        // Lấy chuyên ngành theo khoa
        public List<Major> GetByFaculty(int facultyID)
        {
            using (StudentModel db = new StudentModel())
            {
                return db.Majors
                         .Where(m => m.FacultyID == facultyID)
                         .ToList();
            }
        }

        // Lấy tất cả chuyên ngành
        public List<Major> GetAll()
        {
            using (StudentModel db = new StudentModel())
            {
                return db.Majors.ToList();
            }
        }
    }
}