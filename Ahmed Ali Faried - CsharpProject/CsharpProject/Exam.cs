using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CsharpProject
{
    public abstract class Exam : ICloneable, IComparable<Exam>
    {
        public string Title { get; set; }
        public TimeSpan Duration { get; set; }
        public int NumberOfQuestions => QuestionList.Count;
        public Subject Subject { get; set; }
        public QuestionList QuestionList { get; set; }

        public Dictionary<Question, AnswerList> QuestionAnswerDict { get; set; }

        private ExamMode _mode = ExamMode.Queued;
        public ExamMode Mode
        {
            get => _mode;
            set
            {
                _mode = value;
                if (_mode == ExamMode.Starting)
                    OnExamStarting(new ExamModeChangedEventArgs(_mode, Title));
            }
        }

        public event ExamModeChangedHandler? ExamModeChanged;

        protected virtual void OnExamStarting(ExamModeChangedEventArgs e) =>
            ExamModeChanged?.Invoke(this, e);

        protected Exam() : this("Untitled Exam", TimeSpan.FromHours(1), new Subject()) { }
        protected Exam(string title, TimeSpan duration) : this(title, duration, new Subject()) { }
        protected Exam(string title, TimeSpan duration, Subject subject)
            : this(title, duration, subject, new QuestionList()) { }
        protected Exam(string title, TimeSpan duration, Subject subject, QuestionList questions)
        {
            Title = title;
            Duration = duration;
            Subject = subject;
            QuestionList = questions;
            QuestionAnswerDict = new Dictionary<Question, AnswerList>();
        }

        public abstract void ShowExam();

        public abstract object Clone();
        public int CompareTo(Exam? other) => other is null ? 1 : Duration.CompareTo(other.Duration);
        public override bool Equals(object? obj) => obj is Exam e && Title == e.Title && Subject.Equals(e.Subject);
        public override int GetHashCode() => HashCode.Combine(Title, Subject);
        public override string ToString() =>
            $"{GetType().Name} | {Title} | Subject: {Subject.Name} | Duration: {Duration:hh\\:mm} | Questions: {NumberOfQuestions} | Mode: {Mode}";

        protected void PrintExamHeader()
        {
            Console.WriteLine($"\n  ╔════════════════════════════════════════════════════╗");
            Console.WriteLine($"  ║  {Title,-44}      ║");
            Console.WriteLine($"  ║  Subject : {Subject.Name,-35}     ║");
            Console.WriteLine($"  ║  Duration: {Duration:hh\\:mm} hrs   Mode: {Mode,-22}║");
            Console.WriteLine($"  ╚════════════════════════════════════════════════════╝");
        }
    }
}
