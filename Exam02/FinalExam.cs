using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam02
{
    internal class FinalExam : Exam
    {
        public FinalExam(int time, int num) : base(time, num)
        {
            Questions = new Question[num];

        }

        public override void showExam()
        {
            int grade = 0;
            bool flag;
            for (int i=0; i<Questions.Length; i++)
            {
                Question qu = Questions[i];
                qu.ShowQuestion();
                Console.WriteLine("Enter answer id : ");
                 flag =int.TryParse(Console.ReadLine(),out int idAnswer);
                if(flag)
                {
                    if (qu.RightAnswer.AnswerId == idAnswer)
                    {
                        grade = qu.Mark;
                    }
                }

            }
            Console.WriteLine($"All Grade: {grade}");
        }

        public int allMarks()
        {
            int sum = 0;
            foreach(Question question in Questions)
            {
                sum += question.Mark;
            }
            return sum;
        }



    }
}
