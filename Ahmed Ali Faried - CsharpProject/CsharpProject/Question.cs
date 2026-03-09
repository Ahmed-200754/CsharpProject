using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CsharpProject
{
    public abstract class Question : ICloneable, IComparable<Question>
    {
        public string Header { get; set; }
        public string Body { get; set; }
        public int Marks { get; set; }
        public AnswerList AnswerList { get; set; }

        protected Question() : this("", "", 1) { }
        protected Question(string body, int marks) : this("", body, marks) { }
        protected Question(string header, string body, int marks)
            : this(header, body, marks, new AnswerList()) { }
        protected Question(string header, string body, int marks, AnswerList answers)
        {
            Header = header; Body = body; Marks = marks; AnswerList = answers;
        }

        public abstract void Display();

        public abstract void DisplayCorrectAnswer();

        public abstract object Clone();
        public int CompareTo(Question? other) => other is null ? 1 : Marks.CompareTo(other.Marks);
        public override bool Equals(object? obj) => obj is Question q && Body == q.Body && Header == q.Header;
        public override int GetHashCode() => HashCode.Combine(Header, Body);
        public override string ToString() => $"[{Marks} marks] {Header} | {Body}";

        protected void PrintHeader()
        {
            Console.WriteLine($"\n  ─────────────────────────────────────────");
            if (!string.IsNullOrWhiteSpace(Header))
                Console.WriteLine($"  Header : {Header}");
            Console.WriteLine($"  Question ({Marks} mark{(Marks > 1 ? "s" : "")}): {Body}");
        }
    }

}
