using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CsharpProject
{
    public class Student
    {
        public string Name { get; set; }
        public string StudentId { get; set; }

        public Student() : this("Unknown", "000") { }
        public Student(string name, string id) { Name = name; StudentId = id; }

        public void OnExamStarting(object sender, ExamModeChangedEventArgs e)
        {
            Console.WriteLine($"   NOTIFICATION → Student [{StudentId}] {Name}: Exam '{e.ExamTitle}' is NOW STARTING!");
        }

        public override string ToString() => $"Student({StudentId}) {Name}";
    }
}
