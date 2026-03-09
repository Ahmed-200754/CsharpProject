using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CsharpProject
{
    public class FinalExam : Exam
    {
        public int PassingScore { get; set; }

        public FinalExam() : this("Final Exam", TimeSpan.FromHours(2)) { }
        public FinalExam(string title, TimeSpan duration) : this(title, duration, new Subject()) { }
        public FinalExam(string title, TimeSpan duration, Subject subject)
            : this(title, duration, subject, new QuestionList()) { }
        public FinalExam(string title, TimeSpan duration, Subject subject, QuestionList questions)
            : base(title, duration, subject, questions) { PassingScore = 60; }

        public override void ShowExam()
        {
            PrintExamHeader();
            Console.WriteLine("   FINAL EXAM  — answers will NOT be shown");

            int idx = 1;
            foreach (var q in QuestionList)
            {
                Console.Write($"\n  Q{idx++}. ");
                q.Display();
                Console.Write("\n  Your answer: ");
                Console.ReadLine();
            }

            Console.WriteLine("\n  ── Exam submitted. Results will be announced later. ──\n");
        }

        public override object Clone() =>
            new FinalExam(Title, Duration, (Subject)Subject.Clone(), (QuestionList)QuestionList.Clone())
            { PassingScore = PassingScore };

        public override string ToString() => $"FINAL | PassMark:{PassingScore}% | {base.ToString()}";
    }
}
