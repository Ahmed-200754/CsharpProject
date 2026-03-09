using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CsharpProject
{
    public class Answer : ICloneable, IComparable<Answer>
    {
        public string AnswerText { get; set; }
        public bool IsCorrect { get; set; }

        public Answer() : this("", false) { }
        public Answer(string text) : this(text, false) { }
        public Answer(string text, bool isCorrect) { AnswerText = text; IsCorrect = isCorrect; }

        public object Clone() => new Answer(AnswerText, IsCorrect);
        public int CompareTo(Answer? o) => o is null ? 1 : string.Compare(AnswerText, o.AnswerText, StringComparison.Ordinal);
        public override string ToString() => $"{AnswerText}{(IsCorrect ? " ✓" : "")}";
        public override bool Equals(object? obj) => obj is Answer a && AnswerText == a.AnswerText;
        public override int GetHashCode() => AnswerText.GetHashCode();
    }
}
