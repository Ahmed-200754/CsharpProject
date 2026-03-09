using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CsharpProject
{
    public class ChooseOneQuestion : Question
    {
        public ChooseOneQuestion() : base() { }
        public ChooseOneQuestion(string body, int marks) : base(body, marks) { }
        public ChooseOneQuestion(string header, string body, int marks, AnswerList answers)
            : base(header, body, marks, answers) { }

        public override void Display()
        {
            PrintHeader();
            Console.Write(AnswerList.ToString());
        }

        public override void DisplayCorrectAnswer()
        {
            var correct = AnswerList.GetCorrectAnswers();
            Console.WriteLine($"    Correct Answer: {(correct.Count > 0 ? correct[0].AnswerText : "N/A")}");
        }

        public override object Clone() =>
            new ChooseOneQuestion(Header, Body, Marks, (AnswerList)AnswerList.Clone());

        public override string ToString() => $"MCQ1| {base.ToString()}";
    }
}
