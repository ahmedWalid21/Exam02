using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam02
{
    internal class TrueOrFalsequestion : Question
    {
        public TrueOrFalsequestion(string headerofQues, string body, int mark) : base(headerofQues, body, mark)
        {
        }

        public override void ShowQuestion()
        {
            Console.WriteLine($"Head:{HeaderofQues}");
            Console.WriteLine($"Body:{Body}");
            Console.WriteLine($"Marks:{Mark}");
            Console.WriteLine("1:True / 2: False");
        }
    }
}
