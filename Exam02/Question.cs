using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam02
{
    internal abstract class Question
    {
        public string HeaderofQues {  get; set; }
       public  string Body {  get; set; }
        public int Mark {  get; set; }
        public Answer[] AnswerList { get; set; }
       public  Answer RightAnswer {  get; set; }
        public Question(string headerofQues, string body, int mark)
        {
            this.HeaderofQues = headerofQues;
            this.Body = body;
            this.Mark = mark;
        }

        public abstract void ShowQuestion();
    }
}
