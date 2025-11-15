using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exceptions
{
    public class Group
    {
        public string GroupNo { get; set; }
        public int StudentLimit { get; set; }

        private Student[] Students;

        public Group(string groupNo, int studentLimit)
        {
            if (!CheckGroupNo(groupNo))
                throw new Exception("GroupNo formatı doğru deyil! (Misal: AB123)");

            if (studentLimit < 5 || studentLimit > 18)
                throw new Exception("Student limit 5 - 18 arası olmalıdır!");

            GroupNo = groupNo;
            StudentLimit = studentLimit;
            Students = new Student[0];
        }

        public bool CheckGroupNo(string groupNo)
        {
            if (groupNo.Length != 5) return false;

            if (!char.IsLetter(groupNo[0]) || !char.IsLetter(groupNo[1]))
                return false;

            if (!char.IsDigit(groupNo[2]) ||
                !char.IsDigit(groupNo[3]) ||
                !char.IsDigit(groupNo[4]))
                return false;

            return true;
        }

        public void AddStudent(Student s)
        {
            if (Students.Length >= StudentLimit)
            {
                Console.WriteLine("Qrup doludur! Student əlavə etmək olmur.");
                return;
            }

            Array.Resize(ref Students, Students.Length + 1);
            Students[Students.Length - 1] = s;
        }

        public Student GetStudent(int? id)
        {
            if (id == null)
                return null;

            return Students.FirstOrDefault(s => s.Id == id);
        }

        public Student[] GetAllStudents()
        {
            return Students;
        }
    }

}
