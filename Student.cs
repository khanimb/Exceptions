using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exceptions
{
    public class Student
    {
        private static int _idCounter = 0;

        public int Id { get; }
        public string Fullname { get; set; }
        public int Point { get; set; }

        public Student(string fullname, int point)
        {
            if (string.IsNullOrWhiteSpace(fullname))
                throw new Exception("Fullname boş ola bilməz!");

            if (point < 0 || point > 100)
                throw new Exception("Point 0-100 arası olmalıdır!");

            _idCounter++;
            Id = _idCounter;

            Fullname = fullname;
            Point = point;
        }

        public void StudentInfo()
        {
            Console.WriteLine($"ID: {Id}, Fullname: {Fullname}, Point: {Point}");
        }
    }

}
