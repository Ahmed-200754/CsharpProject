using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CsharpProject
{
    public class PracticeExam : Exam
    {
        public PracticeExam() : base() { }
        public PracticeExam(string title, TimeSpan duration) : base(title, duration) { }
        public PracticeExam(string title, TimeSpan duration, Subject subject) : base(title, duration, subject) { }
        public PracticeExam(string title, TimeSpan duration, Subject subject, QuestionList questions)
            : base(title, duration, subject, questions) { }

        public override void ShowExam()
        {
            PrintExamHeader();
            Console.WriteLine("   PRACTICE EXAM  — correct answers shown after each question");

            int idx = 1;
            foreach (var q in QuestionList)
            {
                Console.Write($"\n  Q{idx++}. ");
                q.Display();

                Console.Write("\n  Your answer: ");
                Console.ReadLine();

                q.DisplayCorrectAnswer();
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n  ── Practice session complete! ──\n");
            Console.ResetColor();
        }

        public override object Clone() =>
            new PracticeExam(Title, Duration, (Subject)Subject.Clone(), (QuestionList)QuestionList.Clone());

        public override string ToString() => $"PRACTICE | {base.ToString()}";
    }
}
