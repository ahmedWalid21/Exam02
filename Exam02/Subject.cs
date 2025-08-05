using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam02
{
    internal class Subject
    {
        public int SubjectId { get; set; }
        public string Name { get; set; }
        public Exam ExamSubject { get; set; }
        public Subject(int subId, string name)
        {
            this.SubjectId = subId;
            this.Name = name;
        }

        public void createExam()
        {
            int kind;
            do
            {
                Console.Write("type Exam 1: Final , 2:practical: ");
            } while (!int.TryParse(Console.ReadLine(), out kind) || kind != 1 && kind != 2);
            int num;
            do
            {
                Console.Write("enter number of question: ");
            } while (!int.TryParse(Console.ReadLine(), out num) || num <= 0);
            int time;
            do
            {
                Console.Write("enter exam time: ");
            } while (!int.TryParse(Console.ReadLine(), out time));


            ExamSubject = (kind == 1) ? new FinalExam(time, num) : new PracticalExam(time, num);
            

            for (int i = 0; i < num; i++)
            {
                int qtype;
                do
                {
                    Console.WriteLine("enter number of question 1:MCQ / 2: true or false");
                } while (!int.TryParse(Console.ReadLine(), out qtype) || qtype != 1 && qtype != 2);
                Console.Write("enter Header: ");
                string header = Console.ReadLine();
                Console.Write("enter Body: ");
                string bodyy = Console.ReadLine();
                int marks;
                do
                {
                    Console.Write("Mark: ");
                } while (!int.TryParse(Console.ReadLine(), out marks));

                Question q;
                if (qtype == 1)
                {
                    q = new MCQquestion(header, bodyy, marks);
                    q.AnswerList = new Answer[3];
                    for (int b = 0; b < 3; b++)
                    {
                        Console.WriteLine($"enter answer{b + 1}");
                        string input = Console.ReadLine();
                        q.AnswerList[b] = new Answer(b + 1, input);

                    }
                }
                else
                {
                    q = new TrueOrFalsequestion(header, bodyy, marks);
                    q.AnswerList = new Answer[2];
                    q.AnswerList[0] = new Answer(1, "True");
                    q.AnswerList[1] = new Answer(2, "False");
                }


                int rightId;
                bool isId = false;
                do
                {
                    Console.Write("enter correct answer id:");
                    if (int.TryParse(Console.ReadLine(), out rightId))
                    {
                        foreach (Answer a in q.AnswerList)
                        {
                            if (a.AnswerId == rightId)
                            {
                                q.RightAnswer = a;
                                isId = true;
                                break;
                            }
                        }
                    }
                    if (!isId)
                        Console.WriteLine("invalid answer iD");
                } while (!isId);

                ExamSubject.Questions[i] = q; ;

            }



        }
    }

}

