using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;

namespace Assignment4_2
{
    public class StudentManager
    {
        private readonly List<Student> students =
            new List<Student>();

        public List<Student> GetStudents()
        {
            return new List<Student>(students);
        }

        public bool AddStudent(Student student)
        {
            bool exists = students.Any(
                s => s.StudentId == student.StudentId);

            if (exists)
            {
                return false;
            }

            students.Add(student);

            return true;
        }

        public bool DeleteStudent(string studentId)
        {
            Student student = students.FirstOrDefault(
                s => s.StudentId == studentId);

            if (student == null)
            {
                return false;
            }

            students.Remove(student);

            return true;
        }

        public Student GetHighestGPA()
        {
            return students
                .OrderByDescending(s => s.GPA)
                .FirstOrDefault();
        }

        public void SaveHighestGPA(string filePath)
        {
            Student student = GetHighestGPA();

            if (student == null)
            {
                throw new InvalidOperationException(
                    "No students available.");
            }

            string details =
                $"Student ID: {student.StudentId}\n" +
                $"Student Name: {student.StudentName}\n" +
                $"GPA: {student.GPA:F2}";

            File.WriteAllText(filePath, details);
        }
    }
}