using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CsharpProject
{ 
    public class Subject : ICloneable, IComparable<Subject>
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public int CreditHours { get; set; }

        public Subject() : this("Unknown", "UNK000", 3) { }
        public Subject(string name, string code) : this(name, code, 3) { }
        public Subject(string name, string code, int creditHours)
        {
            Name = name; Code = code; CreditHours = creditHours;
        }

        public object Clone() => new Subject(Name, Code, CreditHours);
        public int CompareTo(Subject? other) => other is null ? 1 : string.Compare(Code, other.Code, StringComparison.Ordinal);
        public override string ToString() => $"[{Code}] {Name} ({CreditHours} cr.)";
        public override bool Equals(object? obj) => obj is Subject s && Code == s.Code;
        public override int GetHashCode() => Code.GetHashCode();
    }
}
