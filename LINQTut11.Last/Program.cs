using LINQTut11.Shared;

namespace LINQTut11.Last
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var questions = QuestionBank.All;

            var lastQuestion = questions.Last();
            Console.WriteLine(lastQuestion);

            var someQuestion = questions.Last(q => q.Title.Contains("A raw piece of information"));
            Console.WriteLine(someQuestion);

            //var someOtherQuestion = questions.Last(q => q.Title.Length == 0); // InvalidOperationException
            var someOtherQuestion = questions.LastOrDefault(q => q.Title.Length == 0);
            Console.WriteLine(someOtherQuestion); // null

            Console.ReadKey();
        }
    }
}
