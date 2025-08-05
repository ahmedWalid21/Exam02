using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam02
{
    internal class PracticalExam : Exam
    {
        public PracticalExam(int time, int num) : base(time, num)
        {
             Questions = new Question[num];
        }

        public override void showExam()
        {
            for(int i=0; i<Questions.Length; i++)
            {
                Question qu=Questions[i];
                qu.ShowQuestion();
                Console.WriteLine("enter answer id : ");
                int input=int.Parse(Console.ReadLine());

                Console.WriteLine($"Correct Answer: {qu.RightAnswer?.AnswerText ?? "not valid"}");

            }


        }
    }
}
