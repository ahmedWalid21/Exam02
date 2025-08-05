namespace Exam02
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
            
                Subject s = new Subject(1, "C#");
                s.createExam();
                Console.WriteLine($" Starting Exam  {s.Name}");
                s.ExamSubject.showExam();   
            
           
        }
    }
}
