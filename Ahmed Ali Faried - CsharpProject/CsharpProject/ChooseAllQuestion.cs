using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CsharpProject
{
    public class ChooseAllQuestion : Question
    {
        public ChooseAllQuestion() : base() { }
        public ChooseAllQuestion(string body, int marks) : base(body, marks) { }
        public ChooseAllQuestion(string header, string body, int marks, AnswerList answers)
            : base(header, body, marks, answers) { }

        public override void Display()
        {
            PrintHeader();
            Console.WriteLine("  (Select ALL that apply)");
            Console.Write(AnswerList.ToString());
        }

        public override void DisplayCorrectAnswer()
        {
            var correct = AnswerList.GetCorrectAnswers();
            Console.Write("  Correct Answers: ");
            Console.WriteLine(correct.Count > 0
                ? string.Join(", ", correct.ConvertAll(a => a.AnswerText))
                : "N/A");
        }

        public override object Clone() =>
            new ChooseAllQuestion(Header, Body, Marks, (AnswerList)AnswerList.Clone());

        public override string ToString() => $"MCQA| {base.ToString()}";
    }

}
