using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CsharpProject
{
    public class AnswerList : List<Answer>, ICloneable
    {
        public AnswerList() { }
        public AnswerList(IEnumerable<Answer> answers) : base(answers) { }

        public List<Answer> GetCorrectAnswers() => FindAll(a => a.IsCorrect);

        public object Clone()
        {
            var clone = new AnswerList();
            foreach (var a in this) clone.Add((Answer)a.Clone());
            return clone;
        }

        public override string ToString()
        {
            var sb = new StringBuilder();
            char label = 'A';
            foreach (var a in this) sb.AppendLine($"   {label++}. {a.AnswerText}");
            return sb.ToString();
        }
    }
}
