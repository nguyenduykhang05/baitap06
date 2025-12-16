using Lab05.DAL;
using System.Collections.Generic;
using System.Linq;

namespace Lab05.BUS
{
    public class FacultyService
    {
        // Lấy danh sách khoa
        public List<Faculty> GetAll()
        {
            using (StudentModel db = new StudentModel())
            {
                return db.Faculties.ToList();
            }
        }

        // Tìm khoa theo ID
        public Faculty GetById(int facultyID)
        {
            using (StudentModel db = new StudentModel())
            {
                return db.Faculties.FirstOrDefault(f => f.FacultyID == facultyID);
            }
        }
    }
}