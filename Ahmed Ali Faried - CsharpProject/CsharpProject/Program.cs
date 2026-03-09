using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
namespace CsharpProject
{
    public delegate void ExamModeChangedHandler(object sender, ExamModeChangedEventArgs e);

    public enum ExamMode { Queued, Starting, Finished }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("╔══════════════════════════════════════════════════╗");
            Console.WriteLine("║         EXAMINATION MANAGEMENT SYSTEM            ║");
            Console.WriteLine("╚══════════════════════════════════════════════════╝\n");

            var subject = new Subject("Object-Oriented Programming", "CS301", 3);

            var tf = new TrueFalseQuestion("OOP Basics", "C# supports multiple inheritance via classes.", 2);
            tf.AnswerList[1].IsCorrect = true;

            var mcq1Answers = new AnswerList
        {
            new Answer("Encapsulation", false),
            new Answer("Polymorphism", false),
            new Answer("Abstraction",  false),
            new Answer("Compilation",  true )
        };
            var mcq1 = new ChooseOneQuestion("OOP Pillars", "Which is NOT a pillar of OOP?", 3, mcq1Answers);

            var mcqAllAnswers = new AnswerList
        {
            new Answer("abstract",  true ),
            new Answer("interface", true ),
            new Answer("sealed",    false),
            new Answer("virtual",   true )
        };
            var mcqAll = new ChooseAllQuestion("C# Keywords",
                "Which keywords can be used to define a contract or polymorphic behaviour?", 4, mcqAllAnswers);

            var qList = new QuestionList("CS301_Questions.log");
            qList.Add(tf);
            qList.Add(mcq1);
            qList.Add(mcqAll);

            var practiceExam = new PracticeExam(
                "CS301 Practice Exam",
                TimeSpan.FromMinutes(30),
                subject,
                qList);

            var finalExam = new FinalExam(
                "CS301 Final Exam",
                TimeSpan.FromHours(2),
                subject,
                qList);

            var students = new List<Student>
        {
            new Student("Ahmed Ali", "S001"),
            new Student("Mahmoud Ayman",     "S002"),
            new Student("Sama Mohamed",   "S003"),
        };

            Console.WriteLine("  Enrolled students:");
            foreach (var s in students)
            {
                Console.WriteLine($"    • {s}");
                practiceExam.ExamModeChanged += s.OnExamStarting;
                finalExam.ExamModeChanged += s.OnExamStarting;
            }
            Console.WriteLine();

            var clonedFinal = (FinalExam)finalExam.Clone();

            var exams = new List<Exam> { finalExam, practiceExam };
            exams.Sort();
            Console.WriteLine("  Exams sorted by duration:");
            foreach (var e in exams) Console.WriteLine($"    {e.Duration:hh\\:mm}  {e.Title}");
            Console.WriteLine();

            Console.WriteLine("────────────────────────────────────────────────");
            Console.Write("  Select exam type to run  [P = Practice | F = Final]: ");
            var choice = Console.ReadLine()?.Trim().ToUpper();

            Exam selectedExam = choice == "F" ? finalExam : practiceExam;

            Console.WriteLine("\n  Starting Exam Mode");
            selectedExam.Mode = ExamMode.Starting;

            selectedExam.ShowExam();

            selectedExam.Mode = ExamMode.Finished;
            Console.WriteLine($"\n  Exam mode is now: {selectedExam.Mode}");
            Console.WriteLine($"\n  {selectedExam}\n");
        }
    }
}
