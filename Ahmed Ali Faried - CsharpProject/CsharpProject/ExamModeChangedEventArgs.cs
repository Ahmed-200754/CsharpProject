using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CsharpProject
{
    public class ExamModeChangedEventArgs : EventArgs
    {
        public ExamMode NewMode { get; }
        public string ExamTitle { get; }
        public ExamModeChangedEventArgs(ExamMode mode, string title) { NewMode = mode; ExamTitle = title; }
    }
}
