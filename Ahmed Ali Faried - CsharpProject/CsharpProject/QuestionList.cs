using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CsharpProject
{
    public class QuestionList : List<Question>, ICloneable
    {
        private readonly string _logFilePath;

        public QuestionList() : this($"Questions_{Guid.NewGuid():N}.log") { }
        public QuestionList(string logFileName) { _logFilePath = logFileName; }

        public new void Add(Question question)
        {
            base.Add(question);
            LogQuestion(question);
        }

        private void LogQuestion(Question q)
        {
            try
            {
                using var writer = new StreamWriter(_logFilePath, append: true);
                writer.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {q}");
                writer.WriteLine($"   Answers:");
                foreach (var a in q.AnswerList)
                    writer.WriteLine($"      - {a}");
                writer.WriteLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Warning: Could not write to log file '{_logFilePath}': {ex.Message}");
            }
        }

        public object Clone()
        {
            var clone = new QuestionList(_logFilePath);
            foreach (var q in this) clone.Add((Question)q.Clone());
            return clone;
        }

        public string LogFilePath => _logFilePath;
    }
}
