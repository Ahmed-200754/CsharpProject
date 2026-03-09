using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CsharpProject
{
    public class TrueFalseQuestion : Question
    {
        public TrueFalseQuestion() : base() { }
        public TrueFalseQuestion(string body, int marks) : base(body, marks) { }
        public TrueFalseQuestion(string header, string body, int marks) : base(header, body, marks)
        {
            AnswerList.Add(new Answer("True", false));
            AnswerList.Add(new Answer("False", false));
        }

        public override void Display()
        {
            PrintHeader();
            Console.WriteLine("   A. True");
            Console.WriteLine("   B. False");
        }

        public override void DisplayCorrectAnswer()
        {
            var correct = AnswerList.GetCorrectAnswers();
            Console.WriteLine($"    Correct Answer: {(correct.Count > 0 ? correct[0].AnswerText : "N/A")}");
        }

        public override object Clone() =>
            new TrueFalseQuestion(Header, Body, Marks) { AnswerList = (AnswerList)AnswerList.Clone() };

        public override string ToString() => $"TF  | {base.ToString()}";
    }
}
