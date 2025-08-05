using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam02
{
    internal class MCQquestion : Question
    {
        public MCQquestion(string headerofQues, string body, int mark) : base(headerofQues, body, mark)
        {
        }

        public override void ShowQuestion()
        {
            Console.WriteLine($"{HeaderofQues}");
            Console.WriteLine($"Body: {Body}");
            Console.WriteLine($"Mark:{Mark}");
            foreach(Answer a in AnswerList)
                Console.WriteLine(a);
        }
    }
}
