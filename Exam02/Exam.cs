using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam02
{
    internal abstract class Exam
    {
        public int Time {  get; set; }
        public int NumofQues {  get; set; }
        public Question[]Questions { get; set; }

        public Exam(int time,int num)
        {
            this.Time = time;
            this.NumofQues = num;
            Questions= new Question[num];
        }
        public abstract void showExam();
    }
}
