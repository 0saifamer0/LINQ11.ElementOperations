using LINQTut11.Shared;

namespace LINQTut11.ElementAt
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var questions = QuestionBank.All;

            var questionAt10 = questions.ElementAt(10);
            Console.WriteLine(questionAt10);

            //var questionAt300 = questions.ElementAt(300); // ArugumentOutOfRangeException
            var questionAt300 = questions.ElementAtOrDefault(300);
            Console.WriteLine(questionAt300); // null

            Console.ReadKey();
        }
    }
}
